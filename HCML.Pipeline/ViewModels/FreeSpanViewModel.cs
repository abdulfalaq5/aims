using HCML.Proto.Base;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;
using System.Text.Json.Serialization;

namespace HCML.Pipeline.ViewModels
{

    public class StabilityViewModel
    {
        [Key]
        public int StabilityID { get; set; }
        public PipelineSectionViewModel Pipeline { get; set; }

        [Display(Name = "KP")]
        public decimal KP { get; set; }

        [Display(Name = "yw/sg")]
        public decimal YwSg { get; set; }

    }
    public class FreeSpanViewModel
    {
        [Key]
        public int FreeSpanID { get; set; }
        public int PipelineSectionID { get; set; }

        public PipelineViewModel Pipeline { get; set; }
        
        [JsonIgnore]
        public PipelineSectionViewModel PipelineSection { get; set; }


        [Display(Name = "KP")]
        public decimal KP { get; set; }

        [Display(Name = "Span Length(m)   ")]
        public decimal SpanLength { get; set; }

        [Display(Name = "Allowable Span(m)")]
        public decimal AllowableSpan { get; set; }

        private decimal _freeSpan;
        [Display(Name = "Span Length/ Allowable Span (SF)")]
        public decimal LengthSpan
        {
            get
            {
                decimal res = 0;
                if (AllowableSpan > 0)
                    res = Math.Round( SpanLength / AllowableSpan,3);
                return res;
            }
            set => _freeSpan=value;
        }


    }

    public class SeismicDataViewModel
    {
        [Key]
        public int SeismicID { get; set; }
        public PipelineViewModel Pipeline { get; set; }

        [MaxLength(500)]
        public string Description { get; set; }

        [Display(Name = "PGA (g)")]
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
    public class PipelineAssesmentRunViewModel : IAudited
    {
        [Key]
        public int AssesmentRunID { get; set; }

        [MaxLength(500)]
        public string Title { get; set; }
        public DateTime? CreatedOn { get; set; }
        [MaxLength(350)]
        public string CreatedBy { get; set; }
        public DateTime? ModifiedOn { get; set; }
        [MaxLength(350)]
        public string ModifiedBy { get; set; }
    }
    public class PipelineAssesmentDataViewModel : IAudited
    {
        [Key]
        public int AssesmentDataID { get; set; }

        public int PipelineId { get; set; }

        public virtual PipelineViewModel Pipeline { get; set; }

        [MaxLength(100)]
        public string Segment { get; set; }
        [MaxLength(100)]
        public string Area { get; set; }

        [MaxLength(100)]
        public string RiskLevel { get; set; }

        [MaxLength(100)]
        public string AssesmentRemarks { get; set; }

        public DateTime? CreatedOn { get; set; }
        [MaxLength(350)]
        public string CreatedBy { get; set; }
        public DateTime? ModifiedOn { get; set; }
        [MaxLength(350)]
        public string ModifiedBy { get; set; }


        #region pof

        public decimal ThirdPartyDamageFactor { get; set; }
        public decimal CorrosionFactor { get; set; }
        public decimal DesignFactor { get; set; }
        public decimal OperationFactor { get; set; }
        #endregion

        #region cof

        [MaxLength(100)]
        public string People { get; set; }
        [MaxLength(100)]
        public string AssetProduction { get; set; }
        [MaxLength(100)]
        public string Environment { get; set; }
        [MaxLength(100)]
        public string Reputation { get; set; }

        #endregion



    }
    public class PipelineAssesmentDataDetailViewModel : IAudited
    {
        [Key]
        public int AssesmentDataDetailID { get; set; }

        public int AssesmentDataID { get; set; }

        public virtual PipelineAssesmentDataViewModel PipelineAssesmentData { get; set; }

        [MaxLength(350)]
        public string Criteria { get; set; }

        [Column(TypeName = "decimal(12,3)")]
        public decimal Score { get; set; }

        //[Column(TypeName = "decimal(12,3)")]
        //public decimal? Weight { get; set; }
        [MaxLength(100)]
        public string ScoreChar { get; set; }

        [MaxLength(350)]
        public string AssesmentType { get; set; }

        public DateTime? CreatedOn { get; set; }
        [MaxLength(350)]
        public string CreatedBy { get; set; }
        public DateTime? ModifiedOn { get; set; }
        [MaxLength(350)]
        public string ModifiedBy { get; set; }

    }
}
