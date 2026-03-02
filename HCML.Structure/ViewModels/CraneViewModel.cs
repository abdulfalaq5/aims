using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Runtime;
using HCML.Proto;
using HCML.Structure.Calculators;
using HCML.Structure.Models;

namespace HCML.Structure.ViewModels
{
    public class CraneViewModel
    {
        [Key] public int ID { get; set; }

        [MaxLength(100)]
        [Required]
        [Display(Name = "Item No.")]
        public string ItemNo { get; set; }

        [MaxLength(100)]
        [Required]
        [Display(Name = "Serial No.")]
        public string SerialNo { get; set; }

        [Display(Name = "Platform  ")]
        public int PlatformId { get; set; }

        public PlatformViewModel Platform {get;set;}

        [MaxLength(150)]
        public string FuncLoc { get; set; }
        
        public int? EquipmentId { get; set; }

        [MaxLength(100)]
        [Required]
        [Display(Name = "Model No.")]
        public string ModelNo { get; set; }

        [MaxLength(200)]
        [Required]
        [Display(Name = "Unit Type")]
        public string UnitType { get; set; }

        [Column(TypeName = ("decimal(12,3)"))]
        [Display(Name = "Boom Length (m)")]
        public decimal BoomLength { get; set; }

        [MaxLength(250)]
        [Required]
        [Display(Name = "Manufacturer")]
        public string Manufacturer { get; set; }

        [Display(Name = "Year Built")] 
        public int YearBuilt { get; set; }

        [Display(Name = "Last Inspection Year")]
        [Required]
        public int? LastInspectionYear { get; set; }


        [Display(Name = "Operated Since")] public int OperatedSince { get; set; }

        [MaxLength(250)]
        [Required]
        [Display(Name = "Engine Manufacturer")]
        public string EngineManufacturer { get; set; }

        [MaxLength(250)]
        [Required]
        [Display(Name = "Engine Number")]
        public string EngineNumber { get; set; }

        [MaxLength(450)] [Required] public string Location { get; set; }

        [MaxLength(250)]
        [Required]
        [Display(Name = "Type Of Installation")]
        public string TypeOfInstallation { get; set; }

        [Display(Name = "Hazardous Inventory")]
        public bool HazardousInventory { get; set; }

        [MaxLength(450)]
        [Required]
        [Display(Name = "Environmental Data")]
        public string EnvironmentalData { get; set; }

        #region wind_speed

        [Column(TypeName = "decimal(12,3)")]
        [Display(Name = "Manufacturer design (m/sec)")]
        public decimal WindSpeedManufacturerDesign { get; set; }

        [Column(TypeName = "decimal(12,3)")]
        [Display(Name = "Rerated design (m/sec)")]
        public decimal? WindSpeedReratedDesign { get; set; }

        [Column(TypeName = "decimal(12,3)")]
        [Display(Name = "Actual site  data (m/sec)")]
        public decimal WindSpeedActualSiteData { get; set; }

        #endregion

        #region significant_wave_height

        [Column(TypeName = "decimal(12,3)")]
        [Display(Name = "Manufacturer design (m)")]
        public decimal WaveHeightManufacturerDesign { get; set; }

        [Column(TypeName = "decimal(12,3)")]
        [Display(Name = "Rerated design (m)")]
        public decimal? WaveHeightReratedDesign { get; set; }

        [Column(TypeName = "decimal(12,3)")]
        [Display(Name = "Actual site data (m)")]
        public decimal WaveHeightActualSiteData { get; set; }

        #endregion

        #region offboard

        [MaxLength(450)]
        [Required]
        [Display(Name = "Offboard Dynamic factor")]
        public string OffBoardDynamicFactor
        {
            get
            {
                var d = CraneLofCriteria.GetDynamicCoeficient(MaxOffboard);
                if (d != null)
                    return d.Item1;
                return string.Empty;
            }
        }

