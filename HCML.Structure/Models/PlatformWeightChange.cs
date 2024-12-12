using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace HCML.Structure.Models
{
    public class PlatformWeightChange
    {
        public int ID { get; set; }
        public int Year { get; set; }
        [MaxLength(350)]
        public string Description { get; set; }
        
        [Column(TypeName ="decimal(12,3)")]
        public decimal Weight { get; set; }

        //public int PlatformId { get; set; }
        //public Platform Platform { get; set; }
        public int PlatformId { get; set; }
    }
}