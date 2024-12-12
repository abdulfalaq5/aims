using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace HCML.Data.Models
{
    public class AuditEvent
    {
        [Key]
        public int EventId { get; set; }

        [Required]
        public DateTime InsertedDate { get;set;}

        public DateTime? LastUpdatedDate { get; set; }
       
        [Column(TypeName ="Text")]
        public string JsonData{ get; set; }
        [MaxLength(100)]
        public string EventType { get; set; }
        [MaxLength(100)]
        public string User { get; set; }



    }
}
