using Aims.DataPersistence;
using AutoMapper;
using HCML.Structure.Models;
using HCML.Structure.ViewModels;

namespace Aims.Application.Repositories.Platforms
{
    public class FatiqueLifeAnalysisRepository : GenericRepository<FatiqueLifeAnalysis>
    {
        public FatiqueLifeAnalysisRepository(AimsDb dbcontext, IMapper mapper) : base(dbcontext, mapper)
        {
        }
        public FatiqueLifeAnalysis MinFatiqueLife(int platformId)
        {
            var data = (from f in Context.Platform_FatiqueLifeAnalysis
                        where f.PlatformId == platformId
                        orderby f.ActualYears ascending
                        select f).FirstOrDefault();
            if (data!=null)
            {
                return data;
            }
            return new FatiqueLifeAnalysis() { ActualYears=0M, TargetYears=0M };
        }

        internal IEnumerable<FatiqueLifeAnalysisDto> GetByPlatformId(int[] platformids)
        {

            var data = (from p in Context.Platform_FatiqueLifeAnalysis
                        where platformids.Contains(p.PlatformId)
                        select p).ToList();
            var viewmodel = new List<FatiqueLifeAnalysisDto>();
            Mapper.Map(data, viewmodel);

            return viewmodel;
        }
    }
}