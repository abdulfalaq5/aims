using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using HCML.Mechanical.ViewModels;

namespace HCML.Data.Models
{
    [Table("AssetIntegrityStatuses")]
    public class AssetIntegrityStatus
    {
        //public virtual FunctionalLocation FunctionalLocation { get; set; }
        public AssetIntegrityStatus()
        {
            
        }
        

        public AssetIntegrityStatus(Equipment e, RCMMaintenanceTaskListViewModel f)
        {
            FuncLoc = e.FuncLoc;
            SAPNumber = e.SAPNumber;
            EquipmentId = e.ID;
            Description = e.Description;
            Class = e.Class;
            ObjectType = e.ObjectType;
            Manufacturer = e.Manufacturer;
            ModelNumber = e.ModelNumber;
            SinasNo = e.SinasNo;
            PlannerGroup = e.PlannerGroup;
            MainWorkCenter = e.MainWorkCenter;
            FrequencyInterval = f.IntervalReliabilityBased;
            InspectionType = f.PMTask;
            StrategyType = "Risk Based";
        }

        [System.ComponentModel.DataAnnotations.Key]
        public int ID { get; set; }
        
        [MaxLength(250)]
        [Required]
        public string FuncLoc { get; set; }

        [MaxLength(100)]
        public string SAPNumber { get; set; }

        public int? EquipmentId { get; set; }

        [MaxLength(500)]
        public string Description { get; set; }
        public bool Installed { get; set; }

        [MaxLength(18)]
        public string Class { get; set; }

        [MaxLength(10)]
        public string ObjectType { get; set; }
        [MaxLength(30)]
        public string Manufacturer { get; set; }
        [MaxLength(20)]
        public string ModelNumber { get; set; }
        [MaxLength(25)]
        public string SinasNo { get; set; }
        [MaxLength(5)]
        public string PlannerGroup { get; set; }
        [MaxLength(10)]
        public string MainWorkCenter { get; set; }

        [MaxLength(350)]
        public string StrategyType { get; set; }

        [MaxLength(350)]
        public string InspectionType { get; set; }

        public DateTime? PlanDate { get; set; }
        public DateTime? EndDate { get; set; }
        
        
        [DisplayFormat(DataFormatString = "{0:MM/dd/yyyy}")]
        public DateTime? ActualStartDate { get;set;}
        
        [DisplayFormat(DataFormatString = "{0:MM/dd/yyyy}")]
        public DateTime? ActualFinishDate { get; set; }

        [MaxLength(350)]
        public string FrequencyInterval { get; set; }
        
        [MaxLength(100)]
        public string Status { get;set;}
        
        [MaxLength(100)]
        public string WorkOrderNumber { get;set;}
        
        //[Computed]
        public virtual WorkPack? WorkPack { get; set; }
        public  int? WorkPackId { get; set; }
    }
}