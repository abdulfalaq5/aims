using System.ComponentModel.DataAnnotations;
using HCML.Proto;
using HCML.Structure.ViewModels;

namespace HCML.Web.Models;

public class CraneSummaryDashboardViewModel : SummaryDashboardViewModel
{
    public CraneSummaryDashboardViewModel()
    {

    }
    public CraneSummaryDashboardViewModel(string craneItemNo, int craneId,
        string nextInspectionPlan, string nextInspectionDate, RiskRanking riskProfile) : base(nextInspectionPlan, nextInspectionDate, riskProfile)
    {
        ItemNo = craneItemNo;
        CraneId = craneId;
    }
    [Display(Name = "Asset ")]
    public string ItemNo { get; set; }
    public int CraneId { get; set; }
    [Display(Name = "Platform")]
    public string PlatformName { get; set; }

    public List<CraneInspectionSummary> InspectionDataDetails { get; set; } = new List<CraneInspectionSummary>();

}