using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text.Json.Serialization;

namespace HCML.Pipeline.ViewModels
{
    public sealed class PipeSectionComparer : IComparer<PipelineSectionViewModel>
    {
        public int Compare(PipelineSectionViewModel x, PipelineSectionViewModel y)
        {
            return new CaseInsensitiveComparer().Compare(x.Section, y.Section);
        }
    }
    public class PipelineSectionViewModel
    {
        [Key]
        public int PipelineSectionID { get; set; }
        public int PipelineId { get; set; }

        [JsonIgnore]
        public virtual PipelineViewModel Pipeline { get; set; }

        [MaxLength(100)]
        public string PipelineType { get; set; }

        [MaxLength(500)]
        [Required]
        [Display(Name = "Segment")]
        public string Section { get; set; }

        //public DateTime CommisionedDate { get; set; }
        //[Required]
        //public string Product { get; set; }

        //public string[] CathodicProtectionSystems { get { return PipeLineDropdownList.CathodicProtectionSystem; } }

        // public bool Piggable { get; set; }

        [Display(Name = "Nominal Thickness (inch)")]
        [DisplayFormat(DataFormatString = "{0:N3}", ApplyFormatInEditMode = true)]
        public decimal NominalThickness { get; set; }

        [Display(Name = "Inspection Year")]
        [Required]
        public int? InspectionYear { get; set; }

        [Display(Name = "Design Factor")]
        //[Column(TypeName = "decimal(12,3)")]
        public decimal DesignFactor { get; set; }



        [Display(Name = "Remarks")]
        public string PipelineDataRemarks { get; set; }


        #region PipelineOperationMaintenace

        [Display(Name = "Patrol")]
        [MaxLength(500)]
        public string Patrol { get; set; }


        [Display(Name = "Public Awareness Program")]
        [MaxLength(500)]
        public string PublicAwarenessProgram { get; set; }


        [Display(Name = "External Inspection Survey")]
        [MaxLength(500)]
        [Required]
        public string ExternalInspection { get; set; }

        [Display(Name = "CP Survery Status")]
        [MaxLength(500)]
        [Required]
        public string CPSurveryStatus { get; set; }

        [Display(Name = "Cathodic Protections ")]
        public virtual ICollection<PipelineCathodicProtectionViewModel> PipelineCathodicProtections { get; set; } =
            new List<PipelineCathodicProtectionViewModel>();

        [Display(Name = "t Previous (in)")]
        public decimal tPrevious { get; set; }
        [Display(Name = "Year t Previous")]
        public decimal YeartPrevious { get; set; }
        [Display(Name = "t Actual (in)")]
        public decimal tActual { get; set; }
        [Display(Name = "Year t Actual")]
        public decimal YeartActual { get; set; }

        [Display(Name = "RL - Short Term")]
        public decimal RLShortTerm { get; set; }
        [Display(Name = "RL - Long Term")]
        public decimal RLLongTerm { get; set; }


        [MaxLength(200)]
        [Display(Name="Uniform Corrosion")]
        [Required]
        public string AtmosphericCorrosion_Susceptibility { get; set; }
        
        [MaxLength(100)]
        [Display(Name = "Pitting Corrosion")]
        public string PittingCorrosion_Susceptibility { get; set; }

        [MaxLength(200)]
        [Display(Name="Galvanic Corrosion")]
        [Required]
        public string GalvanicCorrosion_Susceptibility { get; set; }

        [Display(Name="Errosion Corrosion")]
        [MaxLength(200)]
        [Required]
        public string ErrosionCorrosion_Susceptibility { get; set; }

        [MaxLength(200)]
        [Required]
        [Display(Name="CO2 Corrosion")]
        public string COCorrosion_Susceptibility { get; set; }

        [MaxLength(200)]
        [Display(Name="H2S Corrosion")]
        [Required]
        public string H2SCorrosion_Susceptibility { get; set; }

        [MaxLength(200)]
        [Display(Name="MIC ")]
        [Required]
        public string MIC_Susceptibility { get; set; }

        [MaxLength(200)]
        [Display(Name="SCC / SSC ")]
        [Required]
        public string SCCSSC_Susceptibility { get; set; }

        [Display(Name="Stray Current Corrosion ")]
        [MaxLength(100)]
        public string StrayCurrentCorrosion_Susceptibility { get; set; }


        [MaxLength(200)]
        public string AtmosphericCorrosion_InspectionEffectiveness { get; set; }

