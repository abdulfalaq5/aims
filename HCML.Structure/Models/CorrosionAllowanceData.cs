using System.ComponentModel.DataAnnotations;

namespace HCML.Structure.Models
{
    public class CorrosionAllowanceData
    {
        public int ID { get; set; }
        [Required]
        [MaxLength(250)]
        public string Elevation { get; set; }
        public double CorrosionAllowance { get; set; }

        public int PlatformId { get; set; }

    }
}