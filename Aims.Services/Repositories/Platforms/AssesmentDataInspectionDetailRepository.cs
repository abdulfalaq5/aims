using AutoMapper;
using HCML.Data.Models;
using HCML.Structure.Models;
using HCML.Structure.ViewModels;
using System.Collections.Generic;
using Aims.DataPersistence;

namespace Aims.Application.Repositories.Platforms
{
    public class AssesmentDataInspectionDetailRepository : GenericRepository<AssesmentDataInspectionDetail>
    {
        public AssesmentDataInspectionDetailRepository(AimsDb dbcontext, IMapper mapper) : base(dbcontext, mapper)
        {
        }
        public int Add(AssesmentDataInspectionDetailDto[] inspections)
        {
            var model = new List<AssesmentDataInspectionDetail>();
            Mapper.Map(inspections, model);
            //Context.Platform_RBIAssesmentInspectionDetails.AddRange(model);
            Insert(model.ToArray());
            int res=Context.SaveChanges();
            if(res>0)
                Mapper.Map(model, inspections);

            return res;
        }
    }
}