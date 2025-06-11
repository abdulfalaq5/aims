using AutoMapper;
using HCML.Data.Models;
using HCML.Pipeline.Models;
using HCML.Pipeline.ViewModels;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Linq;
using Aims.Application.Repositories;
using Aims.DataPersistence;

namespace Aims.Application.Repositories.Pipelines
{
    public class PipelineMethodologyInspectionRepository : GenericRepository<PipelineMethodologyInspection>
    {
        public PipelineMethodologyInspectionRepository(AimsDb dbcontext, IMapper mapper) : base(dbcontext, mapper)
        {
        }

        public IEnumerable<PipelineMethodologyInspectionViewModel> GetInspections(int methodologyId)
        {
            var data = (from s in Context.Pipeline_MethodologyInspections.Include(d=> d.PipelineMethodologyInspectionIntervals)
                        where s.PipelineMethodologyId==methodologyId
                        select s
                        ).ToList();

            var model = new List<PipelineMethodologyInspectionViewModel>();
            Mapper.Map(data,model);
            return model;

        }
    }
}