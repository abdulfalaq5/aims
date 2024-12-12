using Aims.Application.Repositories.MechanicalStatics;
using Aims.Application.Services.Contracts;
using HCML.Mechanical.ViewModels;
using MathNet.Numerics.Distributions;
using MediatR;

namespace Aims.Application.Services.GetMechanicalDashboard;

public class GetMechanicalDashboardHandler : IRequestHandler<GetMechanicalDashboardRequest, GetMechanicalDashboardResult>
{
    private readonly IMechanicalStaticRepository _mechanicalStaticRepository;

    public GetMechanicalDashboardHandler(IMechanicalStaticRepository mechanicalStaticRepository)
    {
        _mechanicalStaticRepository = mechanicalStaticRepository;
    }
    public Task<GetMechanicalDashboardResult> Handle(GetMechanicalDashboardRequest request, CancellationToken cancellationToken)
    {
        var data = _mechanicalStaticRepository.GetByRank(request.Rank,request._Type);
      
        var result = new GetMechanicalDashboardResult(data);
        return Task.FromResult(result);
    }
}