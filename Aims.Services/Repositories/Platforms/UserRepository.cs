using HCML.Data.Models;
using HCML.Data.ViewModels;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Microsoft.EntityFrameworkCore;
using System;
using Aims.DataPersistence;

namespace Aims.Application.Repositories.Platforms
{
    public class UserRepository : Repository
    {
        public UserRepository(AimsDb db) : base(db)
        {
        }
        public int DeactivateUser(AimsUser user)
        {
            var usr = Db.Users.Find(user.ID);
            if (user != null)
            {
                //usr.IsActive = false;
                Db.Users.Attach(usr);
                var updated = Db.SaveChanges();
                return updated;
            }
            return 0;
        }

        public int AddRolesForUser(AimsUser user, int roleid)
        {
            //var r = DB.UserRoles.Where(d => d.User.ID== user.ID).ToList();
            var res = Db.Database.ExecuteSqlRaw($"Insert Into UserRoles(RoleId, UserId) values({roleid},{user.ID})");
           // DB.UserRoles.Add(new AIMSUserRole() {Role = new AIMSRole() {ID = roleid}, User = user});
            //var res = DB.SaveChanges();
            return res;
        }
        public int DeleteRolesForUser(AimsUser user)
        {
            var r = Db.UserRoles.Where(d => d.User.ID== user.ID).ToList();
            Db.UserRoles.RemoveRange(r);
            var res = Db.SaveChanges();
            return res;
        }
        public int AddUser(AimsUser user)
        {
            Db.Users.Add(user);

            var roleUser = Db.Roles.SingleOrDefault(d => d.Role == RoleStatic.User);
            if (roleUser == null)
                throw new DataException("Role for user");
            var userrole = new AimsUserRole()
            {
                User = user,
                Role = roleUser
            };
            Db.UserRoles.Add(userrole);
            int ins = Db.SaveChanges();
            return ins;
        }

        public AimsRole[] GetRolesForUser(string username)
        {
            var roles = (from ur in Db.UserRoles
                         join u in Db.Users on ur.User.ID equals u.ID
                         join r in Db.Roles on ur.Role.ID equals r.ID
                         where u.UserName == username
                         select r).ToArray();

            if (roles.Length > 0)
                return roles;
            return Array.Empty<AimsRole>();
        }
        public IEnumerable<AimsUserRole> AllUser()
        {
            var roles = (from ur in Db.UserRoles
                         join u in Db.Users on ur.User.ID equals u.ID
                         join r in Db.Roles on ur.Role.ID equals r.ID
                         select new AimsUserRole { Role = r, User = u}).ToList();
            return roles;
        }

        public string[] UsersInRole(string rolename)
        {
            var user = (from ur in Db.UserRoles
                        join u in Db.Users on ur.User.ID equals u.ID
                        where ur.Role.Role == rolename
                        select u.UserName).ToList();

            string[] users = user.ToArray();
            if (users.Length > 0)
                return users;
            return null!; // Explicitly return null for empty array
        }
        public AimsUser? GetUser(string username, bool userIsOnline)
        {
            var user = (from us in Db.Users
                        where username.ToLower()==us.UserName.ToLower()
                        select us).FirstOrDefault();

            if (user == null)
            {
                return null;
            }
            //var selectedUser = new CustomMembershipUser(user);

            return user;
        }
        public bool ValidateUser(string username, string password)
        {
            if (string.IsNullOrEmpty(username) )
            {
                return false;
            }

            var user = (from us in Db.Users
                        join ur in Db.UserRoles on us.ID equals ur.User.ID
                        join r in Db.Roles on ur.Role.ID equals r.ID
                        where
                        us.UserName == username
                        //&& us.Password==password
                        && us.IsActive == true
                        //string.Compare(username, us.Username, StringComparison.OrdinalIgnoreCase) == 0
                        //&& string.Compare(password, us.Password, StringComparison.OrdinalIgnoreCase) == 0
                        //&& us.IsActive == true
                        select us).FirstOrDefault();

            return (user != null) ? true : false;
        }
    }
}