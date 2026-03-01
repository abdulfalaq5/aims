using System.ComponentModel.DataAnnotations;

namespace HCML.Mechanical.ViewModels
{
    public class ComponentCofViewModel
    {
        [Key]
        public int ComponentCofID { get; set; }
        [Required]
        public int StaticComponentID { get; set; }
        public MechanicalComponentViewModel StaticComponent { get; set; }

        // [MaxLength(200)]
        // public string FluidCategoryFlamability { get; set; }

        // [MaxLength(200)]
        // public string FluidCategoryToxicity { get; set; }

        public decimal DaysToRepair { get; set; }
        public decimal DailyProductionLost { get; set; }
        public decimal RepairCost { get; set; }
        [Display(Name = "Population Density Factor")]
        public decimal PopulationDensityFactor { get; set; }

        [Display(Name = "Consequence Area (m²)")]
        public decimal ConsequenceArea { get; set; }
        #region HSE_COF
        [Display(Name = "FluidCategory Flammability")]
        [MaxLength(100)]
        public string HSE_COF_FluidCategory_Flammability {get;set;}
        [Display(Name = "FluidCategory Toxicity")]
        [MaxLength(100)]
        public string HSE_COF_FluidCategory_Toxicity {get;set;}

        #endregion

    }
}
