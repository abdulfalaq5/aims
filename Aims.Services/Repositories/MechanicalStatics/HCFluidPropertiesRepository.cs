using AutoMapper;
using HCML.Data.Models;
using HCML.Mechanical.Models;
using HCML.Mechanical.ViewModels;
using System.Linq;
using Aims.Application.Repositories;
using Aims.DataPersistence;

namespace Aims.Application.Repositories.MechanicalStatics
{
    public class HCFluidPropertiesRepository : GenericRepository<HCFluidProperties>
    {
        public HCFluidPropertiesRepository(AimsDb dbcontext, IMapper mapper) : base(dbcontext, mapper)
        {
        }
        public  HCFluidPropertiesViewModel  GetData(string repFluid)
        {
            var res=new HCFluidPropertiesViewModel();
            var data = Get(d=> d.Component==repFluid).FirstOrDefault();
            if (data != null)
                Mapper.Map(data,res);

            return res;
        }
        public int Create(HCFluidPropertiesViewModel model)
        {
            var data = new HCFluidProperties();
            Mapper.Map(model, data);
            Insert(data);
            int res = Context.SaveChanges();
            return res;
        }

        public int Edit(HCFluidPropertiesViewModel model)
        {
            var data = new HCFluidProperties();
            Mapper.Map(model, data);
            Update(data);
            int res= Context.SaveChanges();
            return res;
        }

        public int Remove(int id)
        {
            Delete(id);
            int res = Context.SaveChanges();
            return res;
        }
    }
}