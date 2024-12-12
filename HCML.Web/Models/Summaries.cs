using System.Collections.Generic;

namespace HCML.Web.Models
{
    public class Summaries
    {
        public IEnumerable<PlatformSummaryDashboardViewModel> PlatformSummary { get; set; }
        public IEnumerable<PipelineSummaryDashboardViewModel> PipelineSummary { get; set; }
        public IEnumerable<CraneSummaryDashboardViewModel> CraneSummary { get; set; }
    }
}