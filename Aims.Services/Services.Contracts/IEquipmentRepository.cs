using System.Linq.Expressions;
using HCML.Data.Models;
using HCML.Data.ViewModels;

namespace Aims.Application.Services.Contracts;

public interface IEquipmentRepository
{
    EquipmentViewModel? GetById(int id);
    // Equipment GetById(object id);
    //int Insert(List<EquipmentViewModel> entity);
    void Insert(Equipment entity);
    void Insert(Equipment[] entity);
    IEnumerable<EquipmentViewModel> GetAllExcept(string funcLoc);
    IEnumerable<EquipmentViewModel> Get(string field, string wkCenter);

    IEnumerable<Equipment> Get(Expression<Func<Equipment, bool>>? filter = null,
        Func<IQueryable<Equipment>, IOrderedQueryable<Equipment>>? orderBy = null,
        string includeProperties = "");

    IEnumerable<AssetGrouping> GetMenus();
    IEnumerable<EquipmentSummaryViewModel> GetSummary(string field, string platform);
    //string ConnectionString { get; }
    //Task<Equipment> GetByIdAsync(int? id);
    void Delete(int id);
    //void Delete(Equipment entityToDelete);
    void Update(Equipment entityToUpdate);
    List<Equipment> MapEquipments(List<EquipmentViewModel> entity);
}