        [Column(TypeName = "decimal(12,3)")]
        [Display(Name = "Min Offboard")]
        public decimal MinOffboard { get; set; }

        [Column(TypeName = "decimal(12,3)")]
        [Display(Name = "Max Offboard")]
        public decimal MaxOffboard { get; set; }

        #endregion

        [Column(TypeName = "decimal(12,3)")]
        [Display(Name = "Crane weight (ton)")]
        public decimal CraneWeight { get; set; }

        [Column(TypeName = "decimal(12,3)")]
        [Display(Name = "Calculated Fatique Damage (%)")]
        public decimal CalculatedFatiqueDamage { get; set; }

        [Column(TypeName = "decimal(12,3)")]
        [Display(Name = "Peak Ground Accelaration at Site (g)")]
        public decimal PeakGroundAccelaration { get; set; }

        #region crane_critical_component_inspection

        public virtual ICollection<CraneCriticalComponentInspectionViewModel> CriticalComponentInspections { get; set; }
        public virtual ICollection<CraneReportFileViewModel> ReportFiles { get; set; }

        #endregion

        [MaxLength(250)]
        [Required]
        [Display(Name = "Crane Capacity")]
        public string CraneCapacity { get; set; }

        [Display(Name = "Crane Use As Personal Transfer ?")]
        public bool UseAsPersonalTransfer { get; set; }

        [Column(TypeName = "decimal(12,3)")]
        [Display(Name = "Price ($)")]
        public decimal Price { get; set; }

        #region cof

        [MaxLength(150)]
        [Display(Name = "People")]
        public string PeopleDesc
        {
            get { return CraneCofCriteria.GetPeople(UseAsPersonalTransfer).Item1; }
        }

        private string _AssetProductionDesc;

        [MaxLength(150)]
        [Display(Name = "Asset / Production")]
        public string AssetProductionDesc
        {
            get => CraneCofCriteria.GetAssetProduction(Price).Item1;
            set => _AssetProductionDesc = value;
        }

        [MaxLength(150)]
        [Display(Name = "Environment")]
        public string EnvironmentDesc { get; set; }

        [MaxLength(150)]
        [Display(Name = "Reputation")]
        public string ReputationDesc { get; set; }

        #endregion
    }


    public class SimpleCraneViewModel
    {
        public int ID { get; set; }

        [MaxLength(100)]
        [Required]
        [Display(Name = "Item No.")]
        public string ItemNo { get; set; }

        [MaxLength(100)]
        [Required]
        [Display(Name = "Serial No.")]
        public string SerialNo { get; set; }

        [MaxLength(100)]
        [Required]
        [Display(Name = "Model No.")]
        public string ModelNo { get; set; }

        [MaxLength(200)]
        [Required]
        [Display(Name = "Unit Type")]
        public string UnitType { get; set; }

        [MaxLength(250)]
        [Required]
        [Display(Name = "Manufacturer")]
        public string Manufacturer { get; set; }
    }

    public class CraneCriticalComponentInspectionViewModel
    {
        private string _note;
        [Key] public int ID { get; set; }

        public int CraneId { get; set; }
        public Crane Crane { get; set; }

        [MaxLength(150)] public string ComponentName { get; set; }

        [MaxLength(250)] [Required] public string WallThickness { get; set; }

        [MaxLength(250)] [Required] public string Condition { get; set; }

        [MaxLength(250)]
        public string Note
        {
            get
            {
                if (_note == null)
                    return string.Empty;
                return _note;
            }
            set => _note = value;
        }

