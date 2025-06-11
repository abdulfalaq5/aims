using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace HCML.Structure.Models
{
    public class InspectionDataCathodicProtection
    {
        public int ID { get; set; }
        [MaxLength(150)]
        public string ComponentId { get; set; }
        [MaxLength(250)]
        public string Location { get; set; }

        [Column(TypeName ="decimal(12,3)")]
        public decimal? RPReadingMin { get; set; }
        
        [Column(TypeName ="decimal(12,3)")]
        public decimal? RPReadingMax { get; set; }
        public int InspectionDataID { get; set; }
        public InspectionData InspectionData { get;set;}


    }
}