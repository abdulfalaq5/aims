using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace HCML.Structure.Models
{
    public class InspectionDataMarineGrowth
    {
        public int ID { get; set; }
        [MaxLength(250)]
        public string Elevation { get; set; }
        [MaxLength(250)]
        public string AllowableLevel { get; set; }
        
        [Column(TypeName ="decimal(12,3)")]
        public decimal OC9 { get; set; }
        
        [Column(TypeName ="decimal(12,3)")]
        public decimal OC6 { get; set; }
        
        [Column(TypeName ="decimal(12,3)")]
        public decimal OC3 { get; set; }
        
        [Column(TypeName ="decimal(12,3)")]
        public decimal OC12 { get; set; }
        public int InspectionDataID { get; set; }

        public InspectionData InspectionData { get;set;}

    }
}