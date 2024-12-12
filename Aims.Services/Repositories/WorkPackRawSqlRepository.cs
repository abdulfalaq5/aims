using Dapper;
using Dapper.Contrib.Extensions;
using HCML.Data.ViewModels;
using HCML.Utility;
using Microsoft.Data.SqlClient;
using MiniProfiler.Integrations;
using System.Text;
using Aims.Application.ViewModels;
using HCML.Data;
using Microsoft.Extensions.Options;

namespace Aims.Application.Repositories
{
    public sealed class WorkPackRawSqlRepository : GenericRawSqlRepository<WorkPackViewModel>, IWorkPackRawSqlRepository
    {

        public IEnumerable<WorkPackSelect2Item> SearchWpNumber(string workpacknumber)
        {
            IEnumerable<WorkPackSelect2Item> data = new List<WorkPackSelect2Item>();
            var profiler = CustomDbProfiler.Current;
            using (var connection = ProfiledDbConnectionFactory.New(new SqlServerDbConnectionFactory(base.ConnectionString), profiler))
            {
                string SQL = $@"
SELECT TOP 25 [w].[ID] AS [id], [w].[WpNumber] AS [text]
FROM [WorkPacks] 
AS [w]
WHERE (   [w].[WpNumber] LIKE {Expr.ValueLikeParameter(workpacknumber) } ) AND ([w].[Status] = N'Scheduled')
ORDER BY [w].[WpNumber]";
                data = connection.Query<WorkPackSelect2Item>(SQL, commandTimeout: 30);
            }
            _logger.Debug(profiler.ProfilerContext.GetCommands());
                return data;
        }
        public WorkPackRawSqlRepository(Microsoft.Extensions.Configuration.IConfiguration configuration, IOptions<AimsAppSetting> appsettings ) :
            base(configuration,appsettings, "WorkPacks")
        {
        }
        public new IEnumerable<WorkPackDto> Query()
        {
            string sql = $@"SELECT 
 w.[ID]
      ,w.[WpNumber]
      ,w.[InstructionRemarks]
      ,w.[CreatedBy]
      ,w.[CreatedOn]
      ,w.[ModifiedBy]
      ,w.[ModifiedOn]
      ,w.[EquipmentId]
	  ,e.[FuncLoc] as EquipmentFuncLoc
      ,w.[InspectionScope]
      ,w.[TargetDate]
      ,w.[AssetType]
      ,w.[StartDate]
      ,w.[Duration]
      ,w.[NumberOfCapacities]
      ,w.[Work]
FROM WorkPacks w 
left join Equipments e on w.EquipmentId=e.ID";
            IEnumerable<WorkPackDto> res;

            using (SqlConnection connection = new SqlConnection(ConnectionString))
            {
                _logger.Debug($"Executing Query: {sql}");

                res = connection.Query<WorkPackDto>(sql);
            }
            return res;
        }

        public long InsertWorkPack(IEnumerable<WorkPackDto> asset)
        {
            long res;
            if (asset.Count() == 0)
            {
                return 0;
            }
            using (SqlConnection connection = new SqlConnection(ConnectionString))
            {

                res = connection.Insert<IEnumerable<WorkPackDto>>(asset);

            }
            return res;

        }

