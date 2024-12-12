using HCML.Data.Models;

using System.Linq;
using Aims.DataPersistence;

namespace Aims.Application.Repositories.Platforms
{
    public class RoleRepository : Repository
    {

        public RoleRepository(AimsDb db): base(db)
        {
        }

        public AimsRole[] RolesForUser(string username)
        {
                var role = (from ur in Db.UserRoles
                            join u in Db.Users on ur.User.ID equals u.ID
                            join r in Db.Roles on ur.Role.ID equals r.ID
                            select r).ToList();

                return role.ToArray();
        }
    }
}