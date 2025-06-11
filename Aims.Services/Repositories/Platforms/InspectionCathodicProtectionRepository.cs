using Aims.DataPersistence;
using AutoMapper;
using HCML.Structure.Models;

namespace Aims.Application.Repositories.Platforms
{
    public class InspectionCathodicProtectionRepository : GenericRepository<InspectionDataCathodicProtection>
    {
        public InspectionCathodicProtectionRepository(AimsDb dbcontext, IMapper mapper) : base(dbcontext, mapper)
        {
        }

        //public decimal AverageCathodicProtection(int inspectionDataId)
        //{
        //    // var data = (from i in context.Platform_InspectionDataCathodicProtections
        //    //             where i.InspectionDataID == inspectionDataId
        //    //             select new { Avg = (new[] { (i.RPReadingMin.HasValue ? i.RPReadingMin.Value:  0), (i.RPReadingMax.HasValue ? i.RPReadingMax.Value : 0) }).Average() }).ToList();
        //    decimal avg = 0M;
        //    using (var command = Context.Database.GetDbConnection().CreateCommand())
        //    {
        //        command.CommandText =
        //            $"select AVG(isnull(RPReadingMin,0))+ AVG(isnull(RPReadingMax,0)) as Avg " +
        //            $"from Platform_InspectionDataCathodicProtections WHERE InspectionDataID=@1;";
        //        command.Parameters.Add(inspectionDataId);
        //        Context.Database.OpenConnection();
        //        using ( var result = command.ExecuteReader())
        //        {
        //            result.Read();
        //             decimal.TryParse(result["Avg"].ToString(), out avg);
        //        }
        //        Context.Database.CloseConnection();
        //    }
        //    // if (data.Any())
        //    // {
        //    //     var avg = Math.Round(data.Average(d => d.Avg), 2);
        //    //     return avg;
        //    // }
        //    // return 0;
        //    return avg;

        //}
    }
}