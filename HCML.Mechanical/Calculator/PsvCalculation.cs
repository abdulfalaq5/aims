using System;
using System.ComponentModel.DataAnnotations;
using System.Globalization;
using System.Linq;
using HCML.Mechanical.Constant;
using HCML.Mechanical.Constants;
using HCML.Mechanical.Models;
using HCML.Mechanical.ViewModels;
using MathNet.Numerics.Distributions;
using Serilog;

namespace HCML.Mechanical.Calculator
{
    public sealed class PsvCalculation : IPsvCalculation
    {
        private ILogger logger;
        private readonly PSVComponentViewModel _component;
        private readonly MechanicalComponentViewModel _mechanical;

        public PsvCalculation(PSVComponentViewModel componentViewModel,MechanicalComponentViewModel mechanicalComponentViewModel)
        {
            _component = componentViewModel;
            _mechanical = mechanicalComponentViewModel;
            CalculateCostProduction(_mechanical);
            CalculatedPOFRbiDateMechanical(_mechanical);
            CalculateTotalCof(_mechanical);

            logger = Log.ForContext<PsvCalculation>();
        }
        #region weibull_parameter

        [Display(Name = "Age (year)")]
        public decimal Age
        {
            get
            {
                var r = ((_component.RbiDate ?? DateTime.Now) - (_component.TestingDate ?? DateTime.Now)).TotalDays;
                var result = decimal.Parse(r.ToString("N", CultureInfo.CurrentCulture), CultureInfo.CurrentCulture) / 365M;
                return result;
            }
        }

        [Display(Name = "Age at Plan Date (year)")]
        public decimal AgeAtPlanDate
        {
            get
            {
                var r = ((_component.PlanDate ?? DateTime.Now) - (_component.TestingDate ?? DateTime.Now)).TotalDays;
                var result = decimal.Parse(r.ToString("N", CultureInfo.CurrentCulture), CultureInfo.CurrentCulture) / 365M;
                return result;
            }
        }
        [Display(Name = "Pofod n (Default)")]
        public decimal Pofod
        {
            get
            {
                decimal re = 0M;
                var weibull = DefaultWeibullForPofod.WeibullForPofods.FirstOrDefault(d => d.FluidSeverity == _component.FailToOpen);

                if (_component.PSVType == PsvTypes.Conventional)
                    re = weibull.Conventional;
                else if (_component.PSVType == PsvTypes.BalanceBellows)
                    re = weibull.BalanceBellow;
                else if (_component.PSVType == PsvTypes.Pilot)
                    re = weibull.Pilot;
                else if (_component.PSVType == PsvTypes.PRVWithRuptureDisk)
                    re = weibull.PRVWithRuptureDisk;
                else if (_component.PSVType == PsvTypes.RuptureDisk)
                    re = weibull.RuptureDisk;

                return re;
            }
        }

        [Display(Name = "Pofod B (Default)")]
        public decimal PofodBDefault
        {
            get
            {
                return 1.8M;
            }
        }

        [Display(Name = "Pol B (Default)")]
        public decimal PolBDefault
        {
            get
            {
                return 1.6M;
            }
        }


        [Display(Name = "Pol n (Default)")]
        public decimal Pol
        {
            get
            {
                decimal re = 0M;
                var weibull = DefaultWeibullForPol.WeibullForPols.FirstOrDefault(d => d.FluidSeverity == _component.Leak);

                if (_component.PSVType == PsvTypes.Conventional)
                    re = weibull.Conventional;
                else if (_component.PSVType == PsvTypes.BalanceBellows)
                    re = weibull.BalanceBellow;
                else if (_component.PSVType == PsvTypes.Pilot)
                    re = weibull.Pilot;
                else if (_component.PSVType == PsvTypes.PRVWithRuptureDisk)
                    re = weibull.PRVWithRuptureDisk;
                else if (_component.PSVType == PsvTypes.RuptureDisk)
                    re = weibull.RuptureDisk;

                return re;
            }
        }

        [Display(Name = "Pofod Closed System Factor")]
        public decimal PofodClosedSystemFactor
        {
            get
            {
                decimal res = 1;
                if (_component.PSVType == PsvTypes.Conventional && (_component.DischargeLocation == PsvDischargeLocation.Flare
                                                         || _component.DischargeLocation == PsvDischargeLocation.ClosedProcess))
                {
                    res = 0.75M;
                }

                return res;
            }
        }

        [Display(Name = "POL Softseat Factor (Fsoftseat)")]
        public decimal POLSoftseatFactor
        {
            get
            {
                decimal res = 1;
                if (_component.SoftSeatDesign)
                    res = 1.25M;
                return res;
            }
        }

        [Display(Name = "POFOD Environment Adjustment Factor (Fenv)")]
        public decimal POFODEnvironmentAdjustmentFactor
        {
            get
            {
                decimal res = 1;
                if (_component.HistoryOfExcessiveActuationService || _component.HistoryOfChatter)
                    res = 0.5M;
                return res;
            }
        }

        [Display(Name = "POL Environment Adjustment Factor (Fenv)")]
        public decimal POLEnvironmentAdjustmentFactor
        {
            get
            {
                decimal res = 1M;
                if (_component.OperatingRatio || _component.HistoryOfExcessiveActuationService
                                   || _component.HistoryOfChatter)
                    res = 0.5M;
                else if (_component.TemperatureOp >= 500M)
                    res = 0.6M;
                else if (_component.TemperatureOp > 200 || _component.InstalledPipingVibration
                                             || _component.PulsatingCyclicalService)
                    res = 0.8M;
                return res;
            }
        }

        [Display(Name = "POL Set Pressure Factor (Fset)")]
        [DisplayFormat(DataFormatString = "{0:N7}", ApplyFormatInEditMode = true)]
        public decimal POLSetPressureFactor
        {
            get
            {
                //       =IF(OR(I5="Conventional",I5="Balanced Bellow"),1-((0.9-(MIN(0.9,(P5/Q5))))/0.9),
                // IF(I5="Pilot",1-((0.95-(MIN(0.95,(P5/Q5))))/0.95),1))
                decimal res = 1M;
                if (_component.SetPressure <= 0)
                { return 0; }
                if (_component.PSVType == PsvTypes.Conventional || _component.PSVType == PsvTypes.BalanceBellows)
                {
                    decimal[] datas = new[] { 0.9M, _component.OperatingPressure / _component.SetPressure };
                    var min = (0.9M - datas.Min()) / 0.9M;
                    res = (1M - min);

                }
                else if (_component.PSVType == PsvTypes.Pilot)
                {
                    decimal[] datas = new[] { 0.95M, _component.OperatingPressure / _component.SetPressure };
                    var min = (0.95M - datas.Min()) / 0.95M;
                    res = 1 - (min);
                }

                return res;
            }
        }


