using HCML.Utility;
using MediatR;

namespace Aims.Application.Services.GetDashboardBoxes;

public class GetDashboardBoxesRequest : IRequest<GetDashboardBoxesResult>
{
    public GetDashboardBoxesRequest()
    {
        CurrentMonthEndDate = DateTimeUtil.CurrentMonthEndDate;
        CurrentMonthStartDate=DateTimeUtil.CurrentMonthStartDate;
    }
    public DateTime CurrentMonthStartDate { get; private set; }
    public DateTime CurrentMonthEndDate { get;private set; }
}