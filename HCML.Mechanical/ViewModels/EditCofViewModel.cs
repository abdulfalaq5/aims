using System;
using System.ComponentModel.DataAnnotations;

namespace HCML.Mechanical.ViewModels
{
    public class EditCofViewModel{
        [Key] 
        public int StaticComponentID { get; set; }

        [MaxLength(100)]
        [Display(Name = "Internal Thinning Mechanism")]
        public string Internal_Thinning_Mechanism { get; set; }

        [MaxLength(100)]
        [Display(Name = "CR Method")]
        public string Internal_Thinning_CRMethod { get; set; }
        [Display(Name = "Calculated / Estimated CR (mpy)")]
        
        public decimal Internal_Thinning_CalculatedCR { get; set; }

        [Display(Name = "Last Inspection Date")]
        public DateTime Internal_Thinning_LastInspectionDate { get; set; }

        [Display(Name = "No. Of Inspection")]
        public int Internal_Thinning_NoOfInspection { get; set; }

        [Display(Name = "Inspection Effectiveness")]
        [MaxLength(10)]
        public string Internal_Thinning_InspectionEffectiveness { get; set; }

        [Display(Name = "Measured Thickness")]
        public decimal Internal_Thinning_MeasuredThickness { get; set; }
        
    }
}
