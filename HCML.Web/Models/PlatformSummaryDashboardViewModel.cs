using System.ComponentModel.DataAnnotations;
using HCML.Proto;

namespace HCML.Web.Models;

public class PlatformSummaryDashboardViewModel : SummaryDashboardViewModel
{

    public PlatformSummaryDashboardViewModel(string nextInspectionPlan, string nextInspectionDate, RiskRanking riskProfile, string platformName, string areaName, int platformId) : base(nextInspectionPlan, nextInspectionDate, riskProfile)
    {
        PlatformName = platformName;
        PlatformId = platformId;
        AreaName = areaName;
    }

    private string _platformName;
    [Display(Name = "Asset ")]
    public string PlatformName { get => $"{AreaName}-{_platformName}"; set => _platformName = value; }

    public string AreaName { get; }

    public int PlatformId { get; set; }
    public List<PlatformInspectionSummary> InspectionDataDetails { get; set; } = new List<PlatformInspectionSummary>();

}