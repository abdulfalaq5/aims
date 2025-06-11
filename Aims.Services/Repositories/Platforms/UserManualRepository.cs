using AutoMapper;
using HCML.Data.Models;
using HCML.Structure.Models;
using System.Linq;
using Aims.DataPersistence;

namespace Aims.Application.Repositories.Platforms
{
    public class UserManualRepository : GenericRepository<UserManual>
    {
        public UserManualRepository(AimsDb dbcontext, IMapper mapper) : base(dbcontext, mapper)
        {
        }
        public int AddDocument(UserManual userManual)
        {
            var manuals = Context.UserManuals.ToList();
            foreach (var item in manuals)
            {
                item.Status = false;
                Update(item);
            }
            Insert(userManual);
            return 1;
        }

        public UserManual GetLastUserManual(int? id)
        {
            UserManual manual;
            if (id != null)
                manual = Context.UserManuals.Find(id);//.FirstOrDefault();
            else
                manual = Context.UserManuals.OrderByDescending(d => d.ID).FirstOrDefault();

            return manual;
        }
    }
}