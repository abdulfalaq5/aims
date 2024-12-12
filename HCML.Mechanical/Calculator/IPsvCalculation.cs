using System;
using System.ComponentModel.DataAnnotations;
using HCML.Mechanical.ViewModels;

namespace HCML.Mechanical.Calculator
{



    public interface IPsvCalculation
    {
        [Display(Name = "Age (year)")]
        decimal Age { get; }
        
        [Display(Name = "Age at Plan Date (year)")]
        decimal AgeAtPlanDate { get; }

        [Display(Name = "Pofod n (Default)")]
        decimal Pofod { get; }

        [Display(Name = "Pofod B (Default)")]
        decimal PofodBDefault { get; }

        [Display(Name = "Pol B (Default)")]
        decimal PolBDefault { get; }
        
        [Display(Name = "Pol n (Default)")]
        decimal Pol { get; }
        
        [Display(Name = "Pofod Closed System Factor")]
        decimal PofodClosedSystemFactor { get; }
        
        [Display(Name = "POL Softseat Factor (Fsoftseat)")]
        decimal POLSoftseatFactor { get; }
        
        [Display(Name = "POFOD Environment Adjustment Factor (Fenv)")]
        decimal POFODEnvironmentAdjustmentFactor { get; }
        
        [Display(Name = "POL Environment Adjustment Factor (Fenv)")]
        decimal POLEnvironmentAdjustmentFactor { get; }

        [Display(Name = "POL Set Pressure Factor (Fset)")]
        [DisplayFormat(DataFormatString = "{0:N7}", ApplyFormatInEditMode = true)] 
        decimal POLSetPressureFactor { get; }
        
        [Display(Name = "POFOD n (modified)")]
        decimal POFODnModified { get; }
        
        [Display(Name = "POL n (modified)")]
        decimal POLnModified { get; }

        [Display(Name = "POFOD n (update)")]
        [DisplayFormat(DataFormatString = "{0:N7}", ApplyFormatInEditMode = true)]
        decimal POFODnUpdate { get; }

        [Display(Name = "POFOD n (update) at Plan Date")]
        [DisplayFormat(DataFormatString = "{0:N7}", ApplyFormatInEditMode = true)]
        decimal POFODnUpdateAtPlanDate { get; }

        [Display(Name = "POL n (Update)")]
        [DisplayFormat(DataFormatString = "{0:N7}", ApplyFormatInEditMode = true)]
        decimal POLnUpdate { get; }

        [Display(Name = "POL n (Update) at Plan Date")]
        [DisplayFormat(DataFormatString = "{0:N7}", ApplyFormatInEditMode = true)]
        decimal POLnUpdateAtPlanDate { get; }
        
        [Display(Name = "PRD Probability of Failure (Prior)")]
        decimal PRDProbabilityOfFailurePrior { get; }
        
        [Display(Name = "PRD Probability of Failure (Prior) at Plan Date")]
        decimal PRDProbabilityOfFailurePriorAtPlanDate { get; }
        
        [Display(Name = "Probability that PRD will pass bench test")]
        decimal ProbabilitythatPRDwillpassbenchtest { get; }
        
        [Display(Name = "Probability that PRD will pass bench test at Plan Date")]
        decimal ProbabilitythatPRDwillpassbenchtestatPlanDate { get; }
        
        [Display(Name = "Confidence Factor (CF) of POFOD")]
        decimal ConfidenceFactorCFofPOFOD { get; }
        
        [Display(Name = "PRD Probability of Failure (Conditional)")]
        decimal PRDProbabilityofFailureConditional { get; }

        [Display(Name = "PRD Probability of Failure (Conditional) at Plan Date")]
        decimal PRDProbabilityofFailureConditionalatPlanDate { get; }
        
        [Display(Name = "PRD Probability of Failure  (Weighted)")]
        decimal PRDProbabilityofFailureWeighted { get; }
        
        [Display(Name = "PRD Probability of Failure  (Weighted) at Plan Date")]
        decimal PRDProbabilityofFailureWeightedAtPlanDate { get; }
        
        [Display(Name = "PRD POFOD")]
        decimal PRDPOFOD { get; }
        
        [Display(Name = "PRD POFOD at Plan Date")]
        decimal PRDPOFODatPlanDate { get; }
        
        [Display(Name = "POFOD with Overpressure Factor")]
        decimal POFODwithOverpressureFactor { get; }
        
        [Display(Name = "POFOD with Overpressure Factor at Plan Date")]
        decimal POFODwithOverpressureFactoratPlanDate { get; }


        decimal CalculatedPOFMechanical { get; }
        
        [Display(Name = "Protected Equipment POF")]
        decimal ProtectedEquipmentPOF { get; }
        
        [Display(Name = "Protected Equipment POF at Overpressure")]
        decimal ProtectedEquipmentPOFatOverpressure { get; }
        
