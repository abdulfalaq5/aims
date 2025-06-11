using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace HCML.Pipeline.Models
{
    public class MarineGrowth
    {
        [Key]
        public int MarineGrowthID { get; set; }

        public int PipelineSectionID { get; set; }

        public PipelineSection PipelineSection { get; set; }

        [Display(Name = "Water Depth - Measurement (m)")]
        [Column(TypeName = "decimal(12,3)")]
        public decimal WaterDepth { get; set; }

        // [Display(Name = "Marine Growth")]
        // [Column(TypeName = "decimal(12,3)")]
        // public decimal MarineGrowthMeasured { get; set; }
        //
        // [Display(Name = "Allowable Water Depth")]
        // [MaxLength(200)]
        // public string AllowableWD { get; set; }

        [Display(Name = "Actual ")]
        [Column(TypeName = "decimal(12,3)")]
        public decimal ActualThickness { get; set; }

        [Display(Name = "Allowable ")]
        [Column(TypeName = "decimal(12,3)")]
        public decimal AllowableThickness { get; set; }

        [Column(TypeName = "decimal(12,3)")]
        public decimal RationMeasuredAllowable { get; set; }
    }
}