        [Display(Name = "POFOD n (modified)")]
        public decimal POFODnModified
        {
            get
            {
                decimal res = Pofod * PofodClosedSystemFactor * POFODEnvironmentAdjustmentFactor;
                return res;
            }
        }

        [Display(Name = "POL n (modified)")]
        public decimal POLnModified
        {
            get
            {
                decimal res = Pol * POLEnvironmentAdjustmentFactor * POLSoftseatFactor;
                return res;
            }
        }

        [Display(Name = "POFOD n (update)")]
        [DisplayFormat(DataFormatString = "{0:N7}", ApplyFormatInEditMode = true)]
        public decimal POFODnUpdate
        {
            get
            {
                double r = Math.Log(
                    decimal.ToDouble(1M - PRDProbabilityofFailureWeighted));
                double pow = decimal.ToDouble((1M / PofodBDefault));
                var res = decimal.ToDouble(Age) / (Math.Pow(-r, pow));
                logger.Information($"POFOD n Update : {res}");
                decimal r1 ;
                if(decimal.TryParse(res.ToString(), out r1))
                    return r1;
                return 0;
            }
        }

        [Display(Name = "POFOD n (update) at Plan Date")]
        [DisplayFormat(DataFormatString = "{0:N7}", ApplyFormatInEditMode = true)]
        public decimal POFODnUpdateAtPlanDate
        {
            get
            {
                double r = Math.Log(
                    decimal.ToDouble(1M - PRDProbabilityofFailureWeightedAtPlanDate));
                double pow = decimal.ToDouble((1M / PofodBDefault));
                var res = decimal.ToDouble(AgeAtPlanDate) / (Math.Pow(-r, pow));
                return (decimal)res;
            }
        }

        [Display(Name = "POL n (Update)")]
        [DisplayFormat(DataFormatString = "{0:N7}", ApplyFormatInEditMode = true)]
        public decimal POLnUpdate
        {
            get
            {
                try{
                    double r = Math.Log(decimal.ToDouble(1M - PrdProbabilityOfLeakWeighted));
                    double pow = decimal.ToDouble((1M / PolBDefault));
                    var res = (Math.Pow(-r, pow));
                    return Age / (decimal)res;
                }
                catch(Exception ex){
                    logger.Error(ex, "Error ");
                    return 0;
                }
                
            }
        }

        [Display(Name = "POL n (Update) at Plan Date")]
        [DisplayFormat(DataFormatString = "{0:N7}", ApplyFormatInEditMode = true)]
        public decimal POLnUpdateAtPlanDate
        {
            get
            {
                double r = Math.Log(decimal.ToDouble(1M - PrdProbabilityOfLeakWeightedatPlanDate));
                double pow = decimal.ToDouble((1M / PolBDefault));
                var res = (Math.Pow(-r, pow));
                return AgeAtPlanDate / (decimal)res;
            }
        }
        #endregion


        #region PRD_POFOD

        [Display(Name = "PRD Probability of Failure (Prior)")]
        public decimal PRDProbabilityOfFailurePrior
        {
            get
            {
                decimal r = 0M;
                try
                {
                    double age = decimal.ToDouble(Age), pofodbdefault = decimal.ToDouble(PofodBDefault), pofodnmodified = decimal.ToDouble(POFODnModified);
                    var ww = Weibull.CDF(pofodbdefault, pofodnmodified, age);
                    r = (decimal)ww;
                }
                catch (Exception ex)
                {
                    logger.Error(ex, ex.Message);
                }

                return r;
            }
        }

        [Display(Name = "PRD Probability of Failure (Prior) at Plan Date")]
        public decimal PRDProbabilityOfFailurePriorAtPlanDate
        {
            get
            {
                decimal r = 0M;
                try
                {
                    double age = decimal.ToDouble(AgeAtPlanDate), pofodbdefault = decimal.ToDouble(PofodBDefault), pofodnmodified = decimal.ToDouble(POFODnModified);
                    var ww = Weibull.CDF(pofodbdefault, pofodnmodified, age);
                    r = (decimal)ww;
                }
                catch (Exception ex)
                {
                    logger.Error(ex, ex.Message);
                }
                return r;
            }
        }

        [Display(Name = "Probability that PRD will pass bench test")]
        public decimal ProbabilitythatPRDwillpassbenchtest
        {
            get
            {
                decimal res = 0;
                try
                {
                    res = 1 - PRDProbabilityOfFailurePrior;
                }
                catch (Exception ex)
                {
                    logger.Error(ex, ex.Message);
                }

                return res;
            }
        }

        [Display(Name = "Probability that PRD will pass bench test at Plan Date")]
        public decimal ProbabilitythatPRDwillpassbenchtestatPlanDate
        {
            get
            {
                decimal res = 0;
                try
                {
                    res = 1 - PRDProbabilityOfFailurePriorAtPlanDate;
                }
                catch (Exception ex)
                {
                    logger.Error(ex, ex.Message);
                }
                return res;
            }
        }


        [Display(Name = "Confidence Factor (CF) of POFOD")]
        public decimal ConfidenceFactorCFofPOFOD
        {
            get
            {
                decimal res = 1M;
                try
                {
                    var insp = InspectionResults.ConfidenceFactors.FirstOrDefault(d => d.InspectionResult == _component.PressureTestResults);
                    switch (_component.InspectionEffectiveness)
                    {
                        case PsvInspectionEffectiveness.FairlyEffective:
                            res = insp.FairlyEffective;
                            break;
                        case PsvInspectionEffectiveness.UsuallyEffective:
                            res = insp.UsuallyEffective;
                            break;
                        case PsvInspectionEffectiveness.HighlyEffective:
                            res = insp.HighlyEffective;
                            break;
                    }
                }
                catch (Exception ex)
                {
                    logger.Error(ex, ex.Message);
                }
                return res;
            }
        }

