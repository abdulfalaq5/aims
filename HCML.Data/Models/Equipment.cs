using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using HCML.Mechanical.Models;
using HCML.Structure.Models;

namespace HCML.Data.Models
{
    public class Equipment
    {
        [Key]
        public int ID { get; set; }

        public int? FunctionalLocationID { get; set; }

        public virtual FunctionalLocation FunctionalLocation { get;set;}
        [MaxLength(150)]
        [Required]
        public string FuncLoc { get; set; }

        [MaxLength(100)]
        public string SAPNumber { get;set;}

        [MaxLength(500)]
        public string Description { get; set; }

        public bool Installed { get;set;}
        
        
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

        [MaxLength(50)]
        public string AbcIndicator { get;set;}

        [MaxLength(100)]
        public string StrategyType { get;set;}
        
        public virtual Platform Platform { get; set; }
        public virtual MechanicalComponent MechanicalComponent { get; set; }
        public virtual Pipeline.Models.Pipeline Pipeline { get; set; }
        public virtual PSVComponent Psv{get;set;}
        
        public virtual RCMAsset RcmAsset{get;set;}
        
        public virtual Crane Crane{get;set;}

        public virtual IEnumerable<WorkPackItem> WorkPackItems {get;set;}
        public virtual IEnumerable<WorkPack> WorkPacks { get; set; }
    }
}