using HCML.Data.Models;
using System;
using System.ComponentModel.DataAnnotations;

namespace HCML.Data.ViewModels
{
    public class WorkOrderViewModel
    {
        [Key]
        public int ID { get; set; }

        [MaxLength(200)]
        public string WorkOrderNumber { get; set; }

        public int SyncOperationID { get; set; }
        public virtual SyncOperation SyncOperation { get; set; }

        [MaxLength(100)]
        public string SAPNumber { get; set; }

        [MaxLength(100)]
        public string Status { get; set; }

        public DateTime CreatedOn { get; set; }

        //[Column(TypeName = "TEXT")]
        public string ActionLog { get; set; }


        //[Column(TypeName = "TEXT")]
        public string TaskList { get; set; }

    }
}
