using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Collections.Generic;

namespace HCML.Pipeline.Models
{
    [Table("PipelineFFS")]
    public class PipelineFFS
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int Id { get; set; }

        // ================= BASIC =================
        [Required]
        public int PipelineId { get; set; }

        [NotMapped]
        public string? PipelineName { get; set; }

        [StringLength(50)]
        public string nominal_pipe { get; set; }

        [StringLength(50)]
        public string nominal_pipe_th { get; set; }

        public double? material_yield { get; set; }
        public double? material_yield2 { get; set; }       // NEW (psi)

        public double? material_ultimate { get; set; }
        public double? material_ultimate2 { get; set; }    // NEW (psi)

        public double? od { get; set; }                    // NEW (mm)

        public double? standard_tc { get; set; }
        public double? standard_tc2 { get; set; }          // NEW (inch)

        public double? spec_pipe { get; set; }

        public double? pipeMax { get; set; }
        public double? pipeMax2 { get; set; }              // NEW (psi)

        public double? max_oper { get; set; }
        public double? max_oper2 { get; set; }             // NEW (F)

        public double? safety_factor { get; set; }

        [StringLength(150)]
        public string pipe_material_cat { get; set; }

        // ================= STEP 2 =================
        public double? actual_pipe { get; set; }
        public double? actual_pipe2 { get; set; }          // NEW (inch)

        public string thick_diff { get; set; }

        // ================= LEVEL 0 =================
        public double? max_depth { get; set; }
        public double? max_depth2 { get; set; }            // NEW (inch)

        public string thick_loss { get; set; }

        public double? long_ex { get; set; }
        public double? long_ex2 { get; set; }              // NEW

        public double? pit_int { get; set; }
        public double? pit_int2 { get; set; }              // NEW

        public double? distance_nea { get; set; }
        public double? distance_nea2 { get; set; }         // NEW

        [StringLength(100)]
        public string pit_int_conc { get; set; }

        public double? maximum_depth { get; set; }
        public double? maximum_depth2 { get; set; }        // NEW

        public double? long_ext_pit { get; set; }
        public double? long_ext_pit2 { get; set; }         // NEW

        [StringLength(100)]
        public string selec_res { get; set; }

        public string pit_depth_cons { get; set; }
        public string wall_thick { get; set; }
        public string max_allow_long { get; set; }

        [StringLength(100)]
        public string conc { get; set; }

        // ================= LEVEL 1 =================
        public double? ao { get; set; }
        public double? z_factor_ori { get; set; }

        public double? so { get; set; }
        public double? so2 { get; set; }                    // NEW

        public double? sflow { get; set; }
        public double? sflow2 { get; set; }                 // NEW

        public double? pf1 { get; set; }
        public double? pf12 { get; set; }                   // NEW

        public double? pf2 { get; set; }
        public double? pf22 { get; set; }                   // NEW

        public double? bulg_m { get; set; }
        public double? sf { get; set; }
        public double? sf2 { get; set; }                    // NEW

        public double? bulg_stress_m { get; set; }
        public double? sf_mod { get; set; }
        public double? sf_mod2 { get; set; }                // NEW

        public string eval_ori_b31g { get; set; }
        public string eval_mod_b31g { get; set; }

        public double? safe_opert { get; set; }
        public double? safe_opert2 { get; set; }            // NEW

        public double? safe_rev_b31g { get; set; }
        public double? safe_rev_b31g2 { get; set; }         // NEW

        [StringLength(100)]
        public string eval_w_ori { get; set; }

        [StringLength(100)]
        public string eval_w_mod { get; set; }

        // ================= LEVEL 2 =================
        public double? local_original { get; set; }
        public double? local_metal { get; set; }

        public double? bulging_m { get; set; }
        public double? mod_sf { get; set; }
        public double? mod_sf2 { get; set; }                // NEW

        [StringLength(100)]
        public string eval2 { get; set; }

        // ================= 26-POINT PROFILE =================
        // distanceRow[M1]...distanceRow[M26]
        public string? distanceRow { get; set; }            // JSON serialized array

        // pit_depthRow[M1]...pit_depthRow[M26]
        public string? pit_depthRow { get; set; }           // JSON serialized array

        // ================= Metadata =================
        [StringLength(150)]
        public string CreatedBy { get; set; }

        public DateTime CreatedOn { get; set; } = DateTime.Now;
    }
}
