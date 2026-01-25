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
    public class CraneMethodologyRepository : GenericRepository<CraneMethodology>
    {
        public CraneMethodologyRepository(AimsDb dbcontext, IMapper mapper) : base(dbcontext, mapper)
        {
        }

        public int Create(CraneMethodologyViewModel model)
        {
           var vm= model.Init(model.Name, model.CreatedBy);
           var m = new CraneMethodology();
           vm.CraneMethodologyScore = CraneMethodologyScoreViewModel.Init();
           Mapper.Map(vm, m);
           base.Insert(m);
           int res=Context.SaveChanges();
           model.ID = m.ID; // Set new Id into VM
           return res;
        }

        public CraneMethodologyViewModel First(int id)
        {
            var data = base.Get(d=> d.ID==id,null, "CraneMethodologyScore").FirstOrDefault();
            var m = new CraneMethodologyViewModel   ();
            Mapper.Map(data,m);
            return m;
        }

        public new IEnumerable<CraneMethodologyViewModel> Get(  Expression<Func<CraneMethodology, bool>>? filter = null,
            Func<IQueryable<CraneMethodology>, IOrderedQueryable<CraneMethodology>>? orderBy = null,
            string includeProperties = "" )
        {
            var data = base.Get(filter,orderBy,includeProperties);
            var list = new List<CraneMethodologyViewModel>();
            Mapper.Map(data, list);
            return list;
        }

        public int Update(int id, CraneMethodologyViewModel model)
        {
            var data = base.GetById(id);
            Mapper.Map(model,data );
            Update(data);
            return Context.SaveChanges();
        }

        public int Remove(in int id)
        {
            base.Delete(id);
            return Context.SaveChanges();
        }

        // public CraneMethodologyViewModel GetOne(in int craneMethodologyId)
        // {
        //     var data = base.GetById(craneMethodologyId);
        //     var model = new CraneMethodologyViewModel();
        //     Mapper.Map(data, model);
        //     return model;
        // }
    }
}