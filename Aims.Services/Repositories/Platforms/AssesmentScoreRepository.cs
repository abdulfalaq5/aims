using Aims.DataPersistence;
using AutoMapper;
using HCML.Data.Models;
using HCML.Structure.Models;

namespace Aims.Application.Repositories.Platforms
{
    public class AssesmentScoreRepository : GenericRepository<RBIAssesmentScore>
    {
        public AssesmentScoreRepository(AimsDb dbcontext, IMapper mapper) : base(dbcontext, mapper)
        {
        }
    }
}