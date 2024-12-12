using Aims.DataPersistence;
using AutoMapper;
using HCML.Data.Models;
using HCML.Structure.Models;
using HCML.Structure.ViewModels;

namespace Aims.Application.Repositories.Platforms
{
    public class CraneReportFileRepository : GenericRepository<CraneReportFile>
    {
        public CraneReportFileRepository(AimsDb dbcontext, IMapper mapper) : base(dbcontext, mapper)
        {
        }

        public int Create(CraneReportFileViewModel model)
        {
            var data  = new CraneReportFile();
            Mapper.Map(model, data);
            
            Insert(data);
            return Context.SaveChanges();
        }

        public int Remove(in int id)
        {
            Delete(id);
            return Context.SaveChanges();
        }
    }
}