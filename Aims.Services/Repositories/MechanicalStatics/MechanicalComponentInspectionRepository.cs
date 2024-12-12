using Aims.Application.Services.Contracts;
using Aims.DataPersistence;
using AutoMapper;
using HCML.Mechanical.Models;
using HCML.Mechanical.ViewModels;

namespace Aims.Application.Repositories.MechanicalStatics
{
    public class MechanicalComponentInspectionRepository : GenericRepository<MechanicalComponentInspection>, IEncapsulatedRepository<MechanicalComponentInspectionViewModel>
    {
        private readonly IMechanicalStaticRepository mechanicalStatic;
        public MechanicalComponentInspectionRepository(AimsDb dbcontext,IMechanicalStaticRepository mechanicalStaticRepository, IMapper mapper) : base(dbcontext, mapper)
        {
            mechanicalStatic = mechanicalStaticRepository;
        }

        public MechanicalComponentInspectionViewModel GetData(int id)
        {
            var data = GetById(id);
            var model = new MechanicalComponentInspectionViewModel();
            Mapper.Map(data,model);
            return model;
        }

        public int SetActive(int id)
        {
            var data = GetById(id);
            var components= Get(d=> d.StaticComponentID==data.StaticComponentID).ToList();
            foreach (var item in components)
            {
                item.IsActive=false;
                Update(item);
            }
            data.IsActive=true;
            Update(data);
            
            // Update Inspection
            MechanicalComponentInspectionViewModel model = new MechanicalComponentInspectionViewModel();
            Mapper.Map(data, model);

            //// Waiting Confirmation for updating inspection
            mechanicalStatic.UpdateInspection(model);
            
            int res =Context.SaveChanges();
            return res;
        }

        public int Create(MechanicalComponentInspectionViewModel model)
        {
            var data = new MechanicalComponentInspection();
            Mapper.Map(model, data);
            Insert(data);
            int res = Context.SaveChanges();
            return res;
        }

        public IEnumerable<SimpleMechanicalComponentInspectionViewModel> GetByComponentId(int componentid)
        {
            var data = (from a in Context.ME_ComponentInspections
                       where a.StaticComponentID == componentid
                       select new SimpleMechanicalComponentInspectionViewModel { ID=a.ID,
                       InternalThinningInspectionDate = a.InternalThinningInspectionDate,
                       StaticComponentID=a.StaticComponentID, IsActive=a.IsActive, InspectionYear=a.InspectionYear  }).ToList();
            return data;
        }

        public int Edit(MechanicalComponentInspectionViewModel model)
        {
            var data = GetById(model.ID);
            data.InspectionYear = model.InspectionYear??0;
            data.IsActive = model.IsActive;
            
            data.InternalThinningInspectionDate = model.InternalThinningInspectionDate.Value;
            data.InternalThinningInspectionEffectiveness = model.InternalThinningInspectionEffectiveness;
            data.InternalThinningMeasuredThickness = model.InternalThinningMeasuredThickness;
            data.InternalThinningNumberOfInspection = model.InternalThinningNumberOfInspection;
            data.InternalThinningCrMethod = model.InternalThinningCrMethod;

            data.CrackingInspectionEffectiveness=model.CrackingInspectionEffectiveness;
            data.CrackingLastInspectionDate=model.CrackingLastInspectionDate;
            data.CrackingNoOfInspection= model.CrackingNoOfInspection;

            data.ExternalThinningPaintingCondition = model.ExternalThinningPaintingCondition;
            data.ExternalThinningCrMethod = model.ExternalThinningCrMethod;
            data.ExternalThinningInsulationCondition = model.ExternalThinningInsulationCondition;
            data.ExternalThinningMeasuredExternalCr = model.ExternalThinningMeasuredExternalCr;
            // data.ExternalThinningEstimatedExternalCr = model.ExternalThinningEstimatedExternalCr;
            data.ExternalThinningNoOfInspection = model.ExternalThinningNoOfInspection;
            data.ExternalThinningInspectionEffectiveness = model.ExternalThinningInspectionEffectiveness;

            data.PipeSupportQuality = model.PipeSupportQuality;
            
            data.ModifiedBy = model.ModifiedBy;
            data.ModifiedOn = model.ModifiedOn;

            Update(data);
            int res = Context.SaveChanges();
            return res;
        }

        public int Remove(int id)
        {
            Delete(id);
            int res = Context.SaveChanges();
            return res;
        }
    }
}