using Aims.DataPersistence;
using AutoMapper;
using HCML.Data.Models;
using HCML.Data.ViewModels;
using Microsoft.EntityFrameworkCore;
using Serilog;
using ILogger = Serilog.ILogger;
using WorkPackStatus = HCML.Data.ViewModels.WorkPackStatus;

namespace Aims.Application.Repositories
{
    public sealed class WorkPackRepository : GenericRepository<WorkPack>
    {
        private ILogger _logger;
        public WorkPackRepository(AimsDb dbcontext, IMapper mapper) : base(dbcontext, mapper)
        {
            _logger = Log.ForContext<WorkPackRepository>();
        }
        public IEnumerable<WorkPackViewModel> GetAll()
        {
            var model = base.Get(null, null, "Equipment").ToList();
            var data = new List<WorkPackViewModel>();
            Mapper.Map(model, data);
            return data;
        }

        public WorkPackViewModel GetOne(int id)
        {
            var data = (from w in Context.WorkPacks.Include(d => d.Equipment)
                        where w.ID == id
                        select w
                ).FirstOrDefault();

            var model = new WorkPackViewModel();
            Mapper.Map(data, model);
            return model;
        }

        public int Edit(int id, WorkPackViewModel data, out int newid)
        {
            var model = base.GetById(id);
            if (model.Status == WorkPackStatus.Scheduled)
            {
                model.InstructionRemarks = data.InstructionRemarks;
                model.InspectionScope = data.InspectionScope;
                //model.EquipmentId = data.EquipmentId;
                //model.AssetType = data.AssetType;
                model.ModifiedBy = data.ModifiedBy;
                model.ModifiedOn = data.ModifiedOn;
                model.StartDate = data.StartDate;
                model.TargetDate = data.TargetDate;

                model.Work = data.Work;
                model.NumberOfCapacities = data.NumberOfCapacities;
                model.Duration = data.Duration;

                base.Update(model);
                int res = Context.SaveChanges();
                newid = model.ID;
                return res;
            }
            _logger.Warning("Cannot edit workpack with status!=Scheduled.");
            newid =0;
            return 0;
        }

        public async Task<int> Create(WorkPackViewModel[] model)
        {
            List<WorkPack> data;//new WorkPack[model.Length];
            data = Mapper.Map<WorkPackViewModel[], List<WorkPack>>(model);
            //data.WpNumber = NumberGenerator.RandomString();
            //base.Insert(data);
            List<WorkPack> mod = new List<WorkPack>();;
            foreach (var item in data)
            {
                if (item.StartDate > item.TargetDate)
                {
                    string error = $"Cannot create workpack for EquipmentId : {item.EquipmentId} where startdate is {item.StartDate} and targetdate is {item.TargetDate}.";
                    _logger.Error(error);

                    //data.Remove(item);
                }
                else
                {
                    mod.Add(item);
                }
            }
            await Context.WorkPacks.AddRangeAsync(mod);
            int res = await Context.SaveChangesAsync();
            return res;
        }

        public async Task<(int, int)> Create(WorkPackViewModel model)
        {
            var data = new WorkPack();
            Mapper.Map(model, data);
            if (model.StartDate >= model.TargetDate)
            {
                string error = $"Cannot create workpack for EquipmentId : {model.EquipmentId} where startdate is {model.StartDate} and targetdate is {model.TargetDate}.";
                _logger.Error(error);

                throw new Exception(error);
            }
            data.WpNumber = NumberGenerator.RandomString();
            base.Insert(data);
            int res = await Context.SaveChangesAsync();
            int newid = data.ID;
            return (res, newid);
        }

        

        /// <summary>
        /// GET WorkPack by WpNumber
        /// </summary>
        /// <param name="workpacknumber">WpNumber.</param>
        /// <returns>WorkPackViewModel, if not found return Null.</returns>
        public WorkPackViewModel WPNumber(string workpacknumber)
        {
            var data = (from w in Context.WorkPacks
                        where w.WpNumber == workpacknumber
                        select new WorkPackViewModel()
                        {
                            ID=w.ID,
                            WpNumber=w.WpNumber,
                            Status=w.Status,
                            AssetType=w.AssetType,
                            CreatedBy=w.CreatedBy,
                            CreatedOn=w.CreatedOn,
                            Duration=w.Duration,
                            EquipmentId = w.EquipmentId,
                            InspectionScope=w.InspectionScope, 
                            InstructionRemarks=w.InstructionRemarks,
                            ModifiedBy=w.ModifiedBy,
                            ModifiedOn=w.ModifiedOn,
                            NumberOfCapacities=w.NumberOfCapacities,
                            StartDate=w.StartDate,
                            TargetDate=w.TargetDate,
                            Work=w.Work
                        }
               ).FirstOrDefault();
            //var model = new WorkPackViewModel();
            //Mapper.Map(data, model);
            if (data == null)
                return null;
            return data;
        }

