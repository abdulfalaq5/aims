using Microsoft.AspNetCore.Authentication.Cookies;
using System.Security.Principal;

namespace HCML.Web.Models
{
    public class SimsUser : IIdentity
    {
        public string AuthenticationType { get { return CookieAuthenticationDefaults.AuthenticationScheme; } }

        public bool IsAuthenticated
        {
            get; set;
        }

        public string Name { get; set; }
        public string[] Roles { get; set; }
        public string CreatedOn { get;set;}
    }
}