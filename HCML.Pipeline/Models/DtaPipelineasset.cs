using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace HCML.Pipeline.Models
{
    public partial class Pipeline
    {
        /// <summary>
        /// Primary Key Pipelines 
        /// </summary>
        [Key]
        public int PipelineId { get; set; }
        public int AreaID { get; set; }

        public int? EquipmentId { get; set; }

        
        [MaxLength(500)]
        public string PipelineName { get; set; }

        [MaxLength(150)]
        public string FuncLoc { get; set; }


        [MaxLength(500)]
        [Display(Name="Design Code")]

        public string ServiceName { get; set; }

        [Display(Name="Design Code")]
        [MaxLength(500)]
        public string DesignCode{get;set;}


        [Display(Name="Length (m)")]
        [Column(TypeName ="decimal(12,3)")]
        public decimal Length{get;set;}

        [Display(Name="Design Life (Year)")]
        public int DesignLife{get;set;}

        [Display(Name="Year Build (Year)")]
        public int YearBuild{get;set;}

        [Display(Name = "Last Inspection (Year)")]
        public int LastInspectionYear { get; set; }

        //[Display(Name = "Inspection Year")]
        //public int InspectionYear { get; set; }

        [Display(Name = "Material Grade")]
        [MaxLength(500)]
        public string MaterialGrade { get; set; }


        [Display(Name = "SMYS (Psi)")]
        [Column(TypeName = "decimal(12,3)")]
        public decimal SMYS { get; set; }

        [Display(Name = "Outside Diameter (inch)")]
        [Column(TypeName = "decimal(12,3)")]
        public decimal OutsideDiameter { get; set; }
        
        //[Display(Name="Nominal Thickness (inch)")]
        //[Column(TypeName = "decimal(12,3)")]
        //public decimal NominalThickness{get;set;}

        [Display(Name="Design Pressure (Psig)")]
        [Column(TypeName = "decimal(12,3)")]
        public decimal DesignPressure {get;set; }
        
        [Display(Name = "Design Temperature (F)")]
        [Column(TypeName = "decimal(12,3)")]
        public decimal DesignTemperature { get; set; }
        
        //[Display(Name = "Design Factor")]
        //[Column(TypeName = "decimal(12,3)")]
        //public decimal DesignFactor { get; set; }
        
        [Display(Name="Max. Allowable Operating Pressure / MAOP (Psig)")]
        [Column(TypeName = "decimal(12,3)")]
        public decimal MAOP{get;set;}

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

        public virtual List<PipelineSection> PipeSections{get;set;}

        public virtual List<PipelineRbiRunItem> PipelineRbiRuns { get; set; }


    }
}
