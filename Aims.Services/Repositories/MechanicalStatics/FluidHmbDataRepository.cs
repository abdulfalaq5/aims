using System.Collections.Generic;
using System.Linq;
using Aims.DataPersistence;
using AutoMapper;
using HCML.Data.Models;
using HCML.Mechanical.Models;
using HCML.Mechanical.ViewModels;

namespace Aims.Application.Repositories.MechanicalStatics
{
    public class FluidHmbDataRepository : GenericRepository<FluidHMBData>
    {
        public FluidHmbDataRepository(AimsDb dbcontext, IMapper mapper) : base(dbcontext, mapper)
        {
        }

        public FluidHMBDataViewModel GetFluidData(string HMB)
        {
            FluidHMBDataViewModel model = new FluidHMBDataViewModel();
            var data =  Context.ME_FluidHMBDatas.FirstOrDefault(d => d.StreamNo == HMB);
            if (data != null)
            {
                Mapper.Map(data, model);
                return model;
            }

            return null;
        }

        public  IEnumerable<FluidHMBDataViewModel> Get()
        {
            var k= base.Get().ToList();
            var data = new List<FluidHMBDataViewModel>();
            Mapper.Map(k, data);
            return data;
        }
        public FluidHMBDataViewModel GetByID(int id)
        {
            var model = GetById(id);
            var fluidHMBData = new FluidHMBDataViewModel();
            Mapper.Map(model, fluidHMBData);
            return fluidHMBData;
        }
        public  int Delete(int id)
        {
            base.Delete(id);
            int res = Context.SaveChanges();
            return res;

        }
        public int Create(FluidHMBDataViewModel fluidHMBData)
        {
            var model = new FluidHMBData();
            Mapper.Map(fluidHMBData, model);
            Insert(model);
            int res= Context.SaveChanges();
            return res;
        }

        public int Update(FluidHMBDataViewModel fluidHMBData)
        {
            var model = new FluidHMBData();
            Mapper.Map(fluidHMBData, model);
            Update(model);
            int res = Context.SaveChanges();
            return res;
        }
    }
}