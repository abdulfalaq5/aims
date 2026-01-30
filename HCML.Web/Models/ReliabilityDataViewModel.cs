namespace HCML.Web.Models;

public class ReliabilitySummaryViewModel
{
    public string FunctionalLocation { get; set; } = string.Empty;
    public string FunctLocDescrip { get; set; } = string.Empty;
    public string MainWorkCenter { get; set; } = string.Empty;
    public string AssetClass { get; set; } = string.Empty;
    public decimal? Mtbf { get; set; } = 0;
    public decimal? Mttr { get; set; } = 0;
    public string FailureDesc { get; set; } = "-";
    public string FailureDetailDesc { get; set; } = "-";
    public string FailureCauseDesc { get; set; } = "-";
    public string AssetReplace { get; set; } = "-";
}

public class ReliabilityDataDetailViewModel
{
    public int? Id { get; set; }
    public string FuncLoc { get; set; } = string.Empty;
    public string FuncLocDesc { get; set; } = string.Empty;
    public string AssetClass { get; set; } = string.Empty;
    public int? InstalledYear { get; set; }
    public string Criticality { get; set; } = string.Empty;
    public string FailureMode { get; set; } = string.Empty;
    public string FailureCause { get; set; } = string.Empty;
    public int? NoOfFailure { get; set; } = 0;
    public decimal? MttfOreda { get; set; }
    public decimal? MttrOreda { get; set; }
    public decimal? Mtbf { get; set; } = 0;
    public decimal? Mttr { get; set; } = 0;
    public string Risk { get; set; } = string.Empty;
}

public class FailureModeOption
{
    public string Code { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
}

