using System.ComponentModel.DataAnnotations;

namespace HCML.Structure.ViewModels
{
    public class FatiqueLifeAnalysisDto
    {
        public int ID { get; set; }
        public int PlatformId { get; set; }
        //public PlatformViewModel Platform { get; set; }
        [MaxLength(250)]
        //[Required(ErrorMessage ="Failed jointId.")]
        public string JointID { get; set; }
        [MaxLength(250)]
        //[Required]
        public string Member { get; set; }
        [MaxLength(250)]
        //[Required]
        public string MemberType { get; set; }
        [MaxLength(250)]
        //[Required]
        public string Location { get; set; }

        public decimal ActualYears { get; set; }
        public decimal TargetYears { get; set; }
    }
}