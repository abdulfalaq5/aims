using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Globalization;
using HCML.Mechanical.Calculator;
using HCML.Mechanical.Constant;
using Serilog;
using cons = HCML.Mechanical.Constants;


namespace HCML.Mechanical.ViewModels
{
    public class MechanicalComponentViewModel : MechanicalComponentCreateViewModel
    {
        private decimal _repairCost;
        private string _componentCategory;
        private string _materialSpec;
        private readonly ILogger _logger;

        [MaxLength(100)] 
        [Required] 
        [Display(Name = "Component Type")]
        public string ComponentType { get; set; }

        [MaxLength(100)]
        [Required]
        [Display(Name = "Component Category")]
        public string ComponentCategory
        {
            get => _componentCategory;
            set
            {
                _componentCategory = value;
                ResetRepairCost();
            }
        }

        public string Category
        {
            get
            {
                switch (ComponentCategory)
                {
                    case ComponentCategories.Column:
                    case ComponentCategories.PressureVessel:
                    case ComponentCategories.Filter:
                    case ComponentCategories.FinFanCooler:
                    case ComponentCategories.HeatExchangerShellSide:
                    case ComponentCategories.HeatExchangerTubeSide:
                    case ComponentCategories.AtmosphericCorrosion:
                    case ComponentCategories.AtmosphericStorageTankFloor:
                    case ComponentCategories.CUI:
                    case ComponentCategories.NA:
                        return "Pressure Vesel";
                    case ComponentCategories.Piping10Inch:
                    case ComponentCategories.Piping12Inch:
                    case ComponentCategories.Piping16Inch:
                    case ComponentCategories.Piping1Inch:
                    case ComponentCategories.Piping2Inch:
                    case ComponentCategories.Piping4Inch:
                    case ComponentCategories.Piping6Inch:
                    case ComponentCategories.Piping8Inch:
                    case ComponentCategories.PipingMoreThan16Inch:
                           return "Piping";
                    default:
                        break;
                }
                return string.Empty;

            }
        }

        [MaxLength(100)]
        [Required]
        [Display(Name = "P&ID")]
        public string PID { get; set; }

        [Required]
        [Display(Name = "Start Date")]
        [DisplayFormat(DataFormatString = "{0:MM/dd/yyyy}")]
        public DateTime StartDate { get; set; }

        [Display(Name = "Plan Date")]
        [DisplayFormat(DataFormatString = "{0:MM/dd/yyyy}")]
        public DateTime? PlanDate { get; set; }

        [Display(Name = "RBI Date")]
        [DisplayFormat(DataFormatString = "{0:MM/dd/yyyy}")]
        public DateTime? RBIDate { get; set; }

        [Display(Name = "Maximum Inspection Interval Activation")]
        public bool MaxInspectionIntervalActivation
        {
            get;
            set;
        } = true;

        [Display(Name = "Maximum Inspection Interval (years)")]
        [DisplayFormat(DataFormatString ="{0:N}", ApplyFormatInEditMode =true)]
        public decimal MaxInspectionInterval
        {
            get
            {
                decimal res = 0;
                //=IF(AND(J5="PIPE",AO5<3),5,IF(OR(J5="DRUM",J5="FILTER",J5="DRUM",J5="DRUM",AND(J5="PIPE",AO5>2)),10))
                if (ComponentType == MechanicalComponentType.PIPE && PipingServiceClass < 3)
                    res = 5;
                else if (ComponentType == MechanicalComponentType.DRUM
                         || ComponentType == MechanicalComponentType.FILTER ||
                         (PipingServiceClass > 2 && ComponentType == MechanicalComponentType.PIPE))
                    res = 10;
                return res;
            }
        }

        [Display(Name = "Maximum Inspection Interval Scope")]
        public string MaxInspectionIntervalScope
        {
            get
            {
                string res = "";
                //=IF(AND(J5="PIPE",OR(AO5=1,AO5=3)),"UT",IF(AND(J5="PIPE",AO5=2),"Visual",IF(OR(J5="DRUM",J5="FILTER"),"UT")))
                if (ComponentType == MechanicalComponentType.PIPE &&
                    (PipingServiceClass == 1 || PipingServiceClass == 3))
                    res = "UT";
                else if (ComponentType == MechanicalComponentType.PIPE && PipingServiceClass == 2)
                    res = "Visual";
                else if (ComponentType == MechanicalComponentType.DRUM ||
                         ComponentType == MechanicalComponentType.FILTER)
                    res = "UT";
                return res;
            }
        }

