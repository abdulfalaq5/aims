using System.ComponentModel.DataAnnotations;

namespace HCML.Mechanical.ViewModels
{
    public class RCMMaintenanceTaskListViewModel 
    {
        [Key]
        public int ID { get; set; }
        
        [MaxLength(350)]
        [Display(Name = "PdM & PM Task")]
        public  string PMTask { get; set; }
        
        [MaxLength(350)]
        [Display(Name = "Interval Reliability Based")]
        public  string IntervalReliabilityBased { get; set; }
        
        [MaxLength(50)]
        public  string Code { get; set; }
        
              
        [MaxLength(250)]
        public  string EquiptmentType { get; set; }

    }
    
    public class RCMRecertificationTaskListViewModel
    {
        [Key]
        public int ID { get; set; }
        
        [MaxLength(50)]
        public  string Code { get; set; }
        
        [MaxLength(250)]
        public  string EquiptmentType { get; set; }

       
        public string Activities { get; set; }
         
        [Display(Name = "Verified Document")]
        public string VerifiedDocument { get; set; }
         
         

    }
}