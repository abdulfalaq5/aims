using System.ComponentModel.DataAnnotations;

namespace HCML.Structure.ViewModels
{
    public class PlatformDependencyDto
    {
        public int ID { get; set; }
        [Required]
        public int PlatformId { get; set; }
        [Required]
        public int DependantPlatformId { get; set; }

        public bool HasOil { get; set; }
        public bool HasGas { get; set; }

        public decimal? OilProduction { get; set; }
        public decimal? GasProduction { get; set; }
    }


}