using System.ComponentModel.DataAnnotations.Schema;

namespace HCML.Structure.Models
{
    //public class AssesmentModel  : AssesmentData
    public class PostProcessingData : AssesmentData
    {
        public string PlatformName { get;set;}
        
        [Column(TypeName ="decimal(12,3)")]
        public decimal GasPrice { get; set; }
      
        [Column(TypeName ="decimal(12,3)")]
        public decimal OilPrice { get; set; }
        public string Title { get; set; }
    }
}