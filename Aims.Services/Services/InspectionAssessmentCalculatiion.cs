using System.ComponentModel.DataAnnotations;
using System.Globalization;
using HCML.Mechanical.ViewModels;
using Serilog;

namespace Aims.Application.Services
{
    public class InspectionAssessmentCalculation : IInspectionAssessmentCalculation
    {
        private MechanicalComponentViewModel mechanicalComponentViewModel;

        private MechanicalComponentViewModel MechanicalComponent
        {
            get
            {
                return mechanicalComponentViewModel;
            }

        }
        private ILogger logger;
        private readonly MechanicalStaticRiskResult mechanicalRiskResult;


        public InspectionAssessmentCalculation(in MechanicalComponentViewModel mechanicalComponentViewModel)
        {
            this.mechanicalComponentViewModel = mechanicalComponentViewModel;
            logger = Log.ForContext<InspectionAssessmentCalculation>();
            var mechanicalRiskCalculator = new MechanicalStaticCalculator(mechanicalComponentViewModel, logger);
            mechanicalRiskResult = mechanicalRiskCalculator.GetResult();
        }
        public decimal GradientPof
        {
            get
            {
                decimal res = 0;

                try
                {
                    decimal grad = (mechanicalComponentViewModel.RiskResult.Pof.TotalPofPlanDate - 
                                    mechanicalComponentViewModel.RiskResult.Pof.TotalPofRbiDate) / ((mechanicalComponentViewModel.PlanDate ?? DateTime.Now) - (mechanicalComponentViewModel.RBIDate ?? DateTime.Now)).Days;
                    if (grad == 0)
                        res = 0.000000001M;
                    else
                        res = grad;
                }
                catch (DivideByZeroException ex)
                {
                    logger.Error(ex, ex.Message);
                    return 1;
                }

                return res;
            }
        }
        public decimal PofRiskTarget
        {
            get
            {
                decimal res = 1;
                //if (mechanicalComponentViewModel.CalculateCof.Rating == "B" || mechanicalComponentViewModel.CalculateCof.Rating == "A")
                if(mechanicalRiskResult.Cof.Rating == "B" || mechanicalRiskResult.Cof.Rating == "A")
                {
                    res = 0.01M;
                }
                return res;
            }
        }

        [Display(Name = "POF Target Date")]
        public DateTime PofTargetDate
        {
            get
            {
                // =IF(MIN(N5,((E5-G5)/O5)+M5)>M5,MIN(N5,((E5-G5)/O5)+M5),M5)
                // (POFRiskTarget-ComponentPofRBIDate/GradientPOF)+RBIDate

                DateTime res, date1;
                decimal riskdate = (PofRiskTarget - mechanicalComponentViewModel.RiskResult.Pof.TotalPofRbiDate) / GradientPof;

                try
                {
                    date1 = (mechanicalComponentViewModel.RBIDate ?? DateTime.Now).AddDays(decimal.ToDouble(riskdate));
                }
                catch (ArgumentOutOfRangeException ex)
                {
                    logger.Error(ex, ex.Message + $" - to add : {riskdate}");
                    date1 = DateTime.MaxValue;
                }
                DateTime[] dates = new[] { date1, mechanicalComponentViewModel.PlanDate ?? DateTime.Now };
                if (dates.Min() > mechanicalComponentViewModel.RBIDate)
                    res = dates.Min();
                else
                    res = mechanicalComponentViewModel.RBIDate ?? DateTime.Now;

                return res;
            }
        }

        [Display(Name = "Maximum Inspection Interval Date")]
        public DateTime MaxInspectionIntervalDate
        {
            get
            {
                //=L5+(Q5*365)
                DateTime res = DateTime.MinValue;
                decimal daysToAdd = mechanicalComponentViewModel.MaxInspectionInterval * 365M;
                res = mechanicalComponentViewModel.Internal_Thinning_LastInspectionDate.AddDays(decimal.ToDouble(daysToAdd));
                return res;
            }
        }
        #region workpackProps

        public string InspectionStartDate
        {
            get
            {
                return DateTime.Now.ToString("MM/dd/yyyy");
            }
        }
        public string MaxInspectionIntervalDateString
        {
            get
            {
                return MaxInspectionIntervalDate.ToString("MM/dd/yyyy");
            }
        }

        #endregion

        [Display(Name = "Target Date")]
        [DisplayFormat(DataFormatString = "{0:MM/dd/yyyy}", ApplyFormatInEditMode = true)]
        public DateTime TargetDate
        {
            get
            {
                //=MIN(MIN(T5,U5,R5),N5)
                DateTime res = DateTime.MinValue;

                DateTime[] dates1 = new[]
                {
                    mechanicalComponentViewModel.RiskResult.InternalThinningPofCalculation.RetirementDate,
                    PofTargetDate, MaxInspectionIntervalDate
                };

                DateTime[] dates2 = new[] { dates1.Min(), mechanicalComponentViewModel.PlanDate ?? DateTime.Now };
                res = dates2.Min();

                return res;
            }
        }

