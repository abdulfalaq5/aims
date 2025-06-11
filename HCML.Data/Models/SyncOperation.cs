using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace HCML.Data.Models
{
    public class SyncOperation
    {
        [Key]
        public int ID { get;set;}


        public DateTime CreatedOn { get; set; }

        [MaxLength(200)]
        public string HostName { get; set; }

        [MaxLength(230)]
        public string FileName { get;set;}

        public virtual ICollection<WorkOrder> WorkOrders { get;set;}
        public virtual ICollection<SapNotification> SapNotifications { get;set;}
    }

}