        public static List<CraneCriticalComponentInspection> Init()
        {
            var data = new List<CraneCriticalComponentInspection>()
            {
                new CraneCriticalComponentInspection()
                {
                    ComponentName = "Overall", WallThickness = "No thinning",
                    Condition = "Critical items originally in good condition based on inspection"
                },
                new CraneCriticalComponentInspection()
                {
                    ComponentName = "Boom", WallThickness = "No thinning",
                    Condition = "Critical items originally in good condition based on inspection"
                },
                new CraneCriticalComponentInspection()
                {
                    ComponentName = "Pedestal", WallThickness = "No thinning",
                    Condition = "Critical items originally in good condition based on inspection"
                },
                new CraneCriticalComponentInspection()
                {
                    ComponentName = "Luffing Cylinder", WallThickness = "No thinning",
                    Condition = "Critical items originally in good condition based on inspection"
                },
                new CraneCriticalComponentInspection()
                {
                    ComponentName = "Heel pin", WallThickness = "Not applicable",
                    Condition = "Critical items originally in good condition based on inspection"
                },
                new CraneCriticalComponentInspection()
                {
                    ComponentName = "Jib", WallThickness = "Not applicable",
                    Condition = "Critical items originally in good condition based on inspection"
                },
                new CraneCriticalComponentInspection()
                {
                    ComponentName = "Kingpost", WallThickness = "Not applicable",
                    Condition = "Critical items originally in good condition based on inspection"
                },
                new CraneCriticalComponentInspection()
                {
                    ComponentName = "Swing circle transition piece",
                    WallThickness = "Not applicable",
                    Condition = "Critical items originally in good condition based on inspection"
                },
                new CraneCriticalComponentInspection()
                {
                    ComponentName = "Fasteners", WallThickness = "Not applicable",
                    Condition = "Critical items originally in good condition based on inspection"
                },
                new CraneCriticalComponentInspection()
                {
                    ComponentName = "Bolts", WallThickness = "Not applicable",
                    Condition = "Critical items originally in good condition based on inspection"
                },
                new CraneCriticalComponentInspection()
                {
                    ComponentName = "Nuts", WallThickness = "Not applicable",
                    Condition = "Critical items originally in good condition based on inspection"
                },
                new CraneCriticalComponentInspection()
                {
                    ComponentName = "Welds", WallThickness = "Not applicable",
                    Condition = "Critical items originally in good condition based on inspection"
                },
            };
            return data;
        }
    }

    public class CraneReportFileViewModel
    {
        public int ID { get; set; }

        [MaxLength(350)] [Required] public string Title { get; set; }
        [Required] public int? Year { get; set; }

        [MaxLength(250)] public string ReportCategory { get; set; }

        [MaxLength(500)] public string DownloadUrl { get; set; }

        public virtual int CraneID { get; set; }

        public Crane Crane { get; set; }
    }

    public class CraneMethodologyViewModel
    {
        [Key] public int ID { get; set; }

        [MaxLength(300)] public string Name { get; set; }

        [Display(Name="Safe Working Load")]
        public int SafeWorkingLoad { get; set; }
        
        [Display(Name="Dybanuc Coeficient")]
        public int DynamicCoeficient { get; set; }
        
        [Display(Name = "Environmental Data")]
        public int EnvironmentalData { get; set; }

        [Display(Name="Fatique Damage")]
        public int FatiqueDamage { get; set; }
        
        [Display(Name="Wall Thickness")]
        public int WallThickness { get; set; }

        [Display(Name="Critical Component")]
        public int CriticalComponent { get; set; }

        [Display(Name="Seismic Zone")]
        public int SeismicZone { get; set; }

        [Display(Name = "Type Of Installation")]
        public int TypeOfInstallation { get; set; }
        
        [Display(Name = "Hazardouse Invetory")]
        public int HazardousInventory { get; set; }

        public List<CraneMethodologyScoreViewModel> CraneMethodologyScore { get; set; } =
            new List<CraneMethodologyScoreViewModel>();

        public virtual List<CraneRbiRunViewModel> RbiRuns { get; set; }

        public DateTime? CreatedOn { get; set; }
        public string CreatedBy { get; set; }
        public DateTime? ModifiedOn { get; set; }
        public string ModifiedBy { get; set; }