        [Display(Name = "PRD Probability of Failure (Conditional)")]
        public decimal PRDProbabilityofFailureConditional
        {
            get
            {
                decimal res = 0M;
                try
                {
                    if (_component.PressureTestResults == PressureTestResultsType.Pass)
                    {
                        res = (1 - ConfidenceFactorCFofPOFOD) * ProbabilitythatPRDwillpassbenchtest;
                    }
                    else
                    {
                        decimal confFactor = 0M;
                        var conf = InspectionResults.ConfidenceFactors.FirstOrDefault(d =>
                            d.InspectionResult == PressureTestResultsType.Pass);
                        switch (_component.InspectionEffectiveness)
                        {
                            case PsvInspectionEffectiveness.FairlyEffective:
                                confFactor = conf.FairlyEffective;
                                break;
                            case PsvInspectionEffectiveness.UsuallyEffective:
                                confFactor = conf.UsuallyEffective;
                                break;
                            case PsvInspectionEffectiveness.HighlyEffective:
                                confFactor = conf.HighlyEffective;
                                break;
                        }

                        res = (ConfidenceFactorCFofPOFOD * PRDProbabilityOfFailurePrior) +
                              (1 - confFactor) * ProbabilitythatPRDwillpassbenchtest;
                    }
                }
                catch (Exception e)
                {
                    logger.Error(e, e.Message);

                }
                return res;
            }
        }

        [Display(Name = "PRD Probability of Failure (Conditional) at Plan Date")]
        public decimal PRDProbabilityofFailureConditionalatPlanDate
        {
            get
            {
                decimal res = 0M;
                try
                {
                    if (_component.PressureTestResults == PressureTestResultsType.Pass)
                    {
                        res = (1 - ConfidenceFactorCFofPOFOD) * ProbabilitythatPRDwillpassbenchtestatPlanDate;
                    }
                    else
                    {
                        decimal confFactor = 0M;
                        var conf = InspectionResults.ConfidenceFactors.FirstOrDefault(d =>
                           d.InspectionResult == PressureTestResultsType.Pass);
                        switch (_component.InspectionEffectiveness)
                        {
                            case PsvInspectionEffectiveness.FairlyEffective:
                                confFactor = conf.FairlyEffective;
                                break;
                            case PsvInspectionEffectiveness.UsuallyEffective:
                                confFactor = conf.UsuallyEffective;
                                break;
                            case PsvInspectionEffectiveness.HighlyEffective:
                                confFactor = conf.HighlyEffective;
                                break;
                        }

                        res = (ConfidenceFactorCFofPOFOD * PRDProbabilityOfFailurePriorAtPlanDate) +
                              (1 - confFactor) * ProbabilitythatPRDwillpassbenchtestatPlanDate;
                    }
                }
                catch (Exception e)
                {
                    logger.Error(e, e.Message);

                }
                return res;
            }
        }

        [Display(Name = "PRD Probability of Failure  (Weighted)")]
        public decimal PRDProbabilityofFailureWeighted
        {
            get
            {
                decimal res = PRDProbabilityofFailureConditional;
                try
                {
                    if (_component.PressureTestResults == PressureTestResultsType.Pass)
                    {
                        decimal part1 = PRDProbabilityOfFailurePrior -
                                        (0.2M * PRDProbabilityOfFailurePrior * (Age / POFODnModified)) +
                                        (0.2M * PRDProbabilityofFailureConditional * (Age / POFODnModified));
                        res = part1;
                    }

                }
                catch (Exception e)
                {
                    logger.Error(e, e.Message);
                }
                return res;
            }
        }

        [Display(Name = "PRD Probability of Failure  (Weighted) at Plan Date")]
        public decimal PRDProbabilityofFailureWeightedAtPlanDate
        {
            get
            {
                decimal res = PRDProbabilityofFailureConditionalatPlanDate;
                try
                {
                    if (_component.PressureTestResults == PressureTestResultsType.Pass)
                    {
                        decimal part1 = PRDProbabilityOfFailurePriorAtPlanDate
                                        - (0.2M * PRDProbabilityOfFailurePriorAtPlanDate *
                                           (AgeAtPlanDate / POFODnModified))
                                        + (0.2M * PRDProbabilityofFailureConditionalatPlanDate *
                                           (AgeAtPlanDate / POFODnModified));
                        res = part1;
                    }
                }
                catch (Exception e)
                {
                    logger.Error(e, e.Message);
                }

                return res;

            }
        }

        [Display(Name = "PRD POFOD")]
        public decimal PRDPOFOD
        {
            get
            {
                decimal res = 0;
                try
                {
                    double age = decimal.ToDouble(Age), pofodbdefault = decimal.ToDouble(PofodBDefault), pofodnmodified = decimal.ToDouble(POFODnUpdate);
                    var ww = Weibull.CDF(pofodbdefault, pofodnmodified, age);
                    res = (decimal)ww;
                }
                catch (Exception e)
                {
                    Log.Error(e, e.Message);

                }
                return res;
            }
        }

        [Display(Name = "PRD POFOD at Plan Date")]
        public decimal PRDPOFODatPlanDate
        {
            get
            {
                decimal res = 0;
                try
                {
                    double age = decimal.ToDouble(AgeAtPlanDate), pofodbdefault = decimal.ToDouble(PofodBDefault),
                        pofodnmodified = decimal.ToDouble(POFODnUpdateAtPlanDate);
                    var ww = Weibull.CDF(pofodbdefault, pofodnmodified, age);
                    res = (decimal)ww;
                }
                catch (Exception e)
                {
                    logger.Error(e, e.Message);

                }
                return res;
            }
        }

        [Display(Name = "POFOD with Overpressure Factor")]
        public decimal POFODwithOverpressureFactor
        {
            get
            {
                decimal res = PRDPOFOD;
                try
                {
                    if (_component.PressureTestResults == PressureTestResultsType.Fail)
                    {
                        decimal part1 = _component.Overpressure / _component.SetPressure;
                        if (part1 > 4)
                        {
                            res = 0.2M * PRDPOFOD;
                        }
                        else if (part1 > 1.3M)
                        {
                            res = 1 - ((1 / 3.375M) * (part1 - 1.3M)) * PRDPOFOD;
                        }
                    }
                }
                catch (Exception e)
                {
                    logger.Error(e, e.Message);
                }
                return res;
            }
        }

