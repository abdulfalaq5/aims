using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace HCML.Pipeline.Models
{
    [Table("PipingFFS")]
public class PipingFFS
{
    [Key]
    [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
    public int ID { get; set; }

        [NotMapped]
        public string? TagNumber { get; set; }
    public int? ComponentIds { get; set; }

    public string? assesment_loc { get; set; }
    public string? lvl1asses { get; set; }
    public string? lvl2asses { get; set; }

    [Display(Name = "Material")]
    public string? material { get; set; }

    [MaxLength(100)]
    [Required]
    [Display(Name = "Year Built")]
    public string? year_built { get; set; }

    [Display(Name = "Design Pressure (P)")]
    [Required]
    [Range(0.0, double.MaxValue)]
    public double? design_p { get; set; }

    [Required]
    [Display(Name = "Supplementl loads")]
    [Range(0.0, double.MaxValue)]
    public double? supplementl_loads { get; set; }

    [Required]
    [Display(Name = "Mechanical Allowance (MA)")]
    [Range(0.0, double.MaxValue)]
    public double? ma { get; set; }

    [Display(Name = "Design Temperature (DT)")]
    [Required]
    public double? designT { get; set; }

    [Required]
    [Display(Name = "Pipe Bend Radius (Rb)")]
    [Range(0.0, double.MaxValue)]
    public double? rb { get; set; }

    [Required]
    [Display(Name = "Joint Efficiency (E)")]
    public double? joint_e { get; set; }

    [Required]
    [Display(Name = "Weight")]
    [Range(0.0, double.MaxValue)]
    public double? weight { get; set; }

    [Required]
    [Display(Name = "Outside Diameter (Do)")]
    [Range(0.0, double.MaxValue)]
    public double? outside_d { get; set; }

    [Display(Name = "Nominal Thickness")]
    [Required]
    [Range(0.0, double.MaxValue)]
    public double? nominal_t { get; set; }

    [Required]
    [Display(Name = "Allowable Stress (S)")]
    [Range(0.0, double.MaxValue)]
    public double? allow_stress { get; set; }

    [Required]
    [Display(Name = "Groove width")]
    [Range(0.0, double.MaxValue)]
    public double? groove { get; set; }

    [Required]
    [Display(Name = "Groove Radius")]
    [Range(0.0, double.MaxValue)]
    public double? grooveR { get; set; }

    [Required]
    [Display(Name = "Groove length")]
    [Range(0.0, double.MaxValue)]
    public double? groove_length { get; set; }

    [MaxLength(100)]
    [Display(Name = "Component Type Classification")]
    public string? component_type { get; set; }

    [MaxLength(100)]
    [Display(Name = "Pipe Materials")]
    public string? pipe_mat { get; set; }

    [Required]
    [Display(Name = "Corrosion Rate")]
    [Range(0.0, double.MaxValue)]
    public double? corrosion_rate { get; set; }

    [Required]
    [Display(Name = "Uniform Metal Loss (LOSS)")]
    [Range(0.0, double.MaxValue)]
    public double? loss { get; set; }

    [Display(Name = "Thickness average (tam)")]
    [Required]
    [Range(0.0, double.MaxValue)]
    public double? tam { get; set; }

    [Required]
    [Display(Name = "Remaining Strength Factor (RSFa)")]
    public double? remaining_s { get; set; }

    [Required]
    [Display(Name = "Half apex angle of conical section")]
    [Range(0.0, double.MaxValue)]
    public double? half_apex { get; set; }

    [Required]
    [Display(Name = "Load Controlled Allow. Stress")]
    [Range(0.0, double.MaxValue)]
    public double? load_con { get; set; }

    [Required]
    [Display(Name = "Strain Controlled Allow. Stress")]
    [Range(0.0, double.MaxValue)]
    public double? strain_con { get; set; }

    [Required]
    [Display(Name = "Piping Bends Only -Defect Angle")]
    [Range(0.0, double.MaxValue)]
    public double? piping_bend { get; set; }

    [Required]
    [Display(Name = "Metal Loss Location")]
    public string? metal_loss_loc { get; set; }

    [Required]
    [Display(Name = "Future Corr. Allowance (FCA)")]
    [Range(0.0, double.MaxValue)]
    public double? fca { get; set; }

    [Required]
    [Display(Name = "FCA in local metal loss area")]
    [Range(0.0, double.MaxValue)]
    public double? fca_local { get; set; }

    [Required]
    [Display(Name = "Distance to Nearesr Structural Disc. (Lmsd)")]
    [Range(0.0, double.MaxValue)]
    public double? lmsd { get; set; }

    [Display(Name = "Metal Loss Category")]
    public string? category { get; set; }


    // ================= LEVEL 1 - GENERAL =================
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

    // ================= LEVEL 1 - LOCAL ===================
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

    // ================= LEVEL 2 - GENERAL =================
    public double? tmmFCA { get; set; }
    public double? tcminlvl2 { get; set; }
    public double? tminlvl2 { get; set; }
    public double? mawpclvl2 { get; set; }
    public double? mawpllvl2 { get; set; }
    public double? mawprA { get; set; }
    public string? criterialvl2 { get; set; }
    public string? based_aver { get; set; }
    public string? mawpc_criteria { get; set; }

    // ================= LEVEL 2 - LOCAL ===================
    public double? tmmlvl2 { get; set; }
    public double? mawpclvl2local { get; set; }
    public double? rtSlvl2 { get; set; }
    public string? lamdalvl2 { get; set; }
    public double? mawpllvl2local { get; set; }
    public double? aolvl2 { get; set; }
    public double? aolvl22 { get; set; }
    public double? ailvl2 { get; set; }
    public string? rsf_longlvl2 { get; set; }
    public string? rsf_circumlvl2 { get; set; }
    public string? long_resultlvl2 { get; set; }
    public string? circum_resultlvl2 { get; set; }
    public string? limitinglvl2 { get; set; }

    // ================= EXTRA OUTPUT ======================
    public string? additional_note { get; set; }
    public string? recommend { get; set; }

    [StringLength(150)]
    public string CreatedBy { get; set; }

    public DateTime CreatedOn { get; set; } = DateTime.Now;
}
}
