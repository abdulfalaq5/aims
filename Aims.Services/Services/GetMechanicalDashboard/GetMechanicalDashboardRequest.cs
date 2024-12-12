using HCML.Proto;
using MediatR;

namespace Aims.Application.Services.GetMechanicalDashboard;

public class GetMechanicalDashboardRequest : IRequest<GetMechanicalDashboardResult>
{
    private readonly string _rank;
    private readonly string _type;
    public string Rank
    {
        get { return _rank; }
    }

    public string _Type
    {
        get { return _type; }
    }

    public GetMechanicalDashboardRequest(RiskRanking rank,string type)
    {
        _rank = rank.Rank;
        _type= type;
    }
}