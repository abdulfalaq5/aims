using Aims.Application.Services.Contracts;
using Aims.DataPersistence;
using AutoMapper;
using Dapper.Contrib.Extensions;
using HCML.Data.Models;
using HCML.Data.ViewModels;
using HCML.Mechanical.ViewModels;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using WorkPackStatus = HCML.Data.ViewModels.WorkPackStatus;

namespace Aims.Application.Repositories
{
    public sealed class AssetIntegrityRepository : GenericRepository<AssetIntegrityStatus>
    {
        private IMapper _mapper;
        private IEquipmentRepository _equipment;
        private IMechanicalStaticRepository _mechanicalStatic;

        private WorkPackRepository _workpack;

        public AssetIntegrityRepository(IMapper mapper, IEquipmentRepository equipment, IMechanicalStaticRepository mechanicalStatic,
            AimsDb dbContext, WorkPackRepository workPack) : base(dbContext, mapper)
        {
            _mapper = mapper;
            _equipment = equipment;
            _mechanicalStatic = mechanicalStatic;
            _workpack = workPack;
        }


        public int GetTotalIntegrityByDate(DateTime currentMonthStartDate, DateTime currentMonthEndDate)
        {
            var total = (from i in Context.AssetIntegrityStatuses
                         where i.EndDate >= currentMonthStartDate && i.EndDate <= currentMonthEndDate
                         select i.ID).Count();
            return total;
        }
        public int GetTotalIntegrityByDateOpen( DateTime currentMonthEndDate)
        {
            var total = (from i in Context.AssetIntegrityStatuses
                         where   i.EndDate <= currentMonthEndDate
                         && i.Status== AssetIntegrityStatuses.Open
                         select i.ID).Count();
            return total;
        }
        public int GetTotalIntegrityByDateInProgress( DateTime currentMonthEndDate)
        {
            var total = (from i in Context.AssetIntegrityStatuses
                         where  i.EndDate <= currentMonthEndDate
                         && i.Status == AssetIntegrityStatuses.InProgress
                         select i.ID).Count();
            return total;
        }
        public int GetTotalIntegrityByDateClosed(DateTime currentMonthStartDate, DateTime currentMonthEndDate)
        {
            var total = (from i in Context.AssetIntegrityStatuses
                         where i.EndDate >= currentMonthStartDate && i.EndDate <= currentMonthEndDate
                         && i.Status == AssetIntegrityStatuses.Closed
                         select i.ID).Count();
            return total;
        }

        public DataTableResponse<AssetIntegrityStatusViewModel> GetIntegrityByDate(DateTime currentMonthStartDate, DateTime currentMonthEndDate,int skip, int pagesize,
            string sortcolumn, string sortdirection,string searchvalue)
        {
            var total = (from i in Context.AssetIntegrityStatuses
                         join w in Context.WorkPacks on i.WorkPackId equals w.ID
                         where i.EndDate >= currentMonthStartDate && i.EndDate <= currentMonthEndDate
                         orderby sortcolumn + " "+sortdirection
                         select i);


            var lis = new DataTableResponse<AssetIntegrityStatusViewModel>();
            lis.RecordsTotal = total.Count();

            if(!string.IsNullOrEmpty(searchvalue))
            {    var filtered= total.Where(x=> x.FuncLoc.Contains(searchvalue)|| x.Description.Contains(searchvalue)|| x.InspectionType.Contains(searchvalue)||
                    x.SAPNumber.Contains(searchvalue) || x.Status.Contains(searchvalue)
                    || x.WorkPack.WpNumber.Contains(searchvalue)
                    ).Select(x => new AssetIntegrityStatusViewModel(x, x.WorkPack));
                lis.RecordsFiltered=filtered.Count();
                lis.Data = filtered.Skip(skip).Take(pagesize).ToList();

            }
            else
            {
                var filtered = total.Skip(skip).Take(pagesize).Select(x=> new AssetIntegrityStatusViewModel(x, x.WorkPack));
                lis.RecordsFiltered = total.Count();
                lis.Data=filtered.ToList();
            }
            //Mapper.Map(total, lis);
            return lis;
        }

        public IEnumerable<AssetIntegrityStatusViewModel> GetAll()
        {
            var model = (from a in Context.AssetIntegrityStatuses
                         select a).ToList();
            var data = new List<AssetIntegrityStatusViewModel>();
            _mapper.Map(model, data);

            return data;
        }

