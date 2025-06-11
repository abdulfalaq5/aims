using System.ComponentModel.DataAnnotations;
using HCML.Pipeline.Models;

namespace HCML.Pipeline.ViewModels
{
    public class PipelineSectionDataViewModel
    {
        public int PipelineSectionID { get; set; }
        public int PipelineId { get; set; }

        [MaxLength(100)]
        public string PipelineType { get; set; }
        [MaxLength(500)]
        [Required]
        [Display(Name = "Segment")]
        public string Section { get; set; }

        // public bool Piggable { get; set; }

        [Display(Name = "Nominal Thickness (inch)")]
        [DisplayFormat(DataFormatString = "{0:N3}", ApplyFormatInEditMode = true)]
        public decimal NominalThickness { get; set; }

        [Display(Name = "Inspection Year")]
        public int InspectionYear { get; set; }

        [Display(Name = "Design Factor")]
        //[Column(TypeName = "decimal(12,3)")]
        public decimal DesignFactor { get; set; }


        [Display(Name = "Length (m)")]
        public decimal Length { get; set; }



        // [Display(Name = "Hydrotest Pressure (Psig)")]
        // public decimal HydrotestPressure { get; set; }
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
        #region CorrosionPrevention
        [Display(Name = "Corrosion Allowance (Inch)")]
        [DisplayFormat(DataFormatString = "{0:N3}", ApplyFormatInEditMode = true)]
        public decimal CorrosionAllowance { get; set; }
        [Display(Name = "Cathodic Protection System")]
        [MaxLength(500)]
        public string CathodicProtectionSystem { get; set; }
        [Display(Name = "External Coating Type")]
        [MaxLength(500)]
        public string ExternalCoatingType { get; set; }

        [Display(Name = "External Coating Thickness (Inch)")]
        [DisplayFormat(DataFormatString = "{0:N4}", ApplyFormatInEditMode = true)]
        public decimal ExternalCoatingThickness { get; set; }

        [Display(Name = "Concrete Coating Thickness (Inch)")]
        [DisplayFormat(DataFormatString = "{0:N4}", ApplyFormatInEditMode = true)]
        public decimal ConcreteCoatingThickness { get; set; }

        [Display(Name = "Internal Coating Type")]
        [MaxLength(500)]
        public string InternalCoatingType { get; set; }

        [Display(Name = "Internal Coating Thickness (Inch)")]
        [DisplayFormat(DataFormatString = "{0:N3}", ApplyFormatInEditMode = true)]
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
        public decimal DepthOfCover { get; set; }


        #endregion


    }


}
