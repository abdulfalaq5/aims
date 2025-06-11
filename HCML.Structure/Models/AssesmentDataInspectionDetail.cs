using System.ComponentModel.DataAnnotations;

namespace HCML.Structure.Models
{
    public class AssesmentDataInspectionDetail {
        public int ID { get; set; }
        [MaxLength(100)]
        public string InspectionLevel { get; set; }
        public int Year{ get; set; }
        public bool Inspected { get; set; }
        public int AssesmentDataID { get; set; }
        public virtual AssesmentData AssesmentData { get; set; }


    }
}