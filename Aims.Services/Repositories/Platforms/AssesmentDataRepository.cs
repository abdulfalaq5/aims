using Aims.DataPersistence;
using AutoMapper;
using HCML.Data.Repositories.Platforms;
using HCML.Data.ViewModels;
using HCML.Structure.Models;
using HCML.Structure.ViewModels;
using Microsoft.EntityFrameworkCore;
using Serilog;
using System.Text.RegularExpressions;

namespace Aims.Application.Repositories.Platforms
{
    public class AssesmentDataRepository : GenericRepository<AssesmentData>
    {
        private readonly ILogger logger;

        /// <summary>
        /// Safely parse InspectionInterval string to integer.
        /// Handles formats like "5 Years", "5", or invalid formats.
        /// </summary>
        private static int ParseInspectionInterval(string inspectionInterval)
        {
            if (string.IsNullOrEmpty(inspectionInterval))
                return 5; // default value

            // Extract number from string (e.g., "5 Years" -> 5)
            var match = Regex.Match(inspectionInterval, @"\d+");
            if (match.Success && int.TryParse(match.Value, out int parsedValue))
            {
                return parsedValue;
            }

            return 5; // default value if parsing fails
        }

        //private AssesmentRunRepository _assesmentRunRepository;


        public AssesmentDataRepository(AimsDb dbcontext, IMapper mapper) : base(dbcontext, mapper)
        {
            //_assesmentRunRepository = new AssesmentRunRepository(dbcontext, this);
            logger=Log.ForContext<AssesmentDataRepository>();
        }

        public override AssesmentData GetById(object id)
        {
            int _id = (int)id;
            var data = (from a in Context.Platform_RBIAssesments.Include(d => d.AssesmentRun)
                        where a.AssesmentDataID == _id
                        select a).FirstOrDefault();
            return data;
        }
        public void UpdateInspectionLevel(AssesmentData data)
        {
            var exist = Context.Platform_RBIAssesments.Find(data.AssesmentDataID);
            exist.L1 = data.L1;
            exist.L2 = data.L2;
            exist.L3 = data.L3;
            exist.L4 = data.L4;
            exist.AssesmentRemarks = data.AssesmentRemarks;
            exist.AssesmentDataInspectionDetails = data.AssesmentDataInspectionDetails;
        }
        public IEnumerable<PostProcessingData> List()
        {
            var res = (from r in Context.Platform_RBIAssesmentRuns
                       orderby r.ID descending
                       select new PostProcessingData
                       {
                           OilPrice = r.OilPrice,
                           GasPrice = r.GasPrice,
                           AssesmentRunID = r.ID,
                           Title = r.Title,

                       });
            return res.ToList();
        }
        public IEnumerable<PostProcessingData> List(int platformId)
        {
            var res = (from a in Context.Platform_RBIAssesments
                       join r in Context.Platform_RBIAssesmentRuns on a.AssesmentRunID equals r.ID
                       join p in Context.Platforms on a.PlatformId equals p.PlatformId
                       where a.PlatformId == platformId
                       orderby r.ID descending
                       select new PostProcessingData
                       {
                           OilPrice = r.OilPrice,
                           GasPrice = r.GasPrice,
                           Year = a.Year,
                           CofBin = a.CofBin,
                           LofBin = a.LofBin,
                           CofCategory = a.CofCategory,
                           AssesmentRunID = a.AssesmentRunID,
                           AssesmentDataID = a.AssesmentDataID,
                           Title = r.Title,
                           InspectionInterval = a.InspectionInterval,
                           L1 = a.L1,
                           L2 = a.L2,
                           L3 = a.L3,
                           L4 = a.L4,
                           LastInspectionLevel = a.LastInspectionLevel,
                           LastInspectionYear = a.LastInspectionYear,
                           LofCategory = a.LofCategory,
                           PlatformId = a.PlatformId,
                           PlatformName = p.Name,
                           RiskLevel = a.RiskLevel,
                           CreatedBy = r.CreatedBy,
                           CreatedOn = r.CreatedOn,
                           ModifiedBy = r.ModifiedBy,
                           ModifiedOn = r.ModifiedOn,
                           IsActive = a.IsActive
                       });

            return res.ToList();
        }

