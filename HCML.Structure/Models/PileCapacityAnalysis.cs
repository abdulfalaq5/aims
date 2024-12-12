using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace HCML.Structure.Models
{
    public class PileCapacityAnalysis
    {
        public int ID { get; set; }
        [MaxLength(350)]
        public string Leg { get; set; }
        
        [Column(TypeName ="decimal(12,3)")]
        public decimal PilePenetration { get; set; }
        
        [Column(TypeName ="decimal(12,3)")]
        public decimal DesignCapacity { get; set; }
        
        [Column(TypeName ="decimal(12,3)")]
        public decimal TotalImposedLoad { get; set; }
        
        public int PlatformId { get; set; }
        public virtual Platform Platform { get; set; }

    }
}