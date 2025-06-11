using System;
using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace HCML.Pipeline.ViewModels
{
    public class MarineGrowthViewModel
    {
        [Key]
        public int MarineGrowthID { get; set; }

        public int PipelineSectionID { get; set; }
        [JsonIgnore]
        public PipelineSectionViewModel PipelineSection { get; set; }

        [Display(Name = "Water Depth - Measurement (m)")]
        public decimal WaterDepth { get; set; }

        [Display(Name = "Actual ")]
        public decimal ActualThickness { get; set; }

        [Display(Name = "Allowable ")]
        public decimal AllowableThickness { get; set; }

        // public decimal AllowableWDThickness { get; set; }

        public decimal RationMeasuredAllowable
        {
            get
            {
                if (AllowableThickness == 0)
                    return 0;
                return Math.Round( ActualThickness / AllowableThickness,3);
            }
        }


    }
}