        public AssesmentDataViewModel LastAssesment(int platformId)
        {
            var data = (from a in Context.Platform_RBIAssesments.Include(d => d.AssesmentRun).Include(d => d.AssesmentDataDetails)
                        where a.PlatformId == platformId
                        orderby a.AssesmentDataID
                        select a
                        ).LastOrDefault();
            var res = new AssesmentDataViewModel();
            Mapper.Map(data, res);
            return res;
        }

        public IEnumerable<AssesmentData> LastAssesmentPlatforms()
        {
            var data = (from p in Context.Platforms
                        join a in Context.Platform_RBIAssesments.OrderByDescending(d => d.AssesmentDataID)
                            on p.PlatformId equals a.PlatformId
                        orderby a.AssesmentDataID
                        select a
                ).ToList();
            return data;
        }

        public int Update(AssesmentDataViewModel data)
        {
            var model = GetById(data.AssesmentDataID);
            Mapper.Map(data, model);
            base.Update(model);
            int res = Context.SaveChanges();
            return res;
        }

        public int Add(AssesmentDataViewModel data)
        {
            var model = new AssesmentData();
            Mapper.Map(data, model);
            base.Insert(model);
            int res = Context.SaveChanges();
            if (res > 0)
                Mapper.Map(model,data);
            return res;
        }

        public IEnumerable<AssesmentDataViewModel> GetAll(int[] assesmentIds)
        {
            var data = Context.Platform_RBIAssesments.Include(d => d.AssesmentRun).Include(d => d.AssesmentDataDetails).Where(d => assesmentIds.Contains(d.AssesmentDataID)).ToList();
            var res = new List<AssesmentDataViewModel>();
            return Mapper.Map(data, res);
        }
        public AssesmentDataViewModel GetAll(int assesmentid)
        {
            var data = Context.Platform_RBIAssesments.Include(d => d.AssesmentRun).Include(d => d.AssesmentDataDetails).FirstOrDefault(d => d.AssesmentDataID == assesmentid);
            var res = new AssesmentDataViewModel();
            return Mapper.Map(data, res);
        }
        public IEnumerable<Tuple<int, int>> LastAssesmentOnPlatforms(string field)
        {
            var data = (from a in Context.Platform_RBIAssesments
                        join p in Context.Platforms on a.PlatformId equals p.PlatformId
                        join ar in Context.Areas on p.AreaId equals ar.ID
                        where ar.Name == field
                        group new { a.AssesmentDataID, a.AssesmentRunID } by a.PlatformId into gp
                        select Tuple.Create(gp.Max(d => d.AssesmentDataID), gp.Key)
                        //new { Data = gp.Max(d=> d.AssesmentDataID) , PlatformId=gp.Key }
                        ).ToList();

            return data;
        }
        public IEnumerable<PlatformActiveAssesment> ActiveAssesment(int equipmentId)
        {
            var data = ActiveAssesment().Where(d => d.EquipmentId == equipmentId).ToList();
            return data;
        }

        public IEnumerable<PlatformActiveAssesment> ActiveAssesment()
        {
            var data = (from a in Context.Platform_RBIAssesments.Include(d => d.AssesmentDataInspectionDetails)
                        join p in Context.Platforms on a.PlatformId equals p.PlatformId
                        join r in Context.Platform_RBIAssesmentRuns on a.AssesmentRunID equals r.ID
                        where a.IsActive == true
                        select new PlatformActiveAssesment(a.AssesmentDataID, p.EquipmentId, p.Name, p.PlatformId, r.Title, a.AssesmentDataInspectionDetails)
                        ).TagWith("== Platform Active Assesment ==").ToList();



            return data;
        }

