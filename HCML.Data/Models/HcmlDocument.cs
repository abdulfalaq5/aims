using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using HCML.Proto.Base;

namespace HCML.Data.Models
{
    public class HcmlDocument : IAudited
    {
        [Key] public int ID { get; set; }
        
        [MaxLength(350)]
        [Required]
        public string Title { get; set; }


        [Column(TypeName = "text")]
        public string DownloadUrl { get; set; }

     

        [MaxLength(550)]
        [Display(Name = "  Remarks")]
        public string Remarks { get; set; }

        public DateTime? CreatedOn { get; set; }
        [MaxLength(400)]
        public string CreatedBy { get; set; }
        public DateTime? ModifiedOn { get; set; }
        [MaxLength(400)]
        public string ModifiedBy { get; set; }
    }
}