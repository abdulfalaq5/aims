using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace HCML.Structure.Models
{
    public class DesignWaterDepth
    {
        public int ID { get; set; }
        [Required]
        [MaxLength(300)]
        public string Description { get; set; }
       
        [Column(TypeName ="decimal(12,3)")]
        public decimal? Year5 { get; set; }
        
        [Column(TypeName ="decimal(12,3)")]
        public decimal? Year10 { get; set; }
        
        [Column(TypeName ="decimal(12,3)")]
        public decimal? Year100 { get; set; }
        
        [Column(TypeName ="decimal(12,3)")]
        public decimal? Year1000 { get; set; }
        
        public int PlatformId { get; set; }

        public Platform Platform { get;set;}

    }

    public class WaterDepthDescription
    {
        //public const string MSL = "Mean sea level (MSL)";
        public const string LAT = "Lowest Astronomical Tide (LAT)";
        public const string StormSurge = "Storm Surge";
        public const string HAT = "Highest Astronomical Tide";
        public const string MaxWaterDepth = "Calculated Maximum Water Depth";
        public const string LowestElevation = "Lowest Deck Elevation";

    }
}