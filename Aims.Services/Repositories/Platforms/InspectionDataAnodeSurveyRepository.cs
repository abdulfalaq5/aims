using AutoMapper;
using HCML.Data.Models;
using HCML.Structure.Models;
using HCML.Structure.ViewModels;
using System;
using System.Linq;
using Aims.DataPersistence;

namespace Aims.Application.Repositories.Platforms
{
    public class InspectionDataAnodeSurveyRepository : GenericRepository<InspectionDataAnodeSurvey>
    {
        public InspectionDataAnodeSurveyRepository(AimsDb dbcontext, IMapper mapper) : base(dbcontext, mapper)
        {
        }
        public int Edit(InspectionDataAnodeSurveyDto inspectionDataAnodeSurvey)
        {
            var model = new InspectionDataAnodeSurvey();

            Mapper.Map(inspectionDataAnodeSurvey, model);
            base.Update(model);
            return Context.SaveChanges();
        }

        public decimal AverageDepletion(int inspectionDataid)
        {
            var data = (from i in Context.Platform_InspectionDataAnodeSuveries
                        where i.InspectionDataID == inspectionDataid
                        select new { i.PercentDepletion }).ToList();
            if(data.Any())
                return Math.Round(data.Average(d => d.PercentDepletion), 2);
            return 0;
        }


    }
}