        [Display(Name = "POFOD with Overpressure Factor at Plan Date")]
        public decimal POFODwithOverpressureFactoratPlanDate
        {
            get
            {
                decimal res = PRDPOFODatPlanDate;
                try
                {
                    if (_component.PressureTestResults == PressureTestResultsType.Fail)
                    {
                        decimal part1 = _component.Overpressure / _component.SetPressure;
                        if (part1 > 4)
                        {
                            res = 0.2M * PRDPOFODatPlanDate;
                        }
                        else if (part1 > 1.3M)
                        {
                            res = 1 - ((1 / 3.375M) * (part1 - 1.3M)) * PRDPOFODatPlanDate;
                        }
                    }
                }
                catch (Exception e)
                {
                    logger.Error(e, e.Message);
                }
                return res;
            }
        }

        #endregion


        #region equipment_pof

        private decimal _CalculatedPOFMechanical = 0M;

        public void CalculatedPOFRbiDateMechanical(MechanicalComponentViewModel mechanicalComponentViewModel)
        {
            if(mechanicalComponentViewModel==null)
                _CalculatedPOFMechanical=0;
            else
                _CalculatedPOFMechanical = mechanicalComponentViewModel.RiskResult.Pof.TotalPofRbiDate;
        }
        public decimal CalculatedPOFMechanical
        {
            get
            {
                return _CalculatedPOFMechanical;
            }
        }


        [Display(Name = "Protected Equipment POF")]
        public decimal ProtectedEquipmentPOF
        {
            get
            {
                decimal res = 0M;
                if (_component.ProtectedEquipment)
                {
                    res = CalculatedPOFMechanical;
                }
                else
                {
                    var d = DfForProtectedEquipment.DfForProtectedEquipments.FirstOrDefault(d =>
                        d.Condition == _component.ConditionIfNoProtectionEquipmentIsAvailable);
                    if (d != null)
                    {
                        res = d.Value * 0.0000306M;
                    }
                }
                return res;
            }
        }

        [Display(Name = "Protected Equipment POF at Overpressure")]
        public decimal ProtectedEquipmentPOFatOverpressure
        {
            get
            {
                decimal res = 0M;
                try
                {
                    double exponent = (double)(3.464837M * (_component.Overpressure / _component.SetPressure));
                    res = (0.312881M * ProtectedEquipmentPOF) * ((decimal)Math.Exp(exponent));
                }
                catch (Exception e)
                {
                    logger.Error(e, e.Message);
                }
                return res;
            }
        }
        #endregion

        #region Demand_Rate

        [Display(Name = "Event Frequency (EF)")]
        public decimal EventFrequency
        {
            get
            {
                decimal res = 0M;
                try
                {
                    var ovpdemandcase = PsvDropdownlist.OverPressureDemandCases
                        .FirstOrDefault(d => d.Case == _component.PSVOverpressureCase);
                    if (ovpdemandcase != null)
                    {
                        res = ovpdemandcase.Efj;
                    }

                }
                catch (Exception e)
                {
                    logger.Error(e, e.Message);
                }
                return res;
            }
        }

        [Display(Name = "Demand Rate Reduction Factor (DRRF)")]
        public decimal DemandRateReductionFactor
        {
            get
            {
                decimal res = 0M;
                try
                {
                    var ovpdemandcase = PsvDropdownlist.OverPressureDemandCases
                        .FirstOrDefault(d => d.Case == _component.PSVOverpressureCase);
                    if (ovpdemandcase != null)
                    {
                        res = ovpdemandcase.DRRF;
                    }

                }
                catch (Exception e)
                {
                    logger.Error(e, e.Message);
                }
                return res;
            }
        }


        [Display(Name = "Demand Rate (DR)")]
        public decimal DemandRate
        {
            get
            {
                decimal res = EventFrequency * DemandRateReductionFactor;

                return res;
            }
        }
        #endregion

        [Display(Name = "POFOD at RBI Date")]
        [DisplayFormat(DataFormatString = "{0:N9}", ApplyFormatInEditMode = true)]
        public decimal POFODatRBIDate
        {
            get
            {
                decimal res = DemandRate *
                              POFODwithOverpressureFactor *
                              ProtectedEquipmentPOFatOverpressure;
                return res;
            }
        }

        [Display(Name = "POFOD Rating")]
        public decimal POFODRating
        {
            get
            {
                decimal res = 0M;
                try
                {
                    res = MechanicalMatrix.PofCategory(POFODatRBIDate);
                }
                catch (Exception e)
                {
                    logger.Error(e, e.Message);
                }
                return res;
            }
        }

        [Display(Name = "Total POFOD at Plan Date")]
        [DisplayFormat(DataFormatString = "{0:N9}", ApplyFormatInEditMode = true)]
        public decimal TotalPofoDatPlanDate
        {
            get
            {
                decimal res = 0M;
                try
                {
                    res = DemandRate *
                                 POFODwithOverpressureFactoratPlanDate *
                                 ProtectedEquipmentPOFatOverpressure;
                }
                catch (Exception e)
                {
                    logger.Error(e, e.Message);
                }
                return res;
            }
        }

        [Display(Name = "POFOD Rating at Plan Date")]
        [DisplayFormat(DataFormatString = "{0:N}", ApplyFormatInEditMode = true)]
        public decimal PofodRatingatPlanDate
        {
            get
            {
                decimal res = 0M;
                try
                {
                    res = MechanicalMatrix.PofCategory(TotalPofoDatPlanDate);
                }
                catch (Exception e)
                {
                    logger.Error(e, e.Message);
                }
                return res;
            }
        }

        #region PRD_POL

        [Display(Name = "PRD Probability of Leak (Weighted)")]
        [DisplayFormat(DataFormatString = "{0:N}", ApplyFormatInEditMode = true)]
        public decimal PrdProbabilityOfLeakWeighted
        {
            get
            {
                decimal res = PRDProbabilityofLeakConditional;
                if (_component.LeakTestResults == LeakTestResult.NoLeak)
                {
                    if (POLnModified == 0)
                    {
                        logger.Error($" Failed to calculate PrdProbabilityOfLeakWeighted, {nameof(POLnModified)} = 0.");
                        return 0;
                    }
                    decimal agePolnModified = (Age / POLnModified);
                    var s =  ((0.2M * PrdProbabilityofLeakPrior * agePolnModified) + (0.2M * PRDProbabilityofLeakConditional * agePolnModified));
                res= PrdProbabilityofLeakPrior - (0.2M * PrdProbabilityofLeakPrior * agePolnModified) + (0.2M * PRDProbabilityofLeakConditional * agePolnModified);
                    }
                else
                    res = PRDProbabilityofLeakConditional;
                return res;
            }
        }

