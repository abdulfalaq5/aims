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

            public int? ComponentIds { get; set; }

            public string? lvl1asses { get; set; }
            public string? lvl2asses { get; set; }

            [Display(Name = "Item Description")]
            public string? item_desc { get; set; }


            [Display(Name = "Material")]
            public string? material { get; set; }


            [Display(Name = "Pressure Vessel Type")]
            public string? pvtype { get; set; } // This is a string, so MaxLength is fine


            [Display(Name = "Type of Head")]
            public string? type_head { get; set; } // This is a string, so MaxLength is fine


            [Display(Name = "Design Pressure (P)")]
            [Range(0.0, double.MaxValue, ErrorMessage = "Design Pressure must be a non-negative number.")] // Example: If you need a range
            public double? designP { get; set; }


            [Display(Name = "Pressure Vessel Component")]
            public string? press_vesel { get; set; } // This is a string, so MaxLength is fine



            // FIX HERE: Removed [MaxLength(100)]
            [Required]
            [Display(Name = "Supplementl loads")]
            [Range(0.0, double.MaxValue, ErrorMessage = "Supplemental loads must be a non-negative number.")] // Example range validation
            public double? supplementl_loads { get; set; }



            [Display(Name = "Design Temperature (DT)")]
            [Required] // Add [Required] if mandatory
            [Range(double.MinValue, double.MaxValue, ErrorMessage = "Invalid temperature.")] // Example: If temp can be negative
            public double? designT { get; set; }


            // FIX HERE: Removed [MaxLength(100)]
            [Required]
            [Display(Name = "Vessel High")]
            [Range(0.0, double.MaxValue, ErrorMessage = "Pipe Bend Radius must be a non-negative number.")]
            public double? vh { get; set; }


            // FIX HERE: Removed [MaxLength(100)]
            [Required]
            [Display(Name = "Joint Efficiency (E)")]
            // [Range(0.0, 1.0, ErrorMessage = "Joint Efficiency must be between 0.0 and 1.0.")] // Example: If it's a ratio
            public double? joint_e { get; set; }

            // FIX HERE: Removed [MaxLength(100)]
            [Required]
            [Display(Name = "Vessel Weight (F)")]
            [Range(0.0, double.MaxValue, ErrorMessage = "Weight must be a non-negative number.")]
            public double? VWF { get; set; }


            [Display(Name = "Nominal Thickness")]
            [Required] // Add [Required] if mandatory
            [Range(0.0, double.MaxValue, ErrorMessage = "Nominal Thickness must be a non-negative number.")]
            public double? nominal_t { get; set; }


            // FIX HERE: Removed [MaxLength(100)]
            [Required]
            [Display(Name = "Allowable Stress (S)")]
            [Range(0.0, double.MaxValue, ErrorMessage = "Allowable Stress must be a non-negative number.")]
            public double? allow_stress { get; set; }


            // FIX HERE: Removed [MaxLength(100)]
            [Required]
            [Display(Name = "Inside Diameter")]
            [Range(0.0, double.MaxValue, ErrorMessage = "Allowable Stress must be a non-negative number.")]
            public double? inside_diameter { get; set; }


            // FIX HERE: Removed [MaxLength(100)]
            [Required]
            [Display(Name = "Groove width")]
            [Range(0.0, double.MaxValue, ErrorMessage = "Groove width must be a non-negative number.")]
            public double? groove { get; set; }


            // FIX HERE: Removed [MaxLength(100)]
            [Required]
            [Display(Name = "Groove Radius")]
            [Range(0.0, double.MaxValue, ErrorMessage = "Groove Radius must be a non-negative number.")]
            public double? grooveR { get; set; }


            // FIX HERE: Removed [MaxLength(100)]
            [Required]
            [Display(Name = "Groove length")]
            [Range(0.0, double.MaxValue, ErrorMessage = "Groove length must be a non-negative number.")]
            public double? groove_length { get; set; }


            // FIX HERE: Removed [MaxLength(100)]
            [Required]
            [Display(Name = "Half apex angle of conical section")]
            [Range(0.0, double.MaxValue, ErrorMessage = "Half apex angle of conical section must be a non-negative number.")]
            public double? half_apex { get; set; }


            // FIX HERE: Removed [MaxLength(100)]
            [Required]
            [Display(Name = "Load Controlled Allow. Stress")]
            [Range(0.0, double.MaxValue, ErrorMessage = "Load Controlled Allow. Stress must be a non-negative number.")]
            public double? load_con { get; set; }


            // FIX HERE: Removed [MaxLength(100)]
            [Required]
            [Display(Name = "Strain Controlled Allow. Stress")]
            [Range(0.0, double.MaxValue, ErrorMessage = "Strain Controlled Allow. Stress must be a non-negative number.")]
            public double? strain_con { get; set; }


            // FIX HERE: Removed [MaxLength(100)]
            [Required]
            [Display(Name = "SElliptical Head Height (If applicable)")]
            [Range(0.0, double.MaxValue, ErrorMessage = "Elliptical Head Height (If applicable) must be a non-negative number.")]
            public double? ellip_head { get; set; }

            // FIX HERE: Removed [MaxLength(100)]
            [Required]
            [Display(Name = "Metal Loss Location")]
            public string? metal_loss_loc { get; set; }



            [MaxLength(100)] // Valid for string
            [Display(Name = "Component Type Classification")]
            public string? component_type { get; set; }

            // FIX HERE: Removed [MaxLength(100)]
            [Required]
            [Display(Name = "Corrosion Rate")]
            [Range(0.0, double.MaxValue, ErrorMessage = "Corrosion Rate must be a non-negative number.")]
            public double? corrosion_rate { get; set; }


            // FIX HERE: Removed [MaxLength(100)]
            [Required]
            [Display(Name = "Uniform Metal Loss (LOSS)")]
            [Range(0.0, double.MaxValue, ErrorMessage = "Uniform Metal Loss must be a non-negative number.")]
            public double? loss { get; set; }


            [Display(Name = "Thickness average (tam)")]
            [Required] // Add [Required] if mandatory
            [Range(0.0, double.MaxValue, ErrorMessage = "Thickness average must be a non-negative number.")]
            public double? tam { get; set; }


            // FIX HERE: Removed [MaxLength(100)]
            [Required]
            [Display(Name = "Remaining Strength Factor (RSFa)")]
            // [Range(0.0, 1.0, ErrorMessage = "RSFa must be between 0.0 and 1.0.")] // Example: If it's a ratio
            public double? remaining_s { get; set; }


            // FIX HERE: Removed [MaxLength(100)]
            [Required]
            [Display(Name = "Future Corr. Allowance (FCA)")]
            [Range(0.0, double.MaxValue, ErrorMessage = "FCA must be a non-negative number.")]
            public double? fca { get; set; }


            // FIX HERE: Removed [MaxLength(100)]
            [Required]
            [Display(Name = "FCA in local metal loss area")]
            [Range(0.0, double.MaxValue, ErrorMessage = "FCA in local metal loss area must be a non-negative number.")]
            public double? fca_local { get; set; }


            // FIX HERE: Removed [MaxLength(100)]
            [Required]
            [Display(Name = "Distance to Nearesr Structural Disc. (Lmsd)")]
            [Range(0.0, double.MaxValue, ErrorMessage = "Lmsd must be a non-negative number.")]
            public double? lmsd { get; set; }

            [Display(Name = "Metal Loss Category")]
            public string? category { get; set; }

        [StringLength(150)]
        public string CreatedBy { get; set; }

        public DateTime CreatedOn { get; set; } = DateTime.Now;
    }
}
