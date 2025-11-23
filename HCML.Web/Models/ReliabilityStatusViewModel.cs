namespace HCML.Web.Models;

    public class WorkOrderViewModel
    {
        public int Id { get; set; }
        public string OrderNumber { get; set; } = string.Empty;
        public string OrderDescription { get; set; } = string.Empty;
        public string FunctionalLocation { get; set; } = string.Empty;
        public string FlocDescription { get; set; } = string.Empty;
        public string WorkCenter { get; set; } = string.Empty;
        public string Priority { get; set; } = string.Empty;
        public string PmActType { get; set; } = string.Empty;
        public string ActivityCode { get; set; } = string.Empty;
        public string ActivityText { get; set; } = string.Empty;
        public string ActualStartDateTime { get; set; } = string.Empty;
        public string ActualFinishDateTime { get; set; } = string.Empty;
        public string SystemStatus { get; set; } = string.Empty;
        public string UserStatus { get; set; } = string.Empty;
        // Field baru untuk format CSV V2
        public string FailureMode { get; set; } = string.Empty;
        public string FailureModeDesc { get; set; } = string.Empty;
        public string FailureDetail { get; set; } = string.Empty;
        public string FailureDetailDesc { get; set; } = string.Empty;
        public string FailureCause { get; set; } = string.Empty;
        public string FailureCauseDesc { get; set; } = string.Empty;
        public string AssetClass { get; set; } = string.Empty;
        public string AssetReplacedRepair { get; set; } = string.Empty;
    }

public class ReliabilityStatusKPIData
{
    public int TotalPM { get; set; }
    public int TotalCM { get; set; }
    public int OpenCM { get; set; }
    public int ClosedCM { get; set; }
}

public class ReliabilityStatusChartData
{
    public List<string> DistributionLabels { get; set; } = new();
    public List<int> DistributionData { get; set; } = new();
    public List<string> TrendLabels { get; set; } = new();
    public List<int> TrendData { get; set; } = new();
}

