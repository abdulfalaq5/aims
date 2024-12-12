using Aims.Application.ViewModels;
using HCML.Mechanical.ViewModels;
using HCML.Proto;

namespace Aims.Application.Services.Contracts
{
    public interface IRcmRepository
    {
        IEnumerable<SimplifiedRiskSummary> RcmSummary();
        IEnumerable<RCMAssetViewModel> Get();
        int Create(RCMAssetViewModel viewModel);
        IEnumerable<RCMAssetViewModel> GetByAreaId(int areaId);
        IEnumerable<RCMAssetViewModel> GetByRank(RiskRanking rank);
        RCMAssetViewModel GetDetails(int id);
        int Insert(List<RCMAssetViewModel> rcmAssetViewModels);
        int Remove(in int id);
        int Update(in int id, RCMAssetViewModel data);
    }
}