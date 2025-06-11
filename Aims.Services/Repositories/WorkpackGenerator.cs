using Aims.Application.Repositories.MechanicalStatics;
using Aims.Application.Repositories.Pipelines;
using Aims.Application.Repositories.Platforms;
using Aims.Application.Services.Contracts;
using Aims.Application.ViewModels;
using HCML.Data.Models;
using HCML.Data.ViewModels;
using HCML.Structure.Models;
using Serilog;
using ILogger = Serilog.ILogger;

namespace Aims.Application.Repositories
{
    public sealed class WorkpackGenerator : IWorkpackGenerator
    {
        public WorkpackGenerator(IUnitOfWork unitOfWork, IRCMAssetTaskRepository rcmasset, IManHourRepository manHour)
        {
            Platform = unitOfWork.AssesmentDataRepository;
            MechanicalStatic = unitOfWork.MechanicalStaticRepository;
            Pipeline = unitOfWork.PipelineRbiRunItemRepository;
            Crane = unitOfWork.CraneRbiResultRepository;
            RcmTasks = rcmasset;
            ManHour = manHour;
            Psv= unitOfWork.PsvComponentRepository;
            _logger = Log.ForContext<WorkpackGenerator>();
        }
        public AssesmentDataRepository Platform { get; private set; }

        public IMechanicalStaticRepository MechanicalStatic { get; private set; }

        public PipelineRbiRunItemRepository Pipeline { get; private set; }

        public CraneRbiResultRepository Crane { get; private set; }

        public IRCMAssetTaskRepository RcmTasks { get; private set; }

        public DateTime StartDate { get; private set; }

        private string CreatedBy { get; set; }

        public IManHourRepository ManHour { get; private set; }

        private readonly ILogger _logger;

        private HashSet<ManHour> ManHourData { get; set; }

        public PsvComponentRepository Psv { get;private set;}

