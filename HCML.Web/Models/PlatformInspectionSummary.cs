namespace HCML.Web.Models;

public class PlatformInspectionSummary
{
    public PlatformInspectionSummary(string inspectionInterval, string scope)
    {
        InspectionInterval = inspectionInterval;
        Scope = scope;
    }

    public string InspectionInterval { get; set; }
    public string Scope { get; set; }

}