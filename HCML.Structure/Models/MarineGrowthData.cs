using System.Collections;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace HCML.Structure.Models
{
    public class MarineGrowthData
    {
        public int ID { get; set; }

        [Required]
        [MaxLength(250)]
        public string Level { get; set; }

        [Required]
        [MaxLength(250)]
        public string Elevation { get; set; }

        [Column(TypeName ="decimal(12,3)")]
        public decimal Thickness { get; set; }
        //public Platform Platform { get; set; }

        public int PlatformId { get; set; }

    }
}