using HCML.Web.Providers.QuartzJobs;
using Quartz;
using Serilog;
using ILogger = Serilog.ILogger;

namespace HCML.Web.Providers;

public class CustomerQuartzScheduleManager
{
    public static async Task StartScheduler(IConfiguration config, ISchedulerFactory sch)
    {
        IScheduler scheduler = await sch.GetScheduler();
           
        await scheduler.ResumeAll();
        //await scheduler.Start();
    }
    public static async Task InitScheduler(IConfiguration config, ISchedulerFactory sch)
    {
        ILogger _logger= Log.ForContext<CustomerQuartzScheduleManager>();

        IScheduler scheduler = await sch.GetScheduler();

        var configKey = $"Quartz:{nameof(ImportSapNotification)}";
        var cronSchedule = config[configKey];
        if(cronSchedule != null){

            _logger.Debug($"Schedule {configKey} for : {cronSchedule}");
            IJobDetail job = JobBuilder.Create<ImportSapNotification>()
                .WithIdentity(nameof(ImportSapNotification))
                .Build();

            ITrigger trigger = TriggerBuilder.Create()
                .WithIdentity(nameof(ImportSapNotification))
                .WithCronSchedule(cronSchedule)
                .Build();

            await scheduler.ScheduleJob(job, trigger);
        }
            


        configKey = $"Quartz:{nameof(AnomaliesRegisterNotification)}";
        var cronScheduleAnomalies = config[configKey];
        if(cronScheduleAnomalies != null){
            _logger.Debug($"Schedule {configKey} for : {cronScheduleAnomalies}");

            IJobDetail jobanomalies = JobBuilder.Create<AnomaliesRegisterNotification>()
                .WithIdentity(nameof(AnomaliesRegisterNotification))
                .Build();

            ITrigger triggeranomalies = TriggerBuilder.Create()
                .WithIdentity(nameof(AnomaliesRegisterNotification))
                .WithCronSchedule(cronScheduleAnomalies)
                .Build();

            await scheduler.ScheduleJob(jobanomalies, triggeranomalies);
        }

        configKey = $"Quartz:{nameof(ExportWorkPack)}";
        var cronScheduleExportWP = config[configKey];
        if(cronScheduleExportWP != null){
            _logger.Debug($"Schedule {configKey} for : {cronScheduleExportWP}");

            IJobDetail jobexportwp = JobBuilder.Create<ExportWorkPack>()
                .WithIdentity(nameof(ExportWorkPack))
                .Build();

            ITrigger triggerexportwp = TriggerBuilder.Create()
                .WithIdentity(nameof(ExportWorkPack))
                .WithCronSchedule(cronScheduleExportWP)
                .Build();

            await scheduler.ScheduleJob(jobexportwp, triggerexportwp);

        }
        configKey = $"Quartz:{nameof(RunDummyJob)}";
        var cronScheduleRunDummyJob = config[configKey];
        if(cronScheduleRunDummyJob != null){
            _logger.Debug($"Schedule {configKey} for : {cronScheduleRunDummyJob}");

            IJobDetail jobRunDummyJob = JobBuilder.Create<RunDummyJob>()
                .WithIdentity(nameof(RunDummyJob))
                .Build();

            ITrigger triggerRunDummyJob = TriggerBuilder.Create()
                .WithIdentity(nameof(RunDummyJob))
                .WithCronSchedule(cronScheduleRunDummyJob)
                .Build();

            await scheduler.ScheduleJob(jobRunDummyJob, triggerRunDummyJob);
        }
    }

}