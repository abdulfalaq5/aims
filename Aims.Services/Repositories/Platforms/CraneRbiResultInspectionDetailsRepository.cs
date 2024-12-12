using AutoMapper;
using HCML.Data.Models;
using HCML.Structure.Constants;
using HCML.Structure.Models;
using HCML.Structure.ViewModels;
using System.Collections;
using System.Collections.Generic;
using Aims.DataPersistence;

namespace Aims.Application.Repositories.Platforms
{
    public sealed class CraneRbiResultInspectionDetailsRepository : GenericRepository<CraneRbiResultInspectionDetails>
    {
        public CraneRbiResultInspectionDetailsRepository(AimsDb dbcontext, IMapper mapper) : base(dbcontext, mapper)
        {
        }

        public int Create(CraneRbiResultInspectionDetailsViewModel vm)
        {
            CraneRbiResultInspectionDetails model = new CraneRbiResultInspectionDetails();
            Mapper.Map(vm, model);
            Insert(model);

            return Context.SaveChanges();
        }
        
    }
}