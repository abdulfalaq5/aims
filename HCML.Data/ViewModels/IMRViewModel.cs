using System;
using System.ComponentModel.DataAnnotations;

namespace HCML.Data.ViewModels
{
    public class ImrViewModel{
        [Key]
        public int ID{get;set;}

        public string Title{get;set;}
        
        public DateTime UploadDate {get;set;}

        [MaxLength(350)]
        [Display(Name = "PdM & PM Task")]
        public string PMTask { get; set; }

        [MaxLength(350)]
        [Display(Name = "Interval Reliability Based")]
        public string IntervalReliabilityBased { get; set; }

        [MaxLength(50)]
        public string Code { get; set; }


        [MaxLength(250)]
        public string EquiptmentType { get; set; }
    }
}
