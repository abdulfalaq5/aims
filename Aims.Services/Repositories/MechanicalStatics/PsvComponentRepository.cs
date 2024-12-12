using Aims.Application.Services.Contracts;
using Aims.DataPersistence;
using AutoMapper;
using HCML.Data.Models;
using HCML.Mechanical.Calculator;
using HCML.Mechanical.Models;
using HCML.Mechanical.ViewModels;

namespace Aims.Application.Repositories.MechanicalStatics
{
    public class PsvComponentRepository : GenericRepository<PSVComponent>, IEncapsulatedRepository<PSVComponentViewModel>
    {
        private IEquipmentRepository _equipment;
        private readonly IMechanicalStaticRepository _mechanical;

        public PsvComponentRepository(AimsDb dbcontext, IMapper mapper,GenericRepository<Area> areaRepo, IEquipmentRepository equipment , IMechanicalStaticRepository mechanicalStaticRepository) : base(dbcontext, mapper)
        {
            _areaRepo = areaRepo;
            _equipment=equipment;
            _mechanical = mechanicalStaticRepository;
        }

        public IEnumerable<ActivePsvComponentViewModel> GetActiveComponent()
        {
            IEnumerable<ActivePsvComponentViewModel> data = (from a in Context.PSVComponents
                                                                    where a.EquipmentId.HasValue
                                                                    select new ActivePsvComponentViewModel
                                                                    {
                                                                        PSVComponentID = a.PSVComponentID,
                                                                        EquipmentId = a.EquipmentId,
                                                                        SiteName = a.SiteName,
                                                                        Area = a.Area,
                                                                        FacilityName = a.FacilityName,
                                                                        FuncLoc = a.FuncLoc,
                                                                    }).ToList();
            if (data is null)
                return null;

            return data;
        }
        private readonly GenericRepository<Area> _areaRepo;
        public PSVComponentViewModel GetByID(int id){
            
            var model = new PSVComponentViewModel();
            var data = base.GetById(id);

            Mapper.Map(data,model);

            return model;
        }
        public PSVComponentViewModel GetByEquipmentId(int equipmentid)
        {

            var model = new PSVComponentViewModel();
            var data = Get(d => d.EquipmentId == equipmentid).FirstOrDefault();

            Mapper.Map(data, model);
            MechanicalComponentViewModel m = _mechanical.GetByEquipmentId(model.EquipmentId ?? 0);
            model.SetCalculation(new PsvCalculation(model, m));
            return model;
        }
        public int Create(PSVComponentViewModel model)
        {
            var data = new PSVComponent();
            Mapper.Map(model, data);

            var area = _areaRepo.GetById(model.AreaID);
            data.SiteName=area.Name;
            
            Insert(data);
            int res = Context.SaveChanges();
            return res;
        }

        public int Edit(PSVComponentViewModel model)
        {

            var data = new PSVComponent();
            Mapper.Map(model, data);

            var equipment = _equipment.Get(d=> d.FuncLoc==model.FuncLoc).FirstOrDefault();
            if(equipment != null){
                data.FuncLoc = equipment.FuncLoc;
                data.EquipmentId = equipment.ID;
            }

            var area = _areaRepo.GetById(model.AreaID);
            data.SiteName = area.Name;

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

        public IEnumerable<PSVComponentViewModel> List(){
            var data = Get().ToList();
            var model = new List<PSVComponentViewModel>();
            Mapper.Map(data, model);

            return model;            
        }

        public IEnumerable<PSVComponentViewModel> ListComponent()
        {
            var data = Get().ToList();
            var model = new HashSet<PSVComponentViewModel>();
            Mapper.Map(data,model);
            foreach (var item in model)
            {
                MechanicalComponentViewModel m=  _mechanical.GetByEquipmentId(item.EquipmentId??0);
                item.SetCalculation(new PsvCalculation(item, m));
            }
            return model;

        }
    }
}