        //[Display(Name = "PRD Probability of Leak (Weighted)")]
        //[DisplayFormat(DataFormatString = "{0:N6}", ApplyFormatInEditMode = true)]
        //public decimal PRDProbabilityofLeakWeighted
        //{
        //    get
        //    {
        //        decimal res = PRDProbabilityofLeakConditional;
        //        try
        //        {
        //            if (_component.LeakTestResults == LeakTestResult.NoLeak)
        //            {
        //                decimal ag5 = Age / POLnModified;
        //                decimal part1 = PrdProbabilityofLeakPrior - (0.2M * PrdProbabilityofLeakPrior * (ag5)) +
        //                                (0.2M * PRDProbabilityofLeakConditional * (ag5));
        //                res = part1;
        //            }
        //        }
        //        catch (Exception e)
        //        {
        //            logger.Error(e, e.Message);
        //        }
        //        return res;
        //    }
        //}

        [Display(Name = "PRD Probability of Leak  (Prior)")]
        [DisplayFormat(DataFormatString = "{0:N6}", ApplyFormatInEditMode = true)]
        public decimal PrdProbabilityofLeakPrior
        {
            get
            {
                decimal res = 0;
                try
                {
                    double age = decimal.ToDouble(Age), polbdefault = decimal.ToDouble(PolBDefault),
                        polnmodified = decimal.ToDouble(POLnModified);
                    var ww = Weibull.CDF(polbdefault, polnmodified, age);
                    res = (decimal)ww;
                }
                catch (Exception e)
                {
                    logger.Error(e, e.Message);

                }
                return res;
            }
        }

        [Display(Name = "Probability that PRD will be no leak at bench test")]
        [DisplayFormat(DataFormatString = "{0:N6}", ApplyFormatInEditMode = true)]
        public decimal ProbabilitythatPRDwillbenoleakatbenchtest
        {
            get
            {
                decimal res = 1 - PrdProbabilityofLeakPrior;
                return res;
            }
        }

        [Display(Name = "Confidence Factor (CF) of POFOD")]
        [DisplayFormat(DataFormatString = "{0:N}", ApplyFormatInEditMode = true)]
        public decimal ConfidenceFactorCFofPOFODPOL
        {
            get
            {
                decimal res = 1M;
                try
                {
                    var insp = InspectionResults.ConfidenceFactors.FirstOrDefault(
                        d => d.InspectionResult == _component.LeakTestResults);
                    switch (_component.InspectionEffectiveness)
                    {
                        case PsvInspectionEffectiveness.FairlyEffective:
                            res = insp.FairlyEffective;
                            break;
                        case PsvInspectionEffectiveness.UsuallyEffective:
                            res = insp.UsuallyEffective;
                            break;
                        case PsvInspectionEffectiveness.HighlyEffective:
                            res = insp.HighlyEffective;
                            break;
                    }
                }
                catch (Exception ex)
                {
                    logger.Error(ex, ex.Message);
                }
                return res;
            }
        }

        [Display(Name = "PRD Probability of Leak (Conditional)")]
        [DisplayFormat(DataFormatString = "{0:N6}", ApplyFormatInEditMode = true)]
        public decimal PRDProbabilityofLeakConditional
        {
            get
            {
                decimal res = 0M;

                if (_component.LeakTestResults == LeakTestResult.NoLeak)
                {
                    decimal part1 = (1 - ConfidenceFactorCFofPOFODPOL) * ProbabilitythatPRDwillbenoleakatbenchtest;
                    res = part1;
                }
                else
                {
                    decimal part1 = 0M;

                    var insp = InspectionResults.ConfidenceFactors.FirstOrDefault(
                        d => d.InspectionResult == LeakTestResult.NoLeak);
                    switch (_component.InspectionEffectiveness)
                    {
                        case PsvInspectionEffectiveness.FairlyEffective:
                            part1 = insp.FairlyEffective;
                            break;
                        case PsvInspectionEffectiveness.UsuallyEffective:
                            part1 = insp.UsuallyEffective;
                            break;
                        case PsvInspectionEffectiveness.HighlyEffective:
                            part1 = insp.HighlyEffective;
                            break;
                    }

                    res = (ConfidenceFactorCFofPOFODPOL * PrdProbabilityofLeakPrior) + (1 - part1);
                }

                return res;
            }
        }

        

        [Display(Name = "POL at RBI Date")]
        [DisplayFormat(DataFormatString = "{0:N6}", ApplyFormatInEditMode = true)]
        public decimal PRDPOLatRBIDate
        {
            get
            {
                decimal res = 0;
                try
                {
                    double age = decimal.ToDouble(Age), polbdefault = decimal.ToDouble(PolBDefault),
                        polnupdate = decimal.ToDouble(POLnUpdate);
                    var ww = Weibull.CDF(polbdefault, polnupdate, age);
                    res = (decimal)ww * POLSetPressureFactor;
                }
                catch (Exception e)
                {
                    logger.Error(e, e.Message);
                }
                return res;
            }
        }


        #endregion

        [Display(Name = "POL Rating")]
        [DisplayFormat(DataFormatString = "{0:N0}", ApplyFormatInEditMode = true)]
        public decimal POLRating
        {
            get
            {
                decimal res = MechanicalMatrix.PofCategory(PRDPOLatRBIDate);
                return res;
            }
        }
        #region PRD_POL_at_PlanDate

        [Display(Name = "PRD Probability of Leak  (Prior)")]
        [DisplayFormat(DataFormatString = "{0:N6}", ApplyFormatInEditMode = true)]
        public decimal PRDProbabilityofLeakPrioratPlanDate
        {
            get
            {
                decimal res = 0;
                try
                {
                    double age = decimal.ToDouble(AgeAtPlanDate), polbdefault = decimal.ToDouble(PolBDefault),
                        polnmodified = decimal.ToDouble(POLnModified);
                    var ww = Weibull.CDF(polbdefault, polnmodified, age);
                    res = (decimal)ww;
                }
                catch (ArgumentNullException e)
                {
                    logger.Error(e, e.Message);
                }
                catch (Exception e)
                {
                    logger.Error(e, e.Message);
                }
                return res;
            }
        }