        //private MechanicalStaticRiskResult _riskRanking;
        //private MechanicalStaticRiskResult RiskRanking
        //{
        //    get
        //    {
        //        return _riskRanking;
        //    }
        //}
        public MechanicalComponentViewModel()
        {
            _logger = Log.ForContext<MechanicalComponentViewModel>();
        }

        #region operating

        [Display(Name = "Operating Temperature (F)")]
        public decimal OperatingTemperature { get; set; }

        [Display(Name = "Operating Pressure (psig)")]
        public decimal OperatingPressure { get; set; }

        #endregion

        #region Design

        [Display(Name = "Design Temperature (F)")]
        public decimal DesignTemperature { get; set; }

        [Display(Name = "Design Pressure (psig)")]
        public decimal DesignPressure { get; set; }

        public bool Insulation { get; set; }
        public bool Cladding { get; set; }
        public bool PWHT { get; set; }

        #endregion

        #region Geometry

        private decimal _diameter;
        [Display(Name = "Diameter (inch)")]
        public decimal Diameter
        {
            get => Math.Round(_diameter, 2);
            set => _diameter = value;
        }

        [Display(Name = "Length (feet)")] public decimal Length { get; set; }

        #endregion

        #region Material

        [MaxLength(100)]
        [Display(Name = "Material Spec.")]
        public string MaterialSpec
        {
            get => _materialSpec;
            set
            {
                _materialSpec = value;
                ResetRepairCost();
            }
        }

        [Display(Name = "Furnished Thickness (inch)")]
        [DisplayFormat(DataFormatString = "{0:N2}")]
        public decimal FurnishedThickness { get; set; }

        [Display(Name = "Minimum Thickness per Code (inch)")]
        public decimal MinimumThickness {
            get
            {
                decimal res = 0;
                res = FurnishedThickness - CorrosionAllowance;
                return res;
            }
        }
        

        [Display(Name = "Corrosion Allowance (inch)")]
        public decimal CorrosionAllowance
        { get; set; }
        // {
        //     get
        //     {
        //         decimal res = 0;
        //         res = FurnishedThickness - MinimumThickness;
        //         return res;
        //     }
        // }


        [Display(Name = "Hardness (Brinell)")] public decimal Hardness { get; set; }

        [MaxLength(100)] public string Weld { get; set; }

        #endregion

        #region fluid

        [MaxLength(100)]
        [Display(Name = "Fluid Name")]
        public string FluidName { get; set; }

        [MaxLength(100)] public string HMB { get; set; }
        public FluidHMBDataViewModel FluidHmbData
        {
            get
            {
                if (_fluidHmbData is null)
                    return new FluidHMBDataViewModel()
                    {
                        StreamDesc = "-",
                        RepFluid = "",
                        StreamNo = "-",
                        Phase = ""
                    };
                return _fluidHmbData;
            }
            set => _fluidHmbData = value;
        }
        private FluidHMBDataViewModel _fluidHmbData;

        public HCFluidPropertiesViewModel HcFluidProperty { get; set; }


        [Display(Name = "Cl-Content (ppm)")] public decimal ClContent { get; set; }

        public decimal pH { get; set; }

        #endregion

        #region MaxInterval

        [Display(Name = "Piping Service Class")]
        [DisplayFormat(DataFormatString ="{0:N}", ApplyFormatInEditMode =true)]
        public decimal PipingServiceClass { get; set; }

        // public decimal MaximumInspectionInterval { get; set; }

        // [MaxLength(100)]
        // public string MaximumInspectionIntervalScope { get; set; }

        #endregion

        #region COF

        // [MaxLength(200)]
        // [Display(Name = "Internal Thinning Mechanism")]
        // public string FluidCategoryFlamability { get; set; }
        //
        // [MaxLength(200)]
        // public string FluidCategoryToxicity { get; set; }

        private decimal _DaysToRepair;
        [Display(Name = "Days to Repair (days)")]
        [DisplayFormat(DataFormatString = "{0:N0}")]
        public decimal DaysToRepair
        {
            get
            {
                try
                {
                    _DaysToRepair = ComponentCategories.DaysToRepair(_componentCategory);
                    return _DaysToRepair;
                }
                catch (Exception ex)
                {
                    _logger.Debug(ex, "Error : " + ex.Message);
                }
                return 0;
            }
        }

        [Display(Name = "Daily Production Lost ($)")]
        [DisplayFormat(DataFormatString = "{0:N2}")]
        [Required]
        public decimal? DailyProductionLost { get; set; }

        [Display(Name = "Repair Cost ($)")]
        [DisplayFormat(DataFormatString = "{0:N2}")]
        public decimal RepairCost
        {
            get
            {
                ResetRepairCost();
                return _repairCost;
            }
            set => _repairCost = value;
        }