        public IEnumerable<Tuple<int, int>> LatestAssesmentOnAllPlatforms(string field)
        {
            var data = (from a in Context.Platform_RBIAssesments
                        join p in Context.Platforms on a.PlatformId equals p.PlatformId
                        join ar in Context.Areas on p.AreaId equals ar.ID
                        where ar.Name == field
                        group new { a.AssesmentDataID } by a.PlatformId into gp
                        select Tuple.Create(gp.Max(d => d.AssesmentDataID), gp.Key)).ToList();
            return data;
        }
        public IEnumerable<Tuple<int, int>> LatestAssesmentOnAllPlatforms()
        {
            var data = (from a in Context.Platform_RBIAssesments
                        group new { a.AssesmentDataID } by a.PlatformId into gp
                        select Tuple.Create(gp.Max(d => d.AssesmentDataID), gp.Key)).ToList();
            return data;
        }
        public IEnumerable<Tuple<int, int>> LastAssesmentOnPlatforms()
        {
            var data = (from a in Context.Platform_RBIAssesments
                        group new { a.AssesmentDataID, a.AssesmentRunID } by a.PlatformId into gp
                        select Tuple.Create(gp.Max(d => d.AssesmentDataID), gp.Key)
                        //new { Data = gp.Max(d=> d.AssesmentDataID) , PlatformId=gp.Key }
                        ).ToList();

            return data;
        }
        public IEnumerable<Tuple<int, int>> LastAssesmentOnPlatforms(int runid)
        {
            var data = (from a in Context.Platform_RBIAssesments
                        where a.AssesmentRunID == runid
                        group new { a.AssesmentDataID, a.AssesmentRunID } by a.PlatformId into gp
                        select Tuple.Create(gp.Max(d => d.AssesmentDataID), gp.Key)
                        //new { Data = gp.Max(d=> d.AssesmentDataID) , PlatformId=gp.Key }
                        ).ToList();

            return data;
        }
        public List<Tuple<int, int>> LastAssesmentOnPlatforms(int runsId, string field)
        {
            var data = (from a in Context.Platform_RBIAssesments
                        join p in Context.Platforms on a.PlatformId equals p.PlatformId
                        join ar in Context.Areas on p.AreaId equals ar.ID
                        where ar.Name == field && a.AssesmentRunID == runsId
                        group new { a.AssesmentDataID, a.AssesmentRunID } by a.PlatformId into gp
                        select Tuple.Create(gp.Max(d => d.AssesmentDataID), gp.Key)
                        //new { Data = gp.Max(d=> d.AssesmentDataID) , PlatformId=gp.Key }
                        ).ToList();

            return data;
        }
        public IEnumerable<RiskSummaryDto> AssetOverviewOnLatestAssesment()
        {
            logger.Information("AssesmentDataRepository - [Enter] AssetOverviewOnLatestAssesment");
            IEnumerable<Tuple<int, int>> assesments = LatestAssesmentOnAllPlatforms();
            int[] assesmentids = assesments.Select(d => d.Item1).ToArray();

            var data = (from a in Context.Platform_RBIAssesments
                        join p in Context.Platforms on a.PlatformId equals p.PlatformId
                        join f in Context.Areas on p.AreaId equals f.ID
                        join w in Context.Platform_WaterDepths on p.PlatformId equals w.PlatformId
                        where assesmentids.Contains(a.AssesmentDataID)
                        group new { w.Year5 } by new
                        {
                            a.PlatformId,
                            p.ServiceLifeExtension,
                            p.NextRequalification,
                            p.YearBuild,
                            AreaName = f.Name,
                            p.YearOperation,
                            p.NoOfLegs,
                            p.AreaId,
                            a.RiskLevel,
                            a.InspectionInterval,
                            PlatformName = p.Name,
                            a.CofCategory,
                            a.LofCategory,
                            a.AssesmentDataID,
                            a.LastInspectionYear,
                            a.DesignScore,
                            a.ConditionScore,
                            a.LoadingScore,
                            a.PeopleScore,
                            // a.SafetyScore,
                            a.EnvironmentalScore,
                            a.AssetProductionScore,
                            // a.FacilityScore,
                            a.BusinessReputationScore,
                            a.LastInspectionLevel,
                            a.L1,
                            a.L2,
                            a.L3,
                            a.L4
                        } into gp
                        select new RiskSummaryDto
                        {
                            AreaId = gp.Key.AreaId,
                            AreaName = gp.Key.AreaName,
                            COFSummary = gp.Key.CofCategory,
                            LOFSummary = gp.Key.LofCategory,
                            InspectionPlan = 0, // Will be set after query execution
                            NumOfLegs = gp.Key.NoOfLegs,
                            PlatformName = gp.Key.PlatformName,
                            PlatformId = gp.Key.PlatformId,
                            PlatformRisk = gp.Key.RiskLevel,
                            ServiceYears = gp.Key.YearOperation,
                            WaterDepth = gp.Sum(d => d.Year5 ?? 0),
                            YearDesign = gp.Key.YearBuild,
                            //ServiceYears = gp.Key.ServiceLifeExtension,
                            NextRequal = gp.Key.NextRequalification,
                            AssesmentDataID = gp.Key.AssesmentDataID,
                            DesignScore = gp.Key.DesignScore,
                            ConditionScore = gp.Key.ConditionScore,
                            LoadingScore = gp.Key.LoadingScore,
                            //HealthScore = gp.Key.HealthScore,
                            //SafetyScore = gp.Key.SafetyScore,
                            ProductionScore = gp.Key.AssetProductionScore,
                            EnvironmentalScore = gp.Key.EnvironmentalScore,
                            PeopleScore = gp.Key.PeopleScore,
                            BusinessReputationScore = gp.Key.BusinessReputationScore,
                            LastInspectionYear = gp.Key.LastInspectionYear,
                            LastInspectionLevel = gp.Key.LastInspectionLevel,
                            L1 = gp.Key.L1,
                            L2 = gp.Key.L2,
                            L3 = gp.Key.L3,
                            L4 = gp.Key.L4,
                        }).TagWith("ini overview platform").ToList();
            
            // Parse InspectionInterval after query execution (EF Core can't translate instance methods to SQL)
            var inspectionIntervalsDict = (from a in Context.Platform_RBIAssesments
                                          where assesmentids.Contains(a.AssesmentDataID)
                                          select new { a.AssesmentDataID, a.InspectionInterval })
                                          .ToDictionary(x => x.AssesmentDataID, x => x.InspectionInterval);
            
            foreach (var item in data)
            {
                if (inspectionIntervalsDict.ContainsKey(item.AssesmentDataID))
                {
                    item.InspectionPlan = ParseInspectionInterval(inspectionIntervalsDict[item.AssesmentDataID]);
                }
            }
            
            data.ForEach(da => da.AssesmentDataInspectionDetails = Context.Platform_RBIAssesmentInspectionDetails.Where(d => d.AssesmentDataID == da.AssesmentDataID).ToArray());
            
            logger.Information("AssesmentDataRepository - [End] AssetOverviewOnLatestAssesment");
            return data;
        }
        public IEnumerable<RiskSummaryDto> AssetOverview(int runId)
        {
            var data = (from a in Context.Platform_RBIAssesments
                        join p in Context.Platforms on a.PlatformId equals p.PlatformId
                        join f in Context.Areas on p.AreaId equals f.ID
                        join w in Context.Platform_WaterDepths on p.PlatformId equals w.PlatformId
                        where a.AssesmentRunID == runId
                        group new { w.Year5 } by new
                        {
                            a.PlatformId,
                            p.ServiceLifeExtension,
                            p.NextRequalification,
                            p.YearBuild,
                            AreaName = f.Name,
                            p.YearOperation,
                            p.NoOfLegs,
                            p.AreaId,
                            a.RiskLevel,
                            a.InspectionInterval,
                            PlatformName = p.Name,
                            a.CofCategory,
                            a.LofCategory,
                            a.AssesmentDataID,
                            a.LastInspectionYear,
                            a.DesignScore,
                            a.ConditionScore,
                            a.LoadingScore,
                            a.PeopleScore,
                            // a.SafetyScore,
                            a.EnvironmentalScore,
                            a.AssetProductionScore,
                            // a.FacilityScore,
                            a.BusinessReputationScore,
                            a.LastInspectionLevel,
                            a.L1,
                            a.L2,
                            a.L3,
                            a.L4
                        } into gp
                        select new RiskSummaryDto
                        {
                            AreaId = gp.Key.AreaId,
                            AreaName = gp.Key.AreaName,
                            COFSummary = gp.Key.CofCategory,
                            LOFSummary = gp.Key.LofCategory,
                            InspectionPlan = 0, // Will be set after query execution
                            NumOfLegs = gp.Key.NoOfLegs,
                            PlatformName = gp.Key.PlatformName,
                            PlatformId = gp.Key.PlatformId,
                            PlatformRisk = gp.Key.RiskLevel,
                            ServiceYears = gp.Key.YearOperation,
                            WaterDepth = gp.Sum(d => d.Year5 ?? 0),
                            YearDesign = gp.Key.YearBuild,
                            //ServiceYears = gp.Key.ServiceLifeExtension,
                            NextRequal = gp.Key.NextRequalification,
                            AssesmentDataID = gp.Key.AssesmentDataID,
                            DesignScore = gp.Key.DesignScore,
                            ConditionScore = gp.Key.ConditionScore,
                            LoadingScore = gp.Key.LoadingScore,
                            PeopleScore = gp.Key.PeopleScore,
                            // SafetyScore = gp.Key.SafetyScore,
                            ProductionScore = gp.Key.AssetProductionScore,
                            EnvironmentalScore = gp.Key.EnvironmentalScore,
                            // FacilityScore = gp.Key.FacilityScore,
                            BusinessReputationScore = gp.Key.BusinessReputationScore,
                            LastInspectionYear = gp.Key.LastInspectionYear,
                            LastInspectionLevel = gp.Key.LastInspectionLevel,
                            L1 = gp.Key.L1,
                            L2 = gp.Key.L2,
                            L3 = gp.Key.L3,
                            L4 = gp.Key.L4,
                        }).TagWith("ini overview").ToList();
            
            // Parse InspectionInterval after query execution (EF Core can't translate instance methods to SQL)
            var assesmentIds = data.Select(d => d.AssesmentDataID).ToList();
            var inspectionIntervalsDict = (from a in Context.Platform_RBIAssesments
                                          where assesmentIds.Contains(a.AssesmentDataID)
                                          select new { a.AssesmentDataID, a.InspectionInterval })
                                          .ToDictionary(x => x.AssesmentDataID, x => x.InspectionInterval);
            
            foreach (var item in data)
            {
                if (inspectionIntervalsDict.ContainsKey(item.AssesmentDataID))
                {
                    item.InspectionPlan = ParseInspectionInterval(inspectionIntervalsDict[item.AssesmentDataID]);
                }
            }
            
            data.ForEach(da => da.AssesmentDataInspectionDetails = Context.Platform_RBIAssesmentInspectionDetails.Where(d => d.AssesmentDataID == da.AssesmentDataID).ToArray());

            return data;
        }
        public IEnumerable<RiskSummaryDto> AssetOverview(AssesmentRunRepository assesmentRunRepository)
        {
            var lastruns = assesmentRunRepository.LastAssesmentRun();
            var last = LastAssesmentOnPlatforms(lastruns.ID);
            int[] lastAssesments = last.Select(d => d.Item1).ToArray();
            var data = (from a in Context.Platform_RBIAssesments
                        join p in Context.Platforms on a.PlatformId equals p.PlatformId
                        join f in Context.Areas on p.AreaId equals f.ID
                        join w in Context.Platform_WaterDepths on p.PlatformId equals w.PlatformId
                        where lastAssesments.Contains(a.AssesmentDataID)
                        group new { w.Year5 } by new
                        {
                            a.PlatformId,
                            p.ServiceLifeExtension,
                            p.NextRequalification,
                            p.YearBuild,
                            AreaName = f.Name,
                            p.YearOperation,
                            p.NoOfLegs,
                            p.AreaId,
                            a.RiskLevel,
                            a.InspectionInterval,
                            PlatformName = p.Name,
                            a.CofCategory,
                            a.LofCategory,
                            a.AssesmentDataID,
                            a.LastInspectionYear,
                            a.DesignScore,
                            a.ConditionScore,
                            a.LoadingScore,
                            a.PeopleScore,
                            // a.SafetyScore,
                            a.AssetProductionScore,
                            // a.FacilityScore,
                            a.EnvironmentalScore,
                            a.BusinessReputationScore,
                            a.LastInspectionLevel,
                            a.L1,
                            a.L2,
                            a.L3,
                            a.L4
                        } into gp
                        select new RiskSummaryDto
                        {
                            AreaId = gp.Key.AreaId,
                            AreaName = gp.Key.AreaName,
                            COFSummary = gp.Key.CofCategory,
                            LOFSummary = gp.Key.LofCategory,
                            InspectionPlan = 0, // Will be set after query execution
                            NumOfLegs = gp.Key.NoOfLegs,
                            PlatformName = gp.Key.PlatformName,
                            PlatformId = gp.Key.PlatformId,
                            PlatformRisk = gp.Key.RiskLevel,
                            ServiceYears = gp.Key.YearOperation,
                            WaterDepth = gp.Sum(d => d.Year5 ?? 0),
                            YearDesign = gp.Key.YearBuild,
                            //ServiceYears = gp.Key.ServiceLifeExtension,
                            NextRequal = gp.Key.NextRequalification,
                            AssesmentDataID = gp.Key.AssesmentDataID,
                            DesignScore = gp.Key.DesignScore,
                            ConditionScore = gp.Key.ConditionScore,
                            LoadingScore = gp.Key.LoadingScore,
                            PeopleScore = gp.Key.PeopleScore,
                            // SafetyScore = gp.Key.SafetyScore,
                            ProductionScore = gp.Key.AssetProductionScore,
                            // FacilityScore = gp.Key.FacilityScore,
                            EnvironmentalScore = gp.Key.EnvironmentalScore,
                            BusinessReputationScore = gp.Key.BusinessReputationScore,
                            LastInspectionYear = gp.Key.LastInspectionYear,
                            LastInspectionLevel = gp.Key.LastInspectionLevel,
                            L1 = gp.Key.L1,
                            L2 = gp.Key.L2,
                            L3 = gp.Key.L3,
                            L4 = gp.Key.L4,
                        }).TagWith("ini overview").ToList();

            // Parse InspectionInterval after query execution (EF Core can't translate instance methods to SQL)
            var assesmentIds2 = data.Select(d => d.AssesmentDataID).ToList();
            var inspectionIntervalsDict2 = (from a in Context.Platform_RBIAssesments
                                           where assesmentIds2.Contains(a.AssesmentDataID)
                                           select new { a.AssesmentDataID, a.InspectionInterval })
                                           .ToDictionary(x => x.AssesmentDataID, x => x.InspectionInterval);
            
            foreach (var item in data)
            {
                if (inspectionIntervalsDict2.ContainsKey(item.AssesmentDataID))
                {
                    item.InspectionPlan = ParseInspectionInterval(inspectionIntervalsDict2[item.AssesmentDataID]);
                }
            }

            data.ForEach(da => da.AssesmentDataInspectionDetails = Context.Platform_RBIAssesmentInspectionDetails.Where(d => d.AssesmentDataID == da.AssesmentDataID).ToArray());
            return data;
        }

