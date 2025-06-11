using Aims.DataPersistence;
using AutoMapper;
using HCML.Data.Models;
using HCML.Structure.Models;

namespace Aims.Application.Repositories.Platforms
{
    public class PlatformDependencyRepository : GenericRepository<PlatformDependency>
    {
        public PlatformDependencyRepository(AimsDb dbcontext, IMapper mapper) : base(dbcontext, mapper)
        {
        }


    }
}