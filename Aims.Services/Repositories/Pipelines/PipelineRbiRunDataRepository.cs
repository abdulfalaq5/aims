using System.Linq;
using Aims.Application.Repositories;
using Aims.DataPersistence;
using AutoMapper;
using HCML.Data.Models;
using HCML.Pipeline.Models;
using HCML.Pipeline.ViewModels;
using Microsoft.EntityFrameworkCore;

namespace Aims.Application.Repositories.Pipelines
{
    public class PipelineRbiRunDataRepository : GenericRepository<PipelineRbiRunData>
    {
        public PipelineRbiRunDataRepository(AimsDb dbcontext, IMapper mapper) : base(dbcontext, mapper)
        {
        }

        public PipelineRbiRunItemViewModel GetByItemId(int itemid)
        {
            var data = (from s in Context.Pipeline_RbiRunItems.Include(d => d.PipelineRbiRunDatas)
                        .Include(d => d.PipelineRbiRun)
                        .Include(d => d.Pipeline).ThenInclude(d => d.PipeSections)
                    where s.ID == itemid
                    select s
                ).FirstOrDefault();
            var model = new PipelineRbiRunItemViewModel();
            Mapper.Map(data, model);
            return model;
            //throw new NotImplementedException();
        }
    }
}