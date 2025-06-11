using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Globalization;
using HCML.Mechanical.Calculator;
using HCML.Mechanical.Constant;
using HCML.Mechanical.Models;
using HCML.Mechanical.ViewModels;
using HCML.Proto;
using Serilog;

namespace Aims.Application.Services;

public class MechanicalStaticCalculator : IRbiCalculator<MechanicalStaticRiskResult>
{
        private MechanicalStaticRiskResult? _riskResult;
        
        public MechanicalStaticCalculator(MechanicalComponentViewModel componentViewModel
            , ILogger loggerCalc)
        {
            viewModel = componentViewModel;
            logger = loggerCalc;
            _riskResult = new MechanicalStaticRiskResult(RiskRbiDate, RiskCategoryRbiDate, RiskCategoryPlanDate
                , RiskRankingRbiDate, RiskRankingPlanDateWithInspection, RiskPlanDateWithInspection,
                RiskRankingPlanDate, RiskPlanDate);
        }

        public MechanicalStaticRiskResult GetResult()
        {

            if (_riskResult == null)
            {
                _riskResult = new MechanicalStaticRiskResult(RiskRbiDate, RiskCategoryRbiDate, RiskCategoryPlanDate
                    , RiskRankingRbiDate, RiskRankingPlanDateWithInspection, RiskPlanDateWithInspection,
                    RiskRankingPlanDate, RiskPlanDate);
            }
            _riskResult.SetPof(CalculatePof);
            _riskResult.SetCof(CalculateCof);
            
            _riskResult.SetMinInspEffectiveRecommendation(MinInspEffectiveRecommendation);
            _riskResult.SetInternalThinningPofCalculation(InternalThinningPofCalculation);
            _riskResult.SetExternalThinningPofCalculation(ExternalThinningPofCalculation);
            _riskResult.SetCrackingPofCal(CrackingPofCal);
            _riskResult.SetMechanicalFatiquePofCal(MechanicalFatiquePofCal);



        return _riskResult!;
            
        }
        #region COF

        // [MaxLength(200)]
        // [Display(Name = "Internal Thinning Mechanism")]
        // public string FluidCategoryFlamability { get; set; }
        //
        // [MaxLength(200)]
        // public string FluidCategoryToxicity { get; set; }
        // [Display(Name = "Days to Repair (days)")]
        // [DisplayFormat(DataFormatString = "{0:N0}")]
        // public decimal DaysToRepair
        // {
        //     get
        //     {
        //         try
        //         {
        //
        //             decimal val = ComponentCategories.DaysToRepair(viewModel.ComponentCategory);
        //             return val;
        //         }
        //         catch (Exception ex)
        //         {
        //             logger.Error(ex, "Error : getting DaysToRepair");
        //         }
        //         return 0;
        //     }
        // }

        // [Display(Name = "Daily Production Lost ($)")]
        // [DisplayFormat(DataFormatString = "{0:N2}")]
        // [Required]
        // public decimal? DailyProductionLost { get; set; }

        // [Display(Name = "Repair Cost ($)")]
        // [DisplayFormat(DataFormatString = "{0:N2}")]
        // public decimal RepairCost
        // {
        //     get
        //     {
        //         ResetRepairCost();
        //         return viewModel.RepairCost;
        //     }
        //     private  set => viewModel.RepairCost = value;
        // }
        //
        // private void ResetRepairCost()
        // {
        //     RepairCost = ComponentCategories.RepairCost(viewModel.ComponentCategory, viewModel.MaterialSpec, viewModel.Diameter);
        // }

        #endregion

        private CalculatePof CalculatePof
        {
            get { return new CalculatePof(viewModel); }
        }

        private CalculateCof CalculateCof
        {
            get { return new CalculateCof(viewModel); }
        }

        #region POF

        private RecommendationPofCalculation MinInspEffectiveRecommendation 
        {
            get { return new RecommendationPofCalculation(viewModel); }
        }

        #region expected_damage_mechanism

