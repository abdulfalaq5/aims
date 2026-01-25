using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using Aims.Application.Repositories;
using Aims.DataPersistence;
using AutoMapper;
using HCML.Data.Models;
using HCML.Structure.Models;
using HCML.Structure.ViewModels;

namespace Aims.Application.Repositories.Platforms
{
    public class CraneComponentInspectionRepository : GenericRepository<CraneCriticalComponentInspection>
    {
        public CraneComponentInspectionRepository(AimsDb dbcontext, IMapper mapper) : base(dbcontext, mapper)
        {
        }
        public new IEnumerable<CraneCriticalComponentInspectionViewModel> Get(  Expression<Func<CraneCriticalComponentInspection, bool>>? filter = null,
            Func<IQueryable<CraneCriticalComponentInspection>, IOrderedQueryable<CraneCriticalComponentInspection>>? orderBy = null,
            string includeProperties = "" )
        {
            var data = base.Get(filter,orderBy,includeProperties);
            var model = new List<CraneCriticalComponentInspectionViewModel>();
            Mapper.Map(data, model);
            return model;
        }

        public CraneCriticalComponentInspectionViewModel GetById(int id)
        {
            var data = base.GetById(id);
            var model =new CraneCriticalComponentInspectionViewModel();
            Mapper.Map(data, model);
            return model;
        }

        public int Update(int id, CraneCriticalComponentInspectionViewModel model)
        {
            var data =  base.GetById(id);
            data.ComponentName=model.ComponentName;
            data.Condition = model.Condition;
            data.Note = model.Note;
            data.WallThickness = model.WallThickness;
            base.Update(data);
            return Context.SaveChanges();
        }
        
    }
}