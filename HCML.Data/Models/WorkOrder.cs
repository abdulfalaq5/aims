using CsvHelper.Configuration.Attributes;
using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace HCML.Data.Models
{
    public class WorkOrder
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

        [Column(TypeName = "TEXT")]
        public string ActionLog { get; set; }


        [Column(TypeName = "TEXT")]
        public string TaskList { get; set; }

    }

    public sealed class SapNotification
    {
        [Key]
        [Ignore]
        public int ID { get;set;}
        
        [MaxLength(100)]
        public string NOTIF_NUMBER { get; set; }

        [Ignore]
        public int SyncOperationID { get; set; }

        [MaxLength(250)]
        public string NOTIF_DESCRIPTION { get; set; }
        [MaxLength(100)]
        public string NOTIF_SYSTEM_STATUS { get; set; }
        [MaxLength(100)]
        public string NOTIF_USER_STATUS { get; set; }

        [MaxLength(100)]
        public string FUNCTIONAL_LOCATION { get; set; }
        [MaxLength(250)]
        public string FUNCTLOC_DESCRP { get; set; }
        [MaxLength(100)]
        public string EQUIPMENT { get; set; }
        [MaxLength(250)]
        public string EQUIPMENT_DESCRP { get; set; }

        [MaxLength(100)]
        public string ORDER_NUMBER { get; set; }
        [MaxLength(100)]
        public string ORDER_TYPE { get; set; }
        [MaxLength(250)]
        public string ORDER_DESCRIPTION { get; set; }
        [MaxLength(20)]
        public string PM_ACT_TYPE { get; set; }
        [MaxLength(20)]
        public string ORDER_START_DATE { get; set; }
        [MaxLength(20)]
        public string ORDER_START_TIME { get; set; }
        [MaxLength(20)]
        public string ORDER_FINISH_DATE { get; set; }
        [MaxLength(20)]
        public string ORDER_FINISH_TIME { get; set; }

        [MaxLength(50)]
        public string ORDER_USR_STATUS { get; set; }

        [MaxLength(150)]
        public string ORDER_SYS_STATUS { get; set; }

        [MaxLength(50)]
        [Name("WORKPACK NO")]
        public string WORKPACK_NO {get;set;}

        [MaxLength(500)]
        public string   NOTIF_LONGTXT { get;set;}

        [MaxLength(20)]
        public string    ORDER_ACT_STRT_DATE{get;set; } 
        [MaxLength(20)]
        public string    ORDER_ACT_STRT_TIME{get;set;} 
        [MaxLength(20)]
        public string    ORDER_ACT_FIN_DATE {get;set;}
        [MaxLength(20)]
        public string    ORDER_ACT_FIN_TIME {get;set;}


    }


}
