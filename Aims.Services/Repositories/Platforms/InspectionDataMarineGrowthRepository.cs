using HCML.Data.Models;
using HCML.Structure.Models;
using System.Linq;
using System.Collections.Generic;
using Aims.DataPersistence;
using AutoMapper;

namespace Aims.Application.Repositories.Platforms
{
    public class InspectionDataMarineGrowthRepository : GenericRepository<InspectionDataMarineGrowth>
    {
        public InspectionDataMarineGrowthRepository(AimsDb dbcontext, IMapper mapper) : base(dbcontext, mapper)
        {
        }

        public IEnumerable<MarineGrowthDataMeasurement>? Ratios(int inspectiondataid )
        {
            var ins = Context.Platform_InspectionDatas.Find(inspectiondataid);
            if(ins==null)
                return null;
            var marineGrowths = (from m in Context.Platform_MarineGrowthDatas
                          join im in Context.Platform_InspectionDataMarineGrowths on m.Level equals im.AllowableLevel
                          where m.PlatformId==ins.PlatformId && im.InspectionDataID==ins.InspectionDataID
                          select new { Level = m.Level, Allowable = m.Thickness }).ToList();
            var levels = marineGrowths.Select(d=> d.Level).ToArray();
            var inspections = (from im in Context.Platform_InspectionDataMarineGrowths
                               where levels.Contains( im.AllowableLevel) && im.InspectionDataID == inspectiondataid
                               select new { AvgActual = (im.OC3+im.OC6+im.OC9+im.OC12)/4, Level=im.AllowableLevel }
                               ).ToList();

            var data = (from m in marineGrowths
                        join i in inspections on m.Level equals i.Level
                        group i  by new { m.Level, m.Allowable } into gp
                        select new MarineGrowthDataMeasurement { Level = gp.Key.Level, Allowable =gp.Key.Allowable, AvgActual= gp.Average(d=> d.AvgActual)}).ToList();
            if(data.Any())
                return data;
            return null;
        }

        //private decimal AvgActual(InspectionDataMarineGrowth inspectionDataMarine)
        //{
        //    return (inspectionDataMarine.OC12+inspectionDataMarine.OC9+inspectionDataMarine.OC6+inspectionDataMarine.OC3)/4;
        //}
    }
}