        [Display(Name = "Probability that PRD will be no leak at bench test")]
        [DisplayFormat(DataFormatString = "{0:N6}", ApplyFormatInEditMode = true)]
        public decimal ProbabilitythatPRDwillbenoleakatbenchtestatPlanDate
        {
            get
            {
                decimal res = 1 - PRDProbabilityofLeakPrioratPlanDate;
                return res;
            }
        }

        [Display(Name = "Confidence Factor (CF) of POFOD")]
        [DisplayFormat(DataFormatString = "{0:N6}", ApplyFormatInEditMode = true)]
        public decimal ConfidenceFactorCFofPOFODatPlanDate
        {
            get
            {
                decimal res = 0M;
                try
                {
                    var insp = InspectionResults.ConfidenceFactors.FirstOrDefault(
                        d => d.InspectionResult == _component.LeakTestResults);
                    switch (_component.InspectionEffectiveness)
                    {
                        case PsvInspectionEffectiveness.FairlyEffective:
                            res = insp.FairlyEffective;
                            break;
                        case PsvInspectionEffectiveness.UsuallyEffective:
                            res = insp.UsuallyEffective;
                            break;
                        case PsvInspectionEffectiveness.HighlyEffective:
                            res = insp.HighlyEffective;
                            break;
                    }
                }
                catch (Exception ex)
                {
                    logger.Error(ex, ex.Message);
                }
                return res;
            }
        }

        [Display(Name = "PRD Probability of Leak (Conditional)")]
        [DisplayFormat(DataFormatString = "{0:N6}", ApplyFormatInEditMode = true)]
        public decimal PRDProbabilityofLeakConditionalatPlanDate
        {
            get
            {
                decimal res = PRDProbabilityofLeakConditional;
                try
                {
                    if (_component.LeakTestResults == LeakTestResult.NoLeak)
                    {
                        decimal ag5 = (1 - ConfidenceFactorCFofPOFODatPlanDate) * ProbabilitythatPRDwillbenoleakatbenchtestatPlanDate;

                        res = ag5;
                    }
                    else
                    {
                        decimal part1 = 0M;

                        var insp = InspectionResults.ConfidenceFactors.FirstOrDefault(
                            d => d.InspectionResult == LeakTestResult.NoLeak);
                        switch (_component.InspectionEffectiveness)
                        {
                            case PsvInspectionEffectiveness.FairlyEffective:
                                part1 = insp.FairlyEffective;
                                break;
                            case PsvInspectionEffectiveness.UsuallyEffective:
                                part1 = insp.UsuallyEffective;
                                break;
                            case PsvInspectionEffectiveness.HighlyEffective:
                                part1 = insp.HighlyEffective;
                                break;
                        }
                        part1 = (ConfidenceFactorCFofPOFODatPlanDate * PrdProbabilityofLeakPrior) +
                                       (1 - part1) * ProbabilitythatPRDwillbenoleakatbenchtestatPlanDate;
                        res = part1;
                    }
                }
                catch (Exception e)
                {
                    logger.Error(e, e.Message);
                }
                return res;
            }
        }


        [Display(Name = "PRD Probability of Leak (Weighted) at Plan Date")]
        [DisplayFormat(DataFormatString = "{0:N6}", ApplyFormatInEditMode = true)]
        public decimal PrdProbabilityOfLeakWeightedatPlanDate
        {
            get
            {
                decimal res = PRDProbabilityofLeakConditionalatPlanDate;
                try
                {
                    if (_component.LeakTestResults == LeakTestResult.NoLeak)
                    {
                        decimal ag5 = PRDProbabilityofLeakPrioratPlanDate -
                                      (0.2M * PRDProbabilityofLeakPrioratPlanDate * (AgeAtPlanDate / POLnModified)) +
                                      (0.2M * PRDProbabilityofLeakConditionalatPlanDate * (AgeAtPlanDate / POLnModified));

                        res = ag5;
                    }

                }
                catch (Exception e)
                {
                    logger.Error(e, e.Message);
                }
                return res;
            }
        }

        [Display(Name = "POL at Plan Date")]
        [DisplayFormat(DataFormatString = "{0:N6}", ApplyFormatInEditMode = true)]
        public decimal POLatPlanDate
        {
            get
            {
                decimal res = 0;
                try
                {
                    double age = decimal.ToDouble(AgeAtPlanDate), polbdefault = decimal.ToDouble(PolBDefault),
                        polnmodified = decimal.ToDouble(POLnUpdateAtPlanDate);
                    var ww = Weibull.CDF(polbdefault, polnmodified, age);
                    res = (decimal)ww * POLSetPressureFactor;
                }
                catch (Exception e)
                {
                    logger.Error(e, e.Message);
                }
                return res;
            }
        }

        [Display(Name = "POL Rating at Plan Date")]
        [DisplayFormat(DataFormatString = "{0:N6}", ApplyFormatInEditMode = true)]
        public decimal TotalPOLRatingatPlanDate
        {
            get
            {
                decimal res = MechanicalMatrix.PofCategory(POLatPlanDate);
                return res;
            }
        }

        #endregion
        [Display(Name = "POL Target")]
        public decimal PolTarget
        {
            get
            {
                if (COLRating == "A" || COLRating == "B")
                    return 0.01M;
                else
                    return 1M;
            }
        }

        [Display(Name = "POF Target")]
        public decimal POFTarget
        {
            get
            {
                if (COFODRating == "A" || COFODRating == "B")
                    return 0.01M;
                else
                    return 1M;
            }
        }
        [Display(Name = "Total POF at RBI Date")]
        public decimal TotalPOFatRbiDate
        {
            get
            {
                decimal cat = POFODatRBIDate + PRDPOLatRBIDate;
                return cat;
            }
        }

        [Display(Name = "Total POF Rating at RBI Date")]
        public decimal TotalPOFRatingatRbiDate
        {
            get
            {
                decimal cat = MechanicalMatrix.PofCategory(TotalPOFatRbiDate);
                return cat;
            }
        }

        [Display(Name = "Total POF at Plan Date")]
        public decimal TotalPOFatPlanDate
        {
            get
            {
                decimal res = POLatPlanDate + TotalPofoDatPlanDate;
                return res;
            }
        }


