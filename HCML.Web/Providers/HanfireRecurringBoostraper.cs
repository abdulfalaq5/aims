using Serilog;
using System;

namespace HCML.Web.Providers
{
    public sealed class HanfireRecurringBoostraper
    {
        public static  void RegisterDailyJob()
        {
            //RecurringJob.RemoveIfExists("export-data-daily");
            ////RecurringJob.AddOrUpdate("export-data-daily", ()=>
            ////    Execute()
            ////    , Cron.Daily);
            //RecurringJob.RemoveIfExists("platform-lucene-index");
            //RecurringJob.RemoveIfExists(nameof(IndexingSerarchableJob));
            ////RecurringJob.AddOrUpdate<IndexingSerarchableJob>(nameof(IndexingSerarchableJob), job=> job.Run(), "*/5 * * * *");

            //RecurringJob.RemoveIfExists(nameof(ExportInspectionPlan));
            ////RecurringJob.AddOrUpdate<ExportInspectionPlan>(nameof(ExportInspectionPlan), job => job.Run(), Cron.Monthly(2));


            //RecurringJob.RemoveIfExists(nameof(AnomaliesRegisterNotification));
            //RecurringJob.AddOrUpdate<AnomaliesRegisterNotification>(nameof(AnomaliesRegisterNotification), job => job.Run(), Cron.Monthly(1)
            //    , TimeZoneInfo.Local);


            //RecurringJob.RemoveIfExists(nameof(ExportWorkPack));
            //RecurringJob.AddOrUpdate<ExportWorkPack>(nameof(ExportWorkPack), job => job.Run(), Cron.Monthly(2), TimeZoneInfo.Local);

            //RecurringJob.RemoveIfExists(nameof(ImportSapNotification));
            //RecurringJob.AddOrUpdate<ImportSapNotification>(nameof(ImportSapNotification), job => job.Run(), Cron.Weekly(DayOfWeek.Monday,17), TimeZoneInfo.Local);
        }
        public static void Execute()
        {
            Console.WriteLine("hangfire recurring");
            Log.Information("export data daily");
        }

        public static void ExecuteWeekly()
        {

        }


    }
}
