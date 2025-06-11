using System.Collections.Generic;
using Aims.Application.Repositories;
using Aims.DataPersistence;
using AutoMapper;
using HCML.Data.Models;
using HCML.Data.ViewModels;
using HCML.Mechanical.Models;
using HCML.Mechanical.ViewModels;

namespace Aims.Application.Repositories.MechanicalStatics
{
    public class RcmMaintenanceTaskListRepository : GenericRepository<RCMMaintenanceTaskList>
    {
        public RcmMaintenanceTaskListRepository(AimsDb dbcontext, IMapper mapper) : base(dbcontext, mapper)
        {
        }

        public int Insert(List<RCMMaintenanceTaskListViewModel> taskvm)
        {
            var model = new List<RCMMaintenanceTaskList>();
            Mapper.Map(taskvm, model);
            Context.RCMMaintenanceTaskLists.AddRange(model.ToArray());
            int res= Context.SaveChanges();

           
            return res;
        }
    }

    public class RcmRecertificationTaskListRepository : GenericRepository<RCMRecertificationTaskList>
    {
        public RcmRecertificationTaskListRepository(AimsDb dbcontext, IMapper mapper) : base(dbcontext, mapper)
        {
        }
        public int Insert(List<RCMRecertificationTaskListViewModel> taskvm)
        {
            var model = new List<RCMRecertificationTaskList>();
            Mapper.Map(taskvm, model);
            Context.RCMRecertificationTaskLists.AddRange(model.ToArray());
            return Context.SaveChanges();
        }
    }
}