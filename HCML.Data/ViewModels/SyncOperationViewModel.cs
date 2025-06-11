using HCML.Data.Models;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace HCML.Data.ViewModels
{
    public class SyncOperationViewModel
    {
        [Key]
        public int ID { get; set; }


        public DateTime CreatedOn { get; set; }

        [MaxLength(200)]
        public string HostName { get; set; }

        public virtual ICollection<WorkOrder> WorkOrders { get; set; }

    }
}