        #region consequence
        [Display(Name = "Fr")]
        [DisplayFormat(DataFormatString = "{0:N2}", ApplyFormatInEditMode = true)]
        public decimal Fr
        {
            get
            {
                if (_component.DischargeLocation == PsvDischargeLocation.Flare)
                {
                    return 0.5M;
                }
                else if (_component.DischargeLocation == PsvDischargeLocation.ClosedProcess)
                    return 0;
                return 1;
            }
        }

        [Display(Name = "Estimated Leak Duration (days)")]
        [DisplayFormat(DataFormatString = "{0:N}", ApplyFormatInEditMode = true)]
        public decimal EstimatedLeakDuration
        {
            get
            {
                if (_component.DischargeLocation == PsvDischargeLocation.Flare)
                {
                    if (_component.InletSize < 1)
                        return 60;
                    else if (_component.InletSize < 2)
                        return 30;
                    else if (_component.InletSize < 4)
                        return 15;
                    else if (_component.InletSize < 8)
                        return 7;
                    else
                        return 2;

                }
                else if (_component.DischargeLocation == PsvDischargeLocation.ClosedProcess)
                {
                    if (_component.InletSize < 1)
                        return 60;
                    else if (_component.InletSize < 2)
                        return 30;
                    else if (_component.InletSize < 4)
                        return 15;
                    else if (_component.InletSize < 8)
                        return 7;
                    else
                        return 2;
                }
                else
                {
                    if (_component.InletSize < 1)
                        return 8;
                    else if (_component.InletSize < 2)
                        return 4;
                    else if (_component.InletSize < 4)
                        return 2;
                    else if (_component.InletSize < 8)
                        return 1;
                    else
                        return 0.33M;
                }
            }
        }
        [Display(Name = "Cost Inventory")]
        [DisplayFormat(DataFormatString = "{0:N6}", ApplyFormatInEditMode = true)]
        public decimal CostInventory
        {
            get
            {
                decimal res = 110M * Fr * (0.01M * _component.RatedCapacity) * EstimatedLeakDuration;
                return res;
            }
        }

        [Display(Name = "Cost Shutdown")]
        [DisplayFormat(DataFormatString = "{0:N6}", ApplyFormatInEditMode = true)]
        public decimal CostShutdown
        {
            get
            {
                if (_component.InletSize < 6)
                    return 1000M;
                else
                    return 2000M;

            }
        }
        [Display(Name = "Cost Production")]
        [DisplayFormat(DataFormatString = "{0:N6}", ApplyFormatInEditMode = true)]
        public decimal CostProduction
        {
            get; set;
        }
        public void CalculateCostProduction(MechanicalComponentViewModel mechanicalComponentViewModel)
        {
            try
            {
                if (mechanicalComponentViewModel == null)
                {
                    CostProduction = 10000M;
                    return;
                }
                CostProduction = mechanicalComponentViewModel.DailyProductionLost ?? 0;
            }
            catch (ArgumentNullException e)
            {
                logger.Error(e, e.Message);
            }
        }

        [Display(Name = "Consequence Of Leak (COL)")]
        [DisplayFormat(DataFormatString = "{0:N}", ApplyFormatInEditMode = true)]
        public decimal COL
        {
            get
            {
                return CostInventory + CostShutdown + CostProduction;
            }
        }
        [Display(Name = "COL Rating")]
        public string COLRating
        {
            get
            {
                return MechanicalMatrix.CofRating(COL);
            }
        }
        #endregion
        [Display(Name = "Risk OD at RBI Date")]
        [DisplayFormat(DataFormatString = "{0:N2}", ApplyFormatInEditMode = true)]
        public decimal RiskODatRBIDate
        {
            get
            {

                return POFODatRBIDate * COFOD;
            }
        }

        [Display(Name = "FOD Risk at RBI Date")]
        public string FODRiskatRBIDate
        {
            get
            {
                int pof = (int)POFODRating;

                var res = MechanicalMatrix.GetMatrix(pof, COFODRating);
                return res.Ranking.Rank;
            }
        }

        [Display(Name = "Risk of Leak at RBI Date")]
        [DisplayFormat(DataFormatString = "{0:N2}", ApplyFormatInEditMode = true)]
        public decimal RiskOfLeakatRBIDate
        {
            get
            {
                decimal res = 0;
                res = PRDPOLatRBIDate * COL;
                return res;
            }
        }

        [Display(Name = "Leak Risk Category at RBI Date")]
        public string LeakRiskCategoryatRBIDate
        {
            get
            {
                int pof = (int)POLRating;

                var res = MechanicalMatrix.GetMatrix(pof, COLRating);
                return res.Ranking.Rank;
            }
        }

        [Display(Name = "Target Risk FOD")]
        [DisplayFormat(DataFormatString = "{0:N2}", ApplyFormatInEditMode = true)]
        public decimal TargetRiskFOD
        {
            get
            {
                if (COFODRating == "A")
                    return 5000M;
                else if (COFODRating == "B")
                    return 5000M;
                else
                    return 100000M;
            }
        }

        [Display(Name = "Target Risk of Leak")]
        public decimal TargetRiskOfLeak
        {
            get
            {
                if (COFODRating == "A")
                    return 5000M;
                else if (COFODRating == "B")
                    return 5000M;
                else
                    return 100000M;
            }
        }

        [Display(Name = "Risk FOD Category at Plan Date")]
        public string RiskFODCategoryatPlanDate
        {
            get
            {
                int pof = (int)PofodRatingatPlanDate;

                var res = MechanicalMatrix.GetMatrix(pof, COFODRating);
                return res.Ranking.Rank;
            }
        }

        [Display(Name = "Risk Leak Category at Plan Date")]
        public string RiskLeakCategoryatPlanDate
        {
            get
            {
                int pof = (int)TotalPOLRatingatPlanDate;

                var res = MechanicalMatrix.GetMatrix(pof, COLRating);
                return res.Ranking.Rank;
            }
        }

