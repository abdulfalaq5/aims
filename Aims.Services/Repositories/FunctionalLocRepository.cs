using System.Collections.Generic;
using Aims.DataPersistence;
using AutoMapper;
using HCML.Data.Models;
using HCML.Data.ViewModels;
using Microsoft.EntityFrameworkCore.Query.SqlExpressions;

namespace Aims.Application.Repositories
{
    public sealed class FunctionalLocRepository : GenericRepository<FunctionalLocation>
    {
        public FunctionalLocRepository(AimsDb dbcontext, IMapper mapper) : base(dbcontext, mapper)
        {
        }

        public int Insert(List<FunctionalLocationViewModel> entity)
        {
            List<FunctionalLocation> model;
            //Mapper.Map(entity, model);
            model = entity.Select(x => new FunctionalLocation()
            {
                Description = x.Description,
                AreaID = x.AreaID,
                FuncLoc = x.FuncLoc
            }).ToList();

            Context.FunctionalLocations.AddRange(model.ToArray());
            int res = Context.SaveChanges();
            return res;
        }
    }

    public class ImrRepository
    {
        public ImrRepository()
        {
            
        }
        
    }
    
}