using System;
using System.ComponentModel.DataAnnotations;
using System.Globalization;
using System.Linq;
using HCML.Mechanical.Constant;
using HCML.Mechanical.Constants;
using HCML.Mechanical.Models;
using HCML.Mechanical.ViewModels;
using Serilog;

namespace HCML.Mechanical.Calculator
{
    public class CalculatePof
    {
        private readonly CrackingPofCalculation _crackingPofCalculation;
        private readonly ExternalThinningPofCalculation _externalThinningPofCalculation;
        private readonly InternalThinningPofCalculation _internalThinningPofCalculation;
        private readonly MechanicalFatiguePofCalculation _mechanicalFatiquePofCalculation;
        private readonly MechanicalComponentViewModel _component;
        private readonly ILogger logger;

        public CalculatePof(in MechanicalComponentViewModel component)
        {
            _component = component;

            _crackingPofCalculation = new CrackingPofCalculation(component);
            _externalThinningPofCalculation = new ExternalThinningPofCalculation(component);
            _internalThinningPofCalculation = new InternalThinningPofCalculation(component);
            _mechanicalFatiquePofCalculation = new MechanicalFatiguePofCalculation(component);
            logger = Log.ForContext<CalculatePof>();
        }

        //[Display(Name = "Retirement Date")]
        //public DateTime RetirementDate
        //{
        //    get
        //    {
        //        DateTime[] dates = new[] {_component.RBIDate ?? DateTime.Now };
        //    }
        //}

        [Display(Name = "Remaining Life Since RBI Date Due to Thinning (Year)")]
        [DisplayFormat(DataFormatString = "{0:N2}")]
        public double RemainingLifeSinceRbiDate
        {
            get
            {
                double res = 0;
                try
                {
                    if (_component.Internal_Thinning_CRMethod == CrMethodType.Measured)
                        res = Math.Round(
                                  decimal.ToDouble(
                                      _component.Internal_Thinning_MeasuredThickness) -
                                  decimal.ToDouble(
                                      _component.MinimumThickness), 3)
                              / Math.Round(decimal.ToDouble(_component.Internal_Thinning_MeasuredCR) * 0.001, 3);
                    else
                    {
                        var r1 = (decimal.ToDouble(_component.FurnishedThickness) -
                                  decimal.ToDouble(_component.MinimumThickness));
                        var r2 =decimal.ToDouble(_component.Internal_Thinning_CalculatedCR) * 0.001;
                        res = r1 / r2;

                    
                    }
                }
                catch (Exception ex)
                {
                    logger.Error("Error : ", ex);
                }

                return res;
            }
        }

        [Display(Name = "Total POF (Plan Date)")]
        [DisplayFormat(DataFormatString = "{0:N7}")]
        public decimal TotalPofPlanDate
        {
            get
            {
                decimal res = TotalDfPlanDate * GenericFailureFrequency(_component.ComponentCategory);
                return res;
            }
        }

        [Display(Name = "Total POF (RBI Date)")]
        [DisplayFormat(DataFormatString = "{0:N7}")]
        public decimal TotalPofRbiDate
        {
            get
            {
                decimal res = TotalDfRbiDate * GenericFailureFrequency(_component.ComponentCategory);

                return res;
            }
        }
        [Display(Name = "Total DF (Plan Date with Inspection)")]
        public decimal TotalDfPlanDateWithInspection
        {
            get
            {
                decimal res = 0;
                if (InternalThinningPofCalculation.ThinningType == "General")
                {
                    res = InternalThinningPofCalculation.TotalDfPlanDateVal +
                          _externalThinningPofCalculation.TotalDfPlanDateVal +
                          _crackingPofCalculation.TotalDfPlanDateVal
                          + _mechanicalFatiquePofCalculation.TotalDfFatiqueVal;
                }
                else
                {
                    decimal[] df = new[] { InternalThinningPofCalculation.TotalDfPlanDateVal,
                        _externalThinningPofCalculation.TotalDfPlanDateVal };
                    res = df.Max() + _crackingPofCalculation.TotalDfPlanDateVal +
                          _mechanicalFatiquePofCalculation.TotalDfFatiqueVal;
                }

                return res;
            }
        }
        [Display(Name = "Total DF (Plan Date)")]
        public decimal TotalDfPlanDate
        {
            get
            {
                decimal res = 0;
                if (InternalThinningPofCalculation.ThinningType == "General")
                {
                    res = InternalThinningPofCalculation.TotalDfPlanDateVal +
                                          _externalThinningPofCalculation.TotalDfPlanDateVal +
                                          _crackingPofCalculation.TotalDfPlanDateVal
                                          + _mechanicalFatiquePofCalculation.TotalDfFatiqueVal;
                }
                else
                {
                    decimal[] df = new[] { InternalThinningPofCalculation.TotalDfPlanDateVal,
                        _externalThinningPofCalculation.TotalDfPlanDateVal };
                    res = df.Max() + _crackingPofCalculation.TotalDfPlanDateVal +
                       _mechanicalFatiquePofCalculation.TotalDfFatiqueVal;
                }

                return res;
            }
        }

