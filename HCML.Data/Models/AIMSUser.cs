using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using HCML.Mechanical.Models;
using HCML.Proto.Base;
using HCML.Structure.Models;

namespace HCML.Data.Models
{
    public class AimsUser : IAudited
    {
        public int ID { get; set; }
        [MaxLength(350)]
        public string UserName { get; set; }
        // [MaxLength(350)]
        // public string Password { get; set; }
        [MaxLength(350)]
        public string FirstName { get; set; }
        [MaxLength(350)]
        public string LastName { get; set; }

        [MaxLength(350)]
        public string Email { get; set; }

        public DateTime? CreatedOn { get; set; }
        [MaxLength(350)]
        public string CreatedBy { get; set; }
        public DateTime? ModifiedOn { get; set; }
        [MaxLength(350)]
        public string ModifiedBy { get; set; }
        public ICollection<AimsUserRole> UserRoles{get;set;}
        public bool IsActive { get; set; }
    }

    public class AimsRole{
        public int ID {get;set;}
        public string Role{get;set;}
        public ICollection<AimsUserRole> UserRoles{get;set;}
    }

    public class AimsUserRole{
        public int ID { get;set;}

        //public int UserID { get; set; }
        //public int RoleID { get; set; }

        public AimsUser User { get; set; }
        public AimsRole Role { get; set; }

    }

    public partial class Area
    {
        [Key]
        public int ID { get; set; }
        public string Name { get; set; }
        public ICollection<Pipeline.Models.Pipeline> Pipelines { get; set; }
        public ICollection<Platform> Platforms { get; set; }

        public ICollection<FluidHMBData> FluidHmbDatas { get; set; }


        public ICollection<MechanicalComponent> MechanicalComponents { get; set; }
        public ICollection<RCMAsset> RcmAssets { get; set; }

        public ICollection<FunctionalLocation> FunctionalLocations { get;set;}


    }

}
