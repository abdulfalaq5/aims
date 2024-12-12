using System;
using System.ComponentModel.DataAnnotations;

namespace HCML.Mechanical.ViewModels;

public interface IInspectionAssessmentCalculation
{
    decimal GradientPof { get; }

    [Display(Name = "Inspection Scope")]
    string InspectionScope { get; }
    string InspectionStartDate { get; }
        
    [Display(Name = "Maximum Inspection Interval Date")]
    DateTime MaxInspectionIntervalDate { get; }

    [Display(Name = "Maximum Inspection Interval Date")]
    string MaxInspectionIntervalDateString { get; }

    [Display(Name = "Mitigation Recommendation")]
    string MitigationRecommendation { get; }
    decimal PofRiskTarget { get; }
        
        
    [Display(Name = "POF Target Date")]
    DateTime PofTargetDate { get; }
        
    [Display(Name = "Risk Driver")]
    string RiskDriver { get; }

    [Display(Name = "Target Date")]
    [DisplayFormat(DataFormatString = "{0:MM/dd/yyyy}", ApplyFormatInEditMode = true)]
    DateTime TargetDate { get; }
}