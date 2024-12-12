using System.ComponentModel.DataAnnotations;
using HCML.Proto;

namespace HCML.Web.Models;

public class SummaryDashboardViewModel
{
    public SummaryDashboardViewModel()
    {

    }
    public SummaryDashboardViewModel(string nextInspectionPlan, string nextInspectionDate, RiskRanking riskProfile)
    {
        NextInspectionPlan = nextInspectionPlan;
        NextInspectionDate = nextInspectionDate;
        RiskProfile = riskProfile;
    }
    [Display(Name = "Inspection Plan")]
    public string NextInspectionPlan { get; set; }
    [Display(Name = "Next Inspection Date")]
    public string NextInspectionDate { get; set; }
    [Display(Name = "Risk ")]
    public RiskRanking RiskProfile { get; set; }
}