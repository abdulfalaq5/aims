using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace HCML.Pipeline.Models
{
    public class PipelineCathodicProtection
    {
        [Key]
        public int CathodicProtectionID { get; set; }
        public int PipelineSectionID { get; set; }

        public PipelineSection PipelineSection { get; set; }

        [Display(Name = "KP")]
        [MaxLength(100)]
        public string KP { get; set; }

        [Display(Name = "Potential (-mV)")]
        [Column(TypeName = "decimal(12,3)")]
        public decimal Potential { get; set; }


    }
}
