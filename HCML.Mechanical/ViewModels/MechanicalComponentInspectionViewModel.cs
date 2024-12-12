using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace HCML.Mechanical.ViewModels
{
    public class MechanicalComponentInspectionViewModel
    {
        [Key]
        public int ID { get; set; }

        [Required]
        public int? InspectionYear { get; set; }


        public int StaticComponentID { get; set; }

        public bool IsActive { get; set; }

        #region InternalThinning

        [Column(TypeName = "decimal(12,3)")]
        [Display(Name ="Measured Thickness (inch)")]
        public decimal InternalThinningMeasuredThickness { get; set; }

        [Display(Name = "Inspection Date")]
        [Required]
        public DateTime? InternalThinningInspectionDate { get; set; }

        [Display(Name = "No. Of Inspection")]
        public int InternalThinningNumberOfInspection { get; set; }

        [Display(Name = "Inspection Effectiveness")]
        [MaxLength(10)]
        [Required]
        public string InternalThinningInspectionEffectiveness { get; set; }

        [Display(Name = "CR Method")]
        [MaxLength(100)]
        [Required]
        public string InternalThinningCrMethod { get; set; }

        #endregion
        public string InternalInspectionEffVal
        {
            get
            {
                return  InternalThinningInspectionEffectiveness+ InternalThinningNumberOfInspection;
            }
        }

        #region ExternalThinning

            [Display(Name = "Painting Condition")]
        [MaxLength(100)]
        [Required]
        public string ExternalThinningPaintingCondition { get; set; }

        [Display(Name = "CR Method")]
        [MaxLength(100)]
        [Required]
        public string ExternalThinningCrMethod { get; set; }

        [Display(Name = "Insulation Condition")]
        [MaxLength(100)]
        [Required]
        public string ExternalThinningInsulationCondition { get; set; }

        [Display(Name = "Measured External CR (mpy)")]
        [Column(TypeName = "decimal(12,3)")]
        public decimal ExternalThinningMeasuredExternalCr { get; set; }

        // [Display(Name = "Estimated External CR")]
        // [Column(TypeName = "decimal(12,3)")]
        // public decimal ExternalThinningEstimatedExternalCr { get; set; }

        [Display(Name = "No. Of Inspection")]
        public int ExternalThinningNoOfInspection { get; set; }

        [Display(Name = "Inspection Effectiveness")]
        [Required]
        [MaxLength(100)]
        public string ExternalThinningInspectionEffectiveness { get; set; }

        #endregion

        public string ExternalInspectionEffVal
        {
            get
            {
                return   ExternalThinningInspectionEffectiveness+ ExternalThinningNoOfInspection;
            }
        }

        #region Cracking

        [Display(Name = "No. Of Inspection")]
        public int CrackingNoOfInspection { get; set; }

        [Display(Name = "Inspection Effectiveness")]
        [MaxLength(100)]
        [Required]
        public string CrackingInspectionEffectiveness { get; set; }

        public string CrackingInspectionEffVal
        {
            get
            {
                return   CrackingInspectionEffectiveness+ CrackingNoOfInspection;
            }
        }

        [Display(Name = "Inspection Date")]
        public DateTime? CrackingLastInspectionDate { get; set; }

        #endregion

        #region MechanicalFatique

        [Display(Name="Pipe Support Quality")]
        [Required]
        [MaxLength(100)]
        public string    PipeSupportQuality{get;set;}
        
        #endregion
        [Display(Name="Created On")]
        public DateTime? CreatedOn { get ;  set ; }
        
        [Display(Name="Created By")]
        public string CreatedBy { get ;     set ; }
        public DateTime? ModifiedOn { get ; set ; }
        public string ModifiedBy { get ;    set ; }
    }
}