using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using HCML.Proto.Base;

namespace HCML.Mechanical.Models
{
    public sealed class MechanicalComponentInspection : IAudited
    {
        [Key]
        public int ID { get; set; }

        public int InspectionYear { get; set; }


        public int StaticComponentID { get; set; }

        public  bool IsActive { get; set; }

        #region InternalThinning

        [Column(TypeName = "decimal(12,3)")]
        public decimal InternalThinningMeasuredThickness { get; set; }

        [Display(Name = "Inspection Date")]
        public  DateTime InternalThinningInspectionDate { get; set; }

        [Display(Name = "No. Of Inspection")]
        public  int InternalThinningNumberOfInspection { get; set; }

        [Display(Name = "Inspection Effectiveness")]
        [MaxLength(10)]
        public string InternalThinningInspectionEffectiveness { get; set; }

        [MaxLength(100)]
        [Required]
        public string InternalThinningCrMethod { get; set; }
        
        #endregion

        #region ExternalThinning

        [MaxLength(100)]
        public string ExternalThinningPaintingCondition	{get;set;}

        [MaxLength(100)]
        public string ExternalThinningCrMethod	{get;set;}
        [MaxLength(100)]
        public string ExternalThinningInsulationCondition	{get;set;}

        [Column(TypeName ="decimal(12,3)")]
        public decimal ExternalThinningMeasuredExternalCr	{get;set;}
        
        // [Column(TypeName ="decimal(12,3)")]
        // public decimal ExternalThinningEstimatedExternalCr	{get;set;}
        [Column(TypeName ="decimal(12,3)")]
        public decimal ExternalThinningNoOfInspection {get;set;}
        [MaxLength(100)]
        public string ExternalThinningInspectionEffectiveness {get;set;}

        #endregion

        #region Cracking

        public int  CrackingNoOfInspection	{get;set;}

        [MaxLength(100)]
        public string   CrackingInspectionEffectiveness	{get;set;}

        public DateTime? CrackingLastInspectionDate{get;set;}
     

        #endregion

        #region MechanicalFatique

        [Display(Name="Pipe Support Quality")]
        [Required]
        [MaxLength(100)]
        public string    PipeSupportQuality{get;set;}
        
        #endregion

        public DateTime? CreatedOn { get ;  set ; }
        public string CreatedBy { get ;     set ; }
        public DateTime? ModifiedOn { get ; set ; }
        public string ModifiedBy { get ;    set ; }
    }
}