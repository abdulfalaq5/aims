using HCML.Proto.Base;
using System;
using System.ComponentModel.DataAnnotations;

namespace HCML.Structure.Models
{
    public class AnomalyRegister : IAudited
    {
        public int ID { get;set;}
        [MaxLength(200)]
        public string RecommendationNo { get; set; }
        public DateTime LastInspectionDate { get;set;}
        public int LastInspectionYear { get;set;}
        public int? EquipmentId { get; set; }
        //[MaxLength(500)]
        //public string EquipmentType { get; set; }
        //[MaxLength(500)]
        //public string ProcessComponent { get; set; }
        //[MaxLength(500)]
        //public string TagNumber{ get; set; }
        //[MaxLength(500)]
        //public string EquipmentDescription { get; set; }
        [MaxLength(500)]
        public string Findings { get; set; }

        [MaxLength(500)]
        public string Recommendation{ get; set; }
        [MaxLength(150)]
        public string Priority{ get; set; }
        [MaxLength(150)]
        public string Status{ get; set; }
        
        public DateTime? CloseDate{ get; set; }


        //public int ReportFileId { get;set;}

        //public int PlatformId { get;set;}
        public DateTime? CreatedOn { get; set; }

        [MaxLength(350)]
        public string CreatedBy { get; set; }
        public DateTime? ModifiedOn { get; set; }

        [MaxLength(350)]
        public string ModifiedBy { get; set; }

        [MaxLength(200)]
        [Display(Name = "Tag Number")]
        public string TagNumber { get; set; }
    }
}