        public IEnumerable<WorkPackDto> Generate(DateTime startDate, string createdBy)
        {
            StartDate = startDate;
            CreatedBy = createdBy;

            ManHourData = ManHour.Query().ToHashSet();

            HashSet<WorkPackDto> data = new HashSet<WorkPackDto>();
            GetPlatformWorkpack(data);
            GetPipelineWorkpack(data);
            GetCraneWorkPack(data);
            GetMechanicalWorkPack(data);
            GetPsvWorkpack(data);
            GetRcmWorkPack(data);
            return data;
        }
        public IEnumerable<WorkPackDto> Generate(DateTime startDate, string createdBy, string[] assetTypes)
        {
            StartDate = startDate;
            CreatedBy = createdBy;

            ManHourData = ManHour.Query().ToHashSet();

            HashSet<WorkPackDto> data = new HashSet<WorkPackDto>();

            if(assetTypes.Contains(WorkPackAssetTypes.Platform))
                GetPlatformWorkpack(data);
            if (assetTypes.Contains(WorkPackAssetTypes.Pipeline))
                GetPipelineWorkpack(data);
            if (assetTypes.Contains(WorkPackAssetTypes.MechanicalStatic))
                GetMechanicalWorkPack(data);

            if (assetTypes.Contains(WorkPackAssetTypes.Crane))
                GetCraneWorkPack(data);

            if (assetTypes.Contains(WorkPackAssetTypes.PSV))
                GetPsvWorkpack(data);

            if (assetTypes.Contains(WorkPackAssetTypes.RCM))
                GetRcmWorkPack(data);
            
            return data;
        }
        private void GetPsvWorkpack(HashSet<WorkPackDto> data)
        {
            var active = Psv.ListComponent();
            foreach (var item in active)
            {
                if (item.EquipmentId.HasValue)
                {
                    var wp = new WorkPackDto();
                    wp.EquipmentId = item.EquipmentId;
                    wp.AssetType = WorkPackAssetTypes.PSV;
                    wp.InspectionScope = "Shop Test";
                    wp.InstructionRemarks = $"{item.Calculation.MitigationRecommendation}";
                    wp.StartDate = StartDate;
                    wp.TargetDate = item.Calculation.TargetDatePOFOD;// DateTime.Parse($"{a.Year}-01-01");
                    wp.CreatedOn = DateTime.Now;
                    wp.CreatedBy = CreatedBy;
                    wp.WpNumber = NumberGenerator.RandomString();
                    wp.Status = WorkPackStatus.Scheduled;
                    var mh = ManHourData
                        .Where(x => x.AssetType == WorkPackAssetTypes.MechanicalStatic && x.AssetSubType == wp.AssetType).FirstOrDefault();
                    if (mh != null)
                    {
                        _logger.Debug($@"ManHours found for AssetType={wp.AssetType} and InspectionScope={wp.InspectionScope}. 
                                Set Work = {mh.Work},NumberOfCapacities={mh.NumberOfCapacities} and Duration={mh.Duration}.");
                        wp.Work = mh.Work;
                        wp.NumberOfCapacities = mh.NumberOfCapacities;
                        wp.Duration = mh.Duration;
                    }
                    else
                    {
                        _logger.Error($@"ManHours data not found for AssetType={wp.AssetType} and InspectionScope={wp.InspectionScope}. 
                                Set Work,NumberOfCapacities and Duration to 0.");
                        wp.Work = 0;
                        wp.NumberOfCapacities = 0;
                        wp.Duration = 0;
                    }

                    data.Add(wp);
                }
                else
                {
                    _logger.Error($@" EquipmentId for Psv No. {item.PSVNo} not found. Cannot generate workpack.");
                }
            }
        }

        private void GetRcmWorkPack(HashSet<WorkPackDto> data)
        {
            var active = RcmTasks.GetMaintenanceTasks();
            foreach (var item in active)
            {
                if (item.RCMAsset.EquipmentId.HasValue)
                {
                    
                    DateTime start = StartDate;
                    (DateTime, TimeSpan) interval = GetRcmIntervalTimeLine(start, item.IntervalReliabilityBased);
                    while (start < interval.Item1)
                    {

                        var wp = new WorkPackDto();
                        wp.EquipmentId = item.RCMAsset.EquipmentId;
                        wp.AssetType = WorkPackAssetTypes.RCM;
                        wp.InspectionScope = item.PMTask;
                        wp.InstructionRemarks = $"{item.PMTask}";

                        wp.StartDate = start;
                        wp.TargetDate = start.Add(interval.Item2); // DateTime.Parse($"{a.Year}-01-01");

                        wp.CreatedOn = DateTime.Now;
                        wp.CreatedBy = CreatedBy;
                        wp.WpNumber = NumberGenerator.RandomString();
                        wp.Status = WorkPackStatus.Scheduled;

                        var mh = ManHourData
                                .Where(x => x.AssetType == wp.AssetType && x.AssetSubType == item.EquiptmentType && x.InspectionScope == wp.InspectionScope).FirstOrDefault();
                        if (mh != null)
                        {
                            _logger.Debug($@"ManHours found for AssetType={wp.AssetType} and InspectionScope={wp.InspectionScope}. 
                                    Set Work = {mh.Work},NumberOfCapacities={mh.NumberOfCapacities} and Duration={mh.Duration}.");
                            wp.Work = mh.Work;
                            wp.NumberOfCapacities = mh.NumberOfCapacities;
                            wp.Duration = mh.Duration;
                        }
                        else
                        {
                            _logger.Error($@"ManHours data not found for AssetType={wp.AssetType} and InspectionScope={wp.InspectionScope}. 
                                    Set Work,NumberOfCapacities and Duration to 0.");
                            wp.Work = 0;
                            wp.NumberOfCapacities = 0;
                            wp.Duration = 0;
                        }

                        data.Add(wp);

                        start = start.Add(interval.Item2);
                    }

                }
            }
        }

        public (DateTime, TimeSpan) GetRcmIntervalTimeLine(DateTime start, string intervalReliabilityBased)
        {
            (DateTime, TimeSpan) res;
            int numofdays=0, pengalih=0;

            string angka= intervalReliabilityBased.Substring(0,1);
            string satuan = intervalReliabilityBased.Substring(1).ToLower();
            int angkabulat ;
            if(!int.TryParse(angka, out angkabulat))
                angkabulat=1;
            if (satuan.Contains("day"))
            {
                numofdays=1*angkabulat; pengalih=365;
            }
            else if (satuan.Contains("week"))
            {
                numofdays = 7* angkabulat; pengalih = 365;
            }
            else if (satuan.Contains("month"))
            {
                numofdays = 30*angkabulat; pengalih = 365;
            }
            else if (satuan.Contains("year"))
            {
                numofdays =  angkabulat*365; pengalih = 1*angkabulat;
            }

            res.Item2= TimeSpan.FromDays(numofdays);
            res.Item1 = start.AddDays((pengalih));
            return res;
        }

        private void GetMechanicalWorkPack(HashSet<WorkPackDto> data)
        {
            var active = MechanicalStatic.GetActiveComponent();
            foreach (var item in active)
            {
                if (item.EquipmentId.HasValue)
                {
                    var a = MechanicalStatic.GetData(item.StaticComponentID);
                    if (a != null)
                    {
                        //foreach (var a in item)
                        //{ }
                        var wp = new WorkPackDto();
                        wp.EquipmentId = item.EquipmentId;
                        wp.AssetType = WorkPackAssetTypes.MechanicalStatic;
                        wp.InspectionScope = a.InspectionAssessment.InspectionScope;
                        wp.InstructionRemarks = $"{a.InspectionAssessment.MitigationRecommendation}";
                        wp.StartDate = StartDate;
                        wp.TargetDate = a.InspectionAssessment.TargetDate;// DateTime.Parse($"{a.Year}-01-01");
                        if (wp.StartDate >= wp.TargetDate)
                        {
                            _logger.Error($"Cannot create workpack for EquipmentId : {item.EquipmentId} where startdate is {StartDate} and targetdate is {wp.TargetDate}.");

                            continue;
                        }
                        wp.CreatedOn = DateTime.Now;
                        wp.CreatedBy = CreatedBy;
                        wp.WpNumber = NumberGenerator.RandomString();
                        wp.Status = WorkPackStatus.Scheduled;

                        var mh = ManHourData
                            .Where(x => x.AssetType == wp.AssetType && x.AssetSubType == a.Category && x.InspectionScope == wp.InspectionScope).FirstOrDefault();
                        if (mh != null)
                        {
                            _logger.Debug($@"ManHours found for AssetType={wp.AssetType} and InspectionScope={wp.InspectionScope}. 
                                Set Work = {mh.Work},NumberOfCapacities={mh.NumberOfCapacities} and Duration={mh.Duration}.");
                            wp.Work = mh.Work;
                            wp.NumberOfCapacities = mh.NumberOfCapacities;
                            wp.Duration = mh.Duration;
                        }
                        else
                        {
                            _logger.Error($@"ManHours data not found for AssetType={wp.AssetType} and InspectionScope={wp.InspectionScope}. 
                                Set Work,NumberOfCapacities and Duration to 0.");
                            wp.Work = 0;
                            wp.NumberOfCapacities = 0;
                            wp.Duration = 0;
                        }

                        data.Add(wp);
                    }
                }

            }
        }

        private void GetCraneWorkPack(HashSet<WorkPackDto> data)
        {
            var active = Crane.GetActiveAssesment();
            foreach (var item in active)
            {
                if (item.EquipmentId.HasValue)
                {
                    foreach (var a in item.Gp)
                    {
                        var wp = new WorkPackDto();
                        wp.EquipmentId = item.EquipmentId;
                        wp.AssetType = WorkPackAssetTypes.Crane;
                        wp.InspectionScope = a.Code;
                        wp.InstructionRemarks = $"{a.InspectionScope}";
                        wp.StartDate = StartDate;
                        wp.TargetDate = DateTime.Parse($"{a.Year}-01-01");
                        if (wp.StartDate >= wp.TargetDate)
                        {
                            _logger.Error($"Cannot create workpack for EquipmentId : {item.EquipmentId} where startdate is {StartDate} and targetdate is {wp.TargetDate}.");

                            continue;
                        }
                        wp.CreatedOn = DateTime.Now;
                        wp.CreatedBy = CreatedBy;
                        wp.WpNumber = NumberGenerator.RandomString();
                        wp.Status = WorkPackStatus.Scheduled;

                        var mh = ManHourData
                            .Where(x => x.AssetType == wp.AssetType && x.InspectionScope == wp.InspectionScope).FirstOrDefault();
                        if (mh != null)
                        {
                            _logger.Debug($@"ManHours found for AssetType={wp.AssetType} and InspectionScope={wp.InspectionScope}. 
                                Set Work = {mh.Work},NumberOfCapacities={mh.NumberOfCapacities} and Duration={mh.Duration}.");
                            wp.Work = mh.Work;
                            wp.NumberOfCapacities = mh.NumberOfCapacities;
                            wp.Duration = mh.Duration;
                        }
                        else
                        {
                            _logger.Error($@"ManHours data not found for AssetType={wp.AssetType} and InspectionScope={wp.InspectionScope}. 
                                Set Work,NumberOfCapacities and Duration to 0.");
                            wp.Work = 0;
                            wp.NumberOfCapacities = 0;
                            wp.Duration = 0;
                        }

                        data.Add(wp);
                    }
                }
            }
        }

        private void GetPipelineWorkpack(HashSet<WorkPackDto> data)
        {
            var active = Pipeline.GetActiveAssesments();
            foreach (var item in active)
            {
                if (item.EquipmentId.HasValue)
                {
                    foreach (var a in item.Gp)
                    {
                        var wp = new WorkPackDto();
                        wp.EquipmentId = item.EquipmentId;
                        wp.AssetType = WorkPackAssetTypes.Pipeline;
                        wp.InspectionScope = a.InspectionScope;
                        wp.InstructionRemarks = $"{a.InspectionMethod}";
                        wp.StartDate = StartDate;
                        wp.TargetDate = a.NextInspectionTime;
                        if (wp.StartDate >= wp.TargetDate)
                        {
                            _logger.Error($"Cannot create workpack for EquipmentId : {item.EquipmentId} where startdate is {StartDate} and targetdate is {wp.TargetDate}.");
                            continue;

                        }
                        wp.CreatedOn = DateTime.Now;
                        wp.CreatedBy = CreatedBy;
                        wp.WpNumber = NumberGenerator.RandomString();
                        wp.Status = WorkPackStatus.Scheduled;

                        var mh = ManHourData
                            .Where(x => x.AssetType == wp.AssetType && x.InspectionScope == wp.InspectionScope).FirstOrDefault();
                        if (mh != null)
                        {
                            _logger.Debug($@"ManHours found for AssetType={wp.AssetType} and InspectionScope={wp.InspectionScope}. 
                                Set Work = {mh.Work},NumberOfCapacities={mh.NumberOfCapacities} and Duration={mh.Duration}.");
                            wp.Work = mh.Work;
                            wp.NumberOfCapacities = mh.NumberOfCapacities;
                            wp.Duration = mh.Duration;
                        }
                        else
                        {
                            _logger.Error($@"ManHours data not found for AssetType={wp.AssetType} and InspectionScope={wp.InspectionScope}. 
                                Set Work,NumberOfCapacities and Duration to 0.");
                            wp.Work = 0;
                            wp.NumberOfCapacities = 0;
                            wp.Duration = 0;
                        }

                        data.Add(wp);
                    }
                }
            }
        }

        private void GetPlatformWorkpack(HashSet<WorkPackDto> data)
        {
            var active = Platform.ActiveAssesment();
            foreach (var item in active)
            {
                if (item.EquipmentId.HasValue)
                {
                    foreach (var a in item.Gp)
                    {

                        if (a.InspectionLevel.Split(',').Length > 1)
                        {
                            foreach (var i in a.InspectionLevel.Split(','))
                            {
                                a.InspectionLevel = i;
                                ParsePlatformWorkPack(data, item, a);
                            }
                        }
                        else
                        {
                            ParsePlatformWorkPack(data, item, a);
                        }

                    }

                }
            }
        }

        private void ParsePlatformWorkPack(HashSet<WorkPackDto> data, PlatformActiveAssesment item, AssesmentDataInspectionDetail a)
        {
            var wp = new WorkPackDto();
            wp.EquipmentId = item.EquipmentId;
            wp.AssetType = WorkPackAssetTypes.Platform;
            wp.InspectionScope = a.InspectionLevel;
            wp.InstructionRemarks = $"{a.InspectionLevel}-{a.Year}";
            wp.StartDate = StartDate;
            var targetDate= DateTime.Parse($"{a.Year}-01-01");

            if (wp.StartDate >= targetDate)
            {
                _logger.Error($"Cannot create workpack for EquipmentId : {item.EquipmentId} where startdate is {StartDate} and targetdate is {targetDate}.");

                return;
                //wp.TargetDate = targetDate.AddYears(1);
            }
            else
            {
                wp.TargetDate = targetDate;
            }
            wp.CreatedOn = DateTime.Now;
            wp.CreatedBy = CreatedBy;
            wp.WpNumber = NumberGenerator.RandomString();
            wp.Status = WorkPackStatus.Scheduled;

            var mh = ManHourData
                .Where(x => x.AssetType == wp.AssetType && x.InspectionScope == wp.InspectionScope).FirstOrDefault();
            if (mh != null)
            {
                _logger.Debug($@"ManHours found for AssetType={wp.AssetType} and InspectionScope={wp.InspectionScope}. 
                                Set Work = {mh.Work},NumberOfCapacities={mh.NumberOfCapacities} and Duration={mh.Duration}.");

                wp.Work = mh.Work;
                wp.NumberOfCapacities = mh.NumberOfCapacities;
                wp.Duration = mh.Duration;
            }
            else
            {
                _logger.Error($@"ManHours data not found for AssetType={wp.AssetType} and InspectionScope={wp.InspectionScope}. 
                                Set Work,NumberOfCapacities and Duration to 0.");
                wp.Work = 0;
                wp.NumberOfCapacities = 0;
                wp.Duration = 0;
            }

            data.Add(wp);
        }
    }

}