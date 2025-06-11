using System.Linq;
using System.Security.Claims;

namespace HCML.Web.Models
{
    public class SIMSUSerPrincipal
    {

        private SimsUser _user = new SimsUser();
        public SimsUser GetSIMSUser(ClaimsPrincipal identity)
        {
            _user.IsAuthenticated = identity.Identity.IsAuthenticated;
            string[] names  = identity.Identity.Name.Split('\\');
            if(names.Length>1)
                _user.Name = names[1];
            else
                _user.Name = names[0];

            _user.Roles = identity.Claims.Where(d => d.Type == ClaimTypes.Role).Select(d => d.Value).ToArray();
            _user.CreatedOn = identity.Claims.Where(d=> d.Type.Equals("CreatedOn")).Select(d=> d.Value).FirstOrDefault();
            return _user;
        }
    }
}