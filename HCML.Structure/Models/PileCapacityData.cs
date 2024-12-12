using System.Collections;
using System.ComponentModel.DataAnnotations;

namespace HCML.Structure.Models
{
    public class PileCapacityData
    {
        public int ID { get; set; }
        [Required]
        [MaxLength(300)]
        public string Description { get; set; }
        public double Depth { get; set; }
        public double UltimatePileCapacity { get; set; }

        public int PlatformId { get; set; }

    }
}