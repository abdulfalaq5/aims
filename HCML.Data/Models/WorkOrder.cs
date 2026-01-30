using CsvHelper.Configuration.Attributes;
using CsvHelper.Configuration;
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

        // Field untuk format CSV baru (nullable agar tidak impact data lama)
        [MaxLength(100)]
        public string FAILURE_MODE { get; set; }

        [MaxLength(500)]
        public string FAILURE_MODE_DESC { get; set; }

        [MaxLength(100)]
        public string FAILURE_DETAIL { get; set; }

        [MaxLength(500)]
        public string FAILURE_DETAIL_DESC { get; set; }

        [MaxLength(100)]
        public string FAILURE_CAUSE { get; set; }

        [MaxLength(500)]
        public string FAILURE_CAUSE_DESC { get; set; }

        [MaxLength(100)]
        public string ASSET_CLASS { get; set; }

        [MaxLength(500)]
        public string ASSET_REPLACED_REPAIR { get; set; }


    }

    /// <summary>
    /// Model untuk format CSV SAP baru dengan kolom Failure Mode, Failure Detail, dan Failure Cause
    /// Entity database terpisah untuk format CSV V2
    /// </summary>
    [Table("SapNotificationV2")]
    public class SapNotificationV2
    {
        [Key]
        public int ID { get; set; }

        public int SyncOperationID { get; set; }
        public virtual SyncOperation SyncOperation { get; set; }

        [Column("CsvId")]  // SQL Server case-insensitive, jadi Id tidak bisa digunakan karena sudah ada ID
        [MaxLength(50)]
        public string Id { get; set; }

        [MaxLength(100)]
        public string Message { get; set; }

        [MaxLength(100)]
        public string Order { get; set; }

        [MaxLength(50)]
        public string Type { get; set; }

        [MaxLength(100)]
        public string FunctionalLocation { get; set; }

        [MaxLength(50)]
        public string RefDate { get; set; }

        [MaxLength(100)]
        public string MnWkCtr { get; set; }

        [MaxLength(500)]
        public string Description { get; set; }

        [MaxLength(500)]
        public string FunctLocDescrip { get; set; }

        [MaxLength(100)]
        public string EnteredBy { get; set; }

        [MaxLength(200)]
        public string SystemStatus { get; set; }

        [MaxLength(100)]
        public string UserStatus { get; set; }

        [MaxLength(50)]
        public string MAT { get; set; }

        [MaxLength(50)]
        public string BscStart { get; set; }

        [MaxLength(50)]
        public string ActStart { get; set; }

        [MaxLength(50)]
        public string BasicFin { get; set; }

        [MaxLength(50)]
        public string ActualEnd { get; set; }

        [MaxLength(50)]
        public string ActStartTime { get; set; }

        [MaxLength(50)]
        public string ActFinish { get; set; }

        [MaxLength(50)]
        public string Priority { get; set; }

        [MaxLength(100)]
        public string Equipment { get; set; }

        [MaxLength(100)]
        public string FailureMode { get; set; }

        [MaxLength(500)]
        public string FailureModeDesc { get; set; }

        [MaxLength(100)]
        public string FailureDetail { get; set; }

        [MaxLength(500)]
        public string FailureDetailDesc { get; set; }

        [MaxLength(100)]
        public string FailureCause { get; set; }

        [MaxLength(500)]
        public string FailureCauseDesc { get; set; }

        [MaxLength(100)]
        public string AssetClass { get; set; }

        [MaxLength(500)]
        public string AssetReplacedRepair { get; set; }

        [MaxLength(100)]
        public string Start { get; set; }

        [MaxLength(100)]
        public string Finish { get; set; }

        [MaxLength(50)]
        public string EstimatedLossTimeHr { get; set; }

        [MaxLength(50)]
        public string TotalFailure { get; set; }

        [MaxLength(100)]
        public string StartOfPeriod { get; set; }

        [MaxLength(100)]
        public string EndOfPeriod { get; set; }
    }

    /// <summary>
    /// Model untuk mapping CSV format baru (hanya untuk CSV parsing, bukan entity database)
    /// </summary>
    public sealed class SapNotificationV2CsvMap
    {
        [Key]
        [Ignore]
        public int ID { get; set; }

        [Ignore]
        public int SyncOperationID { get; set; }

        [Name("id")]
        [MaxLength(50)]
        public string Id { get; set; }

        [Name("Message")]
        [MaxLength(100)]
        public string Message { get; set; }

        [Name("Order")]
        [MaxLength(100)]
        public string Order { get; set; }

        [Name("Type")]
        [MaxLength(50)]
        public string Type { get; set; }

        [Name("Functional Location")]
        [MaxLength(100)]
        public string FunctionalLocation { get; set; }

        [Name("RefDate")]
        [MaxLength(50)]
        public string RefDate { get; set; }

        [Name("Mn.wk.ctr")]
        [MaxLength(100)]
        public string MnWkCtr { get; set; }

        [Name("Description")]
        [MaxLength(500)]
        public string Description { get; set; }

        [Name("FunctLocDescrip.")]
        [MaxLength(500)]
        public string FunctLocDescrip { get; set; }

        [Name("Entered by")]
        [MaxLength(100)]
        public string EnteredBy { get; set; }

        [Name("System status")]
        [MaxLength(200)]
        public string SystemStatus { get; set; }

        [Name("UserStatus")]
        [MaxLength(100)]
        public string UserStatus { get; set; }

        [Name("MAT")]
        [MaxLength(50)]
        public string MAT { get; set; }

        [Name("Bsc start")]
        [MaxLength(50)]
        public string BscStart { get; set; }

        [Name("Act. start")]
        [MaxLength(50)]
        public string ActStart { get; set; }

        [Name("Basic fin.")]
        [MaxLength(50)]
        public string BasicFin { get; set; }

        [Name("Actual end")]
        [MaxLength(50)]
        public string ActualEnd { get; set; }

        [Name("ActStart")]
        [MaxLength(50)]
        public string ActStartTime { get; set; }

        [Name("Act.finish")]
        [MaxLength(50)]
        public string ActFinish { get; set; }

        [Name("Priority")]
        [MaxLength(50)]
        public string Priority { get; set; }

        [Name("Equipment")]
        [MaxLength(100)]
        public string Equipment { get; set; }

        [Name("Failure Mode")]
        [MaxLength(100)]
        public string FailureMode { get; set; }

        [Ignore]
        [MaxLength(500)]
        public string FailureModeDesc { get; set; }

        [Name("Failure Detail by user (if any)")]
        [MaxLength(100)]
        public string FailureDetail { get; set; }

        [Ignore]
        [MaxLength(500)]
        public string FailureDetailDesc { get; set; }

        [Name("Failure Cause")]
        [MaxLength(100)]
        public string FailureCause { get; set; }

        [Ignore]
        [MaxLength(500)]
        public string FailureCauseDesc { get; set; }

        [Name("Asset Class")]
        [MaxLength(100)]
        public string AssetClass { get; set; }

        [Name("Asset Replaced/Repair (for corrective maintenance if any)")]
        [MaxLength(500)]
        public string AssetReplacedRepair { get; set; }

        [Name("start")]
        [MaxLength(100)]
        public string Start { get; set; }

        [Name("finish")]
        [MaxLength(100)]
        public string Finish { get; set; }

        [Name("estimated loss time [Hr]")]
        [MaxLength(50)]
        public string EstimatedLossTimeHr { get; set; }

        [Name("total failure")]
        [MaxLength(50)]
        public string TotalFailure { get; set; }

        [Name("start of period")]
        [MaxLength(100)]
        public string StartOfPeriod { get; set; }

        [Name("end of period")]
        [MaxLength(100)]
        public string EndOfPeriod { get; set; }
    }

    /// <summary>
    /// ClassMap untuk mapping CSV format baru dengan kolom Desc yang duplikat
    /// </summary>
    public sealed class SapNotificationV2Map : ClassMap<SapNotificationV2>
    {
        public SapNotificationV2Map()
        {
            Map(m => m.Id).Name("id").Index(0);
            Map(m => m.Message).Name("Message").Index(1);
            Map(m => m.Order).Name("Order").Index(2);
            Map(m => m.Type).Name("Type").Index(3);
            Map(m => m.FunctionalLocation).Name("Functional Location").Index(4);
            Map(m => m.RefDate).Name("RefDate").Index(5);
            Map(m => m.MnWkCtr).Name("Mn.wk.ctr").Index(6);
            Map(m => m.Description).Name("Description").Index(7);
            Map(m => m.FunctLocDescrip).Name("FunctLocDescrip.").Index(8);
            Map(m => m.EnteredBy).Name("Entered by").Index(9);
            Map(m => m.SystemStatus).Name("System status").Index(10);
            Map(m => m.UserStatus).Name("UserStatus").Index(11);
            Map(m => m.MAT).Name("MAT").Index(12);
            Map(m => m.BscStart).Name("Bsc start").Index(13);
            Map(m => m.ActStart).Name("Act. start").Index(14);
            Map(m => m.BasicFin).Name("Basic fin.").Index(15);
            Map(m => m.ActualEnd).Name("Actual end").Index(16);
            Map(m => m.ActStartTime).Name("ActStart").Index(17);
            Map(m => m.ActFinish).Name("Act.finish").Index(18);
            Map(m => m.Priority).Name("Priority").Index(19);
            Map(m => m.Equipment).Name("Equipment").Index(20);
            Map(m => m.FailureMode).Name("Failure Mode").Index(21);
            Map(m => m.FailureModeDesc).Name("Desc").Index(22); // Desc pertama setelah Failure Mode
            Map(m => m.FailureDetail).Name("Failure Detail by user (if any)").Index(23);
            Map(m => m.FailureDetailDesc).Name("Desc").Index(24); // Desc kedua setelah Failure Detail
            Map(m => m.FailureCause).Name("Failure Cause").Index(25);
            Map(m => m.FailureCauseDesc).Name("Desc").Index(26); // Desc ketiga setelah Failure Cause
            Map(m => m.AssetClass).Name("Asset Class").Index(27);
            Map(m => m.AssetReplacedRepair).Name("Asset Replaced/Repair (for corrective maintenance if any)").Index(28);
        }
    }


}