        [Display(Name = "Target Date POFOD (mm/dd/yyyy)")]
        [DisplayFormat(DataFormatString = "{0:MMM/dd/yyyy}")]
        public DateTime TargetDatePOFOD
        {
            get
            {
                DateTime res = DateTime.Now;

                /*
                = MIN(
                    IF((
                        (CM5 - BU5) / ((BW5 - BU5) / (AE5 - AD5))
                        ) + AD5 < (AD5 + 5), 
                    AD5 + 365, 
                    ((CM5 - BU5) / ((BW5 - BU5) / (AE5 - AD5))) + AD5), 
                    AC5 + 1825)
                */
                var pldate = (decimal)((_component.PlanDate ?? DateTime.Now) - (_component.RbiDate ?? DateTime.Now)).TotalDays;
                var years = (TotalPofoDatPlanDate - POFODatRBIDate);
                var r = (POFTarget - POFODatRBIDate) / (years / pldate);
                DateTime rdate ;
                try
                {
                    rdate= _component.RbiDate.Value.AddDays((double)r);
                }
                catch (ArgumentOutOfRangeException ex)
                {
                    logger.Error(ex, "Error :");
                    rdate= DateTime.MaxValue;
                }
                    

                if (rdate < _component.RbiDate.Value.AddDays(5))
                    res = _component.RbiDate.Value.AddDays(365);
                else
                    res = rdate;

                var targets = new[] { res, (_component.TestingDate ?? DateTime.Now).AddDays(1825) };
                return targets.Min();

                
            }
        }
        public string TargetDatePOFODString
        {
            get
            {
                return TargetDatePOFOD.ToString("MM/dd/yyyy");
            }
        }

        [Display(Name = "Target Date POL (mm/dd/yyyy)")]
        [DisplayFormat(DataFormatString = "{0:MMM/dd/yyyy}")]
        public DateTime TargetDatePOL
        {
            get
            {
                DateTime res = DateTime.Now;
                /**
                =MIN(IF((
                    ((AE5-AD5)*(CN5-CD5))/(CK5-CD5))+AD5<(AD5+5)
                    ,AD5+365
                    ,(((AE5-AD5)*(CN5-CD5))/(CK5-CD5))+AD5),AC5+1825)
                */
                var pldate = (decimal)((_component.PlanDate ?? DateTime.Now) - (_component.RbiDate ?? DateTime.Now)).TotalDays;
                var t = (PolTarget - PRDPOLatRBIDate);
                var r = (pldate * t) / (POLatPlanDate - PRDPOLatRBIDate);
                var rdate = _component.RbiDate.Value.AddDays((double)r);
                if (rdate < _component.RbiDate.Value.AddDays(5))
                    res = _component.RbiDate.Value.AddDays(365);
                else
                    res = rdate;

                var targets = new[] { res, (_component.TestingDate ?? DateTime.Now).AddDays(1825) };

                return targets.Min();
            }
        }
        public string MinimumInspectionEffectiveness { get { return "B"; } }

        [Display(Name = "Mitigation Recommendation")]
        public string MitigationRecommendation
        {
            get
            {
                string res = $"Perform Shop Test with minimum effectiveness {MinimumInspectionEffectiveness} prior {TargetDatePOFOD.ToString("MM/dd/yyyy")}";
                return res;
            }

        }

        public void CalculateTotalCof(MechanicalComponentViewModel mechanicalComponentViewModel)
        {
            try
            {
                if (mechanicalComponentViewModel == null)
                {
                    _COFOD = 10000M;
                    return;
                }
                _COFOD = mechanicalComponentViewModel.RiskResult.Cof.TotalCof;
            }
            catch (ArgumentNullException e)
            {
                logger.Error(e, e.Message);
            }
        }
        private decimal _COFOD = 0M;

        [Display(Name = "Total COF")]
        [DisplayFormat(DataFormatString = "{0:N6}", ApplyFormatInEditMode = true)]
        public decimal COFOD
        {
            get
            {
                if (_COFOD == 0)
                    CalculateTotalCof(null);
                return _COFOD;
            }
        }

        [Display(Name = "COF Rating")]
        public string COFODRating
        {
            get
            {
                return MechanicalMatrix.CofRating(COFOD);
            }
        }

        [Display(Name = "Total Risk at RBI Date")]
        public decimal TotalRiskatRbiDate
        {
            get
            {
                decimal res = TotalPOFatRbiDate * COFOD;
                return res;
            }
        }

        [Display(Name = "Total Risk Category at RBI Date")]
        public string TotalRiskCategoryatRBIDate
        {
            get
            {
                int pof = (int)TotalPOFRatingatRbiDate;
                var res = MechanicalMatrix.GetMatrix(pof, COFODRating);
                return res.Ranking.Rank;
            }
        }

        [Display(Name = "Target Risk ($)")]
        public decimal TargetRisk
        {
            get
            {
                decimal res = 100000M;
                if (COFODRating == "A")
                    res = 5000M;
                return res;
            }
        }

        [Display(Name = "Total Risk at Plan Date ($)")]
        public decimal TotalRiskatPlanDate
        {
            get
            {
                decimal res = 0;
                res = TotalPOFatPlanDate * COFOD;
                return res;
            }
        }

        [Display(Name = "Total Risk Category at Plan Date")]
        public string TotalRiskCategoryatPlanDate
        {
            get
            {
                int pof = (int)TotalPOLRatingatPlanDate;
                var res = MechanicalMatrix.GetMatrix(pof, COFODRating);
                return res.Ranking.Rank;
            }
        }

        [Display(Name = "Target Date (mm/dd/yyyy)")]
        [DisplayFormat(DataFormatString = "{0:MM/dd/yyyy}")]
        public DateTime TargetDate
        {
            get
            {
                //=  MIN(
                //  IF(
                //     (
                //         (
                //             (Z5-Y5)*(CK5-CG5)
                //          )/(CI5-CG5)
                //
                //      )+Y5<(Y5+5),Y5+204,(((Z5-Y5)*(CK5-CG5))/(CI5-CG5))+Y5),X5+1820)

                DateTime res = DateTime.Now;
                if (_component.RbiDate is null || _component.PlanDate is null)
                    return res;

                double years = ((_component.PlanDate ?? DateTime.Now) - (_component.RbiDate ?? DateTime.Now)).TotalDays * (double)(POFTarget - TotalPOFatRbiDate);
                double totalpof = (double)(TotalPOFatPlanDate - TotalPOFatRbiDate);
                var cal = _component.RbiDate.Value.AddDays((years / totalpof));
                if (cal < _component.RbiDate.Value.AddDays(5))
                {
                    res = _component.RbiDate.Value.AddDays(204);
                }
                else
                {
                    res = cal;
                }

                var targets = new[] { res, (_component.TestingDate ?? DateTime.Now).AddDays(1820) };
                return targets.Min();
            }
        }


    }
}