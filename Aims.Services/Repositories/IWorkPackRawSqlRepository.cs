using Aims.Application.ViewModels;
using HCML.Data.ViewModels;

namespace Aims.Application.Repositories;

public interface IWorkPackRawSqlRepository
{
    long InsertWorkPack(IEnumerable<WorkPackDto> asset);
    IEnumerable<WorkPackDto> Query();
    DataTableResponse<WorkPackDto> Query(int draw, int pageNumber, int pageSize, DateTime start, DateTime end,string assetType, string? sortColumn = null, string? sortDirection = null, string? searchvalue = null);
    DataTableResponse<WorkPackDto> Query(DataTableRequest req, DateTime start,DateTime end, string assetType);
    IEnumerable<WorkPackSelect2Item> SearchWpNumber(string workPackNumber);

}