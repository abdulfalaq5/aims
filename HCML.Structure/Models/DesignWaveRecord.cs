using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace HCML.Structure.Models
{
    public class DesignWaveRecord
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

    }

    public class WaveRecordDescriptions
    {
        public const string HMax = "Maximum Wave Height - H max";
        public const string TMax = "Maximum Wave Period - T max";
        
        
        public const string AirGap = "Air Gap = Lowest deck elevation - 0.57 Hmax - Surge - HAT (ft)";

    }
}