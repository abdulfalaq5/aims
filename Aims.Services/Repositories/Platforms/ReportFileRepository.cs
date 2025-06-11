using HCML.Data.Models;
using HCML.Structure.Models;
using  AutoMapper;
using System.Collections.Generic;
using System.Linq;
using Aims.DataPersistence;
using HCML.Structure.ViewModels;

namespace Aims.Application.Repositories.Platforms
{
    public class ReportFileRepository : GenericRepository<ReportFile>, IEncapsulatedRepository<ReportFileViewModel>
    {
        public ReportFileRepository(AimsDb dbcontext,IMapper mapper) : base(dbcontext,mapper)
        {
        }

        public IEnumerable<ReportFile> GetByPlatformId(int platformid)
        {
            var data = Context.Platform_ReportFiles.Where(d=> d.PlatformId == platformid);
            return data.ToList();
        }

        public int Create(ReportFileViewModel model)
        {
            ReportFile data = new ReportFile();
            Mapper.Map(model, data);
            Insert(data);
            int res= Context.SaveChanges();
            return res;
        }

        public int Edit(ReportFileViewModel model)
        {
            ReportFile data = new ReportFile();
            Mapper.Map(model, data);
            Update(data);
            int res= Context.SaveChanges();
            return res;
        }

        public int Remove(int id)
        {
            Delete(id);
            int res=Context.SaveChanges();
            return res;
        }
    }
}