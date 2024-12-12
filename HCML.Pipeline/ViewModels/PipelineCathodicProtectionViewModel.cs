using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace HCML.Pipeline.ViewModels
{
    public class PipelineCathodicProtectionViewModel
    {
        [Key]
        public int CathodicProtectionID { get; set; }

        public int PipelineSectionID { get; set; }
        [JsonIgnore]
        public virtual PipelineSectionViewModel PipelineSection { get; set; }

        [Display(Name = "KP")]
        [MaxLength(100)]
        public string KP { get; set; }

        [Display(Name = "Potential (-mV)")]
        public decimal Potential { get; set; }


    }
}