        private void ResetRepairCost()
        {
            _repairCost = ComponentCategories.RepairCost(_componentCategory, _materialSpec, Diameter);
        }

        #endregion

        //private CalculatePof CalculatePof
        //{
        //    get { return new CalculatePof(this); }
        //}

        //private CalculateCof CalculateCof
        //{
        //    get { return new CalculateCof(this); }
        //}

        #region POF

        //private RecommendationPofCalculation MinInspEffectiveRecommendation
        //{
        //    get { return new RecommendationPofCalculation(this); }
        //}

        #region expected_damage_mechanism

        public bool InternalThinning { get; set; }
        public bool ExternalThinning { get; set; }
        public bool MechanicalFatique { get; set; }
        public bool Cracking { get; set; }

        [Display(Name = "Component Age")]
        public string ComponentAge
        {
            get
            {
                if (RBIDate.HasValue)
                {
                    double age = (RBIDate.Value - StartDate).TotalDays / 365;
                    return age.ToString("#.#####", CultureInfo.CreateSpecificCulture("en-US"));
                }
                else
                {
                    return "0";
                }
            }
        }

        #endregion

        public decimal GFF { get; set; }

        #region INTERNAL_THINNING

        //private InternalThinningPofCalculation InternalThinningPofCalculation
        //{
        //    get { return new InternalThinningPofCalculation(this); }
        //}

        [Display(Name = "GFF")]
        [DisplayFormat(DataFormatString = "{0:N7}")]
        public decimal GeneralFailureFrequency
        {
            get
            {
                if (string.IsNullOrEmpty(ComponentCategory))
                    return 0M;

                return CalculatePof.GenericFailureFrequency(ComponentCategory);
            }
        }

        [MaxLength(100)]
        [Display(Name = "Internal Thinning Mechanism")]
        public string Internal_Thinning_Mechanism { get; set; }

        [MaxLength(100)]
        [Display(Name = "CR Method")]
        public string Internal_Thinning_CRMethod { get; set; }

        [Display(Name = "Measured CR Calculator(mpy)")]
        public decimal Internal_Thinning_MeasuredCR =>
            ComponentCategories.CalculateInternalMeasuredCr(FurnishedThickness,
                Internal_Thinning_MeasuredThickness,
                Internal_Thinning_LastInspectionDate,
                StartDate);

        [Display(Name = "Calculated / Estimated CR (mpy)")]
        public decimal Internal_Thinning_CalculatedCR { get; set; }

        [Display(Name = "Last Inspection Date")]
        [DisplayFormat(DataFormatString = "{0:MM/dd/yyyy}")]
        public DateTime Internal_Thinning_LastInspectionDate { get; set; }

        [Display(Name = "No. Of Inspection")] public int Internal_Thinning_NoOfInspection { get; set; }

        [Display(Name = "Inspection Effectiveness")]
        [MaxLength(10)]
        public string Internal_Thinning_InspectionEffectiveness { get; set; }

        [Display(Name = "Measured Thickness (inch)")]
        [DisplayFormat(DataFormatString = "{0:N2}")]
        public decimal Internal_Thinning_MeasuredThickness { get; set; }
        
        [Display(Name = "Min. Internal Thinning No. Of Inspection")]
        public int Internal_Thinning_Min_NoOfInspection { get; set; }
        
        [Display(Name = "Min. Internal Thinning Inspection Effectiveness")]
        public string Internal_Thinning_Min_InspectionEffectiveness { get; set; }
        #endregion

        #region EXTERNAL_THINNING

        //public ExternalThinningPofCalculation ExternalThinningPofCalculation
        //{
        //    get { return new ExternalThinningPofCalculation(this); }
        //}


        [MaxLength(100)]
        [Display(Name = "Governing Thinning Mechanism")]
        public string External_Thinning_GoverningExternalThinningMechanism
        {
            get
            {
                try
                {
                    return ComponentCategories.GetExternalThinningGoverningExternalThinningMechanism(ExternalThinning,
                        Insulation, Cladding, MaterialSpec);
                }
                catch (Exception e)
                {
                    _logger.Debug(e, "Error : " + e.Message);
                }
                return string.Empty;
            }
        }


        [Display(Name = "Painting Condition")]
        [MaxLength(100)]
        public string External_Thinning_PaintingCondition { get; set; }

