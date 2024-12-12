using Aims.Application.Repositories;
using HCML.Web.Hubs;
using Quartz;
using Serilog;
using StackExchange.Profiling.Internal;
using ILogger = Serilog.ILogger;

namespace HCML.Web.Providers.QuartzJobs
{
    public class GenerateWorkPack : IJob
    {
        private readonly IServiceProvider _provider;
       
        private readonly ILogger _logger;

        public GenerateWorkPack(
            IServiceProvider provider
          )
        {
            _provider = provider;

            _logger = Log.ForContext<GenerateWorkPack>();
        }

        public Task Execute(IJobExecutionContext context)
        {
            JobDataMap data = context.JobDetail.JobDataMap;

            string? createdby = data.GetString("createdby");
            DateTime start = data.GetDateTime("start");
            string? assetTypes = data.GetString("assettypes");
            if (assetTypes == null)
                Run(start, createdby);
            else
                Run(start, createdby, assetTypes);

            return Task.CompletedTask;
        }

        //public DateTime? Start { get;set;}
        //public string CreatedBy { get;set;}
        public void Run(DateTime? start, string? createdBy)
        {
            try
            {
                using (var scope = _provider.CreateScope())
                {
                    var wpSql = scope.ServiceProvider.GetRequiredService<IWorkPackRawSqlRepository>();
                    var notificationHub = scope.ServiceProvider.GetRequiredService<NotificationHub>();
                    var workpackGenerator = scope.ServiceProvider.GetRequiredService<IWorkpackGenerator>();
                    if (start.HasValue && createdBy != null)
                    {
                        var data = workpackGenerator.Generate(start.Value, createdBy);
                        wpSql.InsertWorkPack(data);
                    }

                    Task T2 = notificationHub.SendSuccess("Generate workpack", "Generate workpack success.");
                    Task.WaitAll(T2);
                }
            }
            catch (Exception ex)
            {
                _logger.Error(ex, "Send Notification error");
            }
        }
        public void Run(DateTime? start, string? createdBy, string? assetTypes)
        {
            try
            {
                _logger.Debug($"Generate workpack for {assetTypes}.");
                using (var scope = _provider.CreateScope())
                {
                    var wpSql = scope.ServiceProvider.GetRequiredService<IWorkPackRawSqlRepository>();
                    var notificationHub = scope.ServiceProvider.GetRequiredService<NotificationHub>();
                    var workpackGenerator = scope.ServiceProvider.GetRequiredService<IWorkpackGenerator>();
                    if (start.HasValue && createdBy != null)
                    {
                        string[] types = assetTypes.HasValue() ? assetTypes!.Split(','): Array.Empty<string>();

                        var data = workpackGenerator.Generate(start.Value, createdBy, types);
                        wpSql.InsertWorkPack(data);
                    }


                    Task T2 = notificationHub.SendSuccess("Generate workpack", "Generate workpack success.");
                    Task.WaitAll(T2);
                }
            }
            catch (Exception ex)
            {
                _logger.Error(ex, "Send Notification error");
            }
        }

    }

}
