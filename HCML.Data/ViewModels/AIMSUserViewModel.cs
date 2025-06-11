using HCML.Data.Models;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace HCML.Data.ViewModels
{
    
    public class AimsUserViewModel
    {
        public int ID { get; set; }
        [MaxLength(350)]
        public string UserName { get; set; }
        [MaxLength(350)]
        public string Password { get; set; }
        [MaxLength(350)]
        public string FullName { get; set; }
        public DateTime CreatedOn { get; set; }
        public ICollection<AimsUserRole> UserRoles { get; set; }
    }

    public class RoleStatic
    {
        public const string User = "viewer";
        public const string SuperAdmin = "administrator";

        public const string Admin = "user";
        public const string AdminSuperAdmin = "user,administrator";

        public const string UserAdmin = "viewer,user";

        public const string PipelineUser = "user,pipeline", Pipeline = "pipeline", PlatformUser= "user,platform", MechanicalUser = "user,mechanical",Mechanical = "mechanical", Platform="platform";
        

    }


    public class UserDto : RegistrationView
    {
        public int UserId { get; set; }
        public bool IsActive { get; set; }

        [Display(Name = "Roles")]
        public int[] Roles { get; set; }
        public string[] RoleNames { get; set; }

        public bool IsAuthenticated { get;set;}

        public string CreatedOn { get; set; }

    }


    public class LoginView
    {
        [Required]
        [Display(Name = "User Name")]
        public string UserName { get; set; }
        [Required]
        [Display(Name = "Password")]
        public string Password { get; set; }
        [Display(Name = "Remember Me")]
        public bool RememberMe { get; set; }

    }
    public class CustomSerializeModel
    {
        public int UserId { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public List<string> RoleName { get; set; }

    }

    public class RegistrationView
    {
        [Required(ErrorMessage = "User Name required")]
        [Display(Name = "User Name")]
        public string Username { get; set; }

        [Required(ErrorMessage = "First Name required")]
        [Display(Name = "First Name")]
        public string FirstName { get; set; }

        [Required(ErrorMessage = "Last Name required")]
        [Display(Name = "Last Name")]
        public string LastName { get; set; }

        [Required(ErrorMessage = "Email required")]
        [DataType(DataType.EmailAddress)]
        [Display(Name = "Email")]
        public string Email { get; set; }

        //[Required]
        //public Guid ActivationCode { get; set; }

        // [Required(ErrorMessage = "Password required")]
        // [DataType(DataType.Password)]
        // [Display(Name = "Password")]
        // public string Password { get; set; }

        // [Required(ErrorMessage = "Confirm Password required")]
        // [DataType(DataType.Password)]
        // [Display(Name = "Confirm Password")]
        // [Compare("Password", ErrorMessage = "Error : Confirm password does not match with password")]
        // public string ConfirmPassword { get; set; }

    }

}
