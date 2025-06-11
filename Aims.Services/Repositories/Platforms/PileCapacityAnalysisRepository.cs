using AutoMapper;
using HCML.Data.Models;
using HCML.Structure.Models;
using HCML.Structure.ViewModels;
using System.Collections.Generic;
using System.Linq;
using Aims.DataPersistence;

namespace Aims.Application.Repositories.Platforms
{
    public class PileCapacityAnalysisRepository : GenericRepository<PileCapacityAnalysis>
    {
        public PileCapacityAnalysisRepository(AimsDb dbcontext, IMapper mapper) : base(dbcontext, mapper)
        {
        }
        public IEnumerable<PileCapacityAnalysisDto> GetByPlatformId(int[] platformids)
        {
            var data = (from p in Context.Platform_PileCapacityAnalyses
                        where platformids.Contains(p.PlatformId)
                        select p).ToList();
            var viewmodel = new List<PileCapacityAnalysisDto>();
            Mapper.Map(data, viewmodel);

            return viewmodel;
        }
        public decimal LowestSf(int platformId)
        {
            var pilecapac = (from p in Context.Platform_PileCapacityAnalyses
                             where p.PlatformId == platformId
                             select new { safetyfactor = p.DesignCapacity / p.TotalImposedLoad }).ToList();
            if (pilecapac.Any())
            {
                var lowest = pilecapac.Min(d => d.safetyfactor);
                return lowest;
            }
            return 0;
        }
    }
}