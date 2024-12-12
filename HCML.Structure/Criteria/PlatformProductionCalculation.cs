using HCML.Structure.Models;
using HCML.Structure.ViewModels;

namespace HCML.Structure.Criteria
{
    public class PlatformVintage : AssesmentDataDetail
    {
        public PlatformVintage(int yearDesign, string category, string criteria, decimal score, decimal weight)
        {
            YearDesign = yearDesign;
            Category = category;
            Criteria = criteria;
            Score = score;
            Weight = weight;
        }

        public int YearDesign { get; set; }
        public string Category { get; set; }
    }
    public class TypeOfPlatform : AssesmentDataDetail
    {
        public TypeOfPlatform(string type, string criteria, decimal score, decimal weight)
        {
            Criteria = criteria;
            Score = score;
            Weight = weight;
            Type = type;
        }

        public string Type { get; set; }
    }
    public class NumberOfLegs : AssesmentDataDetail
    {
        public NumberOfLegs(int numOfLegs, string category, string criteria, decimal score, decimal weight)
        {
            Criteria = criteria;
            Score = score;
            Weight = weight;
            NumOfLegs = numOfLegs;
            Category = category;
        }

        public int NumOfLegs { get; set; }
        public string Category { get; set; }
    }
    public class BracingCombination : AssesmentDataDetail
    {
        public BracingCombination(string bracing, string criteria, decimal score, decimal weight)
        {
            Criteria = criteria;
            Score = score;
            Weight = weight;
            Bracing = bracing;
        }

        public string Bracing { get; set; }
    }
    public class PileCapacity : AssesmentDataDetail
    {
        public PileCapacity(decimal lowestSafetyFactor, string category, string criteria, decimal score, decimal weight)
        {
            Criteria = criteria;
            Score = score;
            Weight = weight;
            LowestSafetyFactor = lowestSafetyFactor;
            Category = category;
        }

        public decimal LowestSafetyFactor { get; set; }
        public string Category { get; set; }
    }
    public class GroutedPile : AssesmentDataDetail
    {
        public GroutedPile(string groutedPiles, int yearDesign, string category, string criteria, decimal score, decimal weight)
        {
            Criteria = criteria;
            Score = score;
            Weight = weight;
            GroutedPiles = groutedPiles;
            YearDesign = yearDesign;
            Category = category;
        }

        public string GroutedPiles { get; set; }
        public int YearDesign { get; set; }
        public string Category { get; set; }
    }
    public class PlatformProductionCalculation 
    {
        private readonly PlatformViewModel _platform;

        public PlatformProductionCalculation(PlatformViewModel platform) 
        {
            _platform=platform;
        }
        public decimal TotalOilProductionIncDependants
        {
            get
            {
                decimal prod = 0M;
                prod += _platform.OilProduction;
                foreach (var item in _platform.PlatformDependencies)
                {
                    prod += item.OilProduction ?? 0;
                }
                return prod;
            }
        }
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

        public decimal TotalGasProductionIncDependants
        {
            get
            {
                decimal prod = 0M;
                prod += _platform.GasProduction;
                foreach (var item in _platform.PlatformDependencies)
                {
                    prod += item.GasProduction ?? 0;
                }
                return prod;
            }
        }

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

        public decimal TotalProductionIncDependants
        {
            get
            {
                decimal prod = 0M;
                prod=TotalGasProductionIncDependants+ TotalOilProductionIncDependants;
                return prod;
            }
        }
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
    }
}