        public void DeleteById(int assesmentId)
        {
            var details = (from p in Context.Platform_RBIAssesmentDetails
                           where p.AssesmentDataID == assesmentId
                           select p).ToList();
            Context.Platform_RBIAssesmentDetails.RemoveRange(details);
            var asses = (from a in Context.Platform_RBIAssesments
                         where a.AssesmentDataID == assesmentId
                         select a).ToList();
            Context.Platform_RBIAssesments.RemoveRange(asses);

        }

        public IEnumerable<PostProcessingData> GetPostProcessings(int runId)
        {
            var daa = (from p in Context.Platforms
                       join a in Context.Platform_RBIAssesments on p.PlatformId equals a.PlatformId
                       join r in Context.Platform_RBIAssesmentRuns on a.AssesmentRunID equals r.ID
                       where a.AssesmentRunID == runId
                       orderby a.CreatedOn descending
                       select new PostProcessingData
                       {
                           PlatformId = a.PlatformId,
                           AssesmentDataID = a.AssesmentDataID,
                           CreatedBy = a.CreatedBy,
                           CreatedOn = a.CreatedOn,
                           GasPrice = r.GasPrice,
                           InspectionInterval = a.InspectionInterval,
                           OilPrice = r.OilPrice,
                           PlatformName = p.Name,
                           RiskLevel = a.RiskLevel,
                           Title = r.Title,
                           Year = a.Year
                       }).ToList();

            //var data = (from p in context.Platforms )
            return daa;
        }


    }
}