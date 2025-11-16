using System.ComponentModel.DataAnnotations;

namespace HCML.Web.Models.Pipes;

public class PipelineFFSViewModel
{

    [Key] public int ID { get; set; }

    public int PipelineId { get; set; }

    public string nominal_pipe { get; set; }



    [Display(Name = "Nominal Pipe Thickness")]
    [Required] // Add [Required] if this field is mandatory
    public string nominal_pipe_th { get; set; }

    [Display(Name = "Material Yield Strength (SMYS)")]
    [Required] // Add [Required] if this field is mandatory
    [Range(0.0, double.MaxValue, ErrorMessage = "Material Yield Strength (SMYS) must be a non-negative number.")] // Example: If you need a range
    public double material_yield { get; set; }


    // FIX HERE: Removed [MaxLength(100)]
    [Required]
    [Display(Name = "Material Ultimate Tensile Strength (SUT)")]
    [Range(0.0, double.MaxValue, ErrorMessage = "Material Ultimate Tensile Strength (SUT) must be a non-negative number.")] // Example range validation
    public double material_ultimate { get; set; }


    // FIX HERE: Removed [MaxLength(100)]
    [Required]
    [Display(Name = "Standard Thickness")]
    [Range(0.0, double.MaxValue, ErrorMessage = "Standard Thickness must be a non-negative number.")] // Example range validation
    public double standard_tc { get; set; }


    // FIX HERE: Removed [MaxLength(100)]
    [Required]
    [Display(Name = "Spec. Pipe Thickness (If nominal thickness not conform to standard schedule)")]
    [Range(0.0, double.MaxValue, ErrorMessage = "Standard Thickness must be a non-negative number.")] // Example range validation
    public double spec_pipe { get; set; }


    [Display(Name = "Pipe Max. Allowable Operating Pressure (MAOP)")]
    [Required] // Add [Required] if mandatory
    // CORRECTED LINE BELOW:
    [Range(0.0, double.MaxValue, ErrorMessage = "Pipe Max. Allowable Operating Pressure (MAOP) must be a non-negative number.")]
    public double pipeMax { get; set; }


    [Display(Name = "Maximum Operating Temperature")]
    [Required] // Add [Required] if mandatory
    // CORRECTED LINE BELOW:
    [Range(0.0, double.MaxValue, ErrorMessage = "Maximum Operating Temperature must be a non-negative number.")]
    public double max_oper { get; set; }


    // FIX HERE: Removed [MaxLength(100)]
    [Required]
    [Display(Name = "Maximum Operating Temperature")]
    [Range(0.0, double.MaxValue, ErrorMessage = "Maximum Operating Temperature must be a non-negative number.")]
    public double rb { get; set; }


    // FIX HERE: Removed [MaxLength(100)]
    [Required]
    [Display(Name = "Safety Factor")]
    // [Range(0.0, 1.0, ErrorMessage = "Joint Efficiency must be between 0.0 and 1.0.")] // Example: If it's a ratio
    public double safety_factor { get; set; }

   
    [Display(Name = "Pipe Material Category")]
    [Required] // Add [Required] if this field is mandatory
    public string pipe_material_cat { get; set; }


    [Display(Name = "Pit Interaction Conclusion")]
    [Required] // Add [Required] if this field is mandatory
    public string pit_int_conc { get; set; }


    [Display(Name = "Pit Interaction Criteria (3t)")]
    [Required] // Add [Required] if this field is mandatory
    public string pit_int { get; set; }


    // FIX HERE: Removed [MaxLength(100)]
    [Required]
    [Display(Name = "Actual Pipe Thickness as per TML")]
    [Range(0.0, double.MaxValue, ErrorMessage = "Actual Pipe Thickness as per TML must be a non-negative number.")]
    public double actual_pipe { get; set; }

    [Display(Name = "Thickness difference between actual and spec")]
    [Range(0.0, double.MaxValue, ErrorMessage = "Thickness difference between actual and spec must be a non-negative number.")]
    public double thick_diff { get; set; }


    // FIX HERE: Removed [MaxLength(100)]
    [Required]
    [Display(Name = "Maximum Depth of the Corroded Area (d)")]
    [Range(0.0, double.MaxValue, ErrorMessage = "Maximum Depth of the Corroded Area (d) must be a non-negative number.")]
    public double max_depth { get; set; }


