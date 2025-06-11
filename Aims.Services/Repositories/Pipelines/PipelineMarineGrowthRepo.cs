 using HCML.Data.Models;
using HCML.Pipeline.Models;
using AutoMapper;
using HCML.Pipeline.ViewModels;
using System.Collections.Generic;
 using Aims.Application.Repositories;
 using Aims.DataPersistence;

 namespace Aims.Application.Repositories.Pipelines

{
    public class PipelineCathodicProtectionRepo : GenericRepository<PipelineCathodicProtection>
    {
        public PipelineCathodicProtectionRepo(AimsDb dbcontext, IMapper mapper) : base(dbcontext, mapper)
        {
        }
        public IEnumerable<PipelineCathodicProtectionViewModel> GetDataBySectionId(int sectionId) {
            var data = Get(d => d.PipelineSection.PipelineSectionID == sectionId);
            var model = new List<PipelineCathodicProtectionViewModel>();
            Mapper.Map(data, model);
            return model;
        }
        public PipelineCathodicProtectionViewModel GetData(int id)
        {
            var data = GetById(id);

            PipelineCathodicProtectionViewModel model = new PipelineCathodicProtectionViewModel();
            Mapper.Map(data, model);

            return model;
        }
        public int Create(PipelineCathodicProtectionViewModel model)
        {
            var data = new PipelineCathodicProtection();
            Mapper.Map(model, data);
            Insert(data);
            int res = Context.SaveChanges();
            return res;
        }

        public int Update(PipelineCathodicProtectionViewModel model)
        {
            var data = GetById(model.CathodicProtectionID);
            Mapper.Map(model, data);
            Update(data);

            int res = Context.SaveChanges();
            return res;
        }


    }

    public class PipelineMarineGrowthRepo : GenericRepository<MarineGrowth>
    {
        public PipelineMarineGrowthRepo(AimsDb dbcontext, IMapper mapper) : base(dbcontext, mapper)
        {
        }

        public int Create(MarineGrowthViewModel model)
        {
            var data= new MarineGrowth();
            Mapper.Map(model,data);
            Insert(data);
            int res = Context.SaveChanges();

            return res;
        }

        public MarineGrowthViewModel GetData(int id)
        {
            var data = GetById(id);

            MarineGrowthViewModel model = new MarineGrowthViewModel();
            Mapper.Map(data,model);

            return model;
        }

        public int Update(MarineGrowthViewModel model)
        {
            var data = GetById(model.MarineGrowthID);
            Mapper.Map(model, data);
            Update(data);

            int res = Context.SaveChanges();
            return res;
        }
    }
}