        public IEnumerable<WorkPackViewModel> WPNumber(string[] wpnumber)
        {
            var data = (from w in Context.WorkPacks.Include(x => x.Equipment)
                        where wpnumber.Contains(w.WpNumber)
                        select w
                ).ToList();
            var model = new List<WorkPackViewModel>();
            Mapper.Map(data, model);
            if (data == null)
                return null;
            return model;
        }

        public List<WorkPackTemplateViewModel> GetTemplateByDate(DateTime start, DateTime end)
        {
            var data = GetByDate(start, end, WorkPackStatus.Scheduled);
            var list = new List<WorkPackTemplateViewModel>();
            data.ForEach(d => list.Add(new WorkPackTemplateViewModel(d, d.InstructionRemarks)));

            return list;
        }

        public List<WorkPackViewModel> GetByDate(DateTime start, DateTime end, string status)
        {

            var workPacks = Context.WorkPacks;
            if (workPacks == null)
            {
                return new List<WorkPackViewModel>();
            }

            var data = (from w in workPacks.Include(d => d.Equipment)
                        where w.TargetDate >= start && w.TargetDate <= end
                        && w.Status == status
                        select w
               ).ToList();

            var model = new List<WorkPackViewModel>();
            Mapper.Map(data, model);
            return model;
        }

        public IEnumerable<WorkPackViewModel> GetScheduledWorkpack()
        {
            var lis = new List<WorkPackViewModel>();
            lis = (from w in Context.WorkPacks
                   where w.Status== WorkPackStatus.Scheduled
                   select new WorkPackViewModel() { WpNumber = w.WpNumber, ID = w.ID }).TagWith(nameof(GetScheduledWorkpack)).ToList();

            return lis;
        }
        public IEnumerable<WorkPackViewModel> GetAllExcept(string workpackno)
        {
            var lis = new List<WorkPackViewModel>();
            var data = new List<WorkPack>();
            string tags = "- Assigned WorkPack -";

            HashSet<string> ids = new HashSet<string>();
            // var equipmentIdMechanical = (from p in Context.ME_Components
            //     select new{
            //         p.FuncLoc
            //     }).TagWith(tags).ToList();
            // equipmentIdMechanical.ForEach(d=> ids.Add(d.FuncLoc));

            var workPacks = Context.WorkPacks;
            if (workPacks == null)
            {
                return new List<WorkPackViewModel>();
            }

            var integrity = (from p in Context.AssetIntegrityStatuses
                             join w in workPacks on p.WorkPackId equals w.ID
                             select new { w.WpNumber }
                ).TagWith(tags).ToList();
            integrity.ForEach(d => ids.Add(d.WpNumber));
            //
            // var pipeline = (from p in Context.Pipelines
            //     select new {p.FuncLoc}).TagWith(tags).ToList();
            // pipeline.ForEach(d=> ids.Add(d.FuncLoc));
            //
            // var psv = (from p in Context.PSVComponents
            //     select new {p.FuncLoc}).TagWith(tags).ToList();
            // psv.ForEach(d=> ids.Add(d.FuncLoc));

            ids.Remove(workpackno);

            lis = (from w in Context.WorkPacks
                   where !ids.Contains(w.WpNumber)
                   select new WorkPackViewModel() { WpNumber = w.WpNumber, ID = w.ID }).TagWith(tags).ToList();


            return lis;
        }

        /// <summary>
        /// Set WorkPack Status
        /// </summary>
        /// <param name="workPackId">ID of WorkPack to update.</param>
        /// <param name="integrated">WorkPackStatus Scheduled, Integrated, Closed.</param>
        /// <returns></returns>
        internal int SetStatus(int workPackId, string status)
        {
            WorkPack? w = GetById(workPackId);
            if (w == null)
            {
                return 0; // Return 0 if WorkPack not found
            }
            w.Status = status;
            Update(w);
            return Context.SaveChanges();
        }

        public AssetIntegrityStatusViewModel? GetIntegrityStatus(WorkPackViewModel workpack)
        {
            if (workpack.EquipmentId is null)
            {
                _logger.Error("Equipment is null");
                return null;
            }
            AssetIntegrityStatusViewModel res = new AssetIntegrityStatusViewModel()
            {
                FuncLoc = workpack.Equipment.FuncLoc,
                EquipmentId = workpack.EquipmentId,
                SAPNumber = workpack.Equipment.SAPNumber,
                Description = workpack.Equipment.Description,
                MainWorkCenter = workpack.Equipment.MainWorkCenter,
                AssetType = workpack.AssetType,
                PlanDate = workpack.StartDate,
                EndDate = workpack.TargetDate,
                PlannerGroup = workpack.Equipment.PlannerGroup,
                Status = AssetIntegrityStatuses.Open,
                InspectionType = workpack.InspectionScope,
                WorkPackId = workpack.ID,
            };
            return res;
        }
    }



}