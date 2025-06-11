using System.ComponentModel.DataAnnotations;

namespace HCML.Mechanical.ViewModels;

public class MechanicalComponentListItem : MechanicalComponentCreateViewModel
{
    public string Area { get; set; }
    // public int? AreaID { get; set; }
    // public string SiteName { get; set; }
    // public string FacilityName { get; set; }
    // public string SystemID { get; set; }
    // public string PipingID { get; set; }
    // public string PipingTagNo { get; set; }
    public decimal DesignPressure { get; set; }
    public decimal DesignTemperature { get; set; }
    public string MaterialSpec { get; set; }
    public decimal FurnishedThickness { get; set; }
    public string ComponentCategory { get; set; }
    public string ComponentType { get; set; }
    // public int StaticComponentID { get; set; }
    [Display(Name = "Risk Ranking at Plan Date")]
    public string RiskRankingPlanDate { get; set; }
    [Display(Name = "Risk Ranking at Plan Date With Inspection")]
    public string RiskRankingPlanDateWithInspection { get; set; }
    [Display(Name = "Risk Ranking at RBI Date")]
    public string RiskRankingRbiDate { get; set; }
    [Display(Name = "Measured Thickness (inch)")]
    public decimal Internal_Thinning_MeasuredThickness { get; set; }
    [Display(Name = "FSS Summary")]
    public string FSS_Summary { get; set; }

}