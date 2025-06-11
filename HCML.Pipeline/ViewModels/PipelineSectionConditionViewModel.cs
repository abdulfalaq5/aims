using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;

namespace HCML.Pipeline.ViewModels
{
    public class PipelineSectionConditionViewModel
    {
        public int PipelineSectionID { get; set; }
        public int PipelineId { get; set; }

        [Display(Name = "Crossing")]
        [MaxLength(500)]
        public string PipelineCrossing { get; set; }


        [MaxLength(500)]
        public string LeakHistory { get; set; }

        [MaxLength(500)]
        public string Debris { get; set; }

        [MaxLength(500)]
        public string ActivityLevel { get; set; }

        [Display(Name = "Free Span")]
        public virtual ICollection<FreeSpanViewModel> FreeSpans { get; set; }

        [Display(Name="Max SF")]
        [DisplayFormat(DataFormatString ="{0:N3}")]
        public decimal MaxSF
        {
            get
            {
                if (FreeSpans?.Count>0 )
                    return FreeSpans.Max(d => d.LengthSpan);
                return 0;
            }
        }

        [Display(Name ="Damage History")]
        public virtual ICollection<DamageHistoryViewModel> DamageHistories { get; set; }

        [Display(Name = "Remarks")]
        public string PipelineConditionRemarks { get; set; }

        [Display(Name = "Seismic PGA (g)")]
        [DisplayFormat(DataFormatString = "{0:N3}", ApplyFormatInEditMode = true)]
        public decimal Seismic { get; set; }

        [Display(Name = "Length (m)")]
        public decimal Length { get; set; }

        [Display(Name = "Stability")]
        [MaxLength(200)]
        //[DisplayFormat(DataFormatString = "{0:N3}")]
        public string Stability { get; set; }
        public virtual ICollection<StabilityViewModel> Stabilities { get; set; }

        [Display(Name = "Marine Growth")]
        public virtual ICollection<MarineGrowthViewModel> MarineGrowths { get; set; }

        [Display(Name = "Above Ground Facitlities")]
        [MaxLength(500)]
        public string AboveGroundFacility { get; set; }
        [Display(Name = "Atmospheric Exposure")]
        [MaxLength(500)]
        public string AtmosphericExposure { get; set; }

        [Display(Name = "Coating Condition")]
        [MaxLength(500)]
        public string CoatingCondition { get; set; }

        [Display(Name = "Coating Condition")]
        [MaxLength(500)]
        public string ClampCondition { get; set; }

        [Display(Name = "Sub-surface Cotaing Condition")]
        [MaxLength(500)]
        public string SubSurfaceCotaingCondition { get; set; }
        [Display(Name = "Right of Way Condition")]
        [MaxLength(500)]
        public string RightOfWayCondition { get; set; }

        [Display(Name = "Ground Movement")]
        [MaxLength(500)]
        public string GroundMovement { get; set; }

        [Display(Name = "Support")]
        [MaxLength(500)]
        public string Support { get; set; }

        [Display(Name = "Riser Protection")]
        [MaxLength(500)]
        public string RiserProtection { get; set; }
    }


}
