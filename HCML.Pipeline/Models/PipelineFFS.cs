using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace HCML.Pipeline.Models
{
    [Table("PipelineFFS")]
    public class PipelineFFS
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int Id { get; set; }

        [Required]
        public int PipelineId { get; set; } // relasi ke tabel Pipeline

        [StringLength(50)]
        public string nominal_pipe { get; set; }

        [StringLength(50)]
        public string nominal_pipe_th { get; set; }

        public double? material_yield { get; set; }
        public double? material_ultimate { get; set; }
        public double? standard_tc { get; set; }
        public double? spec_pipe { get; set; }
        public double? pipeMax { get; set; }
        public double? max_oper { get; set; }
        public double? safety_factor { get; set; }

        [StringLength(150)]
        public string pipe_material_cat { get; set; }

        public double? actual_pipe { get; set; }
        public string? thick_diff { get; set; }

        public double? max_depth { get; set; }
        public string? thick_loss { get; set; }
        public double? long_ex { get; set; }
        public double? pit_int { get; set; }
        public double? distance_nea { get; set; }

        [StringLength(100)]
        public string pit_int_conc { get; set; }

        public double? maximum_depth { get; set; }
        public double? long_ext_pit { get; set; }

        [StringLength(100)]
        public string selec_res { get; set; }

        public string? pit_depth_cons { get; set; }
        public string? wall_thick { get; set; }
        public string? max_allow_long { get; set; }

        [StringLength(100)]
        public string conc { get; set; }

        // Level 1
        public double? ao { get; set; }
        public double? z_factor_ori { get; set; }
        public double? so { get; set; }
        public double? sflow { get; set; }
        public double? pf1 { get; set; }
        public double? pf2 { get; set; }
        public double? bulg_m { get; set; }
        public double? sf { get; set; }
        public double? bulg_stress_m { get; set; }
        public double? sf_mod { get; set; }
        public string? eval_ori_b31g { get; set; }
        public string? eval_mod_b31g { get; set; }
        public double? safe_opert { get; set; }
        public double? safe_rev_b31g { get; set; }

        [StringLength(100)]
        public string eval_w_ori { get; set; }
        [StringLength(100)]
        public string eval_w_mod { get; set; }

        // Level 2
        public double? local_original { get; set; }
        public double? local_metal { get; set; }
        public double? bulging_m { get; set; }
        public double? mod_sf { get; set; }

        [StringLength(100)]
        public string eval2 { get; set; }

        [StringLength(150)]
        public string CreatedBy { get; set; }

        public DateTime CreatedOn { get; set; } = DateTime.Now;
    }
}