        public CraneMethodologyViewModel Init(string name, string createdBy)
        {
            var data = new CraneMethodologyViewModel()
            {
                Name = name, SafeWorkingLoad = 7, DynamicCoeficient = 4, EnvironmentalData = 5,
                FatiqueDamage = 10,
                WallThickness = 5, CriticalComponent = 7, SeismicZone = 2, TypeOfInstallation = 5,
                HazardousInventory = 4,
                CreatedBy = createdBy, CreatedOn = DateTime.Now
            };
            return data;
        }
    }

    public class CraneMethodologyScoreViewModel
    {
        [Key] public int ID { get; set; }

        public decimal? Upper { get; set; }
        public decimal? Lower { get; set; }
        public int Bin { get; set; }

        [MaxLength(350)] public string Description { get; set; }
        [MaxLength(5)] public string BinLetter { get; set; }

        [MaxLength(100)] public string AssesmentType { get; set; }

        public int CraneMethodologyId { get; set; }
        //public CraneMethodologyViewModel CraneMethodology { get; set; }

        public static List<CraneMethodologyScoreViewModel> Init()
        {
            var data = new List<CraneMethodologyScoreViewModel>()
            {
                new CraneMethodologyScoreViewModel()
                {
                    Bin = 1, Description = CraneLofCategory.HighlyRobust,
                    AssesmentType = RBIAssesmentType.LOF,
                    Lower = 0, Upper = 93.8M
                },
                new CraneMethodologyScoreViewModel()
                {
                    Bin = 2, Description = CraneLofCategory.Robust,
                    AssesmentType = RBIAssesmentType.LOF,
                    Lower = 93.85M, Upper = 101.45M
                },
                new CraneMethodologyScoreViewModel()
                {
                    Bin = 3, Description = CraneLofCategory.ModeratelyRobust,
                    AssesmentType = RBIAssesmentType.LOF,
                    Lower = 101.5M, Upper = 108.75M
                },
                new CraneMethodologyScoreViewModel()
                {
                    Bin = 4, Description = CraneLofCategory.MinimallyRobust,
                    AssesmentType = RBIAssesmentType.LOF,
                    Lower = 108.8M, Upper = 117.8M
                },
                new CraneMethodologyScoreViewModel()
                {
                    Bin = 5, Description = CraneLofCategory.NonRobust,
                    AssesmentType = RBIAssesmentType.LOF,
                    Lower = 117.8M, Upper = 200M
                },
                new CraneMethodologyScoreViewModel()
                {
                    BinLetter = "E", Description = CraneCofCategory.SlightEffect,
                    AssesmentType = RBIAssesmentType.COF
                },
                new CraneMethodologyScoreViewModel()
                {
                    BinLetter = "D", Description = CraneCofCategory.MinorEffect,
                    AssesmentType = RBIAssesmentType.COF
                },
                new CraneMethodologyScoreViewModel()
                {
                    BinLetter = "C", Description = CraneCofCategory.ModerateEffect,
                    AssesmentType = RBIAssesmentType.COF
                },
                new CraneMethodologyScoreViewModel()
                {
                    BinLetter = "B", Description = CraneCofCategory.MajorEffect,
                    AssesmentType = RBIAssesmentType.COF
                },
                new CraneMethodologyScoreViewModel()
                {
                    BinLetter = "A", Description = CraneCofCategory.MassiveEffect,
                    AssesmentType = RBIAssesmentType.COF
                }
            };
            return data;
        }
    }

    public class CraneRbiRunViewModel
    {
        [Key] public int ID { get; set; }
        [MaxLength(250)] public string Title { get; set; }
        public int CraneMethodologyID { get; set; }
        public string CraneMethodologyName { get;set; }
        public virtual CraneMethodologyViewModel Methodology { get; private set; }
        public void SetMethodology(CraneMethodologyViewModel craneMethodology)
        {
            Methodology = craneMethodology;
        }

