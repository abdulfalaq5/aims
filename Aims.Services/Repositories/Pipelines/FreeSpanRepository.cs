using AutoMapper;
using HCML.Data.Models;
using HCML.Pipeline.Models;
using HCML.Pipeline.ViewModels;
using System.Collections.Generic;
using System.Linq;
using Aims.Application.Repositories;
using Aims.DataPersistence;

namespace Aims.Application.Repositories.Pipelines

{
    public class FreeSpanRepository : GenericRepository<FreeSpan>
    {
        public FreeSpanRepository(AimsDb dbcontext, IMapper mapper) : base(dbcontext, mapper)
        {
        }

        public IEnumerable<FreeSpanViewModel> GetData(int sectionId)
        {
            var data = Get(d=> d.PipelineSectionID==sectionId).ToList();
            var vm = new List<FreeSpanViewModel>();
            Mapper.Map(data,vm);

            return vm;
        }

        public FreeSpanViewModel GetDataById(int freeSpanId)
        {
            var data = GetById(freeSpanId);
            var vm = new FreeSpanViewModel();
            Mapper.Map(data, vm);
            return vm;
        }

        public int Create(FreeSpanViewModel freeSpan)
        {
            var data = new FreeSpan();

            Mapper.Map(freeSpan, data);
            Insert(data);
            return Context.SaveChanges();
        }

        public int Update(int freeSpanId, FreeSpanViewModel freeSpan)
        {
            var data =GetById(freeSpanId);
            Mapper.Map(freeSpan,data);

            Update(data);
            return Context.SaveChanges();

        }
    }
}
