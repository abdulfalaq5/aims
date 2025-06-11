using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace HCML.Mechanical.Models
{
    public class RCMMaintenanceTaskList 
    {
        [Key]
        public int ID { get; set; }
        
        [MaxLength(350)]
        public  string PMTask { get; set; }
        
        [MaxLength(350)]
        public  string IntervalReliabilityBased { get; set; }
        
        [MaxLength(50)]
        public  string Code { get; set; }
        
              
        [MaxLength(250)]
        public  string EquiptmentType { get; set; }

    }
    
    public class RCMRecertificationTaskList
    {
        [Key]
        public int ID { get; set; }
        
        [MaxLength(50)]
        public  string Code { get; set; }
        
        [MaxLength(250)]
        public  string EquiptmentType { get; set; }

       
        [Column(TypeName ="TEXT")]
        public string Activities { get; set; }
         
        [Column(TypeName ="TEXT")]
        public string VerifiedDocument { get; set; }
         
         

    }
}