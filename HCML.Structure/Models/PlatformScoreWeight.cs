using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace HCML.Structure.Models
{
    public class PlatformScoreWeight
    {
        public int ID { get; set; }
        [MaxLength(350)]
        public string Category { get; set; }
        [Column(TypeName ="decimal(12,3)")]
        public decimal? CategoryWeight { get; set; }
        [MaxLength(250)]
        public string CategoryType { get; set; }
        public int PlatformMethodologyID { get; set; }
        public virtual PlatformMethodology PlatformMethodology { get;set;}


    }


}
