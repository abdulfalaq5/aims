using System.ComponentModel.DataAnnotations;

namespace HCML.Structure.ViewModels

{
    public class StructureDataDto
    {
        public bool IsEdit { get; set; }
        public int PlatformId { get; set; }
        public string PlatformName { get; set; }

        [MaxLength(450)]
        [Display(Name = "Structure analysis Remarks")]
        public string StructureAnalysisRemarks { get; set; }

    }


}