using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace HCML.Data.Models
{
    [Table("ReliabilityData")]
    public class ReliabilityData
    {
        [Key]
        public int ID { get; set; }

        [Required]
        [MaxLength(250)]
        public string FunctionalLocation { get; set; } = string.Empty;

        [MaxLength(500)]
        public string FunctLocDescrip { get; set; } = string.Empty;

        [MaxLength(100)]
        public string MainWorkCenter { get; set; } = string.Empty;

        [MaxLength(100)]
        public string AssetClass { get; set; } = string.Empty;

        public int? InstalledYear { get; set; }

        [MaxLength(50)]
        public string Criticality { get; set; } = string.Empty;

        [MaxLength(200)]
        public string FailureMode { get; set; } = string.Empty;

        [MaxLength(200)]
        public string FailureCause { get; set; } = string.Empty;

        public decimal? MttfOreda { get; set; }

        public decimal? MttrOreda { get; set; }

        [MaxLength(500)]
        public string FailureDesc { get; set; } = string.Empty;

        [MaxLength(500)]
        public string FailureDetailDesc { get; set; } = string.Empty;

        [MaxLength(500)]
        public string FailureCauseDesc { get; set; } = string.Empty;

        [MaxLength(500)]
        public string AssetReplace { get; set; } = string.Empty;

        [MaxLength(100)]
        public string RiskCategory { get; set; } = string.Empty;

        public DateTime? CreatedOn { get; set; }

        public DateTime? UpdatedOn { get; set; }

        [MaxLength(100)]
        public string CreatedBy { get; set; } = string.Empty;

        [MaxLength(100)]
        public string UpdatedBy { get; set; } = string.Empty;
    }
}