        [Display(Name = "Event Frequency (EF)")]
        decimal EventFrequency { get; }
        
        [Display(Name = "Demand Rate Reduction Factor (DRRF)")]
        decimal DemandRateReductionFactor { get; }
        
        [Display(Name = "Demand Rate (DR)")]
        decimal DemandRate { get; }

        [Display(Name = "POFOD at RBI Date")]
        [DisplayFormat(DataFormatString = "{0:N9}", ApplyFormatInEditMode = true)] 
        decimal POFODatRBIDate { get; }
        
        [Display(Name = "POFOD Rating")]
        decimal POFODRating { get; }

        [Display(Name = "Total POFOD at Plan Date")]
        [DisplayFormat(DataFormatString = "{0:N9}", ApplyFormatInEditMode = true)] 
        decimal TotalPofoDatPlanDate { get; }

        [Display(Name = "POFOD Rating at Plan Date")]
        [DisplayFormat(DataFormatString = "{0:N}", ApplyFormatInEditMode = true)]
        decimal PofodRatingatPlanDate { get; }


        [Display(Name = "PRD Probability of Leak (Weighted)")]
        [DisplayFormat(DataFormatString = "{0:N}", ApplyFormatInEditMode = true)] 
        decimal PrdProbabilityOfLeakWeighted { get; }

        //decimal PRDProbabilityofLeakWeighted { get; }

        [Display(Name = "PRD Probability of Leak  (Prior)")]
        [DisplayFormat(DataFormatString = "{0:N6}", ApplyFormatInEditMode = true)] 
        decimal PrdProbabilityofLeakPrior { get; }

        [Display(Name = "Probability that PRD will be no leak at bench test")]
        [DisplayFormat(DataFormatString = "{0:N6}", ApplyFormatInEditMode = true)]
        decimal ProbabilitythatPRDwillbenoleakatbenchtest { get; }

        [Display(Name = "Confidence Factor (CF) of POFOD")]
        [DisplayFormat(DataFormatString = "{0:N}", ApplyFormatInEditMode = true)]
        decimal ConfidenceFactorCFofPOFODPOL { get; }

        [Display(Name = "PRD Probability of Leak (Conditional)")]
        [DisplayFormat(DataFormatString = "{0:N6}", ApplyFormatInEditMode = true)]
        decimal PRDProbabilityofLeakConditional { get; }

        [Display(Name = "POL at RBI Date")]
        [DisplayFormat(DataFormatString = "{0:N6}", ApplyFormatInEditMode = true)]
        decimal PRDPOLatRBIDate { get; }

        [Display(Name = "POL Rating")]
        [DisplayFormat(DataFormatString = "{0:N0}", ApplyFormatInEditMode = true)]
        decimal POLRating { get; }

        [Display(Name = "PRD Probability of Leak  (Prior)")]
        [DisplayFormat(DataFormatString = "{0:N6}", ApplyFormatInEditMode = true)]
        decimal PRDProbabilityofLeakPrioratPlanDate { get; }

        [Display(Name = "Probability that PRD will be no leak at bench test")]
        [DisplayFormat(DataFormatString = "{0:N6}", ApplyFormatInEditMode = true)]
        decimal ProbabilitythatPRDwillbenoleakatbenchtestatPlanDate { get; }

        [Display(Name = "Confidence Factor (CF) of POFOD")]
        [DisplayFormat(DataFormatString = "{0:N6}", ApplyFormatInEditMode = true)]
        decimal ConfidenceFactorCFofPOFODatPlanDate { get; }

        [Display(Name = "PRD Probability of Leak (Conditional)")]
        [DisplayFormat(DataFormatString = "{0:N6}", ApplyFormatInEditMode = true)] 
        decimal PRDProbabilityofLeakConditionalatPlanDate { get; }


        [Display(Name = "PRD Probability of Leak (Weighted) at Plan Date")]
        [DisplayFormat(DataFormatString = "{0:N6}", ApplyFormatInEditMode = true)] 
        decimal PrdProbabilityOfLeakWeightedatPlanDate { get; }


        [Display(Name = "POL at Plan Date")]
        [DisplayFormat(DataFormatString = "{0:N6}", ApplyFormatInEditMode = true)] 
        decimal POLatPlanDate { get; }

        [Display(Name = "POL Rating at Plan Date")]
        [DisplayFormat(DataFormatString = "{0:N6}", ApplyFormatInEditMode = true)]
        decimal TotalPOLRatingatPlanDate { get; }

        [Display(Name = "POL Target")]
        decimal PolTarget { get; }
        
        [Display(Name = "POF Target")]
        decimal POFTarget { get; }
        
        [Display(Name = "Total POF at RBI Date")]
        decimal TotalPOFatRbiDate { get; }
        