        public IEnumerable<AssetIntegrityStatusViewModel> GetByField(string? field, string? wkCenter)
        {
            var lis = new List<AssetIntegrityStatusViewModel>();
            var data = new List<AssetIntegrityStatus>();

            if (field is null && wkCenter is null)
                data = base.Get().ToList();
            else if (wkCenter is null)
                data = base.Get(d => d.FuncLoc.Contains(field??string.Empty)).ToList();
            else if (field is null)
                data = base.Get(d => d.MainWorkCenter == wkCenter).ToList();
            Mapper.Map(data, lis);
            return lis;


        }

        public Task<int> InsertRcmTaskAsync(List<RCMMaintenanceTaskListViewModel> fm)
        {
            string[] taskcodes = fm.Select(d => d.Code).ToArray();
            var temp = (from c in Context.RcmAssets
                        join e in Context.Equipments on c.EquipmentId equals e.ID
                        where taskcodes.Contains(c.TaskListHCML)
                        select new { e, c.TaskListHCML, c.TaskListMigas }).ToList();

            var rcms = (from f in fm
                        join e in temp on f.Code equals e.TaskListHCML
                        select new AssetIntegrityStatus(e.e, f)).ToList();

            Context.AssetIntegrityStatuses.AddRange(rcms.Distinct().ToArray());
            return Context.SaveChangesAsync();
        }

        internal void UpdateStatus(string status, int assetIntegrityId)
        {
            var a  = GetById(assetIntegrityId);
            a.Status=status;
            Update(a);
            Context.SaveChanges();
        }

        /// <summary>
        /// Update Integrity Status = Closed, also update workpack status = Closed.
        /// </summary>
        /// <param name="workpacknumber">WpNumber to close.</param>
        /// <param name="startDate">Actual WO start date.</param>
        /// <param name="finishDate">Actual WO finish date.</param>
        /// <returns>Number of rows affected.</returns>
        public async Task<int> CloseIntegrityStatus(string workpacknumber, DateTime startDate, DateTime finishDate)
        {
            WorkPackViewModel wp = _workpack.WPNumber(workpacknumber);
            int res = 0;

            var at = Get(x => x.WorkPackId == wp.ID).FirstOrDefault();
            if (at != null)
            {
                at.Status = AssetIntegrityStatuses.Closed;
                at.ActualStartDate=startDate;
                at.ActualFinishDate=finishDate;
                Update(at);
                res = await Context.SaveChangesAsync();
                int r = _workpack.SetStatus(wp.ID, WorkPackStatus.Closed);
            }
            return res;
        }

        public  (long, long) Create(AssetIntegrityStatusViewModel model)
        {
            var data = new AssetIntegrityStatus();
            Mapper.Map(model, data);
            var e=  _equipment.GetById(model.EquipmentId??0);
            string strategyType = string.Empty;
            if (e != null)
            {
                strategyType = e.StrategyType;
            }

            if (!string.IsNullOrEmpty(strategyType)) { 
                data.StrategyType=strategyType;
            }
            base.Insert(data);
            int rowsaffected = Context.SaveChanges();
            long res=  data.ID;

            if (data.WorkPackId.HasValue && data.WorkPackId != 0)
            {
                int r = _workpack.SetStatus(data.WorkPackId.Value, WorkPackStatus.Integrated);
            }
            long newid =res;
            return (res, newid);
        }

        private long Create(AssetIntegrityStatus m)
        {
            long r=0;
            using (SqlConnection connection = new SqlConnection(base.ConnectionString))
            {
               r=   connection.Insert<AssetIntegrityStatus>(m);
            }
            return r;
        }

        public IEnumerable<ItpmData> ItpmPlatform(DateTime start, DateTime end)
        {
            //DateTime staryear=DateTime.Parse($"01-01-{DateTime.Now.Year}"), endyear=DateTime.Parse($"12-31-{DateTime.Now.Year}");
            List<ItpmData> res = new List<ItpmData>();
            res = (from a in Context.AssetIntegrityStatuses
                        .Where(d => d.EndDate >= start && d.EndDate <= end)
                        .AsEnumerable()
                   orderby a.EndDate
                   group a by (a.EndDate ?? DateTime.Now).ToString("MMM") into gp
                   select new ItpmData(gp.Key, gp.Count(), gp.Count(d => d.ActualFinishDate <= d.EndDate
                   && d.Status == AssetIntegrityStatuses.Closed))
                ).ToList();
            return res;

        }
    }
}