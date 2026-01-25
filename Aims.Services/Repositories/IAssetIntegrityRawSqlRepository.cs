using HCML.Data.ViewModels;

namespace Aims.Application.Repositories;

public interface IAssetIntegrityRawSqlRepository
{
    DataTableResponse<AssetIntegrityStatusViewModel> Query(string field, DataTableRequest req,
        DateTime dtstart, DateTime dtend, string assetType,string strategyType,string status);
    DataTableResponse<AssetIntegrityStatusViewModel> Query( DataTableRequest req, DateTime dtstart, DateTime dtend);

    IEnumerable<AssetIntegrityStatusViewModel>? Query(string field, string wkcenter);
}