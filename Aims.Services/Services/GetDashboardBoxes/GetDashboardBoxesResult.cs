namespace Aims.Application.Services.GetDashboardBoxes;

public class GetDashboardBoxesResult
{
    public GetDashboardBoxesResult(int integrityStatus, int anomalies, int wellIntegrity)
    {
        IntegrityStatus = integrityStatus;
        Anomalies = anomalies;
        WellIntegrity = wellIntegrity;
    }
    public void SetIntegrituStatuses(int open, int inprogress, int closed)
    {
        if (IntegrityStatus != 0)
        {
            //IntegrityStatusClosed = (100) * (decimal)closed / (decimal)IntegrityStatus;
            //IntegrityStatusOpen = (100) * (decimal)open / (decimal)IntegrityStatus;
            //IntegrityStatusInProgress = (100) * (decimal)inprogress / (decimal)IntegrityStatus;

            IntegrityStatusClosed = closed;
            IntegrityStatusOpen = open;
            IntegrityStatusInProgress = inprogress;
        }

    }
    public int WellIntegrity { get; private set; }

    public int Anomalies { get; private set; }

    public int IntegrityStatus { get; private set; }

    public decimal IntegrityStatusOpen { get; private set; }
    public decimal IntegrityStatusInProgress { get; private set; }
    public decimal IntegrityStatusClosed { get; private set; }

}