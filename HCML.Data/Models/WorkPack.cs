using System;
using System.ComponentModel.DataAnnotations;
using System.Collections.Generic;
using HCML.Proto.Base;
using System.Linq;
using System.ComponentModel.DataAnnotations.Schema;

namespace HCML.Data.Models
{

    public class WorkPack : IAudited
    {
        [Key]
        public int ID { get; set; }
        
        [MaxLength(50)]
        [Required]
        public string WpNumber { get; set; }

        [MaxLength(450)]
        public string InstructionRemarks { get; set;}
        
        [MaxLength(50)]
        public string AssetType { get; set; }

        //public DateTime? StartDate { get; set; }
        //public DateTime? EndDate { get; set; }
        //public IEnumerable<WorkPackItem> WorkPackItems{get;set;}

        public int? EquipmentId { get; set; }
        public Equipment Equipment { get; set; }

        [MaxLength(350)]
        public string InspectionScope { get; set; }


        public DateTime? TargetDate { get;set;}

        public DateTime? StartDate { get; set; }

        public DateTime? CreatedOn { get; set ; }
        
        [MaxLength(350)]
        public string CreatedBy { get; set ; }
        public DateTime? ModifiedOn { get ; set; }
        
        [MaxLength(350)]
        public string ModifiedBy { get ;set; }

        public virtual ICollection<AssetIntegrityStatus> AssetIntegrityStatuses { get; set; }
        [Column(TypeName ="decimal(12,3)")]
        public decimal NumberOfCapacities
        {
            get;
            set;
        }
        [Column(TypeName ="decimal(12,3)")]
        public decimal Duration
        {
            get;
            set;
        }
        [Column(TypeName ="decimal(12,3)")]
        public decimal Work
        {
            get;
            set;
        }

        [MaxLength(50)]
        public string Status
        {
            get;
            set;
        }
    }

    public class WorkPackItem{
        [Key]
        public int ID{get;set;}

        public int? EquipmentId{get;set;}
        public Equipment Equipment{get;set;}
        
        [MaxLength(350)]
        public string InspectionScope { get; set;}
        
        public int WorkPackId{get;set;}
        
        public WorkPack WorkPack{get;set;}
    }

    public sealed class ManHour
    {
        [Key]
        public int ID { get; set; }
        
        [MaxLength(50)]
        [Required]
        public string AssetType { get; set; }
        [MaxLength(50)]
        public string AssetSubType { get; set; }

        [MaxLength(350)]
        [Required]
        public string InspectionScope { get; set; }

        [Column(TypeName ="decimal(12,3)")]
        public decimal NumberOfCapacities
        {
            get;
            set;
        }
        [Column(TypeName ="decimal(12,3)")]
        public decimal Duration
        {
            get;
            set;
        }
        [Column(TypeName ="decimal(12,3)")]
        public decimal Work
        {
            get;
            set;
        }


    }
}