using System.ComponentModel.DataAnnotations;
using HCML.Pipeline.ViewModels;
using HCML.Proto;

namespace HCML.Web.Models;

public class PipelineSummaryDashboardViewModel : SummaryDashboardViewModel
{
    public PipelineSummaryDashboardViewModel(string nextInspectionPlan, string nextInspectionDate,
        RiskRanking riskProfile, string pipelineName, int pipelineId) : base(nextInspectionPlan, nextInspectionDate, riskProfile)
    {
        PipelineName = pipelineName;
        PipelineId = pipelineId;
    }

    [Display(Name = "Asset ")]
    public string PipelineName { get; set; }
    public int PipelineId { get; set; }

    public List<PipelineInspectionSummary> InspectionDataDetails { get; set; } = new List<PipelineInspectionSummary>();

}