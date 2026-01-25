using System.Linq.Expressions;
using HCML.Structure.Models;
using HCML.Structure.ViewModels;

namespace Aims.Application.Repositories.Platforms;

public interface IAnomalyRegisterRepository
{
    int Create(AnomalyRegisterDto anomalyRegister);
    int Edit(AnomalyRegisterDto anomalyRegister);
    IEnumerable<AnomalyRegister> GetByPlatformId(int platformid);
    List<AnomalyRegisterDto> GetOutStanding();
    int GetTotalByDate(DateTime currentMonthStartDate, DateTime currentMonthEndDate);
    int GetTotalOpen();
    IEnumerable<AnomalyRegisterDto> SearchByDate(DateTime currentMonthStartDate, DateTime currentMonthEndDate);

    string ConnectionString { get; }

    void Delete(object id);
    void Delete(AnomalyRegister entityToDelete);
    IEnumerable<AnomalyRegister> Get(Expression<Func<AnomalyRegister, bool>>? filter = null, Func<IQueryable<AnomalyRegister>, IOrderedQueryable<AnomalyRegister>>? orderBy = null, string includeProperties = "");
    AnomalyRegister GetById(object id);
    Task<AnomalyRegister> GetByIdAsync(int? id);
    void Insert(AnomalyRegister entity);
    void Insert(AnomalyRegister[] entity);
    void Update(AnomalyRegister entityToUpdate);
    DataTableResponse<AnomalyRegisterDto> SearchByDate(DataTableRequest request, DateTime dtstart, DateTime dtend);
}