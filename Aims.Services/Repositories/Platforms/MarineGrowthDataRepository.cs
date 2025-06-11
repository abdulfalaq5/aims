using AutoMapper;
using HCML.Data.Models;
using HCML.Structure.Models;
using HCML.Structure.ViewModels;
using System;
using System.Collections.Generic;
using System.Linq;
using Aims.DataPersistence;

namespace Aims.Application.Repositories.Platforms
{
    public class MarineGrowthDataRepository : GenericRepository<MarineGrowthData>
    {
        public MarineGrowthDataRepository(AimsDb dbcontext, IMapper mapper) : base(dbcontext, mapper)
        {
        }

        internal IEnumerable<MarineGrowthDataDto> GetByPlatformId(int[] platformids)
        {

            var data = (from p in Context.Platform_MarineGrowthDatas
                        where platformids.Contains(p.PlatformId)
                        select p).ToList();
            var viewmodel = new List<MarineGrowthDataDto>();
            Mapper.Map(data, viewmodel);

            return viewmodel;
        }

    }
}