        [Display(Name = "Total DF (RBI Date)")]
        public decimal TotalDfRbiDate
        {
            get
            {
                decimal res = 0;
                if (InternalThinningPofCalculation.ThinningType == "General")
                {
                    res = InternalThinningPofCalculation.TotalDfRbiDateVal +
                          _externalThinningPofCalculation.TotalDfRbiDateVal +
                          _crackingPofCalculation.TotalDfRbiDateVal + _mechanicalFatiquePofCalculation.TotalDfFatiqueVal;
                }
                else
                {
                    decimal[] df = new[] { InternalThinningPofCalculation.TotalDfRbiDateVal,
                        _externalThinningPofCalculation.TotalDfRbiDateVal };
                    res = df.Max() + _crackingPofCalculation.TotalDfRbiDateVal +
                                          _mechanicalFatiquePofCalculation.TotalDfFatiqueVal;
                }

                return res;
            }
        }

        [Display(Name = "Probability Rating")]
        public int ProbabilityRatingRbiDate
        {
            get
            {
                int res = 0;
                res=MechanicalMatrix.PofCategory(TotalPofRbiDate);
                // if (TotalPofRbiDate < 0.0001M)
                //     res = 1;
                // else if (TotalPofRbiDate >= 0.0001M && TotalPofRbiDate < 0.001M)
                //     res = 2;
                // else if (TotalPofRbiDate >= 0.001M && TotalPofRbiDate < 0.01M)
                //     res = 3;
                // else if (TotalPofRbiDate >= 0.01M && TotalPofRbiDate < 0.1M)
                //     res = 4;
                // else if (TotalPofRbiDate >= 0.1M && TotalPofRbiDate < 1)
                //     res = 5;
                return res;
            }
        }
        [Display(Name = "Probability Rating")]
        public int ProbabilityRatingPlanDate
        {
            get
            {
                int res = 0;
                res=MechanicalMatrix.PofCategory(TotalPofPlanDate);
                // if (TotalPofPlanDate < 0.0001M)
                //     res = 1;
                // else if (TotalPofPlanDate >= 0.0001M && TotalPofPlanDate < 0.001M)
                //     res = 2;
                // else if (TotalPofPlanDate >= 0.001M && TotalPofPlanDate < 0.01M)
                //     res = 3;
                // else if (TotalPofPlanDate >= 0.01M && TotalPofPlanDate < 0.1M)
                //     res = 4;
                // else if (TotalPofPlanDate >= 0.1M && TotalPofPlanDate < 1)
                //     res = 5;
                return res;
            }
        }

        public InternalThinningPofCalculation InternalThinningPofCalculation => _internalThinningPofCalculation;

        public static decimal GenericFailureFrequency(string componentCategory)
        {
            if (componentCategory is null)
                return 0;
            switch (componentCategory)
            {
                case ComponentCategories.Column:
                case ComponentCategories.Filter :
                case ComponentCategories.FinFanCooler :
                case ComponentCategories.HeatExchangerShellSide:
                case ComponentCategories.HeatExchangerTubeSide:
                case ComponentCategories.Piping1Inch :
                case ComponentCategories.Piping2Inch :
                case ComponentCategories.Piping4Inch:
                case ComponentCategories.Piping6Inch:
                case ComponentCategories.Piping8Inch:
                case ComponentCategories.Piping10Inch:
                case ComponentCategories.Piping12Inch:
                case ComponentCategories.Piping16Inch:
                case ComponentCategories.PipingMoreThan16Inch:
                case ComponentCategories.PressureVessel:
                    return 0.0000306M;
                case ComponentCategories.AtmosphericStorageTankFloor:
                    return 0.00072M;
                default:
                    return 0M;
            }
        }


    }
}