        // public bool InternalThinning { get; set; }
        // public bool ExternalThinning { get; set; }
        // public bool MechanicalFatique { get; set; }
        // public bool Cracking { get; set; }

        [Display(Name = "Component Age")]
        public string ComponentAge
        {
            get
            {
                if (viewModel.RBIDate.HasValue)
                {
                    double age = (viewModel.RBIDate.Value - viewModel.StartDate).TotalDays / 365;
                    return age.ToString("#.##", CultureInfo.CreateSpecificCulture("en-US"));
                }
                else
                {
                    return "0";
                }
            }
        }

        #endregion

        // public decimal GFF { get; set; }

        #region INTERNAL_THINNING

        private InternalThinningPofCalculation InternalThinningPofCalculation
        {
            get { return new InternalThinningPofCalculation(viewModel); }
        }

        [Display(Name = "GFF")]
        [DisplayFormat(DataFormatString = "{0:N7}")]
        public decimal GeneralFailureFrequency
        {
            get
            {
                if (string.IsNullOrEmpty(viewModel.ComponentCategory))
                    return 0M;

                return CalculatePof.GenericFailureFrequency(viewModel.ComponentCategory);
            }
        }

        // [MaxLength(100)]
        // [Display(Name = "Internal Thinning Mechanism")]
        // public string Internal_Thinning_Mechanism { get; set; }
        //
        // [MaxLength(100)]
        // [Display(Name = "CR Method")]
        // public string Internal_Thinning_CRMethod { get; set; }

        [Display(Name = "Measured CR Calculator(mpy)")]
        public decimal InternalThinningMeasuredCr
        {
            get
            {
                return ComponentCategories.CalculateInternalMeasuredCr(viewModel.FurnishedThickness,
                    viewModel.Internal_Thinning_MeasuredThickness,
                    viewModel.Internal_Thinning_LastInspectionDate,
                    viewModel.StartDate);
            }
        }

        // [Display(Name = "Calculated / Estimated CR (mpy)")]
        // public decimal Internal_Thinning_CalculatedCR { get; set; }
        //
        // [Display(Name = "Last Inspection Date")]
        // [DisplayFormat(DataFormatString = "{0:MM/dd/yyyy}")]
        // public DateTime Internal_Thinning_LastInspectionDate { get; set; }

        // [Display(Name = "No. Of Inspection")] 
        // public int Internal_Thinning_NoOfInspection { get; set; }

        // [Display(Name = "Inspection Effectiveness")]
        // [MaxLength(10)]
        //public string Internal_Thinning_InspectionEffectiveness { get; set; }

        // [Display(Name = "Measured Thickness (inch)")]
        // [Column(TypeName = "decimal(12,3)")]
        //public decimal Internal_Thinning_MeasuredThickness { get; set; }

        #endregion

        #region EXTERNAL_THINNING

        public ExternalThinningPofCalculation ExternalThinningPofCalculation
        {
            get { return new ExternalThinningPofCalculation(viewModel); }
        }


        [MaxLength(100)]
        [Display(Name = "Governing Thinning Mechanism")]
        public string ExternalThinningGoverningExternalThinningMechanism
        {
            get
            {
                try
                {
                    return ComponentCategories.GetExternalThinningGoverningExternalThinningMechanism(viewModel.ExternalThinning,
                        viewModel.Insulation,viewModel.Cladding, viewModel.MaterialSpec);
                }
                catch (Exception e)
                {
                    logger.Error(e, "Error : getting External_Thinning_GoverningExternalThinningMechanism");
                }
                return string.Empty;
            }
        }


        // [Display(Name = "Painting Condition")]
        // [MaxLength(100)]
        // public string External_Thinning_PaintingCondition { get; set; }

