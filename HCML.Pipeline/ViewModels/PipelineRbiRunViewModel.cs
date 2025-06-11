using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using HCML.Pipeline.Models;
using HCML.Proto.Base;

namespace HCML.Pipeline.ViewModels
{
    public class PipelineRbiRunViewModel : IAudited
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
        [Column(TypeName = "TEXT")]
        public string Remarks { get; set; }="-";

        public ICollection<PipelineRbiRunItemViewModel> PipelineRbiRunItems { get; set; }


        public int PipelineMethodologyId { get; set; }
        public PipelineMethodologyViewModel PipelineMethodology { get; set; }


        public int PipelineId { get; set; }
        public PipelineViewModel Pipeline { get; set; }

        //[Key]
        //public int ID { get; set; }
        //[MaxLength(250)]
        //public string Title { get; set; }
        //public DateTime? CreatedOn { get; set; }
        //public string CreatedBy { get; set; }
        //public DateTime? ModifiedOn { get; set; }
        //public string ModifiedBy { get; set; }
        //[Required]
        //[Column(TypeName = "TEXT")]
        //public string Remarks { get; set; }
        //public ICollection<PipelineRbiRunItem> PipelineRbiRunItems { get; set; }
        //public int PipelineMethodologyId { get; set; }
        //public PipelineMethodology PipelineMethodology { get; set; }
    }

    public class PipelineRbiRunListViewModel
    {
        public int ID { get; set; }
        public string Title { get; set; }
        public string CreatedBy { get; set; }
        public string PipelineName { get; set; }
        public string FFS_Summary { get; set; }
    }


    public class PipelineRbiRunItemViewModel
    {
        [Key]
        public int ID { get; set; }
        public int PipelineID { get; set; }
        public PipelineViewModel Pipeline { get; set; }
        public int PipelineRbiRunID { get; set; }
        public PipelineRbiRunViewModel PipelineRbiRun { get; set; }
        public IList<PipelineRbiRunDataViewModel> PipelineRbiRunDatas { get; set; }
        
        public List<PipelineRbiRunInspectionDetailViewModel> InspectionDataDetails { get; set; } = new List<PipelineRbiRunInspectionDetailViewModel>();

        public string RiskProfile { get; set; }
        public bool IsActive{get;set;}
        public string InspectionIntervalLevel{
            get{
                if(PipelineRbiRunDatas is null )
                    return string.Empty;
                else if(PipelineRbiRunDatas.Count ==0)    
                    return string.Empty;

                StringBuilder result =new StringBuilder();
                foreach(var item in PipelineRbiRunDatas){
                    result.Append($"{item.InspectionMethod} - {item.InspectionScope} - {item.Interval} - {item.TimeUnit}\n");
                }
                return result.ToString();
            }
        }
    }
    public class PipelineRbiRunDataViewModel
    {
        [Key]
        public int ID { get; set; }
        public int PipelineRbiRunItemID { get; set; }
        public PipelineRbiRunItemViewModel PipelineRbiRunItem { get; set; }

        [MaxLength(250)]
        public string InspectionMethod { get; set; }


        [MaxLength(50)]
        public string InspectionScope { get; set; }

        public int? Interval { get; set; }
        [MaxLength(100)]
        public string TimeUnit { get; set; }

        public bool Inspected { get; set; }

    }

    public class PipelineRbiSummaryViewModel
    {
        public PipelineRbiSummaryViewModel(string pipelineName, int pipelineId, string riskProfile)
        {
            RiskProfile = riskProfile;
            PipelineName = pipelineName;
            PipelineId = pipelineId;
        }
        public PipelineRbiSummaryViewModel(string pipelineName, int pipelineId,  string nextInspectionPlan, 
            string nextInspectionDate, string riskProfile, string nextInspectionInterval)
        {
            PipelineName = pipelineName;
            PipelineId = pipelineId;
            NextInspectionPlan = nextInspectionPlan;
            NextInspectionDate = nextInspectionDate;
            RiskProfile = riskProfile;
            NextInspectionInterval = nextInspectionInterval;
        }
        public PipelineRbiSummaryViewModel(string pipelineName, int pipelineId,  string nextInspectionPlan, 
            string nextInspectionDate, string riskProfile, int runItemId, int lastInspectionYear)
        {
            PipelineName = pipelineName;
            PipelineId = pipelineId;
            NextInspectionPlan = nextInspectionPlan;
            NextInspectionDate = nextInspectionDate;
            RiskProfile = riskProfile;
            RunItemId = runItemId;
            LastInspectionYear = lastInspectionYear;

        }
        [Display(Name = "Name ")]
        public string PipelineName { get; set; }
        public int PipelineId { get; set; }
        public int RunItemId { get; set; }

        public int LastInspectionYear { get;set;}
        
        
        [Display(Name = "Next Inspection ")]
        public string NextInspectionPlan { get; set; }
        [Display(Name = "Next Inspection Date")]
        public string NextInspectionDate { get; set; }
        [Display(Name = "Risk Profile ")]
        public string RiskProfile { get; set; } 
        [Display(Name = "Inspection Interval")]
        public string NextInspectionInterval { get; set; }
        
        public List<PipelineInspectionSummary> InspectionDataDetails { get; set; }  = new List<PipelineInspectionSummary>();
    }

    public class PipelineInspectionSummary
    {
        public PipelineInspectionSummary(string inspectionInterval, string scope,string timeunit)
        {
            InspectionInterval = inspectionInterval;
            Scope = scope;
            TimeUnit= timeunit;
        }

        public string InspectionInterval { get; set; }
        public string TimeUnit { get;set;}
        public string Scope { get; set; }

    }
    public class PipelineRbiRunInspectionDetailViewModel
    {
        // public PipelineRbiRunInspectionDetailViewModel(int pipelineRbiRunItemId, PipelineRbiRunItemViewModel pipelineRbiRunItem, int year, DateTime inspectionTime, string month, string inspectionScope, string inspectionMethod, bool inspected)
        // {
        //     PipelineRbiRunItemID = pipelineRbiRunItemId;
        //     PipelineRbiRunItem = pipelineRbiRunItem;
        //     Year = year;
        //     InspectionTime = inspectionTime;
        //     Month = month;
        //     InspectionScope = inspectionScope;
        //     InspectionMethod = inspectionMethod;
        //     Inspected = inspected;
        // }

        public int ID { get; set; }
        public int PipelineRbiRunItemID { get; set; }
        public PipelineRbiRunItemViewModel PipelineRbiRunItem { get; set; }

        public int Year { get; set; }
        public DateTime NextInspectionTime { get; set; }

        public string Month { get; set; }
        public string InspectionScope { get; set; }
        public string InspectionMethod { get; set; }
        public bool Inspected { get; set; }

    }
}
