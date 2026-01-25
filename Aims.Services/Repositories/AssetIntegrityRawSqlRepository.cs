using Dapper;
using HCML.Data;
using HCML.Data.ViewModels;
using HCML.Utility;
using Microsoft.Extensions.Options;
using MiniProfiler.Integrations;
using System.Text;

namespace Aims.Application.Repositories
{
    public sealed class AssetIntegrityRawSqlRepository : GenericRawSqlRepository<AssetIntegrityStatusViewModel>, IAssetIntegrityRawSqlRepository
    {
        public AssetIntegrityRawSqlRepository(IOptions<AimsAppSetting> appsettings, Microsoft.Extensions.Configuration.IConfiguration configuration, string tableName ) 
            : base(configuration,appsettings, tableName)
        {
        }

        public IEnumerable<AssetIntegrityStatusViewModel>? Query(string field, string wkcenter)
        {
            _logger.Information("===== INI QUERY ASSET INTEGRITY =====");

            return null;
        }

        public DataTableResponse<AssetIntegrityStatusViewModel> Query(string field, DataTableRequest req, 
            DateTime dtstart, DateTime dtend, string assetType, string strategyType, string status)
        {
            StringBuilder sql = new StringBuilder($@"SELECT  w.[FuncLoc]
      ,w.[SAPNumber]
      ,w.[Description]
      ,w.[Installed]
      ,w.[ObjectType]
      ,w.[PlannerGroup]
      ,w.[MainWorkCenter]
      ,w.[StrategyType]
      ,w.[InspectionType]
      ,w.[PlanDate]
      ,w.[EndDate]
      ,w.[Status] as IntegrityStatus
      ,w.[ID]
      ,w.[FrequencyInterval]
      ,w.[WorkOrderNumber]
      ,w.[WorkPackId]
      ,w.[ActualFinishDate]
      ,w.[ActualStartDate]
,wp.*
  FROM [AssetIntegrityStatuses] as w
left join WorkPacks as wp on w.WorkPackId=wp.ID
where w.FuncLoc like 'H-ID-M-MBD-{field}%'  AND w.EndDate between @start and @end
  ");

            string where = string.Empty;

            if (!string.IsNullOrEmpty(req.SearchValue))
            {
                where = $"  " +
                    $" AND (w.FuncLoc like '%{req.SearchValue}' OR " +
                    $"w.SAPNumber like '%{req.SearchValue}%' OR " +
                    $"w.Description like '%{req.SearchValue}%' OR " +
                    $"w.ObjectType like '%{req.SearchValue}%' OR " +
                    $"w.PlannerGroup like '%{req.SearchValue}%' OR " +
                    $"w.MainWorkCenter like '%{req.SearchValue}%' OR " +
                    $"w.StrategyType like '%{req.SearchValue}%' OR " +
                    $"w.InspectionType like '%{req.SearchValue}%' OR " +
                    $"w.PlanDate like '%{req.SearchValue}%' OR " +
                    $"w.FrequencyInterval like '%{req.SearchValue}%' OR " +
                    $"wp.WpNumber like '%{req.SearchValue}%' OR " +

                    $"w.Status like '%{req.SearchValue}%' )";

                sql.Append(where);
            }

            //if (!string.IsNullOrEmpty(assetType) && !assetType.Equals(WorkPackAssetTypes.AllType))
            //{
            //    sql.Append($" AND wp.AssetType = '{assetType}'");
            //}
           

           


            StringBuilder sqlfilter =new StringBuilder( $@"select count(*) FROM [AssetIntegrityStatuses] w 
left join WorkPacks as wp on w.WorkPackId=wp.ID
where w.FuncLoc like '%{field}%' AND w.EndDate between @start and @end {where}");



            StringBuilder sqltotal = new StringBuilder( $@"select count(*) from [AssetIntegrityStatuses] w 
left join WorkPacks as wp on w.WorkPackId=wp.ID
where w.FuncLoc like '%{field}%' AND w.EndDate between @start and @end");

            if (!string.IsNullOrEmpty(assetType) && !assetType.Equals(WorkPackAssetTypes.AllType))
            {
                sql.Append($" AND wp.AssetType = '{assetType}'");
                sqlfilter.Append($" AND wp.AssetType = '{assetType}'");
                sqltotal.Append($" AND wp.AssetType = '{assetType}'");

            }
            if (!string.IsNullOrEmpty(strategyType) && !strategyType.Equals(EquipmentStrategyTypes.AllType))
            {
                sql.Append($" AND w.StrategyType = {Expr.Value(strategyType)}");
                sqlfilter.Append($" AND w.StrategyType = {Expr.Value(strategyType)}");
                sqltotal.Append($" AND w.StrategyType = {Expr.Value(strategyType)}");

            }
            if (!string.IsNullOrEmpty(status) && !status.Equals(AssetIntegrityStatuses.AllType))
            {
                sql.Append($" AND w.Status = {Expr.Value(status)}");
                sqlfilter.Append($" AND  w.Status = {Expr.Value(status)}");
                sqltotal.Append($" AND  w.Status = {Expr.Value(status)}");
            }

            sql.Append(" order by w.ID ");

            if (req.SortColumn != null)
                sql.Replace("order by w.ID", $"order by {req.SortColumn} {req.SortColumnDirection}");

            sql.Append(@" OFFSET @offset ROWS  FETCH NEXT @pageSize ROWS ONLY");

            DataTableResponse<AssetIntegrityStatusViewModel> res = new DataTableResponse<AssetIntegrityStatusViewModel>();

            var profiler = CustomDbProfiler.Current;
            using (var connection = ProfiledDbConnectionFactory.New(new SqlServerDbConnectionFactory(base.ConnectionString), profiler))
            {

                res.Data = connection.Query<AssetIntegrityStatusViewModel, WorkPackViewModel, AssetIntegrityStatusViewModel>(sql.ToString(),(a,w)=>{ a.WorkPack=w; return a; }
                , new { offset = req.Start, pageSize = req.PageSize, start=dtstart,end=dtend }, splitOn: "wpNumber", commandTimeout: 30);
                res.RecordsTotal = connection.ExecuteScalar<int>(sqltotal.ToString(), new{ start = dtstart, end = dtend }, commandTimeout: 30);
                res.RecordsFiltered = connection.ExecuteScalar<int>(sqlfilter.ToString(), new{ start = dtstart, end = dtend }, commandTimeout: 30);

            }
            _logger.Debug(profiler.ProfilerContext.GetCommands());

            res.Draw = req.Draw;
            return res;
        }

        public DataTableResponse<AssetIntegrityStatusViewModel> Query(DataTableRequest req, DateTime dtstart, DateTime dtend)
        {
            StringBuilder sql = new StringBuilder($@"SELECT  w.[FuncLoc]
      ,w.[SAPNumber]
      ,w.[Description]
      ,w.[Installed]
      ,w.[ObjectType]
      ,w.[PlannerGroup]
      ,w.[MainWorkCenter]
      ,w.[StrategyType]
      ,w.[InspectionType]
      ,w.[PlanDate]
      ,w.[EndDate]
      ,w.[Status] as IntegrityStatus
      ,w.[ID]
      ,w.[FrequencyInterval]
      ,w.[WorkOrderNumber]
      ,w.[WorkPackId]
      ,w.[ActualFinishDate]
      ,w.[ActualStartDate]
,wp.*
  FROM [AssetIntegrityStatuses] as w
left join WorkPacks as wp on w.WorkPackId=wp.ID
where w.EndDate between @start and @end
  ");

            string where = string.Empty;

            if (!string.IsNullOrEmpty(req.SearchValue))
            {
                where = $"  " +
                    $" AND (w.FuncLoc like '%{req.SearchValue}' OR " +
                    $"w.SAPNumber like '%{req.SearchValue}%' OR " +
                    $"w.Description like '%{req.SearchValue}%' OR " +
                    $"w.ObjectType like '%{req.SearchValue}%' OR " +
                    $"w.PlannerGroup like '%{req.SearchValue}%' OR " +
                    $"w.MainWorkCenter like '%{req.SearchValue}%' OR " +
                    $"w.StrategyType like '%{req.SearchValue}%' OR " +
                    $"w.InspectionType like '%{req.SearchValue}%' OR " +
                    $"w.PlanDate like '%{req.SearchValue}%' OR " +
                    $"w.FrequencyInterval like '%{req.SearchValue}%' OR " +
                    $"wp.WpNumber like '%{req.SearchValue}%' OR " +

                    $"w.Status like '%{req.SearchValue}%' )";

                sql.Append(where);
            }

          

            sql.Append(" order by w.ID ");

            if (req.SortColumn != null)
                sql.Replace("order by w.ID", $"order by {req.SortColumn} {req.SortColumnDirection}");


            StringBuilder sqlfilter = new StringBuilder($@"select count(*) FROM [AssetIntegrityStatuses] w 
left join WorkPacks as wp on w.WorkPackId=wp.ID
where w.EndDate between @start and @end {where}");

            sql.Append(@" OFFSET @offset ROWS  FETCH NEXT @pageSize ROWS ONLY");


            StringBuilder sqltotal = new StringBuilder($@"select count(*) from [AssetIntegrityStatuses] w 
left join WorkPacks as wp on w.WorkPackId=wp.ID
where w.EndDate between @start and @end");

           
            DataTableResponse<AssetIntegrityStatusViewModel> res = new DataTableResponse<AssetIntegrityStatusViewModel>();

            var profiler = CustomDbProfiler.Current;
            using (var connection = ProfiledDbConnectionFactory.New(new SqlServerDbConnectionFactory(base.ConnectionString), profiler))
            {

                res.Data = connection.Query<AssetIntegrityStatusViewModel, WorkPackViewModel, AssetIntegrityStatusViewModel>(sql.ToString(), (a, w) => { a.WorkPack = w; return a; }
                , new { offset = req.Start, pageSize = req.PageSize, start = dtstart, end = dtend }, splitOn: "wpNumber", commandTimeout: 30);
                res.RecordsTotal = connection.ExecuteScalar<int>(sqltotal.ToString(), new { start = dtstart, end = dtend }, commandTimeout: 30);
                res.RecordsFiltered = connection.ExecuteScalar<int>(sqlfilter.ToString(), new { start = dtstart, end = dtend }, commandTimeout: 30);

            }
            _logger.Debug(profiler.ProfilerContext.GetCommands());

            res.Draw = req.Draw;
            return res;
        }
    }
}