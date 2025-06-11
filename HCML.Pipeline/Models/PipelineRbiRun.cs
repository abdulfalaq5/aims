using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using HCML.Proto.Base;

namespace HCML.Pipeline.Models
{
    public class PipelineRbiRun : IAudited
    {
        [Key]
        public int ID { get; set; }

        [MaxLength(250)]
        public string Title { get; set; }

        public DateTime? CreatedOn { get; set; }
        public string CreatedBy { get; set; }
        public DateTime? ModifiedOn { get; set; }
        public string ModifiedBy { get; set; }

        [Required]
        [Column(TypeName ="TEXT")]
        public string Remarks { get; set; }

        public ICollection<PipelineRbiRunItem> PipelineRbiRunItems { get; set; }


        public int PipelineMethodologyId { get; set; }
        public PipelineMethodology PipelineMethodology { get; set; }
        public string FFS_Summary { get; set; }
    }
    public class PipelineRbiRunItem
    {
        /// <summary>
        /// Primary Key Pipeline_RbiRunItems
        /// </summary>
        [Key]
        public int ID { get; set; }
        public int PipelineID { get; set; }
        public Pipeline Pipeline { get; set; }

        public int PipelineRbiRunID { get; set; }
        public PipelineRbiRun PipelineRbiRun { get;set;}

        public ICollection<PipelineRbiRunData> PipelineRbiRunDatas { get; set; }
        public List<PipelineRbiRunInspectionDetail> InspectionDataDetails { get; set; }  = new List<PipelineRbiRunInspectionDetail>();
        
        [MaxLength(150)]
        public string RiskProfile { get; set; }
        public bool IsActive {get;set;}
    }
    public class PipelineRbiRunData
    {
        [Key]
        public int ID { get; set; }
        public int PipelineRbiRunItemID { get; set; }
        public PipelineRbiRunItem PipelineRbiRunItem { get; set; }

        [MaxLength(250)]
        public string InspectionMethod { get; set; }


        [MaxLength(50)]
        public string InspectionScope { get; set; }

        public int? Interval { get; set; }
        [MaxLength(100)]
        public string TimeUnit { get; set; }

    }
    
    public class PipelineRbiRunInspectionDetail
    {
        /// <summary>
        /// Primary Key Pipeline_RbiRunInspectionDetails
        /// </summary>
        public int ID { get; set; }
        public int PipelineRbiRunItemID { get; set; }
        public PipelineRbiRunItem PipelineRbiRunItem { get; set; }

        public int Year { get; set; }
        [MaxLength(200)]
        public string Month { get; set; }
        public DateTime NextInspectionTime { get; set; }

        [MaxLength(200)]
        public string InspectionScope { get; set; }
        [MaxLength(200)]
        public string InspectionMethod { get; set; }
        
        public bool Inspected { get; set; }

    }
}
