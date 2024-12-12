using System;
using System.ComponentModel.DataAnnotations;

namespace HCML.Structure.ViewModels
{
    public class PileCapacityAnalysisDto
    {
        public int ID { get; set; }
        [MaxLength(350)]
        [Required]
        public string Leg { get; set; }
        [Display(Name = "Pile Penetration (ft)")]
        public decimal PilePenetration { get; set; }
        [Display(Name = "Design Capacity (kips)")]
        public decimal DesignCapacity { get; set; }
        [Display(Name = "Total Imposes Load (kips)")]
        public decimal TotalImposedLoad { get; set; }
        public decimal SafetyFactor
        {
            get
            {
                if (TotalImposedLoad == 0)
                    return 0;
                decimal VAL = DesignCapacity / TotalImposedLoad;
                return Math.Round(VAL, 2);
            }
        }
        public int PlatformId { get; set; }
    }
}