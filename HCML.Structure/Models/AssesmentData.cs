using HCML.Proto.Base;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace HCML.Structure.Models
{
    public class AssesmentData : IAudited
    {
        public int AssesmentDataID { get; set; }
        public int AssesmentRunID { get; set; }
        public virtual AssessmentRun AssesmentRun { get; set; }
        //[MaxLength(350)]
        //public string Title { get; set; }

        //public int PlatformMethodologyID { get; set; }

        public int PlatformId { get; set; }

        [MaxLength(350)]
        public string RiskLevel { get; set; }
        [MaxLength(350)]
        public string InspectionInterval { get; set; }

        [MaxLength(100)]
        public string LofCategory { get; set; }
        [MaxLength(100)]
        public string CofCategory { get; set; }

        public int LofBin { get; set; }
        public string CofBin { get; set; }

        public int LastInspectionYear { get; set; }

        [MaxLength(300)]
        public string LastInspectionLevel { get; set; }

        public bool L1 { get; set; }
        public bool L2 { get; set; }
        public bool L3 { get; set; }
        public bool L4 { get; set; }

        [Column(TypeName = "decimal(12,3)")]
        public decimal DesignScore { get; set; }

        [Column(TypeName = "decimal(12,3)")]
        public decimal ConditionScore { get; set; }

        [Column(TypeName = "decimal(12,3)")]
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




        [MaxLength(550)]
        public string AssesmentRemarks { get; set; }
        public AssesmentData()
        {
            AssesmentDataDetails = new List<AssesmentDataDetail>();
        }
        public ICollection<AssesmentDataDetail> AssesmentDataDetails { get; set; }
        public ICollection<AssesmentDataInspectionDetail> AssesmentDataInspectionDetails { get; set; }

        public int Year { get; set; }
        public DateTime? CreatedOn { get; set; }
        [MaxLength(350)]
        public string CreatedBy { get; set; }
        public DateTime? ModifiedOn { get; set; }
        [MaxLength(350)]
        public string ModifiedBy { get; set; }
        
        public bool IsActive{get;set;}
    }
}