        [MaxLength(100)]
        public string PittingCorrosion_InspectionEffectiveness { get; set; }
        [MaxLength(200)]
        public string GalvanicCorrosion_InspectionEffectiveness { get; set; }
        [MaxLength(200)]
        public string ErrosionCorrosion_InspectionEffectiveness { get; set; }
        [MaxLength(200)]
        public string COCorrosion_InspectionEffectiveness { get; set; }
        [MaxLength(200)]
        public string H2SCorrosion_InspectionEffectiveness { get; set; }
        [MaxLength(200)]
        public string MIC_InspectionEffectiveness { get; set; }
        [MaxLength(200)]
        public string SCCSSC_InspectionEffectiveness { get; set; }

        [MaxLength(100)]
        [Required]
        public string StrayCurrentCorrosion_InspectionEffectiveness { get; set; }


        [Display(Name = "Pressure Cycling")]
        public decimal PressureCycling { get; set; }


        [Display(Name = "Safety Factor (DP/MOP)")]
        public decimal SafetyFactorDPOP
        {
            get
            {
                if (MaxOperatingPressure.Equals(0) || Pipeline == null)
                    return 0;
                return Math.Round(Pipeline.DesignPressure / MaxOperatingPressure, 3);                
            }
        }

        public decimal SafetyFactor
        {
            get;set;

            //{
            //    if (MaxOperatingPressure.Equals(0) || Pipeline == null)
            //        return 0;
            //    //return Math.Round(Pipeline.DesignPressure / MaxOperatingPressure, 3);
            //    return 1.39M;
            //}
        }


        [Display(Name = "Cleaning Pigging")]
        [MaxLength(500)]
        public string CleaningPigging { get; set; }

        [Display(Name = "Management System")]
        public decimal HSEManagementSystem { get; set; }

        [Display(Name = "Remarks")]
        public string PipelineOperationRemarks { get; set; }



        #endregion


        #region PipelineCondition
        [Display(Name = "Crossing")]
        [MaxLength(500)]
        public string PipelineCrossing { get; set; }


        [MaxLength(500)]
        public string LeakHistory { get; set; }

        [MaxLength(500)]
        public string Debris { get; set; }

        [MaxLength(500)]
        [Display(Name = "Activity Level")]
        public string ActivityLevel { get; set; }
        public virtual ICollection<FreeSpanViewModel> FreeSpans { get; set; }

        [Display(Name = "Max SF")]
        [DisplayFormat(DataFormatString = "{0:N3}")]
        public decimal MaxSF
        {
            get
            {
                if (FreeSpans?.Count > 0)
                    return FreeSpans.Max(d => d.LengthSpan);
                return 0;
            }
        }
        [Display(Name = "Damage History")]
        public virtual ICollection<DamageHistoryViewModel> DamageHistories { get; set; }
            = new List<DamageHistoryViewModel>();

        [Display(Name = "Remarks")]
        public string PipelineConditionRemarks { get; set; }
        [Display(Name = "Seismic PGA (g)")]
        [DisplayFormat(DataFormatString = "{0:N3}", ApplyFormatInEditMode = true)]
        public decimal Seismic { get; set; }


        [Display(Name = "Length (m)")]
        public decimal Length { get; set; }

        [Display(Name = "Stability")]
        [MaxLength(200)]
        //[DisplayFormat(DataFormatString = "{0:N3}")]
        public string Stability { get; set; }
        public virtual ICollection<StabilityViewModel> Stabilities { get; set; }

        public virtual ICollection<MarineGrowthViewModel> MarineGrowths { get; set; }


        #endregion



        [Display(Name = "Above Ground Facitlities")]
        [MaxLength(500)]
        public string AboveGroundFacility { get; set; }
        [Display(Name = "Atmospheric Exposure")]
        [MaxLength(500)]
        public string AtmosphericExposure { get; set; }

        [Display(Name = "Coating Condition")]
        [MaxLength(500)]
        public string CoatingCondition { get; set; }

        [Display(Name = "Clamp Condition")]
        [MaxLength(500)]
        public string ClampCondition { get; set; }

        [Display(Name = "Sub-surface Cotaing Condition")]
        [MaxLength(500)]
        public string SubSurfaceCotaingCondition { get; set; }
        [Display(Name = "Right of Way Condition")]
        [MaxLength(500)]
        public string RightOfWayCondition { get; set; }

        [Display(Name = "Ground Movement")]
        [MaxLength(500)]
        public string GroundMovement { get; set; }

        [Display(Name = "Support")]
        [MaxLength(500)]
        public string Support { get; set; }

        [Display(Name = "Riser Protection")]
        [MaxLength(500)]
        public string RiserProtection { get; set; }

        #region DesignData




        // [Display(Name = "Hydrotest Pressure (Psig)")]
        //
        // public decimal HydrotestPressure { get; set; }


        #endregion

