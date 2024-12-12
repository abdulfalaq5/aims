using Serilog;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace HCML.Structure.ViewModels
{
    public class AssesmentDataViewModel
    {
        private string _inspectionInterval;

        public AssesmentDataViewModel()
        {
            _platforms = Array.Empty<int>();
            //AssesmentDataInspectionDetails = Array.Empty<AssesmentDataInspectionDetailDto>();
            _logger = Log.ForContext< AssesmentDataViewModel>();
        }

        public AssesmentDataViewModel(int[] platforms)
        {
            _platforms = Array.Empty<int>();
            //AssesmentDataInspectionDetails = Array.Empty<AssesmentDataInspectionDetailDto>();
            _logger = Log.ForContext<AssesmentDataViewModel>();


        }
        private int[] _platforms;
        [Required(ErrorMessage = "Please choos one or all platform.", AllowEmptyStrings = false)]
        public int[] Platforms
        {
            get => (int[])_platforms.Clone();
            set => _platforms = value;
        }

        public int AssesmentDataID { get; set; }
        public int AssesmentRunID { get; set; }

        public AssesmentRunViewModel AssesmentRun { get;set;}
        public DateTime CreatedOn { get; set; }
        [MaxLength(350)]
        public string CreatedBy { get; set; }
        [MaxLength(350)]
        public string Title { get; set; }

        [MaxLength(100)]
        [Display(Name = "Likelihood of failure")]
        public string LofCategory { get; set; }
        [MaxLength(100)]
        [Display(Name = "Consequence of failure")]
        public string CofCategory { get; set; }

        [MaxLength(550)]
        [Display(Name = "Assesment Remarks")]
        public string AssesmentRemarks { get; set; }

        [Display(Name = "Fabrication Cost (USD/MT)")]
        [Required]
        public decimal? FabricationCost { get; set; }


        public int LofBin { get; set; }
        public string CofBin { get; set; }
        public bool L1 { get; set; }
        public bool L2 { get; set; }
        public bool L3 { get; set; }
        public bool L4 { get; set; }
        public int LastInspectionYear { get; set; }
        public string LastInspectionLevel { get; set; }

        public int NextInspectionSchedule { get { return LastInspectionYear + int.Parse(InspectionInterval ?? "0"); } }
        public string FinalInspectionLevel
        {
            get
            {
                string res = "";
                if (L1 && L2)
                    res += "L1,L2";
                if (L3)
                    res += ",L3";
                if (L4)
                    res += ",L4";
                return res;
            }
        }
        public int PlatformId { get; set; }
        public virtual PlatformViewModel Platform { get; set; }

        public string Field { get; set; }


        public int PlatformMethodology { get; set; }

        [Display(Name = "Platform Name")]
        public string PlatformName { get; set; }

        [Display(Name = "Oil Price (USD/bbls)")]
        [Required]
        public decimal? OilPrice { get; set; }
        
        [Display(Name = "Gas Price (USD/mmscfd)")]
        [Required]
        public decimal? GasPrice { get; set; }
        [Display(Name = "Risk Level")]
        public string RiskLevel { get; set; }
        [Display(Name = "Inspection Interval (years)")]
        public string InspectionInterval { get => _inspectionInterval ?? "0"; set => _inspectionInterval = value; }
        [Display(Name = "RBI Assesment Year")]
        public int Year { get; set; }

        public ICollection<AssesmentDataDetailDto> AssesmentDataDetails { get; set; } = new List<AssesmentDataDetailDto>();
        public AssesmentDataInspectionDetailDto[] AssesmentDataInspectionDetails { get; set; }

        private readonly ILogger _logger;

        public bool IsActive{get;set;}

        public decimal DesignScore { get; set; }

        public decimal ConditionScore { get; set; }

        public decimal LoadingScore { get; set; }

        // [Column(TypeName = "decimal(12,3)")]
        // public decimal HealthScore { get; set; }

        // [Column(TypeName = "decimal(12,3)")]
        [MaxLength(50)]
        public string EnvironmentalScore { get; set; }


        // [Column(TypeName = "decimal(12,3)")]
        // public decimal SafetyScore { get; set; }

        // [Column(TypeName = "decimal(12,3)")]
        [MaxLength(50)]
        public string AssetProductionScore { get; set; }

        // [Column(TypeName = "decimal(12,3)")]
        [MaxLength(50)]
        public string PeopleScore { get; set; }

        // [Column(TypeName = "decimal(12,3)")]
        [MaxLength(50)]
        public string BusinessReputationScore { get; set; }


        public override bool Equals(object obj)
        {
            var item = obj as AssesmentDataViewModel;
            if(item==null)
                return false;
            try
            {
                bool result = AssesmentDataID.Equals(item.AssesmentDataID)
              && DesignScore.Equals(item.DesignScore)
              && ConditionScore.Equals(item.ConditionScore)
              && LoadingScore.Equals(item.LoadingScore);

              //result= LofBin.Equals(item.LofBin)
              //&& LofCategory.Equals(item.LofCategory)
              //&& CofBin.Equals(item.CofBin)
              //&& CofCategory.Equals(item.CofCategory);

                result =  PeopleScore.Equals(item.PeopleScore)
              && EnvironmentalScore.Equals(item.EnvironmentalScore)
              && AssetProductionScore.Equals(item.AssetProductionScore)
              && BusinessReputationScore.Equals(item.BusinessReputationScore)
              ;
                return result;
            }
            catch(Exception ex)
            {
                _logger.Error("Error : ", ex);
                throw ;
            }
          
            }

        public override int GetHashCode()
        {
            return this.AssesmentDataID.GetHashCode();
        }



    }
}