using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace HCML.Structure.Models
{
    public class ReportFile
    {

        public int ID { get; set; }
        [MaxLength(350)]
        [Required]
        public string Title { get; set; }

        public int Year { get; set; }

        [MaxLength(250)]
        [Required]
        public string ReportCategory { get; set; }

        [MaxLength(500)]
        [Required]
        public string DownloadUrl { get; set; }

        public int PlatformId { get; set; }

        //public virtual ICollection<AnomalyRegister> AnomalyRegisters { get; set; }

    }
}