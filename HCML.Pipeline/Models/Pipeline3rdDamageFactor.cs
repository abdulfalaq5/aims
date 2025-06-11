using HCML.Proto.Base;
using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace HCML.Pipeline.Models
{

    public class Stability
    {
        [Key]
        public int StabilityID { get; set; }
        public int PipelineSectionID { get; set; }

        public PipelineSection PipelineSection { get; set; }


        [Display(Name = "KP")]
        [Column(TypeName = "decimal(12,3)")]
        public decimal KP { get; set; }

        [Display(Name = "yw/sg")]
        [Column(TypeName = "decimal(12,3)")]
        public decimal YwSg { get; set; }

    }
    public class FreeSpan
    {
        [Key]
        public int FreeSpanID { get; set; }

        public int PipelineSectionID { get; set; }

        public PipelineSection PipelineSection { get; set; }


        [Display(Name = "KP")]
        [Column(TypeName = "decimal(12,3)")]
        public decimal KP { get; set; }

        [Display(Name = "Span Length(m)   ")]
        [Column(TypeName = "decimal(12,3)")]
        public decimal SpanLength { get; set; }

        [Display(Name = "Allowable Span(m)")]
        [Column(TypeName = "decimal(12,3)")]
        public decimal AllowableSpan { get; set; }


    }

    public class SeismicData
    {
        [Key]
        public int SeismicID { get; set; }
        public PipelineSection PipelineSection { get; set; }


        [MaxLength(500)]
        public string Description { get; set; }

        [Display(Name = "PGA (g)")]
        [Column(TypeName = "decimal(12,3)")]
        public decimal PGA { get; set; }


    }
    //public interface IAudited
    //{
    //    DateTime? CreatedOn { get; set; }
    //    [MaxLength(350)]
    //    string CreatedBy { get; set; }

    //    DateTime? ModifiedOn { get; set; }
    //    [MaxLength(350)]
    //    string ModifiedBy { get; set; }
    //}
    // public class PipelineAssesmentRun : IAudited
    // {
    //     [Key]
    //     public int AssesmentRunID { get; set; }
    //
    //     [MaxLength(500)]
    //     public string Title { get; set; }
    //     public DateTime? CreatedOn { get; set; }
    //     [MaxLength(350)]
    //     public string CreatedBy { get; set; }
    //     public DateTime? ModifiedOn { get; set; }
    //     [MaxLength(350)]
    //     public string ModifiedBy { get; set; }
    // }

    // public class PipelineAssesmentData : IAudited
    // {
    //     [Key]
    //     public int AssesmentDataID { get; set; }
    //
    //     public int PipelineSectionID { get; set; }
    //
    //
    //     public virtual PipelineSection PipelineSection { get; set; }
    //
    //     [MaxLength(100)]
    //     public string Segment { get; set; }
    //     [MaxLength(100)]
    //     public string Area { get; set; }
    //
    //     [MaxLength(100)]
    //     public string RiskLevel { get; set; }
    //
    //     [MaxLength(100)]
    //     public string AssesmentRemarks { get; set; }
    //
    //     public DateTime? CreatedOn { get; set; }
    //     [MaxLength(350)]
    //     public string CreatedBy { get; set; }
    //     public DateTime? ModifiedOn { get; set; }
    //     [MaxLength(350)]
    //     public string ModifiedBy { get; set; }
    //
    //
    //     #region pof
    //
    //     [Column(TypeName = "decimal(12,3)")]
    //     public decimal ThirdPartyDamageFactor { get; set; }
    //
    //     [Column(TypeName = "decimal(12,3)")]
    //     public decimal CorrosionFactor { get; set; }
    //
    //     [Column(TypeName = "decimal(12,3)")]
    //     public decimal DesignFactor { get; set; }
    //
    //     [Column(TypeName = "decimal(12,3)")]
    //     public decimal OperationFactor { get; set; }
    //     #endregion
    //
    //     #region cof
    //
    //     [MaxLength(100)]
    //     public string People { get; set; }
    //     [MaxLength(100)]
    //     public string AssetProduction { get; set; }
    //     [MaxLength(100)]
    //     public string Environment { get; set; }
    //     [MaxLength(100)]
    //     public string Reputation { get; set; }
    //
    //     #endregion
    //
    //
    //
    // }
    // public class PipelineAssesmentDataDetail : IAudited
    // {
    //     [Key]
    //     public int AssesmentDataDetailID { get; set; }
    //
    //     public int AssesmentDataID { get; set; }
    //
    //     public virtual PipelineAssesmentData PipelineAssesmentData { get; set; }
    //
    //     [MaxLength(350)]
    //     public string Criteria { get; set; }
    //
    //     [Column(TypeName = "decimal(12,3)")]
    //     public decimal Score { get; set; }
    //
    //     //[Column(TypeName = "decimal(12,3)")]
    //     //public decimal? Weight { get; set; }
    //     [MaxLength(100)]
    //     public string ScoreChar { get; set; }
    //
    //     [MaxLength(350)]
    //     public string AssesmentType { get; set; }
    //
    //     public DateTime? CreatedOn { get; set; }
    //     [MaxLength(350)]
    //     public string CreatedBy { get; set; }
    //     public DateTime? ModifiedOn { get; set; }
    //     [MaxLength(350)]
    //     public string ModifiedBy { get; set; }
    //
    // }

    public class Pipeline3rdDamageFactor
    {
        [Key]
        public int DamageFactorID { get; set; }

        public PipelineSection PipelineSection { get; set; }

        public int ActivityLevelScore { get; set; }
        public string DamageHistory { get; set; }
        public int DamageHistoryScore { get; set; }

        public string RiserProtection { get; set; }
        public int RiserProtectionScore { get; set; }

        public string DepthOfCover { get; set; }
        public int DepthOfCoverScore { get; set; }

        public string AboveGroundFacilities { get; set; }
        public int AboveGroundFacilitiesScore { get; set; }

        public string RightOfWayCondition { get; set; }
        public int RightOfWayConditionScore { get; set; }

        public string Patrol { get; set; }
        public int PatrolScore { get; set; }
        public string PublicAwarenessProgram { get; set; }
        public int PublicAwarenessProgramScore { get; set; }

        public string WaterDepthAndCover { get; set; }
        public int WaterDepthAndCoverScore { get; set; }
        public string ExternalInspection { get; set; }
        public int ExternalInspectionScore { get; set; }

        public int DebrisScore { get; set; }



    }
}
