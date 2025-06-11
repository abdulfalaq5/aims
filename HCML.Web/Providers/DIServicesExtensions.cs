using Aims.Application.Repositories;
using Aims.Application.Repositories.MechanicalStatics;
using Aims.Application.Repositories.Pipelines;
using Aims.Application.Repositories.Platforms;
using Aims.Application.Services.Contracts;
using HCML.Data;
using HCML.Utility;
using HCML.Web.Hubs;
using HCML.Web.Models;
using HCML.Web.Providers.QuartzJobs;
using Quartz;
using ILogger = Serilog.ILogger;

namespace HCML.Web.Providers
{
    public static class DIServicesExtensions
    {

        public static void AddSerilog(this IServiceCollection services, IConfiguration configuration)
        {
            var applicationOptions = services
                .AddOptions()
                .Configure<AimsAppSetting>(configuration.GetSection(AimsAppSetting.SectionName));

            // var logLevel = configuration["Serilog:MinimumLevel:Default"] ?? "Information";


            // var logger = new LoggerConfiguration()
            //     .ReadFrom.Configuration(configuration)
            //     .Enrich.FromLogContext()
            //     .CreateLogger();

            // services.AddLogging(builder => builder.AddSerilog(logger));
        }

        public static IServiceCollection AddAimsServices(this IServiceCollection services)
        {
            string lucenedir = Path.Combine(Directory.GetCurrentDirectory(), "Lucene_Index");

            services.AddScoped<IUnitOfWork, UnitOfWork>();
            services.AddTransient<FileUploadHelper>();
            services.AddSingleton(lucenedir);
            services.AddScoped<IndexingSerarchableJob>();
            services.AddScoped<SIMSUSerPrincipal>();
            services.AddScoped<FileExporter>();
            services.AddScoped<IRCMAssetTaskRepository, RCMAssetTaskRepository>();
            services.AddScoped<IFtpClientWrapper, FtpClientWrapper>();

            services.AddScoped<IManHourRepository, ManHourRepository>();

            services.AddSingleton<NotificationHub>();

            services.AddScoped<IWorkpackGenerator, WorkpackGenerator>();

            services.AddScoped<WorkPackRepository>();
            services.AddScoped<AssetIntegrityRepository>();
            services.AddScoped<IAnomalyRegisterRepository, AnomalyRegisterRepository>();

            services.AddScoped<IWorkPackRawSqlRepository, WorkPackRawSqlRepository>();
            services.AddScoped<IAssetIntegrityRawSqlRepository, AssetIntegrityRawSqlRepository>();
            services.AddScoped<IAnomalyRawSqlRepository, AnomalyRawSqlRepository>();
            services.AddScoped<IRCMAssetTaskRepository, RCMAssetTaskRepository>();

            services.AddScoped<IMechanicalStaticRepository, MechanicalStaticRepository>();
            services.AddScoped<IEquipmentRepository, EquipmentRepository>();
            services.AddScoped<IRcmRepository, RcmRepository>();


            services.AddTransient<FluidHmbDataRepository>();

            services.AddScoped<EquipmentRepository>();

            services.AddScoped<PipelineRepository>();
            services.AddScoped<AreaRepository>();

            services.AddScoped<AnomaliesRegisterNotification>();
            services.AddTransient<ICacheService, CacheService>();
            services.AddTransient<IEmailService, EmailService>();


            //services.AddSingleton<RawSqlRepository>();
            return services;
        }
        public static async void AddJobs(this IServiceCollection services, IConfiguration config)
        {
            await StartingQuartzTriggers(services, config);

        }

        private static async Task StartingQuartzTriggers(IServiceCollection services, IConfiguration config)
        {
            ISchedulerFactory sch = services.BuildServiceProvider()
                            .GetRequiredService<ISchedulerFactory>();
            await CustomerQuartzScheduleManager.InitScheduler(config, sch);
        }


        public static void AddJobAndTrigger<T>(
        this IServiceCollectionQuartzConfigurator quartz,
        IConfiguration config, ILogger logger)
        where T : IJob
        {
            // Use the name of the IJob as the appsettings.json key
            string jobName = typeof(T).Name;

            // Try and load the schedule from configuration
            var configKey = $"Quartz:{jobName}";
            var cronSchedule = config[configKey];

            // Some minor validation
            if (string.IsNullOrEmpty(cronSchedule))
            {
                throw new Exception($"No Quartz.NET Cron schedule found for job in configuration at {configKey}");
            }
            logger.Information($"Add Quartz Job {jobName} scheduled in  {cronSchedule}");
            // register the job as before
            var jobKey = new JobKey(jobName);
            quartz.AddJob<T>(opts => opts.WithIdentity(jobKey));

            quartz.AddTrigger(opts => opts
                .ForJob(jobKey)
                .WithIdentity(jobName)
                .WithCronSchedule(cronSchedule)); // use the schedule from configuration

        }
    }
}
