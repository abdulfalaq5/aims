using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace HCML.Structure.Models
{
    public class InspectionDataScourSurvey
    {
        public int ID { get; set; }
        [MaxLength(150)]
        public string Leg { get; set; }
        
        [Column(TypeName ="decimal(12,3)")]
        public decimal Depth { get; set; }

        public int InspectionDataID { get; set; }

        public InspectionData InspectionData { get;set;}

    }
}