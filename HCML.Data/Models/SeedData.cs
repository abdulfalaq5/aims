using HCML.Data.ViewModels;
using System;

namespace HCML.Data.Models
{
    public class SeedData
    {

        //public const MyProperty { get; set; }
        public static readonly AimsRole RoleAdmin = new AimsRole { ID = 1, Role = RoleStatic.Admin, UserRoles = new[] { UrAdmin } };
        public static readonly AimsRole RoleSuperAdmin = new AimsRole { ID = 2, Role = RoleStatic.SuperAdmin, UserRoles = new[] { UrSuperAdmin } };
        public static readonly AimsRole RoleUser = new AimsRole { ID = 3, Role = RoleStatic.User, UserRoles = new[] { UrUser } };
        public static readonly AimsRole RolePipeline = new AimsRole { ID = 4, Role = RoleStatic.Pipeline, UserRoles = new[] { UrPipeline } };
        public static readonly AimsRole RolePlatform = new AimsRole { ID = 5, Role = RoleStatic.Platform, UserRoles = new[] { UrPlatform } };
        public static readonly AimsRole RoleMechanical = new AimsRole { ID = 6, Role = RoleStatic.Mechanical, UserRoles = new[] { UrMechanical } };


        public static readonly AimsUser UserGadael = new AimsUser
        {
            FirstName = "Gadael",
            LastName = "Sedubun",
            Email = "gsedubun@gmail.com",
            IsActive = true,
            //Password = EncodeDecode.Encrypt("makanlemper123!"),
            UserName = "gadael",
            ID = 1,
            CreatedOn = DateTime.Now,
            CreatedBy = "system",
            ModifiedOn = null,
            ModifiedBy = null,
            //UserRoles = new[] { SeedData.UR_Admin }
        };

        // , SeedData.UR_SuperAdmin, SeedData.UR_User, UR_Pipeline, UR_Platform, UR_Mechanical 
        private static readonly AimsUserRole UrAdmin = new AimsUserRole { ID = 1, Role = SeedData.RoleAdmin, User = SeedData.UserGadael };
        private static readonly AimsUserRole UrSuperAdmin = new AimsUserRole { ID = 2, Role = SeedData.RoleSuperAdmin, User = SeedData.UserGadael };
        private static readonly AimsUserRole UrUser = new AimsUserRole { ID = 3, Role = SeedData.RoleUser, User = SeedData.UserGadael };
        private static readonly AimsUserRole UrPipeline = new AimsUserRole { ID = 4, Role = SeedData.RolePipeline, User = SeedData.UserGadael };
        private static readonly AimsUserRole UrPlatform = new AimsUserRole { ID = 5, Role = SeedData.RolePlatform, User = SeedData.UserGadael };
        private static readonly AimsUserRole UrMechanical = new AimsUserRole { ID = 6, Role = SeedData.RoleMechanical, User = SeedData.UserGadael };
    }
}
