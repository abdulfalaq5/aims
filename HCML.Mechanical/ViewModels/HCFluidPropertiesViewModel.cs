using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace HCML.Mechanical.ViewModels
{
    public class HCFluidPropertiesViewModel
    {
        public HCFluidPropertiesViewModel()
        {

        }
        public HCFluidPropertiesViewModel( string component, string toxicityPotential, string environmentalToxicity, string vcePotential, decimal boilingPoint, decimal flashPoint, decimal autoIgnitionPoint, decimal liquidSpecificGravity, decimal gasSpecificGravity, decimal? liquidDensity, decimal molecullarWeight, bool flammable)
        {
            Component = component;
            ToxicityPotential = toxicityPotential;
            EnvironmentalToxicity = environmentalToxicity;
            VcePotential = vcePotential;
            BoilingPoint = boilingPoint;
            FlashPoint = flashPoint;
            AutoIgnitionPoint = autoIgnitionPoint;
            LiquidSpecificGravity = liquidSpecificGravity;
            GasSpecificGravity = gasSpecificGravity;
            LiquidDensity = liquidDensity;
            MolecullarWeight = molecullarWeight;
            Flammable = flammable;
        }

        [Key]
        public int ID { get; set; }


        [MaxLength(100)]
        [Required]
        public string Component { get; set; }

        [Display(Name = "Toxicity Potential")]
        [MaxLength(100)]
        [Required]
        public  string ToxicityPotential { get; set; }

        [Display(Name = "Environmental Toxicity")]
        [MaxLength(100)]
        [Required]
        public string EnvironmentalToxicity { get; set; }

        [Display(Name = "VCE Potential")]
        [MaxLength(100)]
        [Required]
        public string VcePotential { get; set; }

        [Display(Name = "Boiling Point")]
        [Column(TypeName = "decimal(12,3)")]
        public decimal BoilingPoint { get; set; }

        [Display(Name = "Flash Point")]
        [Column(TypeName = "decimal(12,3)")]
        public decimal FlashPoint { get; set; }

        [Display(Name = "Auto Ignition Point")]
        [Column(TypeName = "decimal(12,3)")]
        public decimal AutoIgnitionPoint { get; set; }

        [Display(Name = "Liquid Specifig Gravity")]
        [Column(TypeName = "decimal(12,3)")]
        public decimal LiquidSpecificGravity { get; set; }

        [Display(Name = "Gas Specifig Gravity")]
        [Column(TypeName = "decimal(12,3)")]
        public decimal GasSpecificGravity { get; set; }

        [Display(Name = "Liquid Density (lb/ft3)")]
        [Column(TypeName = "decimal(12,3)")]
        public decimal? LiquidDensity { get; set; }

        [Display(Name = "Molecullar Weight ")]
        [Column(TypeName = "decimal(12,3)")]
        public decimal MolecullarWeight { get; set; }

        [Display(Name = "Flammable")]
        public bool Flammable { get; set; }


    }
}