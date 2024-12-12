using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace HCML.Structure.Models
{
    public class InspectionDataWallThicknes
    {
        public int ID { get; set; }
        [MaxLength(150)]
        public string ComponentId { get; set; }
        [MaxLength(250)]
        public string Location { get; set; }

        [Column(TypeName ="decimal(12,3)")]
        public decimal? Measurement { get; set; }
        [MaxLength(250)]
        public string Position { get; set; }
        [Column(TypeName ="decimal(12,3)")]
        public decimal? Nominal { get; set; }
        public int InspectionDataID { get; set; }
        public InspectionData InspectionData { get; set; }

    }
}