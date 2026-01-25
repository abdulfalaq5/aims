using System.Collections.Generic;
using System.Linq;
using Aims.Application.Repositories;
using Aims.DataPersistence;
using AutoMapper;
using HCML.Data.Models;
using HCML.Data.Repositories.Platforms;
using HCML.Data.ViewModels;
using HCML.Structure.Models;
using HCML.Structure.ViewModels;
using Microsoft.EntityFrameworkCore;
using Serilog;

namespace Aims.Application.Repositories.Platforms
{
    public class CraneRbiResultRepository : GenericRepository<CraneRbiResult>
    {
        private readonly ILogger logger;
        private readonly CraneRepository _crane;
        //private readonly CraneRbiRunRepository _craneRbiRun;

        public CraneRbiResultRepository(AimsDb dbcontext, IMapper mapper,
            CraneRepository crane) : base(dbcontext, mapper)
        {
            logger =Log.ForContext<CraneRbiResultRepository>();
            _crane = crane;
            //_craneRbiRun = craneRbiRun;
        }
        public IEnumerable<CraneActiveAssesment> GetActiveAssesment(int equipmentid)
        {
            var res = new List<CraneActiveAssesment>();
            
            var data = (from a in Context.Crane_RbiResults.Include(d=> d.CraneRbiRun).ThenInclude(d=> d.Methodology)
                    .Include(d=> d.Crane).ThenInclude(d=> d.CriticalComponentInspections)
                where a.IsActive==true && a.Crane.EquipmentId==equipmentid
                select new CraneActiveAssesment(a.Crane.EquipmentId.Value,a.ID,a.Crane.ItemNo,a.CraneRbiRun.Title, a.CraneID,a)).ToList();
            Mapper.Map(data,res);

            return res;
        }
        public IEnumerable<CraneActiveAssesment> GetActiveAssesment()
        {
            var res = new List<CraneActiveAssesment>();
            
            var data = (from a in Context.Crane_RbiResults.Include(d=> d.CraneRbiRun).ThenInclude(d=> d.Methodology)
                    .Include(d=> d.Crane).ThenInclude(d=> d.CriticalComponentInspections)
                where a.IsActive==true
                select new CraneActiveAssesment(a.Crane.EquipmentId.Value,a.ID,a.Crane.ItemNo,a.CraneRbiRun.Title, a.CraneID,a)).ToList();
            Mapper.Map(data,res);

            return res;
        }

        public IEnumerable<CraneRbiResultViewModel> GetAll()
        {
            var dta = base.Get().ToList();
            var res = new List<CraneRbiResultViewModel>();
            Mapper.Map(dta,res);
            return res;
        }

     
        public CraneRbiResultViewModel GetOne(int rbiResultId)
        {
            var data = (from a in Context.Crane_RbiResults
                where a.ID==rbiResultId
                select a).FirstOrDefault();
            var model = new CraneRbiResultViewModel();
            Mapper.Map(data,model);

            var crane = _crane.GetById(data.CraneID);
            model.SetCrane(crane);

            var craneRbiRun = (from c in Context.Crane_RbiRuns
                               where c.ID== data.CraneRbiRunID
                               select c).FirstOrDefault();
            var craneRbiRunVm = new CraneRbiRunViewModel();
            Mapper.Map(craneRbiRun,craneRbiRunVm);

            var method = (from m in Context.Crane_Methodologies
                          where m.ID== craneRbiRunVm.CraneMethodologyID
                          select m).FirstOrDefault();
            var methodVM = new CraneMethodologyViewModel();
            Mapper.Map(method, methodVM);

            craneRbiRunVm.SetMethodology(methodVM);
            model.SetCraneRbiRun(craneRbiRunVm);

            return model;
        }

        public int Create(CraneRbiResultViewModel[] model, int runId)
        {
            List<CraneRbiResult> data = new List<CraneRbiResult>(model.Length);
            Mapper.Map(model, data);
            foreach(var item in data)
                item.CraneRbiRunID=runId;

            base.Insert(data.ToArray());
            return Context.SaveChanges();
        }

        public int Create(CraneRbiResultViewModel model)
        {
            var data = new CraneRbiResult();
            Mapper.Map(model,data);
            base.Insert(data);
            return Context.SaveChanges();
        }

        public IEnumerable<CraneRbiRunViewModel> GetRbiRun(int craneid)
        {
            var data = (from c in Context.Crane_RbiResults
                    join a in Context.Crane_RbiRuns on c.CraneRbiRunID equals a.ID
                    where c.CraneID==craneid
                    select new CraneRbiRunViewModel() { ID=c.ID, Title=a.Title, IsActive =  c.IsActive }
                ).Distinct().ToList();

            var m = new List<CraneRbiRunViewModel>();
            Mapper.Map(data,m);
            return m;
        }

        public RiskGrouping GetMatrixData(int assesmentid)
        {
            var data = (from r in Context.Crane_RbiResults
                    where r.ID== assesmentid
                    select r
                ).FirstOrDefault();
            
            // Null check for data
            if (data == null)
            {
                return new RiskGrouping() { Lof = 1, Cof = "E", PlatformNames = string.Empty, TotalPl = 0 };
            }
            
            RiskGrouping result = new RiskGrouping() { Lof=data.ScoreLofBin, Cof = data.ScoreCofBinLetter ?? "E", PlatformNames=string.Empty, TotalPl=0 };
            return result;
        }

        public IEnumerable<CraneRbiSummaryViewModel> LatestAssesment()
        {
            logger.Information("CraneRbiResult - [Enter]LatestAssesment()");
            string tag = "ini overview crane";
            var da  = (from c in Context.Crane_RbiResults
                    join a in (from ac in Context.Crane_RbiResults.OrderByDescending(d=> d.ID)
                            select ac
                        ).Take(1) on c.CraneID equals a.CraneID
                       
                    group c by new {c.CraneID, a.ID}
                    into ca
                    select ca.Key.ID
                ).TagWith(tag).ToList();

            var re = (from c in Context.Crane_RbiResults.Include(d=> d.Crane)
                where da.Contains( c.ID)
                select c).TagWith(tag).ToList();


            var res = new List<CraneRbiResultViewModel>(re.Count);
            Mapper.Map(re,res);
            logger.Information("CraneRbiResult - [End]LatestAssesment()");
            
            var platformids = re.Select(d=> d.Crane.PlatformId).ToArray();
            var platforms = (from p in Context.Platforms 
                             join c in Context.Cranes on p.PlatformId equals c.PlatformId
                             where platformids.Contains(p.PlatformId)
                             select new {p.Name, p.PlatformId, CraneId=c.ID }).ToList();

            var summary  = new List<CraneRbiSummaryViewModel>(res.Count);
            foreach(var r in res)
            {
               var p=  platforms.Where(p=> p.CraneId==r.CraneID).FirstOrDefault();
                if (p != null)
                {
                    summary.Add(new CraneRbiSummaryViewModel(r, p.Name));
                }
            }
            
            return  summary;
        }
    }
}