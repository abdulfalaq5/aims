using System.ComponentModel.DataAnnotations;

namespace HCML.Structure.ViewModels
{
    public class PlatformWeightChangeDto
    {
        public int ID { get; set; }
        public int Year { get; set; }
        [MaxLength(350)]
        [Required]
        public string Description { get; set; }
        [Display(Name ="Weight (kips)")]
        public decimal Weight { get; set; }

        //public int PlatformId { get; set; }
        //public Platform Platform { get; set; }
        public int PlatformId { get; set; }
    }
}