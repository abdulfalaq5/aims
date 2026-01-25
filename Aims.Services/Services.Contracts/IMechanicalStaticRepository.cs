using System.Linq.Expressions;
using Aims.Application.ViewModels;
using HCML.Mechanical.Calculator;
using HCML.Mechanical.Models;
using HCML.Mechanical.ViewModels;

namespace Aims.Application.Services.Contracts;

public interface IMechanicalStaticRepository
{
    IEnumerable<SimplifiedRiskSummary> MechanicalStaticSummary();

    IEnumerable<ActiveMechanicalComponentViewModel> GetActiveComponent();
    MechanicalComponentViewModel GetByEquipmentId(int? equipmentId);
    IEnumerable<MechanicalComponentListItem> GetByAreaId(int areaId, string[] categories);
    IEnumerable<MechanicalComponentViewModel> GetByAreaId(int areaId);
    IEnumerable<MechanicalComponentViewModel> Get();
    IEnumerable<MechanicalComponentListItem> GetIndexData(int areaid=0);
    IEnumerable<MechanicalComponentListItem> GetIndexDataCom(int areaid);
    IEnumerable<MechanicalComponentListItem> GetIndexDataCategory(string[] categories, int areaid = 0);
    IEnumerable<MechanicalComponentViewModel> Get(int[] componentIds);
    IEnumerable<FluidHMBDataViewModel> GetFluidHmbData();
    // IEnumerable<HCFluidPropertiesViewModel> GetFluidProperties();
    IEnumerable<MechanicalComponent> Get(
        Expression<Func<MechanicalComponent, bool>>? filter = null,
        Func<IQueryable<MechanicalComponent>, IOrderedQueryable<MechanicalComponent>>? orderBy = null,
        string includeProperties = "");

    MechanicalComponentViewModel GetFluidData(MechanicalComponentViewModel model);

    MechanicalComponentViewModel GetInspections(MechanicalComponentViewModel model,
        IEnumerable<MechanicalComponentInspectionViewModel> inspectionviewmodel);

    MechanicalComponentViewModel GetData(int staticComponentId);
    int CreateComponent(MechanicalComponent data);
    int UpdateInspection(MechanicalComponentInspectionViewModel inspectionViewModel);
    int Create(MechanicalComponentViewModel mechanicalComponent);
    int Edit(MechanicalComponentViewModel mechanicalComponent);
    int Remove(int id);
    Dictionary<InspectionAssessmentCalculation, MechanicalComponentViewModel> InspectionAssessment();
    MechanicalComponent? GetById(int id);
    List<MechanicalComponentListItem> GetByRank(string rank,string type);
    void Update(MechanicalComponent data);
    int Update(MechanicalComponentViewModel[] data);
    void UpdateFssSummary(int staticComponentId, string fssSummary);
}