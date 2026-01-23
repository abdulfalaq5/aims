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
        // [Name] untuk format FTP/CSV dengan spasi di header (mis. FAILURE MODE, FAILURE DESC)
        [MaxLength(100)]
        [Name("FAILURE MODE")]
        public string FAILURE_MODE { get; set; }

        [MaxLength(500)]
        [Name("FAILURE DESC")]
        public string FAILURE_MODE_DESC { get; set; }

        [MaxLength(100)]
        [Name("FAILURE DETAIL")]
        public string FAILURE_DETAIL { get; set; }

        [MaxLength(500)]
        [Name("FAILURE DETAIL DESC")]
        public string FAILURE_DETAIL_DESC { get; set; }

        [MaxLength(100)]
        [Name("FAILURE CAUSE")]
        public string FAILURE_CAUSE { get; set; }

        [MaxLength(500)]
        [Name("FAILURE CAUSE DESC")]
        public string FAILURE_CAUSE_DESC { get; set; }

        [MaxLength(100)]
        [Name("ASSET CLASS")]
        public string ASSET_CLASS { get; set; }

        [MaxLength(500)]
        [Name("ASSET REPLACE")]
        public string ASSET_REPLACED_REPAIR { get; set; }

        // --- Kolom format CSV V2 (untuk ImportCsvFromSapV2 & ReliabilityStatus) ---
        [MaxLength(50)]
        [Column("CsvId")]
        public string CsvId { get; set; }

        [MaxLength(100)]
        public string Message { get; set; }

        [MaxLength(100)]
        public string OrderNo { get; set; }

        [MaxLength(50)]
        public string Type { get; set; }

        [MaxLength(50)]
        public string RefDate { get; set; }

        [MaxLength(100)]
        [Name("MAIN_WORK_CTR")]
        public string MnWkCtr { get; set; }

        [MaxLength(500)]
        public string Description { get; set; }

        [MaxLength(100)]
        [Name("ENTER BY")]
        public string EnteredBy { get; set; }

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

        // --- Properti alias [NotMapped] agar kode ReliabilityStatus (x.FunctionalLocation, x.Order, dll) tetap dipakai ---
        [NotMapped]
        public string FunctionalLocation { get => FUNCTIONAL_LOCATION; set => FUNCTIONAL_LOCATION = value; }

        [NotMapped]
        public string FunctLocDescrip { get => FUNCTLOC_DESCRP; set => FUNCTLOC_DESCRP = value; }

        [NotMapped]
        public string Equipment { get => EQUIPMENT; set => EQUIPMENT = value; }

        [NotMapped]
        public string FailureMode { get => FAILURE_MODE; set => FAILURE_MODE = value; }

        [NotMapped]
        public string FailureModeDesc { get => FAILURE_MODE_DESC; set => FAILURE_MODE_DESC = value; }

        [NotMapped]
        public string FailureDetail { get => FAILURE_DETAIL; set => FAILURE_DETAIL = value; }

        [NotMapped]
        public string FailureDetailDesc { get => FAILURE_DETAIL_DESC; set => FAILURE_DETAIL_DESC = value; }

        [NotMapped]
        public string FailureCause { get => FAILURE_CAUSE; set => FAILURE_CAUSE = value; }

        [NotMapped]
        public string FailureCauseDesc { get => FAILURE_CAUSE_DESC; set => FAILURE_CAUSE_DESC = value; }

        [NotMapped]
        public string AssetClass { get => ASSET_CLASS; set => ASSET_CLASS = value; }

        [NotMapped]
        public string AssetReplacedRepair { get => ASSET_REPLACED_REPAIR; set => ASSET_REPLACED_REPAIR = value; }

        [NotMapped]
        public string Order { get => OrderNo; set => OrderNo = value; }

        [NotMapped]
        public string SystemStatus { get => NOTIF_SYSTEM_STATUS; set => NOTIF_SYSTEM_STATUS = value; }

        [NotMapped]
        public string UserStatus { get => NOTIF_USER_STATUS; set => NOTIF_USER_STATUS = value; }
    }

    /// <summary>
    /// Model untuk mapping CSV format baru (hanya untuk CSV parsing, bukan entity database)
    /// Dipakai di ImportCsvFromSapV2; hasilnya di-map ke SapNotification dan disimpan ke SapNotifications.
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

}
