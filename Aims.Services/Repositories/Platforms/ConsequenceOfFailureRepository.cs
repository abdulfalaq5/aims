
using System.Collections.Generic;
using System.Linq;
using HCML.Data.Models;
using HCML.Structure.Models;

namespace HCML.Data.Repositories.Platforms
{
    //public class ConsequenceOfFailureRepository : Repository
    //{
    //    public ConsequenceOfFailureRepository(AimsDb db) : base(db)
    //    {
    //    }
        //public decimal TotalOilProductionIncDependants(int platformId)
        //{
        //    decimal prod = 0M;
        //    var platform = (from p in Db.Platforms
        //                    where p.PlatformId == platformId
        //                    select new { p.OilProduction }
        //                    ).FirstOrDefault();
        //    var dependants = (from p in Db.Platform_Dependencies
        //                      join d in Db.Platforms on p.DependantPlatformId equals d.PlatformId
        //                      where p.PlatformId == platformId
        //                      select new { p.OilProduction }
        //                    ).ToList();
        //    prod += platform.OilProduction;
        //    foreach (var item in dependants)
        //    {
        //        prod += item.OilProduction ?? 0;
        //    }
        //    return prod;
        //}
        //public decimal TotalGasProductionIncDependants(int platformId)
        //{
        //    decimal prod = 0M;
        //    var platform = (from p in Db.Platforms
        //                    where p.PlatformId == platformId
        //                    select new { p.GasProduction }
        //                    ).FirstOrDefault();
        //    var dependants = (from p in Db.Platform_Dependencies
        //                      join d in Db.Platforms on p.DependantPlatformId equals d.PlatformId
        //                      where p.PlatformId == platformId
        //                      select new { p.GasProduction }
        //                    ).ToList();
        //    prod += platform.GasProduction;
        //    foreach (var item in dependants)
        //    {
        //        prod += item.GasProduction ?? 0;//item.GasProduction;
        //    }
        //    //return ConversionUtility.MMSCFD_TO_BOE(prod);
        //    return prod;

        //}
        //public decimal TotalProductionIncDependants(int platformId)
        //{
        //    decimal oilproductions = 0M, gasproductions = 0M; 
        //    var platform = (from p in Db.Platforms
        //                    where p.PlatformId == platformId
        //                    select new { p.OilProduction, p.GasProduction }
        //                    ).FirstOrDefault();
        //    var dependants = (from p in Db.Platform_Dependencies
        //                      join d in Db.Platforms on p.DependantPlatformId equals d.PlatformId
        //                      where p.PlatformId == platformId
        //                      select new { p.OilProduction, p.GasProduction }
        //                    ).ToList();

        //    oilproductions += platform.OilProduction;
        //    gasproductions += platform.GasProduction;
        //    foreach (var item in dependants)
        //    {
        //        oilproductions += item.OilProduction ?? 0;
        //        gasproductions += item.GasProduction ?? 0;
        //    }

        //    //return oilproductions + ConversionUtility.MMSCFD_TO_BOE(gasproductions);
        //    return oilproductions + gasproductions;
        //}

        //public IEnumerable<PlatformDependencyRow> GetDependants(int platformid)
        //{
        //    var dependants = (from p in Db.Platform_Dependencies
        //                      join d in Db.Platforms on p.DependantPlatformId equals d.PlatformId
        //                      where p.PlatformId == platformid
        //                      select new PlatformDependencyRow
        //                      {
        //                          ID = p.ID,
        //                          GasProduction = p.GasProduction ?? 0, //d.GasProduction - d.GasLift,
        //                          OilProduction = p.OilProduction ?? 0,
        //                          PlatformID = d.PlatformId,
        //                          PlatformName = d.Name
        //                      }
        //                  ).ToList();
        //    return dependants;
        //}
    //}
}