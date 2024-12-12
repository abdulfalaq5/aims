using System;
using System.ComponentModel.DataAnnotations;

namespace HCML.Structure.ViewModels
{
    public class UserManualViewModel
    {
        public int ID { get; set; }
        [MaxLength(500)]
        [Display(Name = "Title")]
        [Required]
        public string Title { get; set; }
        [MaxLength(500)]
        public string FileUrl { get; set; }

        public bool Status { get; set; }

        [Display(Name = "Document File")]
        [Required]
        public string DocumentFile { get; set; }

        public DateTime? CreatedOn { get; set; }
        public string CreatedBy { get; set; }
        public DateTime? ModifiedOn { get; set; }
        public string ModifiedBy { get; set; }
    }

}