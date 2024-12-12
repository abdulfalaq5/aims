using System.ComponentModel.DataAnnotations;

namespace HCML.Pipeline.ViewModels
{
    public class PipelineSectionRLViewModel
    {
        public int PipelineSectionID { get;set;}

        [Display(Name = "Prediction Year")]
        public int PredictionYear { get; set; }
        [Display(Name = "% depth")]
        public decimal PercentDepth { get; set; }
        [Display(Name = "Metal Loss Length (mm)")]
        public decimal MetalLossLength { get; set; }
        [Display(Name = "Min. Actual Thickness (mm)")]
        public decimal MinActualThickness { get; set; }

        [Display(Name = "Safety Factor")]
        public decimal SafetyFactor { get;set;}

        [Display(Name = "Absolute distance (m)")]
        [MaxLength(100)]
        public string AbsoluteDistance { get; set; }

        [Display(Name = "Corrosion Rate (mm/year)")]
        [DisplayFormat(DataFormatString = "{0:N4}", ApplyFormatInEditMode = true)]
        public decimal CorrosionRate { get; set; }
    }


}
