using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using HCML.Proto.Base;

namespace HCML.Pipeline.Models
{
    public class PipelineMethodology : IAudited{
        [Key]
        public int ID { get; set; }

        [MaxLength(250)]
        [Required]
        public string MethodologyName         { get; set; }

         public DateTime? CreatedOn { get ; set ; }
        public string CreatedBy { get ; set ; }
        public DateTime? ModifiedOn { get ; set ; }
        public string ModifiedBy { get ; set ; }

        public ICollection<PipelineRbiRun> PipelineRbiRuns { get; set; }

        public ICollection<PipelineMethodologyInspection> MethodologyInspections { get;set;}
    }

    public class PipelineMethodologyInspection
    {
        [Key]
        public int ID { get;set;}

        public int PipelineMethodologyId { get; set; }

        public PipelineMethodology PipelineMethodology { get; set; }

        [MaxLength(250)]
        public string InspectionMethod { get;set;}


        [MaxLength(50)]
        public string InspectionScope { get; set; }

        public ICollection<PipelineMethodologyInspectionInterval> PipelineMethodologyInspectionIntervals { get; set; }


    }
    public class PipelineMethodologyInspectionInterval
    {
        [Key]
        public int ID { get; set; }
        
        public int PipelineMethodologyInspectionId { get; set; }
        public PipelineMethodologyInspection PipelineMethodologyInspection { get; set; }

        [MaxLength(100)]
        public string MaximumRisk { get;set;}

        //public int NumOfYears { get;set;}

        public int? Interval { get; set; }

        [MaxLength(100)]
        public string TimeUnit { get;set;}

    }
}
