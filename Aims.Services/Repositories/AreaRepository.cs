using Aims.Application.Repositories;
using Aims.DataPersistence;
using AutoMapper;
using HCML.Data.Models;

namespace Aims.Application.Repositories
{
    public class AreaRepository : GenericRepository<Area>
    {
        public AreaRepository(AimsDb dbcontext, IMapper mapper) : base(dbcontext, mapper)
        {
        }
        public int Remove(int id)
        {
            base.Delete(id);
            return Context.SaveChanges();
        }
        public int Create(Area data)
        {
            base.Insert(data);
            var res = Context.SaveChanges();
            return res;
        }

        public int Edit(Area data)
        {
            base.Update(data);
            var res = Context.SaveChanges();
            return res;
        }
    }
}