        public DataTableResponse<WorkPackDto> Query(int draw, int offset, int pageSize, DateTime start, DateTime end, string assetType,
            string? sortColumn , string? sortDirection , string? searchvalue )
        {
            StringBuilder sql = new StringBuilder($@"select w.[ID]
      ,w.[WpNumber]
      ,w.[InstructionRemarks]
      ,w.[CreatedBy]
      ,w.[CreatedOn]
      ,w.[ModifiedBy]
      ,w.[ModifiedOn]
      ,w.[EquipmentId]
	  ,CONCAT(e.[FuncLoc],' ') as EquipmentFuncLoc
      ,e.Description as EquipmentDescription
      ,w.[InspectionScope]
      ,w.[TargetDate]
      ,w.[AssetType]
      ,w.[StartDate]
      ,w.[Duration]
      ,w.[NumberOfCapacities]
      ,w.[Work]
FROM WorkPacks w 
left join Equipments e on w.EquipmentId=e.ID
where w.Status = '{WorkPackStatus.Scheduled}' AND w.TargetDate between @start and @end
  ");

            string where = string.Empty;
           
            if (searchvalue != null && !string.IsNullOrEmpty(searchvalue))
            {
                where = $" where w.Status = '{WorkPackStatus.Scheduled}'" +
                    $" AND w.TargetDate between @start and @end" +
                    $" AND (e.FuncLoc like '%{searchvalue}%' OR " +
                    $"w.WpNumber like '%{searchvalue}%' OR " +
                    $"w.InstructionRemarks like '%{searchvalue}%' OR " +
                    $"e.Description like '%{searchvalue}%' OR " +
                    //$"w.CreatedBy like '%{searchvalue}%' OR " +
                    //$"w.CreatedOn like '%{searchvalue}%' OR " +
                    //$"w.ModifiedBy like '%{searchvalue}%' OR " +
                    //$"w.ModifiedOn like '%{searchvalue}%' OR " +
                    $"w.InspectionScope like '%{searchvalue}%' OR " +
                    //$"w.TargetDate like '%{searchvalue}%' OR " +
                    //$"w.AssetType like '%{searchvalue}%' OR " +
                    $"w.StartDate like '%{searchvalue}%' )";

                sql.Replace($"where w.Status = '{WorkPackStatus.Scheduled}'", where);
            }
            if (!string.IsNullOrEmpty(assetType) && !assetType.Equals(WorkPackAssetTypes.AllType))
            {
                sql.Append($" AND w.AssetType = {Expr.Value(assetType)}");
            }

            sql.Append(" order by w.ID ");

            if (sortColumn != null)
                sql.Replace("order by w.ID", $"order by {Expr.ToDbValue(sortColumn)} {Expr.ToDbValue(sortDirection)}");


            StringBuilder sqlfilter = new StringBuilder( $@"select count(w.ID) FROM WorkPacks w 
                left join Equipments e on w.EquipmentId = e.ID 
                where w.Status = '{WorkPackStatus.Scheduled}' AND w.TargetDate between @start and @end");



            if (searchvalue != null && !string.IsNullOrEmpty(searchvalue))
            {
                sqlfilter.Replace($"where w.Status = '{WorkPackStatus.Scheduled}' AND w.TargetDate between @start and @end", where);

            }


            sql.Append(@" OFFSET @offset ROWS   FETCH NEXT @pageSize ROWS ONLY");


            StringBuilder sqltotal = new StringBuilder( $@"select count(w.ID) from WorkPacks w 
                left join Equipments e on w.EquipmentId = e.ID 
                where w.Status = '{WorkPackStatus.Scheduled}' AND w.TargetDate between @start and @end");
            if (!string.IsNullOrEmpty(assetType) && !assetType.Equals(WorkPackAssetTypes.AllType))
            {
                sqlfilter.Append($" AND w.AssetType = {Expr.Value( assetType)}");
                sqltotal.Append($" AND w.AssetType = {Expr.Value(assetType)}");

            }

            DataTableResponse<WorkPackDto> res = new DataTableResponse<WorkPackDto>();
            var cp = CustomDbProfiler.Current;
            using (var connection =  ProfiledDbConnectionFactory.New(new SqlServerDbConnectionFactory(ConnectionString), cp))
            {
                res.Data = connection.Query<WorkPackDto>(sql.ToString(), new { offset = offset, pageSize = pageSize ,start=start,end=end}, commandTimeout:30);
                res.RecordsTotal = connection.ExecuteScalar<int>(sqltotal.ToString(), new { start = start, end = end }, commandTimeout: 30);
                res.RecordsFiltered = connection.ExecuteScalar<int>(sqlfilter.ToString(), new { start = start, end = end }, commandTimeout: 30);

            }
            _logger.Debug(cp.ProfilerContext.GetCommands());
            res.Draw = draw;
            //res.RecordsFiltered = res.data.Count();
            //if (pageNumber==0)
            return res;
        }

        public DataTableResponse<WorkPackDto> Query(DataTableRequest req, DateTime start, DateTime end, string assetType)
        {
            return Query(req.Draw, req.Start, req.PageSize,  start, end, assetType, req.SortColumn, req.SortColumnDirection, req.SearchValue);
        }
    }
}