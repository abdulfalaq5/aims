using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;


namespace HCML.Mechanical.ViewModels
{
    public class FluidHMBDataViewModel
    {
        [Key]
        public int ID { get; set; }

        [Display(Name = "Facility")]
        public int AreaId { get; set; }

        [Display(Name = "Stream No.")]
        [MaxLength(50)]
        [Required]
        public string StreamNo { get; set; }

        [Display(Name = "Stream Desc.")]
        [MaxLength(350)]
        [Required]
        public string StreamDesc { get; set; }

        [Display(Name = "Temperature (deg.F)")]
        [Column(TypeName = "decimal(12,3)")]
        public decimal Temperature { get; set; }

        [Display(Name = "Pressure (psig)")]
        [Column(TypeName = "decimal(12,3)")]
        public decimal Pressure { get; set; }

        [Display(Name = "Mass Flow (lb/h)")]
        [Column(TypeName = "decimal(12,3)")]
        public decimal MassFlow { get; set; }



        [Display(Name = "MW")]
        [Column(TypeName = "decimal(12,3)")]
        public decimal MW { get; set; }

        [Display(Name = "Mass Density (lb/ft3)")]
        [Column(TypeName = "decimal(12,3)")]
        public decimal MassDensity { get; set; }


        [Display(Name = "pCO2 (psia)")]
        [Column(TypeName = "decimal(12,3)")]
        public decimal PCO2 { get; set; }

        [Display(Name = "pH2S (psia)")]
        [Column(TypeName = "decimal(12,3)")]
        public decimal PH2S { get; set; }

        [Display(Name = "H2S (mole-%)")]
        [Column(TypeName = "decimal(12,3)")]
        public decimal H2S { get; set; }

        [Display(Name = "CO2 (mole-%)")]
        [Column(TypeName = "decimal(12,3)")]
        public decimal CO2 { get; set; }

        [Display(Name = "H2O (mole-%)")]
        [Column(TypeName = "decimal(12,3)")]
        public decimal H2O { get; set; }

        [Display(Name = "Rep. Fluid")]
        [MaxLength(100)]
        public string RepFluid { get; set; }

        [Display(Name = "Phase")]
        [MaxLength(150)]
        public string Phase { get; set; }


    }
}