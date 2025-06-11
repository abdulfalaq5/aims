using HCML.Data.Models;

namespace Aims.Application.Repositories;

public interface IManHourRepository
{
    ManHour? GetData(string assetType, string inspectionScope);
    ManHour? GetData(string assetType, string assetSubType, string inspectionScope);
    IEnumerable<ManHour> Query();
}