        [Display(Name = "Painting Calculated CR (mpy)")]
        public decimal External_Thinning_PaintingCalculatedCR
        {
            get
            {
                decimal result = 0M;

                try
                {
                    result = ComponentCategories.PaintingCalculateExternalMeasuredCr(External_Thinning_PaintingCondition,
                 External_Thinning_ClimateFactor);
                }
                catch (Exception e)
                {
                    _logger.Debug(e, $"Error : {FuncLoc} " + e.Message);
                }

                return result;
            }
        }

        [Column(TypeName = "decimal(12,3)")]
        [Display(Name = "Climate Factor")]
        public decimal External_Thinning_ClimateFactor { get; set; }

        [MaxLength(100)]
        [Display(Name = "CR Method")]
        public string External_Thinning_CRMethod { get; set; }

        [Display(Name = "Insulation Condition")]
        [MaxLength(100)]
        public string External_Thinning_InsulationCondition { get; set; }

        [Display(Name = "Insulation Calculated CR (mpy)")]
        public decimal External_Thinning_InsulationCalculatedCR
        {
            get
            {
                decimal result = 0M;

                try
                {
                    result = ComponentCategories.InsulationCalculateExternalMeasuredCr(
                  External_Thinning_InsulationCondition, External_Thinning_ClimateFactor);
                }
                catch (Exception e)
                {
                    _logger.Debug(e, "Error :" + e.Message);
                }

                return result;
            }
        }


        [Display(Name = "Measured External CR (mpy)")]
        [Column(TypeName = "decimal(12,3)")]
        public decimal External_Thinning_MeasuredExternalCR { get; set; }

        [Display(Name = "Governing Thinning Mechanism ID")]
        public decimal GoverningThinningMechanismID
        {
            get
            {
                decimal result =
                    ComponentCategories.GetExternalThiningGoverningMechanismId(
                        External_Thinning_GoverningExternalThinningMechanism);
                return result;
            }
        }

        [Display(Name = "Estimated External CR (mpy)")]
        [Column(TypeName = "decimal(12,3)")]
        public decimal External_Thinning_EstimatedExternalCR { get; set; }

        [Display(Name = "No Of Inspection")] public int External_Thinning_NoofInspection { get; set; }

        [Display(Name = "Inspection Effectiveness")]
        [MaxLength(100)]
        public string External_Thinning_InspectionEffectiveness { get; set; }
        [Display(Name = "Min. External Thinning No. Of Inspection")]
        public int External_Thinning_Min_NoOfInspection { get; set; }
        
        [Display(Name = "Min. Internal Thinning Inspection Effectiveness")]
        public string External_Thinning_Min_InspectionEffectiveness { get; set; }
        #endregion

        #region CRACKING

        //public CrackingPofCalculation CrackingPofCal
        //{
        //    get { return new CrackingPofCalculation(this); }
        //}

        [Display(Name = "No Of Inspection")] public int Cracking_NoofInspection { get; set; }

        [MaxLength(100)]
        [Display(Name = "Inspection Effectiveness")]
        public string Cracking_InspectionEffectiveness { get; set; }

        [Display(Name = "Last Inspection Date")]
        [DisplayFormat(DataFormatString = "{0:MM/dd/yyyy}")]
        public DateTime? Cracking_LastInspectionDate { get; set; }
        [Display(Name = "Min. Cracking Thinning No. Of Inspection")]
        public int Cracking_Min_NoOfInspection { get; set; }
        
        [Display(Name = "Min. Internal Thinning Inspection Effectiveness")]
        public string Cracking_Min_InspectionEffectiveness { get; set; }
        #endregion

        #region FATIQUE

        //public MechanicalFatiguePofCalculation MechanicalFatiquePofCal
        //{
        //    get { return new MechanicalFatiguePofCalculation(this); }
        //}

        [MaxLength(100)]
        [Display(Name = "Pipe Support Quality")]
        public string PipeSupportQuality { get; set; }

        #endregion

        #region RISK_RESULT


        //[Display(Name = "Risk ($)")]
        //[DisplayFormat(DataFormatString = "{0:N2}")]
        //private decimal RiskRbiDate
        //{
        //    get
        //    {
        //        decimal res = 0;
        //        res = CalculateCof.TotalCof * CalculatePof.TotalPofRbiDate;
        //        return res;
        //    }
        //}

        //[Display(Name = "Risk Category")]
        //private string RiskCategoryRbiDate
        //{
        //    get
        //    {
        //        string res = "";
        //        res = CalculatePof.ProbabilityRatingRbiDate + CalculateCof.Rating;
        //        return res;
        //    }
        //}