        [Display(Name = "Painting Calculated CR (mpy)")]
        public decimal ExternalThinningPaintingCalculatedCr
        {
            get
            {
                decimal result = 0M;

                try
                {
                    result = ComponentCategories.PaintingCalculateExternalMeasuredCr(viewModel.External_Thinning_PaintingCondition,
                        viewModel.External_Thinning_ClimateFactor);
                }
                catch (Exception e)
                {
                    logger.Error(e, $"Error : getting External_Thinning_PaintingCalculatedCR" );
                }

                return result;
            }
        }

        // [Column(TypeName = "decimal(12,3)")]
        // [Display(Name = "Climate Factor")]
        // public decimal External_Thinning_ClimateFactor { get; set; }
        //
        // [MaxLength(100)]
        // [Display(Name = "CR Method")]
        // public string External_Thinning_CRMethod { get; set; }
        //
        // [Display(Name = "Insulation Condition")]
        // [MaxLength(100)]
        // public string External_Thinning_InsulationCondition { get; set; }

        [Display(Name = "Insulation Calculated CR (mpy)")]
        public decimal ExternalThinningInsulationCalculatedCr
        {
            get
            {
                decimal result = 0M;

                try
                {
                    result = ComponentCategories.InsulationCalculateExternalMeasuredCr(
                  viewModel.External_Thinning_InsulationCondition, viewModel.External_Thinning_ClimateFactor);
                }
                catch (Exception e)
                {
                    logger.Error(e, "Error : getting External_Thinning_InsulationCalculatedCR" );
                }

                return result;
            }
        }


        // [Display(Name = "Measured External CR (mpy)")]
        // [Column(TypeName = "decimal(12,3)")]
        // public decimal External_Thinning_MeasuredExternalCR { get; set; }

        [Display(Name = "Governing Thinning Mechanism ID")]
        public decimal GoverningThinningMechanismId
        {
            get
            {
                decimal result =
                    ComponentCategories.GetExternalThiningGoverningMechanismId(
                        viewModel.External_Thinning_GoverningExternalThinningMechanism);
                return result;
            }
        }

        // [Display(Name = "Estimated External CR (mpy)")]
        // [Column(TypeName = "decimal(12,3)")]
        // public decimal External_Thinning_EstimatedExternalCR { get; set; }
        //
        // [Display(Name = "No Of Inspection")] public int External_Thinning_NoofInspection { get; set; }
        //
        // [Display(Name = "Inspection Effectiveness")]
        // [MaxLength(100)]
        // public string External_Thinning_InspectionEffectiveness { get; set; }

        #endregion

        #region CRACKING

        public CrackingPofCalculation CrackingPofCal
        {
            get { return new CrackingPofCalculation(viewModel); }
        }

        // [Display(Name = "No Of Inspection")] public int Cracking_NoofInspection { get; set; }
        //
        // [MaxLength(100)]
        // [Display(Name = "Inspection Effectiveness")]
        // public string Cracking_InspectionEffectiveness { get; set; }
        //
        // [Display(Name = "Last Inspection Date")]
        // [DisplayFormat(DataFormatString = "{0:MM/dd/yyyy}")]
        // public DateTime? Cracking_LastInspectionDate { get; set; }

        #endregion

        #region FATIQUE

        public MechanicalFatiguePofCalculation MechanicalFatiquePofCal
        {
            get { return new MechanicalFatiguePofCalculation(viewModel); }
        }

        // [MaxLength(100)]
        // [Display(Name = "Pipe Support Quality")]
        // public string PipeSupportQuality { get; set; }

        #endregion

        #region HSE_COF

        // [Display(Name = "FluidCategory Flammability")]
        // [MaxLength(100)]
        // public string HSE_COF_FluidCategory_Flammability { get; set; }
        //
        // [Display(Name = "FluidCategory Toxicity")]
        // [MaxLength(100)]
        // public string HSE_COF_FluidCategory_Toxicity { get; set; }

        #endregion

        #region ECONOMIC_COF

        #endregion

