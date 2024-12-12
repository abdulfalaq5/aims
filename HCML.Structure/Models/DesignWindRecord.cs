using System.ComponentModel.DataAnnotations;

namespace HCML.Structure.Models
{
    public class DesignWindRecord
    {
        public int ID { get; set; }

        [MaxLength(250)]
        public string Condition { get; set; }
        public double Velocity { get; set; }
        public int PlatformId { get; set; }

    }
}