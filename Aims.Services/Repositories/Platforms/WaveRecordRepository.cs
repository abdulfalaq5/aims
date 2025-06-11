using AutoMapper;
using HCML.Data.Models;
using HCML.Structure.Models;
using HCML.Structure.ViewModels;
using System.Collections.Generic;
using System.Linq;
using Aims.DataPersistence;

namespace Aims.Application.Repositories.Platforms
{
    public class WaveRecordRepository : GenericRepository<DesignWaveRecord>
    {
        public WaveRecordRepository(AimsDb dbcontext, IMapper mapper) : base(dbcontext, mapper)
        {
        }
        internal IEnumerable<DesignWaveRecordDto> GetByPlatformId(int[] platformids)
        {
            var data = (from p in Context.Platform_WaveRecords
                        where platformids.Contains(p.PlatformId)
                        select p).ToList();
            var viewmodel = new List<DesignWaveRecordDto>();
            Mapper.Map(data, viewmodel);

            return viewmodel;
        }
        public int Update(DesignWaveRecordDto dto)
        {
            var model = new DesignWaveRecord();
            Mapper.Map(dto, model);
            base.Update(model);
            return Context.SaveChanges();
        }
    }
}