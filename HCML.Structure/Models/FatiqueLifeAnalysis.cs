using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace HCML.Structure.Models
{
    public class FatiqueLifeAnalysis
    {
        public int ID { get; set; }
        public int PlatformId { get; set; }
        public Platform Platform { get; set; }
        [MaxLength(250)]
        public string JointID { get; set; }
        [MaxLength(250)]
        public string Member { get; set; }
        [MaxLength(250)]
        public string MemberType { get; set; }
        [MaxLength(250)]
        public string Location { get; set; }

        [Column(TypeName ="decimal(12,3)")]
        public decimal ActualYears { get; set; }
        
        [Column(TypeName ="decimal(12,3)")]
        public decimal TargetYears { get; set; }



    }
}