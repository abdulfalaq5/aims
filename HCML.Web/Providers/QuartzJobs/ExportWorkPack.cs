using Aims.Application.Repositories;
using HCML.Data.ViewModels;
using HCML.Proto.Base;
using HCML.Utility;
using HCML.Web.Models;
using Quartz;
using Serilog;
using System.Globalization;
using ILogger = Serilog.ILogger;

namespace HCML.Web.Providers.QuartzJobs
{
    /// <summary>
    /// Export Workpack into csv file and upload to FTP Server.
    /// </summary>
    public sealed class ExportWorkPack : IMyRecurringJob, IJob
    {
        private readonly ILogger _logger;
        private readonly IServiceProvider _provider;

        public ExportWorkPack(IServiceProvider provider)
        {
            _logger = Log.ForContext<ExportWorkPack>();
            _provider = provider;

        }
        /// <summary>
        /// Generate csv file contains workpack data where TargetDate is in next month. Then upload the file into FTP Server. 
        /// </summary>
        public async Task Run()
        {
            try
            {
                using (var scope = _provider.CreateScope())
                {
                    IUnitOfWork unitOfWork = scope.ServiceProvider.GetRequiredService<IUnitOfWork>();
                    FileExporter exporter = scope.ServiceProvider.GetRequiredService<FileExporter>();


                    var searchModel = new WorkPackSearchViewModel();
                    DateTime supposedDates = DateTime.Now.AddMonths(1);
                    DateTime startDate = DateTime.Parse($"{supposedDates.Month}/01/{supposedDates.Year}", CultureInfo.CurrentCulture);

                    DateTime endDate = startDate.AddMonths(1).AddDays(-1);// DateTime.Parse($"{supposedDates.Month}/01/{supposedDates.Year}", CultureInfo.CurrentCulture);

                    searchModel.TemplateWP = unitOfWork.WorkPack.GetTemplateByDate(startDate, endDate);
                    searchModel.StartDate = startDate;
                    searchModel.EndDate = endDate;

                    string fileLoc = Path.Combine(Directory.GetCurrentDirectory(), AIMSConfig.FilesDir, AIMSConfig.WorkPackDir);

                    Dictionary<string, string> path = exporter.ExportWorkPack(searchModel);
                    string zipFileName = $"WP{startDate.ToString("yyyyMMddHHmm")}.zip";
                    string zipPath = Path.Combine(Directory.GetCurrentDirectory(), AIMSConfig.FilesDir, AIMSConfig.WorkPackDir,
                        zipFileName);


                    //ZipUtility.CreateZip(zipPath, fileLoc, path);
                    //file = System.IO.File.ReadAllBytes(zipPath);

                    //Uri uri = AIMSConfig.FtpUri;
                    //string username = AIMSConfig.FtpUserName;
                    //string password = AIMSConfig.FtpPassword;
                    //string ftpDirectoryPath = Path.Combine( AIMSConfig.FtpDirectoryPath);

                    //FtpClientWrapper ftp = new FtpClientWrapper(uri, username, password);
                    ////ftp.UploadFile(zipPath, "/"+ftpDirectoryPath, true);


                    string uri = AIMSConfig.FtpUri.ToString();
                    string username = AIMSConfig.FtpUserName;
                    string password = AIMSConfig.FtpPassword;
                    FtpClientWrapper ftp = new FtpClientWrapper(uri, username, password);

                    foreach (var item in path)
                    {
                        var ftpDirectoryPath = Path.Combine(AIMSConfig.FtpDirectoryPath, item.Value);
                        await ftp.UploadFileAsync(item.Key, "/" + ftpDirectoryPath, true);
                    }

                }
            }
            catch (Exception ex)
            {
                _logger.Error(ex, "Error :");
            }
        }

        public async Task Execute(IJobExecutionContext context)
        {
            await Run();
        }
    }

}
