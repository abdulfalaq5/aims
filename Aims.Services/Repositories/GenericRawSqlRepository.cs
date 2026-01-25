using Dapper;
using HCML.Data;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Options;
using Serilog;

namespace Aims.Application.Repositories
{
    public interface IRawSqlRepository
    {
        public string ConnectionString{get;}
        //SqlConnection SqlConnection { get;}
    }
    public class GenericRawSqlRepository<TEntity> where TEntity : class
    {
        protected readonly string ConnectionString ;
        protected readonly string TableName;

        protected ILogger _logger { get; set;}
        public IEnumerable<TEntity> Query()
        {
            string sql=$"SELECT * FROM {TableName}";
            IEnumerable<TEntity> res;

            using (SqlConnection connection = new SqlConnection(ConnectionString))
            {
                _logger.Debug($"Executing Query: {sql}");

                res = connection.Query<TEntity>(sql);
            }
            return res;

        }
        public IEnumerable<TEntity> Query(string sql, object? param= null)
        {
            IEnumerable<TEntity>  res;
            using (SqlConnection connection = new SqlConnection(ConnectionString))
            {
                _logger.Debug($"Executing Query: {sql}");

                res=  connection.Query<TEntity>(sql, param);
            }
            return res;
        }

        public int ExecuteNonQuery(string sql, object? param = null)
        {
            int res;
            using (SqlConnection connection = new SqlConnection(ConnectionString))
            {
                _logger.Debug($"Executing Command: {sql}");

                res = connection.Execute(sql, param);
            }
            return res;
        }

        public int ExecuteNonQueryBulk(string sql, object[]? param = null)
        {
            int res;
            using (SqlConnection connection = new SqlConnection(ConnectionString))
            {
                _logger.Debug($"Executing Bulk Command: {sql}");

                res = connection.Execute(sql, param);
            }
            return res;
        }
        public GenericRawSqlRepository(IConfiguration configuration, IOptions<AimsAppSetting> appsettings, string tableName)
        {
            ConnectionString = appsettings.Value.AIMSDBConnectionString;// configuration.GetConnectionString("Default");
            if (string.IsNullOrEmpty(ConnectionString)){
                throw new NullReferenceException("Connection string 'Default' not found in appsettings.json");
            }
            TableName =tableName;
            _logger = Log.ForContext("SourceContext",this.GetType().FullName);
        }

        public GenericRawSqlRepository(IConfiguration configuration, string tableName, ILogger logger)
        {
            ConnectionString = configuration.GetConnectionString("Default");
            if (string.IsNullOrEmpty(ConnectionString)){
                throw new NullReferenceException("Connection string 'Default' not found in appsettings.json");
            }
            _logger=logger;
            TableName = tableName;

        }
    }

}