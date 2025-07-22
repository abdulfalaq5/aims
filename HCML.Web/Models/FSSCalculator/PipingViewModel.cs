using System.ComponentModel.DataAnnotations;

namespace HCML.Web.Models.Pipes;

public class PipingViewModel
{

    [Key] public int ID { get; set; }

    public int ComponentIds { get; set; }

    public string GresultLvl1Ass { get; set; }
    public string GresultLvl2Ass { get; set; }

    [Display(Name = "Material")]
    public string material { get; set; }


    [MaxLength(100)] // Valid for string
    [Required]      // Valid for string
    [Display(Name = "Year Built")]
    public string year_built { get; set; } // This is a string, so MaxLength is fine


    [Display(Name = "Design Pressure (P)")]
    [Required] // Add [Required] if this field is mandatory
    [Range(0.0, double.MaxValue, ErrorMessage = "Design Pressure must be a non-negative number.")] // Example: If you need a range
    public double design_p { get; set; }


    // FIX HERE: Removed [MaxLength(100)]
    [Required]
    [Display(Name = "Supplementl loads")]
    [Range(0.0, double.MaxValue, ErrorMessage = "Supplemental loads must be a non-negative number.")] // Example range validation
    public double supplementl_loads { get; set; }


    // FIX HERE: Removed [MaxLength(100)]
    [Required]
    [Display(Name = "Mechanical Allowance (MA)")]
    [Range(0.0, double.MaxValue, ErrorMessage = "MA must be a non-negative number.")] // Example range validation
    public double ma { get; set; }


    [Display(Name = "Design Temperature (DT)")]
    [Required] // Add [Required] if mandatory
    [Range(double.MinValue, double.MaxValue, ErrorMessage = "Invalid temperature.")] // Example: If temp can be negative
    public double designT { get; set; }


    // FIX HERE: Removed [MaxLength(100)]
    [Required]
    [Display(Name = "Pipe Bend Radius (Rb)")]
    [Range(0.0, double.MaxValue, ErrorMessage = "Pipe Bend Radius must be a non-negative number.")]
    public double rb { get; set; }


    // FIX HERE: Removed [MaxLength(100)]
    [Required]
    [Display(Name = "Joint Efficiency (E)")]
    // [Range(0.0, 1.0, ErrorMessage = "Joint Efficiency must be between 0.0 and 1.0.")] // Example: If it's a ratio
    public double joint_e { get; set; }

    // FIX HERE: Removed [MaxLength(100)]
    [Required]
    [Display(Name = "Weight")]
    [Range(0.0, double.MaxValue, ErrorMessage = "Weight must be a non-negative number.")]
    public double weight { get; set; }


    // FIX HERE: Removed [MaxLength(100)]
    [Required]
    [Display(Name = "Outside Diameter (Do)")]
    [Range(0.0, double.MaxValue, ErrorMessage = "Outside Diameter must be a non-negative number.")]
    public double outside_d { get; set; }

    [Display(Name = "Nominal Thickness")]
    [Required] // Add [Required] if mandatory
    [Range(0.0, double.MaxValue, ErrorMessage = "Nominal Thickness must be a non-negative number.")]
    public double nominal_t { get; set; }


    // FIX HERE: Removed [MaxLength(100)]
    [Required]
    [Display(Name = "Allowable Stress (S)")]
    [Range(0.0, double.MaxValue, ErrorMessage = "Allowable Stress must be a non-negative number.")]
    public double allow_stress { get; set; }


    // FIX HERE: Removed [MaxLength(100)]
    [Required]
    [Display(Name = "Groove width")]
    [Range(0.0, double.MaxValue, ErrorMessage = "Groove width must be a non-negative number.")]
    public double groove { get; set; }


    // FIX HERE: Removed [MaxLength(100)]
    [Required]
    [Display(Name = "Groove Radius")]
    [Range(0.0, double.MaxValue, ErrorMessage = "Groove Radius must be a non-negative number.")]
    public double grooveR { get; set; }


    // FIX HERE: Removed [MaxLength(100)]
    [Required]
    [Display(Name = "Groove length")]
    [Range(0.0, double.MaxValue, ErrorMessage = "Groove length must be a non-negative number.")]
    public double groove_length { get; set; }

    [MaxLength(100)] // Valid for string
    [Display(Name = "Component Type Classification")]
    public string component_type { get; set; }

    // FIX HERE: Removed [MaxLength(100)]
    [Required]
    [Display(Name = "Corrosion Rate")]
    [Range(0.0, double.MaxValue, ErrorMessage = "Corrosion Rate must be a non-negative number.")]
    public double corrosion_rate { get; set; }


    // FIX HERE: Removed [MaxLength(100)]
    [Required]
    [Display(Name = "Uniform Metal Loss (LOSS)")]
    [Range(0.0, double.MaxValue, ErrorMessage = "Uniform Metal Loss must be a non-negative number.")]
    public double loss { get; set; }


    [Display(Name = "Thickness average (tam)")]
    [Required] // Add [Required] if mandatory
    [Range(0.0, double.MaxValue, ErrorMessage = "Thickness average must be a non-negative number.")]
    public double tam { get; set; }


    // FIX HERE: Removed [MaxLength(100)]
    [Required]
    [Display(Name = "Remaining Strength Factor (RSFa)")]
    // [Range(0.0, 1.0, ErrorMessage = "RSFa must be between 0.0 and 1.0.")] // Example: If it's a ratio
    public double remaining_s { get; set; }


    // FIX HERE: Removed [MaxLength(100)]
    [Required]
    [Display(Name = "Future Corr. Allowance (FCA)")]
    [Range(0.0, double.MaxValue, ErrorMessage = "FCA must be a non-negative number.")]
    public double fca { get; set; }


    // FIX HERE: Removed [MaxLength(100)]
    [Required]
    [Display(Name = "FCA in local metal loss area")]
    [Range(0.0, double.MaxValue, ErrorMessage = "FCA in local metal loss area must be a non-negative number.")]
    public double fca_local { get; set; }


    // FIX HERE: Removed [MaxLength(100)]
    [Required]
    [Display(Name = "Distance to Nearesr Structural Disc. (Lmsd)")]
    [Range(0.0, double.MaxValue, ErrorMessage = "Lmsd must be a non-negative number.")]
    public double lmsd { get; set; }

    [Display(Name = "Metal Loss Category")]
    public string category { get; set; }
}