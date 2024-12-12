using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace HCML.Structure.Models
{
    public class WaveInDeck
    {
        public int ID { get; set; }
        public int PlatformId { get; set; }
        [Display(Name ="Elevation")]
        [MaxLength(350)]
        public string Description { get; set; }
        public DesignWaterDepth DesignWaterDepth { get; set; }
        
        [Column(TypeName ="decimal(12,3)")]
        public decimal? Year1 { get;  set; }
        
        [Column(TypeName ="decimal(12,3)")]
        public decimal? Year10 { get;  set; }
        
        [Column(TypeName ="decimal(12,3)")]
        public decimal? Year100 { get;  set; }
        
        [Column(TypeName ="decimal(12,3)")]
        public decimal? Year1000 { get;  set; }
        
        public WaveInDeck(decimal lowestDeckElevation, DesignWaterDepth DesignWaterDepth)
        {

        }

        public WaveInDeck() { }

       
    }
}