        public virtual ICollection<CraneRbiResultViewModel> CraneRbiResults { get; private set; } =
            new List<CraneRbiResultViewModel>();

        public void SetRbiResult(ICollection<CraneRbiResultViewModel> rbiResult) { 
            CraneRbiResults = rbiResult;
        }

        public DateTime? CreatedOn { get; set; }
        public string CreatedBy { get; set; }
        public bool IsActive { get; set; }
    }

    public class CraneRbiResultViewModel
    {
        [Key] public int ID { get; set; }
        public int CraneRbiRunID { get; set; }

        public virtual CraneRbiRunViewModel CraneRbiRun { get; private set; }
        public void SetCraneRbiRun
            (CraneRbiRunViewModel craneRbiRun)
        {
            CraneRbiRun = craneRbiRun;
        }
        public int CraneID { get; set; }

        [Display(Name = "Item No.")]
        public string CraneItemNo { get;set;}

        [Display(Name = "Location")]
        public string CraneLocation { get;set;}

        [Display(Name = "Year Built")]
        public string CraneYearBuilt { get;set;}

        public string CraneSerialNo { get; set; }

        public virtual CraneViewModel Crane { get; private set; }
        public void SetCrane(CraneViewModel crane)
        {
            Crane=crane;
            CraneItemNo = crane.ItemNo;
            CraneLocation = crane.Location;
            CraneYearBuilt = crane.YearBuilt.ToString();
        }
        //[MaxLength(250)]
        //public string Title { get; set; }
        //public int CraneMethodologyID { get; set; }

        //public virtual CraneMethodologyViewModel Methodology { get; set; }

        public int SafeWorkingLoad { get; set; }
        public int DynamicCoeficient { get; set; }
        public int EnvironmentalData { get; set; }


        public int FatiqueDamage { get; set; }
        public int WallThickness { get; set; }
        public int CriticalComponent { get; set; }

        public int SeismicZone { get; set; }
        public int TypeOfInstallation { get; set; }
        public int HazardousInventory { get; set; }

        [MaxLength(100)] public string PeopleDesc { get; set; }
        [MaxLength(10)] public string PeopleCategory { get; set; }

        [MaxLength(100)] public string AssetDesc { get; set; }
        [MaxLength(10)] public string AssetCategory { get; set; }

        [MaxLength(100)] public string EnvironmentDesc { get; set; }
        [MaxLength(10)] public string EnvironmentCategory { get; set; }

        [MaxLength(100)] public string ReputationDesc { get; set; }
        [MaxLength(10)] public string ReputationCategory { get; set; }

        #region formatting_helpers
        public static string CofToNumber(string binLetter) => binLetter switch
        {
            null => string.Empty,
            "E" => "1",
            "D" => "2",
            "C" => "3",
            "B" => "4",
            "A" => "5",
            _ => binLetter
        };

        public string PeopleCategoryNumber => CofToNumber(PeopleCategory);
        public string AssetCategoryNumber => CofToNumber(AssetCategory);
        public string EnvironmentCategoryNumber => CofToNumber(EnvironmentCategory);
        public string ReputationCategoryNumber => CofToNumber(ReputationCategory);
        #endregion

        #region score_result

        public int ScoreLofBin { get; set; }

        [MaxLength(350)] public string ScoreLofDescription { get; set; }

        [MaxLength(5)] public string ScoreCofBinLetter { get; set; }

        [MaxLength(350)] public string ScoreCofDescription { get; set; }

        public string ScoreLofLetter => ScoreLofBin switch
        {
            1 => "A",
            2 => "B",
            3 => "C",
            4 => "D",
            5 => "E",
            _ => ScoreLofBin.ToString()
        };

        public string ScoreCofNumber => ScoreCofBinLetter switch
        {
            null => string.Empty,
            "E" => "1",
            "D" => "2",
            "C" => "3",
            "B" => "4",
            "A" => "5",
            _ => ScoreCofBinLetter
        };

