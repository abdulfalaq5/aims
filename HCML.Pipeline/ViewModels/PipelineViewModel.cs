using HCML.Proto;
using System;
using System.ComponentModel.DataAnnotations;
using System.Linq;

namespace HCML.Pipeline.ViewModels
{
    public class PipelineViewModel
    {
        [Key]
        public int PipelineId { get; set; }

        [Display(Name = "Field ")]
        public int AreaID { get; set; }
        public int? EquipmentId { get; set; }


        public string AreaName { get; set; }

        [MaxLength(500)]
        [Required]
        public string PipelineName { get; set; }

        [MaxLength(150)]
        [Required]
        public string FuncLoc { get; set; }

        [MaxLength(500)]
        [Display(Name = "Service")]
        [Required]
        public string ServiceName { get; set; }


        [Display(Name = "Design Code")]
        [MaxLength(500)]
        [Required]
        public string DesignCode { get; set; }


        [Display(Name = "Length (m)")]
        public decimal Length { get; set; }

        [Display(Name = "Design Life (Year)")]
        public int DesignLife { get; set; }

        [Display(Name = "Year Build (Year)")]
        public int YearBuild { get; set; }

        [Display(Name = "Last Inspection (Year)")]
        public int LastInspectionYear { get; set; }

        //[Display(Name = "Inspection Year")]
        //public int InspectionYear { get; set; }

        [Display(Name = "Material Grade")]
        [MaxLength(500)]
        [Required]
        public string MaterialGrade { get; set; }

        [Display(Name = "SMYS (Psi)")]
        public decimal SMYS { get; set; }

        [Display(Name = "Outside Diameter (inch)")]
        public decimal OutsideDiameter { get; set; }
        //[Display(Name = "Nominal Thickness (inch)")]
        //public decimal NominalThickness { get; set; }

        [Display(Name = "Design Pressure (Psig)")]
        public decimal DesignPressure { get; set; }
        [Display(Name = "Design Temperature (F)")]
        public decimal DesignTemperature { get; set; }
        //[Display(Name = "Design Factor")]
        //public decimal DesignFactor { get; set; }
        [Display(Name = "Max. Allowable Operating Pressure / MAOP (Psig)")]
        public decimal MAOP { get; set; }

        #region ConsequenceOfFailure
        [MaxLength(500)]
        public string People { get; set; }

        [MaxLength(500)]
        public string Asset_Production { get; set; }
        [MaxLength(500)]
        public string Environment { get; set; }
        [MaxLength(500)]
        public string Reputation { get; set; }

        [MaxLength(500)]
        public string ConsequenceOfFailureRemarks { get; set; }


        #endregion

        private PipelineSectionViewModel[] pipelineSections;
        public PipelineSectionViewModel[] PipeSections
        {
            get
            {
                return pipelineSections;;
            }
            set
            {
                pipelineSections = value;
                Array.Sort(pipelineSections, new PipeSectionComparer());
            }
        }

        public Matrix MaximumRisk
        {
            get
            {
                if(pipelineSections==null)
                    return Matrix.Default;

                var m = pipelineSections.Select(d => d.RbiAssesment.GetRiskLevel);
                if(m!=null)
                    m = m.ToArray();
                else 
                    return Matrix.Default;
                // Array.Sort(m, new MatrixComparer());
                if(m.Count()>0)
                    return m.Max();
                return Matrix.Default;

            }
        }
    }
}
