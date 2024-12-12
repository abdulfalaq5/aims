using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace HCML.Mechanical.Models
{
    public class RCMAsset{
        [Key]
        public  int ID { get; set; }
        
        public int AreaID { get; set; }

        //[MaxLength(150)]
        //public string ItemNumber	 {get; set;}

        //[MaxLength(150)]
        public int? SAPNumber { get; set; }

        public int? EquipmentId { get; set; }

        // [MaxLength(150)]
        // public string FuncNumber { get; set; }
        
        [MaxLength(150)]
        public string FuncLoc { get; set; }
        
        public int Si { get; set; }
        
        public int Oi { get; set; }
        
        public int Di { get; set; }
        
        [MaxLength(50)]
        public string RPNi { get; set; }
        
        [MaxLength(100)]
        public string RiskCategory	 {get;set;}
        
        
        [MaxLength(50)]
        public string RdaSafety { get; set; }
        [MaxLength(50)]
        public string RdaDetectability { get; set; }
        [MaxLength(50)]
        public string RdaOperation { get; set; }
        [MaxLength(50)]
        public string RdaEconomic { get; set; }
        
        [MaxLength(150)]
        public string TaskListHCML { get; set; }
        [MaxLength(150)]
        public string TaskListMigas { get; set; }

        [MaxLength(250)]
        public  string EquiptmentType { get; set; }
        [MaxLength(250)]
        public string Description	 {get;set;}
        // [MaxLength(150)]
        // public string ReferenceNumber	 {get;set;}
        // [MaxLength(150)]
        // public string Name	 {get;set;}
        // [MaxLength(150)]
        // public string PartNumber	 {get;set;}
        // [MaxLength(150)]
        // public string AlternatePartNumber	 {get;set;}
        //

        //
        // [MaxLength(250)]
        // [Column(TypeName ="TEXT")]
        // public string Comments	 {get;set;}
        // [MaxLength(150)]
        // public string Supplier	 {get;set;}
        // [MaxLength(150)]
        // public string SimilarTo	 {get;set;}
        // [MaxLength(150)]
        // public string URD	 {get;set;}
        // [MaxLength(150)]
        // public string ReliabilityModel {get;set;}
        public virtual ICollection<RCMAssetMaintenanceTask> MaintenanceTasks { get; set; }
        public virtual ICollection<RCMAssetRecertificationTask> RecertificationTasks { get; set; }

    }

    public class RCMAssetMaintenanceTask
    {
        [Key]
        public int ID { get; set; }

        public int RCMAssetID { get; set; }
        public virtual RCMAsset RCMAsset { get; set; }
        [MaxLength(350)]
        [Display(Name ="PdM & PM Task")]
        public string PMTask { get; set; }

        [MaxLength(350)]
        [Display(Name ="Interval Reliability Based")]
        public string IntervalReliabilityBased { get; set; }

        [MaxLength(50)]
        public string Code { get; set; }


        [Display(Name ="Equiptment Type")]
        [MaxLength(250)]
        public string EquiptmentType { get; set; }
    }

    public class RCMAssetRecertificationTask
    {
        [Key]
        public int ID { get; set; }

        public int RCMAssetID { get; set; }
        public virtual RCMAsset RCMAsset { get; set; }

        [MaxLength(50)]
        public string Code { get; set; }

        [MaxLength(250)]
        public string EquiptmentType { get; set; }


        [Column(TypeName = "TEXT")]
        public string Activities { get; set; }

        [Column(TypeName = "TEXT")]
        public string VerifiedDocument { get; set; }



    }
}