        #endregion

        [Display(Name = "Last Inspection Year")]
        public int LastInspectionYear { get; set; }

        public string RiskLevel
        {
            get
            {
                string risklevel =
                    $"{GetMatrix.Ranking.Rank}\nCOF :{ScoreCofNumber} - {ScoreCofDescription}\nLOF :{ScoreLofLetter} - {ScoreLofDescription}";
                return risklevel;
            }
        }

        public ICraneLofCriteria CraneLofCriteria
        {
            get { return new CraneLofCriteria(Crane, CraneRbiRun.Methodology); }
        }

        public int TotalDesign
        {
            get { return SafeWorkingLoad + DynamicCoeficient + EnvironmentalData; }
        }

        [Display(Name = "Condition")]
        public int TotalCondition
        {
            get { return FatiqueDamage + WallThickness + CriticalComponent; }
        }

        public int TotalLoading
        {
            get { return SeismicZone + TypeOfInstallation + HazardousInventory; }
        }

        public int TotalLof
        {
            get { return TotalDesign + TotalCondition + TotalLoading; }
        }

        private CraneRiskMatrix craneRiskMatrix;

        public CraneRbiResultViewModel()
        {
            craneRiskMatrix = new CraneRiskMatrix();
        }

        public Matrix GetMatrix
        {
            get { return craneRiskMatrix.GetMatrix(ScoreLofBin, ScoreCofBinLetter); }
        }

        public Matrix GetInterval
        {
            get { return craneRiskMatrix.GetInterval(ScoreLofBin, ScoreCofBinLetter); }
        }

        public int NextInspectionYear
        {
            get
            {
                int interval;
                if (int.TryParse(GetInterval.Value, out interval))
                {
                    return LastInspectionYear + interval;
                }

                return 0;
            }
        }

        public bool IsActive { get; set; }

        // public IEnumerable<CraneRbiRunInspectionDetail> RbiRunInspectionDetails
        // {
        //     get
        //     {
        //         return new List<CraneRbiRunInspectionDetail>();
        //     }
        // }
        public ICollection<CraneRbiResultInspectionDetailsViewModel> CraneRbiResultInspectionDetails { get; set; }

    }
    public sealed class CraneRbiResultInspectionDetailsViewModel
    {
        public CraneRbiResultInspectionDetailsViewModel(string inspectionLevel,  string inspectionInterval)
        {
            InspectionLevel = inspectionLevel;
            InspectionInterval = inspectionInterval;
        }

        public int ID { get; set; }
        public string InspectionLevel { get; set; }

        public int CraneRbiResultID { get; set; }

        public string InspectionInterval { get; set; }
    }

    public class CraneRbiRunInspectionDetail
    {
        public CraneRbiRunInspectionDetail(string code, string scope, int year)
        {
            InspectionScope = scope;
            Year = year;
            Code=code;
        }
        public string Code { get;private set;}
        public string InspectionScope { get; set; }
        public int Year { get; set; }
    }

    public class CraneRbiSummaryViewModel
    {
        private string itemNo;

        public string ItemNo { get => $"{itemNo}"; set => itemNo = value; }
        public int CraneID { get; set; }
        public string PlatformName { get; private set; }
        [Display(Name = "Next Inspection ")] public string NextInspectionPlan { get; set; }

        [Display(Name = "Next Inspection Date")]
        public string NextInspectionDate { get; set; }

        [Display(Name = "Risk Profile ")] public RiskRanking RiskProfile { get; set; }

        [Display(Name = "Inspection Interval")]
        public string NextInspectionInterval { get; set; }
      