        #region OperatingData
        [Display(Name = "Max. Operating Pressure (Psig)")]
        public decimal MaxOperatingPressure { get; set; }
        [Display(Name = "Operating Pressure (Psig)")]
        public decimal OperatingPressure { get; set; }
        [Display(Name = "Max. Operating Temperature (F)")]
        public decimal MaxOperatingTemperature { get; set; }
        [Display(Name = "Operating Temperature (F)")]
        public decimal OperatingTemperature { get; set; }

        #endregion

        #region Production

        [Display(Name = "Gas Flowrate (SCFD)")]
        public decimal GasFlowrate { get; set; }
        [Display(Name = "Oil Flowrate (BOPD)")]
        public decimal OilFlowrate { get; set; }
        [Display(Name = "Water Flowrate (BWPD)")]
        public decimal WaterFlowrate { get; set; }
        [Display(Name = "Total (BOEPD)")]
        public decimal Total { get; set; }

        #endregion
        #region CorrosionPrevention
        [Display(Name = "Corrosion Allowance (Inch)")]
        public decimal CorrosionAllowance { get; set; }
        [Display(Name = "Cathodic Protection System")]
        [MaxLength(500)]
        public string CathodicProtectionSystem { get; set; }
        [Display(Name = "External Coating Type")]
        [MaxLength(500)]
        public string ExternalCoatingType { get; set; }
        [Display(Name = "External Coating Thickness (Inch)")]
        public decimal ExternalCoatingThickness { get; set; }
        [Display(Name = "Concrete Coating Thickness (Inch)")]
        public decimal ConcreteCoatingThickness { get; set; }
        [Display(Name = "Internal Coating Type")]
        [MaxLength(500)]
        public string InternalCoatingType { get; set; }
        [Display(Name = "Internal Coating Thickness (Inch)")]
        public decimal InternalCoatingThickness { get; set; }
        [Display(Name = "Internal Corrosion Prevention")]
        [MaxLength(500)]
        public string InternalCorrosionPrevention { get; set; }




        #endregion
        #region AnotherData
        [Display(Name = "Safety System")]
        [MaxLength(500)]
        public string SafetySystem { get; set; }
        [Display(Name = "Rating")]
        public decimal Rating { get; set; }
        [Display(Name = "Water Depth (m)")]
        public decimal WaterDepth { get; set; }

        [Display(Name = "Cover ")]
        [MaxLength(500)]
        public string Cover { get; set; }

        [Display(Name = "Right Of Way (m)")]
        public decimal RightOfWay { get; set; }

        [Display(Name = "Depth Of Cover (m)")]
        [DisplayFormat(DataFormatString = "{0:N3}", ApplyFormatInEditMode = true)]
        public decimal DepthOfCover { get; set; }


        #endregion

        public PipelineSectionDataViewModel Data { get; set; }

        #region rlcal
        [Display(Name = "Corrosion Rate (mm/year)")]
        [DisplayFormat(DataFormatString = "{0:N5}", ApplyFormatInEditMode = true)]
        public decimal CorrosionRate { get;set;}

        [Display(Name = "Prediction Year")]
        public int PredictionYear { get; set; }
        [Display(Name = "% depth")]
        public decimal PercentDepth { get; set; }
        [Display(Name = "Metal Loss Length (mm)")]
        public decimal MetalLossLength { get; set; }
        [Display(Name = "Min Actual Thickness (mm)")]
        public decimal MinActualThickness { get; set; }

        [Display(Name = "Absolute distance (m)")]
        [MaxLength(100)]
        public string AbsoluteDistance { get; set; }

        // private int _inspectionYear;

        //[Display(Name = "Inspection Year")]
        //public int InspectionYear
        //{
        //    get
        //    {
        //        if (Pipeline != null )
        //            if(Pipeline.InspectionYear > 0)
        //                _inspectionYear = Pipeline.InspectionYear;

        //        return _inspectionYear;
        //    }
        //    set => _inspectionYear = value;
        //}
        public SectionRemainingLifeCalc RemainingLifeCalc { get => new SectionRemainingLifeCalc(Pipeline, this); }

        public SectionOnBottomCalc OnBottomCalc { get => new SectionOnBottomCalc(this); }

        public PipelinePofCriteriaCalculation Pof { get => new PipelinePofCriteriaCalculation(this); }

        public PipelineCofCriteriaCalculation Cof { get => new PipelineCofCriteriaCalculation(this); }

        public PipelineRbiAssesment RbiAssesment
        {
            get => new PipelineRbiAssesment(this, Cof, Pof);
        }
        #endregion

        #region ConsequenceOfFailure
        [MaxLength(500)]
        public string People { get;set;}

        [MaxLength(500)]
        public string Asset_Production { get; set; }
        [MaxLength(500)]
        public string Environment { get; set; }
        [MaxLength(500)]
        public string Reputation { get; set; }

        [MaxLength(500)]
        public string ConsequenceOfFailureRemarks { get; set; }
        #endregion

    }


}
