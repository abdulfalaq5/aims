using HCML.Structure.ViewModels;
using Microsoft.AspNetCore.Http;
using System.ComponentModel.DataAnnotations;

namespace HCML.Web.Models
{
    public class UserManualDto : UserManualViewModel
    {
        [Display(Name = "Document File")]
        [Required]
        public new IFormFile DocumentFile { get; set; }
    }


}