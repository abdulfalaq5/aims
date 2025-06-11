using Aims.DataPersistence;
using AutoMapper;
using HCML.Data.Models;
using HCML.Pipeline.Models;

namespace Aims.Application.Repositories.Pipelines
{
    public class PipelineRbiRunInspectionDetailRepository : GenericRepository<PipelineRbiRunInspectionDetail>
    {
        public PipelineRbiRunInspectionDetailRepository(AimsDb dbcontext, IMapper mapper) : base(dbcontext, mapper)
        {
        }
    }
}