        private void SetSummaryValues(CraneRbiResultViewModel craneRbiResultViewModel)
        {
            ItemNo = craneRbiResultViewModel.CraneItemNo;
            CraneID = craneRbiResultViewModel.CraneID;

            NextInspectionPlan = " Physical Crane Inspection (PCI)";
            NextInspectionDate = craneRbiResultViewModel.NextInspectionYear.ToString();
            NextInspectionInterval = craneRbiResultViewModel.NextInspectionYear.ToString();

            // Null check untuk GetMatrix dan Ranking
            var matrix = craneRbiResultViewModel?.GetMatrix;
            RiskProfile = matrix?.Ranking ?? RiskRanking.Low; // Default ke Low jika null

            SetInspectionSummary(craneRbiResultViewModel);
        }
        public CraneRbiSummaryViewModel(CraneRbiResultViewModel craneRbiResultViewModel)
        {
            SetSummaryValues(craneRbiResultViewModel);
        }
        public CraneRbiSummaryViewModel(CraneRbiResultViewModel craneRbiResultViewModel, string platformName)
        {
            SetSummaryValues(craneRbiResultViewModel);
          
            PlatformName = platformName;
        }

        private void SetInspectionSummary(CraneRbiResultViewModel craneRbiResultViewModel)
        {
            InspectionDataDetails.Add(new CraneInspectionSummary(
                (craneRbiResultViewModel.LastInspectionYear + 1).ToString(),
                CraneInspections.PUI.Scope,
                CraneInspections.PUI.TimeUnit));
            InspectionDataDetails.Add(new CraneInspectionSummary(CraneInspections.MI.Interval,
                CraneInspections.MI.Scope,
                CraneInspections.MI.TimeUnit));
            InspectionDataDetails.Add(new CraneInspectionSummary(CraneInspections.QI.Interval,
                CraneInspections.QI.Scope,
                CraneInspections.QI.TimeUnit));
            InspectionDataDetails.Add(new CraneInspectionSummary(
                (craneRbiResultViewModel.LastInspectionYear + 1).ToString(),
                CraneInspections.AI.Scope,
                CraneInspections.AI.TimeUnit));
            InspectionDataDetails.Add(new CraneInspectionSummary(craneRbiResultViewModel.NextInspectionYear.ToString(),
                CraneInspections.PCI.Scope,
                CraneInspections.PCI.TimeUnit));
            InspectionDataDetails.Add(new CraneInspectionSummary(craneRbiResultViewModel.NextInspectionYear.ToString(),
                CraneInspections.FT.Scope,
                CraneInspections.FT.TimeUnit));
        }


        public List<CraneInspectionSummary> InspectionDataDetails { get; private set; } = new List<CraneInspectionSummary>();
    }

    class CraneInspections
    {
        CraneInspections(string category, string scope, string interval, string timeUnit)
        {
            Category = category;
            Scope = scope;
            Interval = interval;
            TimeUnit = timeUnit;
        }

        public static CraneInspections PUI = new CraneInspections("Pre-use Inspection (PUI)", "PUI", "1", "Year");
        public static CraneInspections MI = new CraneInspections("Monthly Inspection (MI)", "MI", "", "Monthly");

        public static CraneInspections QI =
            new CraneInspections("Monthly Inspection (QI)", "QI", "", "Quarterly");

        public static CraneInspections AI = new CraneInspections("Annually Inspection (AI)", "AI", "1", "Year");

        public static CraneInspections PCI =
            new CraneInspections("Physical Crane Inspection (PCI)", "PCI", "Annually", "Year");

        public static CraneInspections FT =
            new CraneInspections("Functional Testing Inspection (FT)", "FT", "Annually", "Year");

        public string Category { get; set; }
        public string Scope { get; set; }
        public string Interval { get; set; }
        public string TimeUnit { get; set; }
    }

    public class CraneInspectionSummary
    {
        public CraneInspectionSummary(string inspectionInterval, string scope, string timeunit)
        {
            InspectionInterval = inspectionInterval;
            Scope = scope;
            TimeUnit = timeunit;
        }

        public string InspectionInterval { get; set; }
        public string TimeUnit { get; set; }
        public string Scope { get; set; }
    }
}