        // [Display(Name = "Population Density Factor")]
        // public decimal PopulationDensityFactor
        // {
        //     get
        //     {
        //         decimal res = (4M / 2M) * 8M / 24M;
        //         return res;
        //     }
        // }
        [Display(Name = "Volume of Equipment (feet^3)")]
        [DisplayFormat(DataFormatString = "{0:N4}")]
        public decimal VolumeofEquipment
        {
            get
            {
                double val = 1;
                double diameter = Convert.ToDouble(viewModel.Diameter) / 2;
                double length = Convert.ToDouble(viewModel.Length);
                val = Math.PI * (Math.Pow(diameter, 2) / 12) * length;
                if (val == 0)
                    return 0;
                //return decimal.Parse(val.ToString("#.##", CultureInfo.CurrentCulture), CultureInfo.CurrentCulture);
                return decimal.Parse(val.ToString(CultureInfo.CurrentCulture), CultureInfo.CurrentCulture);
            }
        }

        [Column(TypeName = "decimal(12,3)")]
        [Display(Name = "Inventory Mass (lbs)")]
        public decimal InventoryMass
        {
            get
            {
                if (viewModel.FluidHmbData is null)
                    return inventoryMass;
                var fluidprop =
                    HcFluidPropertiesTable.Properties.FirstOrDefault(d => 
                        d.Component == viewModel.FluidHmbData.RepFluid);
                if (fluidprop != null)
                    inventoryMass = (51.76M + 3.2M) * (fluidprop.MolecullarWeight * 1M);
                return inventoryMass;
            }
            set { inventoryMass = value; }
        }

        private decimal inventoryMass;
        private readonly MechanicalComponentViewModel viewModel;
        private readonly ILogger logger;

        #endregion
        
        
        #region RISK_RESULT


        [Display(Name = "Risk ($)")]
        [DisplayFormat(DataFormatString = "{0:N2}")]
        public decimal RiskRbiDate
        {
            get
            {
                decimal res = 0;
                res = CalculateCof.TotalCof * CalculatePof.TotalPofRbiDate;
                return res;
            }
        }

        [Display(Name = "Risk Category")]
        public string RiskCategoryRbiDate
        {
            get
            {
                string res = "";
                res = CalculatePof.ProbabilityRatingRbiDate + CalculateCof.Rating;
                return res;
            }
        }

        [Display(Name = "Risk Category")]
        public string RiskCategoryPlanDate
        {
            get
            {
                string res = "";
                res = CalculatePof.ProbabilityRatingPlanDate + CalculateCof.Rating;
                return res;
            }
        }

        [Display(Name = "Risk Ranking")]
        public RiskRanking RiskRankingRbiDate
        {
            get
            {
                Matrix res = MechanicalMatrix.GetMatrix(CalculatePof.ProbabilityRatingRbiDate, CalculateCof.Rating);

                return res.Ranking;
            }
        }

        [Display(Name = "Risk Ranking")]
        public RiskRanking RiskRankingPlanDateWithInspection
        {
            get
            {
                Matrix res = MechanicalMatrix.GetMatrix(MinInspEffectiveRecommendation.ProbabilityRatingPlanDate,
                    CalculateCof.Rating);

                return res.Ranking;
            }
        }

        [Display(Name = "Risk ($)")]
        [DisplayFormat(DataFormatString = "{0:N2}")]
        public decimal RiskPlanDateWithInspection
        {
            get
            {
                decimal res = 0;
                res = CalculateCof.TotalCof * MinInspEffectiveRecommendation.TotalPofPlanDate;
                return res;
            }
        }

        [Display(Name = "Risk Ranking")]
        public RiskRanking RiskRankingPlanDate
        {
            get
            {
                Matrix res = MechanicalMatrix.GetMatrix(CalculatePof.ProbabilityRatingPlanDate, CalculateCof.Rating);

                return res.Ranking;
            }
        }

        [Display(Name = "Risk ($)")]
        [DisplayFormat(DataFormatString = "{0:N2}")]
        public decimal RiskPlanDate
        {
            get
            {
                decimal res = 0;
                res = CalculateCof.TotalCof * CalculatePof.TotalPofPlanDate;
                return res;
            }
        }
        #endregion
}