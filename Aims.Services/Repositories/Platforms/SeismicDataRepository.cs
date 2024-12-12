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
    public class SeismicDataRepository : GenericRepository<DesignSeismicData>
    {
        public SeismicDataRepository(AimsDb dbcontext, IMapper mapper) : base(dbcontext, mapper)
        {
        }

        public decimal MaxSeismicData(int platformid)
        {
            var max = (from p in Context.Platform_SeismicDatas
                       where p.PlatformId==platformid
                       select new { p.PGA }).ToList();
            if(max.Any())
                return max.Max(d=> d.PGA);
            return 0;
        }

        internal IEnumerable<DesignSeismicDataDto> GetByPlatformId(int[] platformids)
        {
            var data = (from p in Context.Platform_SeismicDatas
                        where platformids.Contains(p.PlatformId)
                        select p).ToList();
            var viewmodel = new List<DesignSeismicDataDto>();
            Mapper.Map(data, viewmodel);

            return viewmodel;
        }
    }
}