using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace HCML.Pipeline.Models
{
    public class PipelineSection{
        [Key]
        public int PipelineSectionID{get;set;}

        public int PipelineId{get;set;}

        public virtual Pipeline Pipeline{get;set;}

        [MaxLength(100)]
        public string PipelineType { get; set; }

        [MaxLength(500)]
        public string Section { get; set; }


        [Display(Name = "Pipeline Data Remarks")]
        [Column(TypeName ="TEXT")]
        public string PipelineDataRemarks { get; set; }



        [Display(Name = "Nominal Thickness (inch)")]
        [Column(TypeName = "decimal(12,3)")]
        public decimal NominalThickness { get; set; }

        [Display(Name = "Inspection Year")]
        public int InspectionYear { get; set; }

        [Display(Name = "Design Factor")]
        [Column(TypeName = "decimal(12,3)")]
        public decimal DesignFactor { get; set; }



        #region PipelineOperationMaintenace

        [Display(Name = "Patrol")]
        [MaxLength(500)]
        public string Patrol { get; set; }

        [Display(Name = "Public Awareness Program")]
        [Column(TypeName = "TEXT")]
        public string PublicAwarenessProgram { get; set; }

        [Display(Name = "External Inspection")]
        [MaxLength(500)]
        public string ExternalInspection { get; set; }

        [Display(Name = "CP Survery Status")]
        [MaxLength(500)]
        public string CPSurveryStatus { get; set; }

        public virtual ICollection<PipelineCathodicProtection> PipelineCathodicProtections { get;set;}

        [Display(Name = "t Previous (in)")]
        [Column(TypeName = "decimal(12,3)")]
        public decimal tPrevious { get;set;}

        [Display(Name = "Year t Previous")]
        [Column(TypeName = "decimal(12,3)")]
        public decimal YeartPrevious { get; set; }

        [Display(Name = "t Actual (in)")]
        [Column(TypeName = "decimal(12,3)")]
        public decimal tActual { get; set; }

        [Display(Name = "Year t Actual")]
        [Column(TypeName = "decimal(12,3)")]
        public decimal YeartActual { get; set; }

        [Display(Name ="RL - Short Term")]
        [Column(TypeName = "decimal(12,3)")]
        public decimal RLShortTerm { get; set; }

        [Display(Name ="RL - Long Term")]
        [Column(TypeName = "decimal(12,3)")]
        public decimal RLLongTerm { get; set; }


        [MaxLength(100)]
        public string AtmosphericCorrosion_Susceptibility { get;set;}
        [MaxLength(100)]
        public string PittingCorrosion_Susceptibility { get; set; }

        [MaxLength(100)]
        public string GalvanicCorrosion_Susceptibility { get; set; }
        [MaxLength(100)]
        public string ErrosionCorrosion_Susceptibility { get; set; }
        [MaxLength(100)]
        public string COCorrosion_Susceptibility { get; set; }
        [MaxLength(100)]
        public string H2SCorrosion_Susceptibility { get; set; }
        [MaxLength(100)]
        public string MIC_Susceptibility { get; set; }
        [MaxLength(100)]
        public string SCCSSC_Susceptibility { get; set; }

        [MaxLength(100)]
        public string StrayCurrentCorrosion_Susceptibility { get; set; }

        [MaxLength(100)]
        public string AtmosphericCorrosion_InspectionEffectiveness { get; set; }
        [MaxLength(100)]
        public string PittingCorrosion_InspectionEffectiveness { get; set; }
        [MaxLength(100)]
        public string GalvanicCorrosion_InspectionEffectiveness { get; set; }
        [MaxLength(100)]
        public string ErrosionCorrosion_InspectionEffectiveness { get; set; }
        [MaxLength(100)]
        public string COCorrosion_InspectionEffectiveness { get; set; }
        [MaxLength(100)]
        public string H2SCorrosion_InspectionEffectiveness { get; set; }
        [MaxLength(100)]
        public string MIC_InspectionEffectiveness { get; set; }
        [MaxLength(100)]
        public string SCCSSC_InspectionEffectiveness { get; set; }

        [MaxLength(100)]
        public string StrayCurrentCorrosion_InspectionEffectiveness { get; set; }


        [Display(Name = "Pressure Cycling")]
        [Column(TypeName = "decimal(12,3)")]
        public decimal PressureCycling{ get; set; }


        [Display(Name ="Cleaning Pigging")]
        [MaxLength(500)]
        public string CleaningPigging { get;set;}

        [Display(Name ="HSE Management System")]
        [Column(TypeName = "decimal(12,3)")]
        public decimal  HSEManagementSystem { get;set; }

        [Display(Name = "Pipeline Operation & Maintenance Remarks")]
        //[MaxLength(500)]
        [Column(TypeName ="TEXT")]
        public string PipelineOperationRemarks { get; set; }


        #endregion


        #region PipelineCondition

        [MaxLength(500)]
        public string PipelineCrossing { get; set; }


        [MaxLength(500)]
        public string LeakHistory { get; set; }

        [MaxLength(500)]
        public string Debris { get; set; }

        [MaxLength(500)]
        public string ActivityLevel { get; set; }
        public virtual ICollection<FreeSpan> FreeSpans { get;set;}
        public virtual ICollection<DamageHistory> DamageHistories{ get; set; }


        [Display(Name = "Pipeline Condition Remarks")]
        //[MaxLength(500)]
        [Column(TypeName ="TEXT")]
        public string PipelineConditionRemarks { get; set; }

        [Display(Name = "Seismic PGA (g)")]
        [Column(TypeName = "decimal(12,3)")]
        public decimal Seismic { get;set;}


        [Display(Name = "Length (m)")]
        [Column(TypeName = "decimal(12,3)")]
        public decimal Length { get; set; }

        //[Display(Name = "yw/sg")]
        //[Column(TypeName = "decimal(12,3)")]
        //public decimal Stability { get; set; }
        [Display(Name = "Stability")]
        [MaxLength(200)]
        //[DisplayFormat(DataFormatString = "{0:N3}")]
        public string Stability { get; set; }
        public virtual ICollection<Stability> Stabilities { get; set; }
        public virtual ICollection<MarineGrowth> MarineGrowths { get; set; }



        [Display(Name = "Above Ground Facitlities")]
        [MaxLength(500)]
        public string AboveGroundFacility { get; set; }
        [Display(Name = "Atmospheric Exposure")]
        [MaxLength(500)]
        public string AtmosphericExposure { get; set; }

        [Display(Name = "Coating Condition")]
        [MaxLength(500)]
        public string CoatingCondition { get; set; }

        [Display(Name = "Coating Condition")]
        [Column(TypeName = "TEXT")]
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
        [Column(TypeName = "TEXT")]
        public string RiserProtection { get; set; }
        #endregion


        #region DesignData




        #endregion

        #region OperatingData
        [Display(Name = "Max. Operating Pressure (Psig)")]
        [Column(TypeName = "decimal(12,3)")]
        public decimal MaxOperatingPressure { get; set; }

        [Display(Name = "Operating Pressure (Psig)")]
        [Column(TypeName = "decimal(12,3)")]
        public decimal OperatingPressure { get; set; }

        [Display(Name = "Max. Operating Temperature (F)")]
        [Column(TypeName = "decimal(12,3)")]
        public decimal MaxOperatingTemperature { get; set; }

        [Display(Name = "Operating Temperature (F)")]
        [Column(TypeName = "decimal(12,3)")]
        public decimal OperatingTemperature { get; set; }

        #endregion

        #region Production

        [Display(Name = "Gas Flowrate (SCFD)")]
        [Column(TypeName = "decimal(12,3)")]
        public decimal GasFlowrate { get; set; }

        [Display(Name = "Oil Flowrate (BOPD)")]
        [Column(TypeName = "decimal(12,3)")]
        public decimal OilFlowrate { get; set; }

        [Display(Name = "Water Flowrate (BWPD)")]
        [Column(TypeName = "decimal(12,3)")]
        public decimal WaterFlowrate { get; set; }

        [Display(Name = "Total (BOEPD)")]
        [Column(TypeName = "decimal(12,3)")]
        public decimal Total { get; set; }

        #endregion
        #region CorrosionPrevention
        [Display(Name = "Corrosion Allowance (Inch)")]
        [Column(TypeName = "decimal(12,3)")]
        public decimal CorrosionAllowance { get; set; }

        [Display(Name = "Cathodic Protection System")]
        [MaxLength(500)]
        public string CathodicProtectionSystem { get; set; }

        [Display(Name = "External Coating Type")]
        [MaxLength(500)]
        public string ExternalCoatingType { get; set; }

        [Display(Name = "External Coating Thickness (Inch)")]
        [Column(TypeName = "decimal(12,3)")]
        public decimal ExternalCoatingThickness { get; set; }

        [Display(Name = "Concrete Coating Thickness (Inch)")]
        [Column(TypeName = "decimal(12,3)")]
        public decimal ConcreteCoatingThickness { get; set; }

        [Display(Name = "Internal Coating Type")]
        [MaxLength(500)]
        public string InternalCoatingType { get; set; }

        [Display(Name = "Internal Coating Thickness (Inch)")]
        [Column(TypeName = "decimal(12,3)")]
        public decimal InternalCoatingThickness { get; set; }

        [Display(Name = "Internal Corrosion Prevention")]
        [MaxLength(500)]
        public string InternalCorrosionPrevention { get; set; }



        #endregion
        #region AnotherData
        [Display(Name = "Safety System")]
        [MaxLength(500)]
        public string SafetySystem { get; set; }

        [Display(Name = "Safety Factor")]
        [Column(TypeName = "decimal(12,3)")]
        public decimal SafetyFactor { get;set;}

        [Display(Name = "Rating")]
        [Column(TypeName = "decimal(12,3)")]
        public decimal Rating { get; set; }

        [Display(Name = "Water Depth (m)")]
        [Column(TypeName = "decimal(12,3)")]
        public decimal WaterDepth { get; set; }


        [Display(Name = "Cover ")]
        [MaxLength(500)]
        public string Cover { get; set; }

        [Column(TypeName = "decimal(12,3)")]
        public decimal RightOfWay { get; set; }
        [Column(TypeName = "decimal(12,3)")]
        public decimal DepthOfCover { get; set; }
        #endregion


        #region rlCAL
        [Column(TypeName = "decimal(12,5)")]
        public decimal CorrosionRate { get; set; }
        
        [Display(Name = "Prediction Year")]
        public int PredictionYear { get; set; }

        [Display(Name = "% depth")]
        [Column(TypeName = "decimal(12,3)")]
        public decimal PercentDepth { get; set; }

        [Display(Name = "Metal Loss Length (mm)")]
        [Column(TypeName = "decimal(12,3)")]
        public decimal MetalLossLength { get; set; }

        [Display(Name = "Width (mm)")]
        [Column(TypeName = "decimal(12,4)")]
        public decimal MinActualThickness { get; set; }

        [Display(Name = "Absolute distance (m)")]
        [MaxLength(100)]
        public string AbsoluteDistance { get; set; }
        #endregion


        #region ConsequenceOfFailure
        [MaxLength(500)]
        [Column(TypeName = "TEXT")]
        public string People { get;set;}

        [MaxLength(500)]
        [Column(TypeName = "TEXT")]
        public string Asset_Production { get; set; }
        [MaxLength(500)]
        [Column(TypeName = "TEXT")]
        public string Environment { get; set; }
        [MaxLength(500)]
        [Column(TypeName = "TEXT")]
        public string Reputation { get; set; }

        [MaxLength(500)]
        [Column(TypeName = "TEXT")]
        public string ConsequenceOfFailureRemarks { get; set; }
        #endregion

    }
}
