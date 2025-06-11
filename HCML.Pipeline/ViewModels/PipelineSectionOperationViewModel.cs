using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace HCML.Pipeline.ViewModels
{
    public class PipelineSectionOperationViewModel
    {
        // private int _inspectionYear;
        public int PipelineSectionID { get; set; }
        public int PipelineId { get; set; }

        [Display(Name = "Max. Operating Pressure (Psig)")]
        public decimal MaxOperatingPressure { get; set; }
        //public decimal SafetyFactor { get;set;}
        public PipelineViewModel Pipeline { get;set;}

        [Display(Name = "Patrol")]
        [MaxLength(500)]
        public string Patrol { get; set; }

        [Display(Name = "Public Awareness Program")]
        [MaxLength(500)]
        public string PublicAwarenessProgram { get; set; }

        [Display(Name = "External Inspection Survey")]
        [MaxLength(500)]
        public string ExternalInspection { get; set; }

        [Display(Name = "CP Survery Status")]
        [MaxLength(500)]
        public string CPSurveryStatus { get; set; }

        [Display(Name="Cathodic Protections ")]
        public virtual ICollection<PipelineCathodicProtectionViewModel> PipelineCathodicProtections { get; set; }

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
        [Required]
        [Display(Name = "Uniform Corrosion")]
        public string AtmosphericCorrosion_Susceptibility { get; set; }

        [MaxLength(100)]
        [Display(Name = "Pitting Corrosion")]
        public string PittingCorrosion_Susceptibility { get; set; }

        [MaxLength(200)]
        [Required]
        [Display(Name="Galvanic Corrosion")]
        public string GalvanicCorrosion_Susceptibility { get; set; }

        [MaxLength(200)]
        [Required]
        [Display(Name="Errosion Corrosion")]
        public string ErrosionCorrosion_Susceptibility { get; set; }

        [MaxLength(200)]
        [Required]
        [Display(Name="CO2 Corrosion")]
        public string COCorrosion_Susceptibility { get; set; }

        [MaxLength(200)]
        [Required]
        [Display(Name="H2S Corrosion")]
        public string H2SCorrosion_Susceptibility { get; set; }

        [MaxLength(200)]
        [Required]
        [Display(Name="MIC ")]
        public string MIC_Susceptibility { get; set; }

        [MaxLength(200)]
        [Display(Name="SCC / SSC ")]
        [Required]
        public string SCCSSC_Susceptibility { get; set; }

        [MaxLength(100)]
        [Display(Name="Stray Current Corrosion ")]
        public string StrayCurrentCorrosion_Susceptibility { get; set; }


        [MaxLength(100)]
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
        public string StrayCurrentCorrosion_InspectionEffectiveness { get; set; }


        [Display(Name = "Pressure Cycling")]
        [Required]
        public decimal? PressureCycling { get; set; }

        public decimal SafetyFactor
        {
            get
            {
                if (Pipeline == null)
                    return 0;
                if (MaxOperatingPressure==0)
                    return 0;

                return Math.Round(Pipeline.DesignPressure/MaxOperatingPressure,3);
            }
        }


        [Display(Name = "Cleaning Pigging")]
        [MaxLength(500)]
        public string CleaningPigging { get; set; }

        [Display(Name = "Management System")]
        public decimal HSEManagementSystem { get; set; }

        [Display(Name = "Remarks")]
        public string PipelineOperationRemarks { get; set; }


        #region rlcal

        [Display(Name ="Prediction Year")]
        public int PredictionYear { get;set;}
        [Display(Name = "% depth")]
        public decimal PercentDepth { get; set; }
        [Display(Name = "Metal Loss Length (mm)")]
        public decimal MetalLossLength { get; set; }
        [Display(Name = "Width (mm)")]
        public decimal Width { get; set; }

        [Display(Name = "Absolute distance (m)")]
        [MaxLength(100)]
        public string AbsoluteDistance { get;set;}

        [Display(Name = "Inspection Year")]
        public int InspectionYear { get; set; }

       
        public SectionRemainingLifeCalc RemainingLifeCalc { get => new SectionRemainingLifeCalc(Pipeline, this); }

        // public SectionOnBottomCalc OnBottomCalc { get => new SectionOnBottomCalc(this); }

        #endregion

    }


}
