using HCML.Proto.Base;
using System;
using System.ComponentModel.DataAnnotations;

namespace HCML.Structure.Models
{
    public class UserManual : IAudited
    {
        public int ID { get; set; }
        [MaxLength(500)]
        public string Title { get; set; }
        [MaxLength(500)]
        public string FileUrl { get; set; }

        public bool Status{ get; set; }

        public DateTime? CreatedOn { get; set; }
        [MaxLength(350)]
        public string CreatedBy { get; set; }
        public DateTime? ModifiedOn { get; set; }
        [MaxLength(350)]
        public string ModifiedBy { get; set; }
    }
}