        [Display(Name = "Risk Driver")]
        public string RiskDriver
        {
            get
            {
                //=IF(AH5=T5,
                //{"Minimum thickness reached"}
                // Else IF(AH5=R5
                //{
                //  IF(AE5="YES")
                //  {"Maximum Interval")
                //  else IF(Z5<>"E0" ){
                //  $'2. PoF Calculation'.Y6
                //  }
                //  else IF(AA5<>"E0")
                //  {
                //  $'2. PoF Calculation'.AQ6
                //  else IF(AB5<>"E0")
                //  {"Cracking"}
                //  else
                //  {"No further mitigation necessary"
                //  }
                //}
                // Else IF(Z5<>"E0",$'2. PoF Calculation'.Y6,IF(AA5<>"E0",$'2. PoF Calculation'.AQ6,"Cracking"))))
                string res = "Cracking";
                if (TargetDate == mechanicalComponentViewModel.RiskResult.InternalThinningPofCalculation.RetirementDate)
                    res = "Minimum thickness reached";
                else if (TargetDate == MaxInspectionIntervalDate)
                {
                    if (mechanicalComponentViewModel.MaxInspectionIntervalActivation)
                        res = "Maximum Interval";
                    else if (mechanicalRiskResult.MinInspEffectiveRecommendation.InternalThinningPof
                        .InspectionEffectiveness != "E0")
                        res = mechanicalComponentViewModel.Internal_Thinning_Mechanism;
                    else if (mechanicalRiskResult.MinInspEffectiveRecommendation.ExternalThinningPof
                        .InspectionEffectiveness != "E0")
                        res = mechanicalComponentViewModel.External_Thinning_GoverningExternalThinningMechanism;
                    else if (mechanicalRiskResult.MinInspEffectiveRecommendation.CrackingPof
                        .CrackingEffect != "E0")
                        res = "Cracking";
                    else
                        res = "No further mitigation necessary";
                }
                else
                {
                    if (mechanicalRiskResult.MinInspEffectiveRecommendation.InternalThinningPof
                        .InspectionEffectiveness != "E0")
                        res = mechanicalComponentViewModel.Internal_Thinning_Mechanism;
                    else if (mechanicalRiskResult.MinInspEffectiveRecommendation.ExternalThinningPof
                        .InspectionEffectiveness != "E0")
                        res = mechanicalComponentViewModel.External_Thinning_GoverningExternalThinningMechanism;
                    else
                        res = "Cracking";
                }


                return res;

            }
        }

        [Display(Name = "Inspection Scope")]
        public string InspectionScope
        {
            get
            {
                string res = string.Empty;
                //                    =IF(AND(AE5="YES",AH5=R5),W5,IF(AH5=T5,"Internal Thinning",IF(OR(AF5="Erosion",AF5="Acid Sour Water Corrosion",AF5="CO2 Corrosion",AF5="HCl Corrosion"),"Internal Thinning",IF(AF5="CUI","CUI Inspection",IF(AF5="Cracking","SCC","NA")))))
                if (mechanicalComponentViewModel.MaxInspectionIntervalActivation == true &&
                    TargetDate == MaxInspectionIntervalDate)
                    res = mechanicalComponentViewModel.MaxInspectionIntervalScope;
                else if (TargetDate == mechanicalComponentViewModel.RiskResult.InternalThinningPofCalculation.RetirementDate)
                    res = "Internal Thinning";
                else if (RiskDriver == "Erosion" || RiskDriver == "Acid Sour Water Corrosion"
                || RiskDriver == "CO2 Corrosion" || RiskDriver == "HCL Corrosion")
                    res = "Internal Thinning";
                else if (RiskDriver == "CUI")
                    res = "CUI Inspection";
                else if (RiskDriver == "Cracking")
                    res = "SCC";
                else
                    res = "N/A";

                return res;
            }
        }
        [Display(Name = "Mitigation Recommendation")]
        public string MitigationRecommendation
        {
            get
            {
                //=IF(AF5="No further mitigation necessary","No further mitigation necessary.","Perform "&X5&" Inspection with inspection effectiveness "
                //&IF(Z5<>"E0",LEFT(Z5,1),IF(AA5<>"E0",LEFT(AA5,1),IF(AB5<>"E0",LEFT(AB5,1),"D")))&" prior "&TEXT(AH5,"mm/dd/yyyy")&" due to "&AF5&".")
                string res = "";
                string effectiveness;
                if (mechanicalComponentViewModel.Internal_Thinning_InspectionEffectiveness != "E0")
                    effectiveness = mechanicalComponentViewModel.Internal_Thinning_InspectionEffectiveness;
                else if (mechanicalComponentViewModel.External_Thinning_InspectionEffectiveness != "E0")
                    effectiveness = mechanicalComponentViewModel.Internal_Thinning_InspectionEffectiveness;
                else if (mechanicalComponentViewModel.Cracking_InspectionEffectiveness != "E0")
                    effectiveness = mechanicalComponentViewModel.Cracking_InspectionEffectiveness;
                else
                    effectiveness = "D";
                res = $"Perform {InspectionScope} Inspection with inspection effectiveness {effectiveness} prior {TargetDate.ToString("MM/dd/yyyy", CultureInfo.CurrentCulture)} due to {RiskDriver}";
                return res;
            }
        }

    }
}