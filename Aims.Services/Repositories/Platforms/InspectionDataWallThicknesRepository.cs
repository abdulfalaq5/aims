using AutoMapper;
using HCML.Data.Models;
using HCML.Structure.Models;
using System;
using System.Linq;
using Aims.DataPersistence;

namespace Aims.Application.Repositories.Platforms
{
    public class InspectionDataWallThicknesRepository : GenericRepository<InspectionDataWallThicknes>
    {
        public InspectionDataWallThicknesRepository(AimsDb dbcontext, IMapper mapper) : base(dbcontext, mapper)
        {
        }

        public decimal MinRatioMeasurement(int inspectiondataid)
        {
            var data = (from i in Context.Platform_InspectionDataWallThicknes
                        where i.InspectionDataID == inspectiondataid
                        select new { Ratio = Math.Round((i.Measurement / i.Nominal) ?? 0, 3) }).ToList();
            if (data.Any())
            {
                var min = data.Min(d => d.Ratio);
                return min;
            }
            return 0;
        }
    }
}