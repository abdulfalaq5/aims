using System;
using System.ComponentModel.DataAnnotations;

namespace HCML.Structure.ViewModels
{
    public class AnomalyRegisterDto
    {
        public int ID { get; set; }
        [Display(Name = "Recommendation No.")]
        [MaxLength(200)]
        [Required]
        public string RecommendationNo { get; set; }

        [Required]
        [Display(Name = "Last Inspection Date ")]
        [DisplayFormat(DataFormatString = "{0:yyyy-MM-dd}")]
        public DateTime? LastInspectionDate { get; set; }
        public string LastInspectionDateStr
        {
            get
            {
                if(LastInspectionDate.HasValue)
                    return LastInspectionDate.Value.ToString("yyyy-MM-dd");
                return "";
            }
        }

        [Display(Name = "Last Inspection Year")]
        public int LastInspectionYear { get; set; }

        [Display(Name = "Equipment")]
        public int? EquipmentId { get; set; }

        [Display(Name = "Equipment")]
        public string Funcloc { get; set; }

        [MaxLength(200)]
        [Display(Name = "Tag Number")]
        public string TagNumber { get; set; }

        //[MaxLength(500)]
        //[Required]
        //[Display(Name = "Equipment Type")]
        //public string EquipmentType { get; set; }

        //[MaxLength(500)]
        //[Required]
        //[Display(Name = "Process Component")]
        //public string ProcessComponent { get; set; }

        //[MaxLength(500)]
        //[Required]
        //[Display(Name = "Tag Number")]
        //public string TagNumber { get; set; }

        //[MaxLength(500)]
        //[Required]
        //[Display(Name = "Equipment Description")]
        //public string EquipmentDescription { get; set; }

        [MaxLength(500)]
        [Required]
        [Display(Name = "Findings")]
        public string Findings { get; set; }

        [MaxLength(500)]
        [Required]
        [Display(Name = "Recommendation")]
        public string Recommendation { get; set; }

        [MaxLength(150)]
        [Required]
        [Display(Name = "Priority")]
        public string Priority { get; set; }

        [MaxLength(150)]
        [Display(Name = "Status")]
        public string Status { get; set; }

        [Display(Name = "Close Date")]
        [DisplayFormat(DataFormatString = "{0:yyyy-MM-dd}")]
        public DateTime? CloseDate { get; set; }
        public string CloseDateStr
        {
            get
            {
                if (CloseDate.HasValue)
                    return CloseDate.Value.ToString("yyyy-MM-dd");
                return "";
            }
        }
        //[Display(Name = "Detailed Findings")]
        //public int ReportFileId { get; set; }
        //[Display(Name = "Detailed Findings")]
        //public string ReportFileName { get; set; }



        //public int PlatformId { get; set; }
        //public string PlatformName { get; set; }
        public string Field { get; set; }
        public int FieldId { get; set; }

        public DateTime? CreatedOn { get; set; }
        public string CreatedOnStr
        {
            get
            {
                if (CreatedOn.HasValue)
                    return CreatedOn.Value.ToString("yyyy-MM-dd");
                return "";
            }
        }
        [MaxLength(350)]
        public string CreatedBy { get; set; }
        public DateTime? ModifiedOn { get; set; }

        [MaxLength(350)]
        public string ModifiedBy { get; set; }
    }
}
