using Aims.DataPersistence;
using AutoMapper;
using HCML.Pipeline.Models;
using HCML.Pipeline.ViewModels;

namespace Aims.Application.Repositories.Pipelines

{
    public class DamageHistoryRepository : GenericRepository<DamageHistory>
    {
        private readonly PipelineSectionRepository _pipelineSection;

        public DamageHistoryRepository(AimsDb dbcontext, IMapper mapper, PipelineSectionRepository sectionRepository) : base(dbcontext, mapper)
        {
            _pipelineSection = sectionRepository;
        }

        public int Create(DamageHistoryViewModel damageHistory)
        {
            //Mapper.Map(pipeSection.Pipeline, damageHistory.Pipeline);
            damageHistory.Pipeline=GetPipeline(damageHistory.PipelineSectionID);
            //damageHistory.Pipeline = pipeSection.Pipeline;
            DamageHistory dh = new DamageHistory();
            Mapper.Map(damageHistory, dh);
            Insert(dh);
            return Context.SaveChanges();
        }
        private PipelineViewModel GetPipeline(int pipeSectionId) {
            var pipeSection = _pipelineSection.GetByID(pipeSectionId);
            var pipelineVm = new PipelineViewModel();
            Mapper.Map(pipeSection.Pipeline, pipelineVm);

            return pipelineVm;
        }

        public int Update(DamageHistoryViewModel damageHistory)
        {
            damageHistory.Pipeline = GetPipeline(damageHistory.PipelineSectionID);
            DamageHistory dh = new DamageHistory();
            Mapper.Map(damageHistory,dh);
            Update(dh);

            int res=Context.SaveChanges();

            return res;
        }

        public DamageHistoryViewModel GetData(int id)
        {
            var data = GetById(id);
            var vm = new DamageHistoryViewModel();
            var pipeSection = _pipelineSection.GetById(data.PipelineSectionID);
            //var pipelineViewModel = new PipelineViewModel();
            data.PipelineSection = pipeSection;

            //Mapper.Map(pipeSection.Pipeline, pipelineViewModel);
            Mapper.Map(data, vm);

            vm.Pipeline = GetPipeline(data.PipelineSectionID);

            return vm;
        }

    }
}
