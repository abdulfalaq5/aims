using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace HCML.Pipeline.Models
{
    [Table("PVFFS")]
    public class PVFFS
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int ID { get; set; }
        [NotMapped]
        public string? TagNumber { get; set; }

        public int? ComponentIds { get; set; }

        public string? lvl1asses { get; set; }
        public string? lvl2asses { get; set; }

        [Display(Name = "Item Description")]
        public string? item_desc { get; set; }

        [Display(Name = "Material")]
        public string? material { get; set; }

        [Display(Name = "Pressure Vessel Type")]
        public string? pvtype { get; set; }

        [Display(Name = "Type of Head")]
        public string? type_head { get; set; }

        [Display(Name = "Design Pressure (P)")]
        [Range(0.0, double.MaxValue, ErrorMessage = "Design Pressure must be a non-negative number.")]
        public double? designP { get; set; }

        [Display(Name = "Pressure Vessel Component")]
        public string? press_vesel { get; set; }

        [Required]
        [Display(Name = "Supplementl loads")]
        [Range(0.0, double.MaxValue, ErrorMessage = "Supplemental loads must be a non-negative number.")]
        public double? supplementl_loads { get; set; }

        [Display(Name = "Design Temperature (DT)")]
        [Required]
        [Range(double.MinValue, double.MaxValue, ErrorMessage = "Invalid temperature.")]
        public double? designT { get; set; }

        [Required]
        [Display(Name = "Vessel High")]
        [Range(0.0, double.MaxValue, ErrorMessage = "Pipe Bend Radius must be a non-negative number.")]
        public double? vh { get; set; }

        [Required]
        [Display(Name = "Joint Efficiency (E)")]
        public double? joint_e { get; set; }

        [Required]
        [Display(Name = "Vessel Weight (F)")]
        [Range(0.0, double.MaxValue, ErrorMessage = "Weight must be a non-negative number.")]
        public double? VWF { get; set; }

        [Display(Name = "Nominal Thickness")]
        [Required]
        [Range(0.0, double.MaxValue, ErrorMessage = "Nominal Thickness must be a non-negative number.")]
        public double? nominal_t { get; set; }

        [Required]
        [Display(Name = "Allowable Stress (S)")]
        [Range(0.0, double.MaxValue, ErrorMessage = "Allowable Stress must be a non-negative number.")]
        public double? allow_stress { get; set; }

        [Required]
        [Display(Name = "Inside Diameter")]
        [Range(0.0, double.MaxValue, ErrorMessage = "Allowable Stress must be a non-negative number.")]
        public double? inside_diameter { get; set; }

        [Required]
        [Display(Name = "Groove width")]
        [Range(0.0, double.MaxValue, ErrorMessage = "Groove width must be a non-negative number.")]
        public double? groove { get; set; }

        [Required]
        [Display(Name = "Groove Radius")]
        [Range(0.0, double.MaxValue, ErrorMessage = "Groove Radius must be a non-negative number.")]
        public double? grooveR { get; set; }

        [Required]
        [Display(Name = "Groove length")]
        [Range(0.0, double.MaxValue, ErrorMessage = "Groove length must be a non-negative number.")]
        public double? groove_length { get; set; }

        [Required]
        [Display(Name = "Half apex angle of conical section")]
        [Range(0.0, double.MaxValue, ErrorMessage = "Half apex angle must be a non-negative number.")]
        public double? half_apex { get; set; }

        [Required]
        [Display(Name = "Load Controlled Allow. Stress")]
        [Range(0.0, double.MaxValue, ErrorMessage = "Load Controlled Allow. Stress must be a non-negative number.")]
        public double? load_con { get; set; }

        [Required]
        [Display(Name = "Strain Controlled Allow. Stress")]
        [Range(0.0, double.MaxValue, ErrorMessage = "Strain Controlled Allow. Stress must be a non-negative number.")]
        public double? strain_con { get; set; }

        [Required]
        [Display(Name = "SElliptical Head Height (If applicable)")]
        [Range(0.0, double.MaxValue, ErrorMessage = "Elliptical Head Height must be a non-negative number.")]
        public double? ellip_head { get; set; }

        [Required]
        [Display(Name = "Metal Loss Location")]
        public string? metal_loss_loc { get; set; }

        [MaxLength(100)]
        [Display(Name = "Component Type Classification")]
        public string? component_type { get; set; }

        [Required]
        [Display(Name = "Corrosion Rate")]
        [Range(0.0, double.MaxValue, ErrorMessage = "Corrosion Rate must be a non-negative number.")]
        public double? corrosion_rate { get; set; }

        [Required]
        [Display(Name = "Uniform Metal Loss (LOSS)")]
        [Range(0.0, double.MaxValue, ErrorMessage = "Uniform Metal Loss must be a non-negative number.")]
        public double? loss { get; set; }

        [Display(Name = "Thickness average (tam)")]
        [Required]
        [Range(0.0, double.MaxValue, ErrorMessage = "Thickness average must be a non-negative number.")]
        public double? tam { get; set; }

        [Required]
        [Display(Name = "Remaining Strength Factor (RSFa)")]
        public double? remaining_s { get; set; }

        [Required]
        [Display(Name = "Future Corr. Allowance (FCA)")]
        [Range(0.0, double.MaxValue, ErrorMessage = "FCA must be a non-negative number.")]
        public double? fca { get; set; }

        [Required]
        [Display(Name = "FCA in local metal loss area")]
        [Range(0.0, double.MaxValue, ErrorMessage = "FCA in local metal loss area must be a non-negative number.")]
        public double? fca_local { get; set; }

        [Required]
        [Display(Name = "Distance to Nearesr Structural Disc. (Lmsd)")]
        [Range(0.0, double.MaxValue, ErrorMessage = "Lmsd must be a non-negative number.")]
        public double? lmsd { get; set; }

        [Display(Name = "Metal Loss Category")]
        public string? category { get; set; }


        // =============== NEW FIELDS START HERE ===================
        // ===== LEVEL 1 GENERAL =====
        public double? tmm { get; set; }
        public double? dL { get; set; }
        public double? rtS { get; set; }
        public double? tml { get; set; }
        public double? tsam { get; set; }
        public double? tcam { get; set; }
        public double? tlmin { get; set; }
        public double? tcmin { get; set; }

        public double? mawpr { get; set; }
        public double? mawpc { get; set; }
        public string? criteria { get; set; }

        public string? thickness_based { get; set; }
        public string? mawp_based { get; set; }
        public string? minimum_thickness { get; set; }

        // ===== LEVEL 1 LOCAL =====
        public double? tmmlvl1local { get; set; }
        public double? mawpclvl1local { get; set; }
        public double? rtSlvl1local { get; set; }
        public string? lamda { get; set; }
        public double? mawpllvl1local { get; set; }
        public string? mtlvl1local { get; set; }
        public string? rsflvl1local { get; set; }
        public string? tlminlvl1local { get; set; }

        public string? long_result { get; set; }
        public string? circum_result { get; set; }
        public string? limitlvl1local { get; set; }

        // ===== LEVEL 2 GENERAL =====
        public double? tmmFCA { get; set; }
        public double? tcminlvl2 { get; set; }
        public double? tminlvl2 { get; set; }
        public double? mawpclvl2 { get; set; }
        public double? mawpllvl2 { get; set; }
        public double? mawprA { get; set; }
        public string? criterialvl2 { get; set; }
        public string? based_aver { get; set; }
        public string? mawpc_criteria { get; set; }

        // ===== LEVEL 2 LOCAL =====
        public double? tmmlvl2 { get; set; }
        public double? mawpclvl2local { get; set; }
        public double? rtSlvl2 { get; set; }
        public string? lamdalvl2 { get; set; }
        public double? mawpllvl2local { get; set; }
        public double? aolvl2 { get; set; }
        public double? ailvl2 { get; set; }
        public string? rsf_longlvl2 { get; set; }
        public string? rsf_circumlvl2 { get; set; }
        public string? long_resultlvl2 { get; set; }
        public string? circum_resultlvl2 { get; set; }
        public string? limitinglvl2 { get; set; }

        // ===== EXTRA OUTPUT =====
        public string? additional_note { get; set; }
        public string? recommend { get; set; }

        // ===== AUDIT =====
        [StringLength(150)]
        public string CreatedBy { get; set; }
        public DateTime CreatedOn { get; set; } = DateTime.Now;
    }
}