    // FIX HERE: Removed [MaxLength(100)]
    [Display(Name = "Thickness Loss from Corrosion")]
    [Range(0.0, double.MaxValue, ErrorMessage = "Thickness Loss from Corrosion must be a non-negative number.")]
    public double thick_loss { get; set; }


    // FIX HERE: Removed [MaxLength(100)]
    [Required]
    [Display(Name = "Longitudinal Extent of the Corroded Area (L)")]
    [Range(0.0, double.MaxValue, ErrorMessage = "Longitudinal Extent of the Corroded Area (L) must be a non-negative number.")]
    public double long_ex { get; set; }


    // FIX HERE: Removed [MaxLength(100)]
    [Required]
    [Display(Name = "Distance of Nearest Pit (Edge-to-Edge)")]
    [Range(0.0, double.MaxValue, ErrorMessage = "Distance of Nearest Pit (Edge-to-Edge) must be a non-negative number.")]
    public double distance_nea { get; set; }

    
    [Display(Name = "Maximum Depth of the Combined Pit (d2)")]
    public double maximum_depth { get; set; }


    [Display(Name = "Longitudinal Extent of the Combined Pit")]
    public double long_ext_pit { get; set; }


    [Display(Name = "Selection of Respective Table")]
    public double selec_res { get; set; }

    


    [Display(Name = "Pit Depth Considered")]
    public double pit_depth_cons { get; set; }


    [Display(Name = "Wall Thickness Considered")]
    public double wall_thick { get; set; }


    [Display(Name = "Conclusion")]
    public double conc { get; set; }


    [Display(Name = "Local Original Metal Area (Ao)")]
    public double ao { get; set; }


    [Display(Name = "Max. Allowable Long. Extent of Corroded Area")]
    public double max_allow_long { get; set; }


    [Display(Name = "Z factor for Original and Modified B31G")]
    public double z_factor_ori { get; set; }


    [Display(Name = "Hoop Stress at the Operating Pressure (So)")]
    public double so { get; set; }


    [Display(Name = "Flow Stress for T < 120 C (Sflow)")]
    public double sflow { get; set; }


    [Display(Name = "Estimated Failure Pressure, Original B31G (PF1)")]
    public double pf1 { get; set; }


    [Display(Name = "Estimated Failure Pressure, Original B31G (PF2)")]
    public double pf2 { get; set; }


    [Display(Name = "Bulging Stress Magnification Factor (M)")]
    public double bulg_m { get; set; }


    [Display(Name = "Original B31G Failure Stress Level (Sf)")]
    public double sf { get; set; }


    [Display(Name = "Bulging Stress Magnification Factor (M)")]
    public double bulg_stress_m { get; set; }


    [Display(Name = "Modified B31G Failure Stress Level (Sf)")]
    public double sf_mod { get; set; }


    [Display(Name = "Evaluate with Original B31G Method")]
    public string eval_ori_b31g { get; set; }


    [Display(Name = "Evaluate with Modified B31G Method")]
    public string eval_mod_b31g { get; set; }


    [Display(Name = "Safe Operating Pressure, Original B31G")]
    public double safe_opert { get; set; }


    [Display(Name = "Safe Operating Pressure, Original B31G")]
    public double safe_rev_b31g { get; set; }


    [Display(Name = "Evaluate with Original B31G Method")]
    public string eval_w_ori { get; set; }


    [Display(Name = "Evaluate with Modified B31G Method")]
    public string eval_w_mod { get; set; }


    [Display(Name = "Local Original Metal Area (Ao)")]
    public double local_original { get; set; }


    [Display(Name = "Local Metal Loss Area (A)")]
    public double local_metal { get; set; }


    [Display(Name = "Bulging Stress Magnification factor (M)")]
    public double bulging_m { get; set; }


    [Display(Name = "Modified B31G Failure Stress Level (Sf)")]
    public double mod_sf { get; set; }


    [Display(Name = "Evaluate with B31G Method Level 2")]
    public string eval2 { get; set; }


    [Display(Name = "Normalized Defect Depth (d/t)")]
    public double normalized { get; set; }


    [Display(Name = "Normalized Defect Length (2c/Rt^0.5)")]
    public double normalized_defect { get; set; }

    public DateTime? CreatedOn {get; set;}



}