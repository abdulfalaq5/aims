using AutoMapper;
using HCML.Data.Models;
using HCML.Structure.Models;
using System;
using System.Linq;
using Aims.DataPersistence;

namespace Aims.Application.Repositories.Platforms
{
    public class InspectionDataScourSurveyRepository : GenericRepository<InspectionDataScourSurvey>
    {
        public InspectionDataScourSurveyRepository(AimsDb dbcontext, IMapper mapper) : base(dbcontext, mapper)
        {
        }

        public decimal MaxScourDepth(int inspectionDataId)
        {
            var data = (from i in Context.Platform_InspectionDataScourSurveys
                        where i.InspectionDataID == inspectionDataId
                        select new { i.Depth }).ToList();

            if(data.Any())
            {var max = data.Max(d => d.Depth);

            return Math.Round(max, 2);
            }
            return 0;
        }
    }
}