        //[Display(Name = "Risk Category")]
        //private string RiskCategoryPlanDate
        //{
        //    get
        //    {
        //        string res = "";
        //        res = CalculatePof.ProbabilityRatingPlanDate + CalculateCof.Rating;
        //        return res;
        //    }
        //}

        //[Display(Name = "Risk Ranking")]
        //private RiskRanking RiskRankingRbiDate
        //{
        //    get
        //    {
        //        Matrix res = MechanicalMatrix.GetMatrix(CalculatePof.ProbabilityRatingRbiDate, CalculateCof.Rating);

        //        return res.Ranking;
        //    }
        //}

        //[Display(Name = "Risk Ranking")]
        //private RiskRanking RiskRankingPlanDateWithInspection
        //{
        //    get
        //    {
        //        Matrix res = MechanicalMatrix.GetMatrix(MinInspEffectiveRecommendation.ProbabilityRatingPlanDate,
        //            CalculateCof.Rating);

        //        return res.Ranking;
        //    }
        //}

        //[Display(Name = "Risk ($)")]
        //[DisplayFormat(DataFormatString = "{0:N2}")]
        //private decimal RiskPlanDateWithInspection
        //{
        //    get
        //    {
        //        decimal res = 0;
        //        res = CalculateCof.TotalCof * MinInspEffectiveRecommendation.TotalPofPlanDate;
        //        return res;
        //    }
        //}

        //[Display(Name = "Risk Ranking")]
        //private RiskRanking RiskRankingPlanDate
        //{
        //    get
        //    {
        //        Matrix res = MechanicalMatrix.GetMatrix(CalculatePof.ProbabilityRatingPlanDate, CalculateCof.Rating);

        //        return res.Ranking;
        //    }
        //}

        //[Display(Name = "Risk ($)")]
        //[DisplayFormat(DataFormatString = "{0:N2}")]
        //private decimal RiskPlanDate
        //{
        //    get
        //    {
        //        decimal res = 0;
        //        res = CalculateCof.TotalCof * CalculatePof.TotalPofPlanDate;
        //        return res;
        //    }
        //}
        #endregion

        #region HSE_COF

        [Display(Name = "FluidCategory Flammability")]
        [MaxLength(100)]
        public string HSE_COF_FluidCategory_Flammability { get; set; }

        [Display(Name = "FluidCategory Toxicity")]
        [MaxLength(100)]
        public string HSE_COF_FluidCategory_Toxicity { get; set; }

        #endregion

        #region ECONOMIC_COF

        #endregion

        [Display(Name = "Population Density Factor")]
        public decimal PopulationDensityFactor
        {
            get;
            set;
        }

        [Display(Name = "Consequence Area (m²)")]
        [Column(TypeName = "decimal(12,3)")]
        public decimal ConsequenceArea { get; set; }
        [Display(Name = "Volume of Equipment (feet^3)")]
        [DisplayFormat(DataFormatString = "{0:N4}")]
        public decimal VolumeofEquipment
        {
            get
            {
                double val = 1;
                double diameter = Convert.ToDouble(Diameter) / 2;
                double length = Convert.ToDouble(Length);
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
                // if (FluidHmbData is null)
                //     return inventoryMass;
                // var fluidprop =
                //     HcFluidPropertiesTable.Properties.FirstOrDefault(d => d.Component == FluidHmbData.RepFluid);
                // if (fluidprop != null)
                //     inventoryMass =(1398.6M) * (fluidprop.MolecullarWeight * 1M); //(51.76M + 3.2M) * (fluidprop.MolecullarWeight * 1M);
                return inventoryMass;
            }
            set => inventoryMass = value;
        }

        private decimal inventoryMass;

        #endregion

        public void SetActiveInspection(MechanicalComponentInspectionViewModel model)
        {
            ActiveInspection = model;
        }

        public MechanicalComponentInspectionViewModel ActiveInspection { get; private set; }
        public ICollection<MechanicalComponentInspectionViewModel> Inspections { get; set; }
        private IInspectionAssessmentCalculation _InspectionAssessment;

        public void SetInspectionAssessment(IInspectionAssessmentCalculation model)
        {
            _InspectionAssessment = model;
        }
        public IInspectionAssessmentCalculation InspectionAssessment => _InspectionAssessment;
        public MechanicalStaticRiskResult RiskResult { get; set; }

        [MaxLength(50)]
        public string RiskRankingRbiDate { get; set; }

        [MaxLength(50)]
        public string RiskRankingPlanDateWithInspection { get; set; }


        [MaxLength(50)]
        public string FSS_Summary { get; set; }

        [MaxLength(50)]
        public string RiskRankingPlanDate { get; set; }
    }
}