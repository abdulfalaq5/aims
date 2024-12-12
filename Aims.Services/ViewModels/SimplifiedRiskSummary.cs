namespace Aims.Application.ViewModels;

public sealed class SimplifiedRiskSummary
{
    public SimplifiedRiskSummary(string rank, int totalAssetRbiDate)
    {
        if (string.IsNullOrEmpty(rank))
            Rank = "L";
        else
            Rank = rank;
        TotalAssetRbiDate = totalAssetRbiDate;
    }

    public SimplifiedRiskSummary(string rank, int totalAssetRbiDate, int totalAssetPlanDate, int totalAssetPlanDateWithInspection)
    {
        if (string.IsNullOrEmpty(rank))
            Rank = "L";
        else
            Rank = rank;
        TotalAssetRbiDate = totalAssetRbiDate;
        TotalAssetPlanDate = totalAssetPlanDate;
        TotalAssetPlanDateWithInspection = totalAssetPlanDateWithInspection;
    }

    public string Rank { get; set; }
    public int TotalAssetRbiDate { get; set; }
    public int TotalAssetPlanDate { get; set; }
    public int TotalAssetPlanDateWithInspection { get; set; }

}