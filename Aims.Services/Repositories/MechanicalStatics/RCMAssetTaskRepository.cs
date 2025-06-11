using Aims.Application.Services.Contracts;
using Dapper;
using HCML.Data;
using HCML.Mechanical.Models;
using HCML.Mechanical.ViewModels;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Options;
using System.Text;

namespace Aims.Application.Repositories.MechanicalStatics
{
    public class RCMAssetTaskRepository : GenericRawSqlRepository<RCMAssetMaintenanceTask>, IRCMAssetTaskRepository
    {
        public RCMAssetTaskRepository(IOptions<AimsAppSetting> appsettings, IConfiguration configuration) 
            : base(configuration,appsettings, "RCMAssetMaintenanceTasks")
        {
            //_logger = Log.ForContext<RCMAssetTaskRepository>();
        }



        private int InsertMaintenanceTask(RCMAssetViewModel asset)
        {
            int res;
            if (asset.MaintenanceTaskLists.Count == 0)
            {
                return 0;
            }
            using (SqlConnection connection = new SqlConnection(ConnectionString))
            {
                StringBuilder sql = new StringBuilder($@"
INSERT INTO [dbo].[RCMAssetMaintenanceTasks]
           ([RCMAssetID]
           ,[PMTask]
           ,[IntervalReliabilityBased]
           ,[Code]
           ,[EquiptmentType])
     VALUES ");
                HashSet<string> values = new HashSet<string>();
                foreach (var item in asset.MaintenanceTaskLists)
                {
                    values.Add($@"({asset.ID},'{item.PMTask}','{item.IntervalReliabilityBased}', '{item.Code}','{item.EquiptmentType}')");
                }

                sql.Append(string.Join(',', values.ToArray()));
                _logger.Debug(sql.ToString());
                res = connection.Execute(sql.ToString());
            }
            return res;

        }

        public IEnumerable<RCMAssetMaintenanceTaskVM> GetMaintenanceTasks()
        {
            var sql = @"select * from RCMAssetMaintenanceTasks t 
left join  RcmAssets r on t.RCMAssetID=r.id
order by r.ID";

            IEnumerable<RCMAssetMaintenanceTaskVM> res;

            using (SqlConnection connection = new SqlConnection(ConnectionString))
            {
                _logger.Debug(sql.ToString());

                res = connection.Query< RCMAssetMaintenanceTaskVM, RCMAssetViewModel, RCMAssetMaintenanceTaskVM>(sql, (task, rcm) => { task.RCMAsset=rcm; return task; });

            }
            return res;
        }

        public IEnumerable<RCMAssetMaintenanceTaskVM> GetMaintenanceTasks(int rcmassetid)
        {
            IEnumerable<RCMAssetMaintenanceTaskVM> res;

            using (SqlConnection connection = new SqlConnection(ConnectionString))
            {
                StringBuilder sql = new StringBuilder($@"select * from RCMAssetMaintenanceTasks where RCMAssetID = @rcmassetid");
                _logger.Debug(sql.ToString());
                res = connection.Query<RCMAssetMaintenanceTaskVM>(sql.ToString(), new { rcmassetid });

            }
            return res;
        }

        public int InsertMaintenanceTask(IEnumerable<RCMAssetViewModel> assets)
        {
            int res = 0;
            using (SqlConnection connection = new SqlConnection(ConnectionString))
            {
                StringBuilder sql = new StringBuilder($@"select * from RCMMaintenanceTaskLists where code in @code
                    ");
                foreach (var item in assets)
                {
                    _logger.Debug(sql.ToString());

                    item.MaintenanceTaskLists = connection.Query<RCMMaintenanceTaskListViewModel>(sql.ToString(), new { code = item.TaskListHCML.Split(',') }).ToList();

                    res += InsertMaintenanceTask(item);
                }
            }
            return res;

        }
        public int InsertRecertificationTask(IEnumerable<RCMAssetViewModel> assets)
        {
            int res = 0;
            using (SqlConnection connection = new SqlConnection(ConnectionString))
            {
                StringBuilder sql = new StringBuilder($@"
                    select * from RCMRecertificationTaskLists where code in @code");
                foreach (var item in assets)
                {
                    _logger.Debug(sql.ToString());
                    item.RecertificationTaskLists = connection.Query<RCMRecertificationTaskListViewModel>(sql.ToString(), new { code = item.TaskListMigas.Split(',') }).ToList();
                    res += InsertRecertficationTask(item);
                }
            }
            return res;
        }

        private int InsertRecertficationTask(RCMAssetViewModel asset)
        {
            int res;
            if (asset.RecertificationTaskLists.Count == 0)
            {
                return 0;
            }
            using (SqlConnection connection = new SqlConnection(ConnectionString))
            {

                StringBuilder sql = new StringBuilder($@"
INSERT INTO [dbo].[RCMAssetRecertificationTasks]
           ([RCMAssetID]
           ,[Code]
           ,[EquiptmentType]
           ,[Activities]
           ,[VerifiedDocument])
     VALUES ");
                HashSet<string> values = new HashSet<string>();
                foreach (var item in asset.RecertificationTaskLists)
                {
                    values.Add($@"({asset.ID},'{item.Code}','{item.EquiptmentType}', '{item.Activities}','{item.VerifiedDocument}')");
                }
                sql.Append(string.Join(',', values.ToArray()));
                _logger.Debug(sql.ToString());
                res = connection.Execute(sql.ToString());
            }
            return res;
        }
    }
}