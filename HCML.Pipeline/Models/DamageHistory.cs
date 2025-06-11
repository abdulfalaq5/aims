using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace HCML.Pipeline.Models
{
    public class DamageHistory

    {
        [Key]
        public int DamageHistoryID { get; set; }

        public int PipelineSectionID { get; set; }

        public PipelineSection PipelineSection { get; set; }



        [Display(Name = "KP")]
        [MaxLength(100)]
        public string KP { get; set; }

        [Display(Name = "Dent(in)   ")]
        [Column(TypeName = "decimal(12,3)")]
        public decimal Dent { get; set; }

        [Display(Name = "Dent/Diameter(%)")]
        [Column(TypeName = "decimal(12,3)")]
        public decimal DentDiameter { get; set; }


    }
}
