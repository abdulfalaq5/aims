using HCML.Data;
using HCML.Data.Models;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Options;

namespace Aims.Application.Repositories
{
    public sealed class ManHourRepository : GenericRawSqlRepository<ManHour>, IManHourRepository
    {
        public ManHourRepository(IOptions<AimsAppSetting> appsettings, IConfiguration configuration) : base(configuration,appsettings, "ManHours")
        {
            //_logger = Log.ForContext<ManHourRepository>();
        }

        public ManHour? GetData(string assetType, string inspectionScope)
        {
            string sql = "SELECT *  from ManHours where AssetType=@assettype and InspectionScope=@inspectionscope";
            var data = Query(sql, new { @assettype = assetType, @inspectionscope = inspectionScope });
            var manHours = data.ToList();
            if (manHours.Any())
                return manHours.First();

            return null;
        }

        public ManHour? GetData(string assetType, string assetSubType, string inspectionScope)
        {
            string sql = "SELECT *  from ManHours where AssetType=@assettype and InspectionScope=@inspectionscope and AssetSubType=@assetsubtype";
            var data = Query(sql, new { @assettype = assetType, @assetsubtype = assetSubType, @inspectionscope = inspectionScope });
            var manHours = data.ToList();
            if (manHours.Any())
                return manHours.First();

            return null;
        }
    }
}