        [Display(Name = "Total POF Rating at RBI Date")]
        decimal TotalPOFRatingatRbiDate { get; }
        
        [Display(Name = "Total POF at Plan Date")]
        decimal TotalPOFatPlanDate { get; }

        [Display(Name = "Fr")]
        [DisplayFormat(DataFormatString = "{0:N2}", ApplyFormatInEditMode = true)] 
        decimal Fr { get; }

        [Display(Name = "Estimated Leak Duration (days)")]
        [DisplayFormat(DataFormatString = "{0:N}", ApplyFormatInEditMode = true)]
        decimal EstimatedLeakDuration { get; }

        [Display(Name = "Cost Inventory")]
        [DisplayFormat(DataFormatString = "{0:N6}", ApplyFormatInEditMode = true)]
        decimal CostInventory { get; }

        [Display(Name = "Cost Shutdown")]
        [DisplayFormat(DataFormatString = "{0:N6}", ApplyFormatInEditMode = true)]
        decimal CostShutdown { get; }

        [Display(Name = "Cost Production")]
        [DisplayFormat(DataFormatString = "{0:N6}", ApplyFormatInEditMode = true)]
        decimal CostProduction { get; set; }

        [Display(Name = "Consequence Of Leak (COL)")]
        [DisplayFormat(DataFormatString = "{0:N}", ApplyFormatInEditMode = true)]
        decimal COL { get; }

        [Display(Name = "COL Rating")]
        string COLRating { get; }

        [Display(Name = "Risk OD at RBI Date")]
        [DisplayFormat(DataFormatString = "{0:N2}", ApplyFormatInEditMode = true)]
        decimal RiskODatRBIDate { get; }
        
        [Display(Name = "FOD Risk at RBI Date")]
        string FODRiskatRBIDate { get; }

        [Display(Name = "Risk of Leak at RBI Date")]
        [DisplayFormat(DataFormatString = "{0:N2}", ApplyFormatInEditMode = true)]
        decimal RiskOfLeakatRBIDate { get; }
        
        [Display(Name = "Leak Risk Category at RBI Date")]
        string LeakRiskCategoryatRBIDate { get; }

        [Display(Name = "Target Risk FOD")]
        [DisplayFormat(DataFormatString = "{0:N2}", ApplyFormatInEditMode = true)]
        decimal TargetRiskFOD { get; }

        [Display(Name = "Target Risk of Leak")]
        decimal TargetRiskOfLeak { get; }


        [Display(Name = "Risk FOD Category at Plan Date")]
        string RiskFODCategoryatPlanDate { get; }
        
        
        [Display(Name = "Risk Leak Category at Plan Date")]
        string RiskLeakCategoryatPlanDate { get; }


        [Display(Name = "Target Date POFOD (mm/dd/yyyy)")]
        [DisplayFormat(DataFormatString = "{0:MM/dd/yyyy}", ApplyFormatInEditMode = true)] 
        DateTime TargetDatePOFOD { get; }

        [Display(Name = "Target Date POL (mm/dd/yyyy)")]
        [DisplayFormat(DataFormatString = "{0:MM/dd/yyyy}", ApplyFormatInEditMode = true)]
        DateTime TargetDatePOL { get; }


        string MinimumInspectionEffectiveness { get; }
        
        [Display(Name = "Mitigation Recommendation")]
        string MitigationRecommendation { get; }

        [Display(Name = "Total COF")]
        [DisplayFormat(DataFormatString = "{0:N6}", ApplyFormatInEditMode = true)]
        decimal COFOD { get; }
        
        
        [Display(Name = "COF Rating")]
        string COFODRating { get; }
        
        
        [Display(Name = "Total Risk at RBI Date")]
        decimal TotalRiskatRbiDate { get; }
        
        
        [Display(Name = "Total Risk Category at RBI Date")]
        string TotalRiskCategoryatRBIDate { get; }
        
        [Display(Name = "Target Risk ($)")]
        decimal TargetRisk { get; }
        
        [Display(Name = "Total Risk at Plan Date ($)")]
        decimal TotalRiskatPlanDate { get; }
        
        [Display(Name = "Total Risk Category at Plan Date")]
        string TotalRiskCategoryatPlanDate { get; }

        [Display(Name = "Target Date (mm/dd/yyyy)")]
        [DisplayFormat(DataFormatString = "{0:MM/dd/yyyy}", ApplyFormatInEditMode =true)]
        DateTime TargetDate { get; }

        void CalculateCostProduction(MechanicalComponentViewModel mechanicalComponentViewModel);
        void CalculatedPOFRbiDateMechanical(MechanicalComponentViewModel mechanicalComponentViewModel);
        void CalculateTotalCof(MechanicalComponentViewModel mechanicalComponentViewModel);
    }
}