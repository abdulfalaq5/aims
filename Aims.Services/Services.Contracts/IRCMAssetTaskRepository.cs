using HCML.Mechanical.ViewModels;

namespace Aims.Application.Services.Contracts;

public interface IRCMAssetTaskRepository
{
    IEnumerable<RCMAssetMaintenanceTaskVM> GetMaintenanceTasks();
    IEnumerable<RCMAssetMaintenanceTaskVM> GetMaintenanceTasks(int rcmassetid);
    int InsertMaintenanceTask(IEnumerable<RCMAssetViewModel> assets);
    int InsertRecertificationTask(IEnumerable<RCMAssetViewModel> assets);
}