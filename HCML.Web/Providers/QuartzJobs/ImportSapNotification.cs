using Aims.Application.Repositories;
using CsvHelper;
using CsvHelper.Configuration;
using HCML.Data.Models;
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
    /// Import csv file from FTP server, the file contains SAP Work Order status.
    /// </summary>
    public sealed class ImportSapNotification : IMyRecurringJob, IJob
    {
        private IServiceProvider _provider;
        private IUnitOfWork _unitofwork;
        private FileExporter _fileexporter;
        private ILogger _logger;
        public bool allFiles { private get;set;}
        public ImportSapNotification(IServiceProvider provider)
        {
            _provider = provider;
            _logger = Log.ForContext<ImportSapNotification>();
        }

        public async Task Execute(IJobExecutionContext context)
        {
            JobDataMap dataMap = context.MergedJobDataMap;

            allFiles= dataMap.GetBoolean("allFiles");
            await Run();
        }

        /// <summary>
        /// Read files from FTP Server where the filename conntains HM02 or PM02.
        /// Then match with workpack number, check the WO status before update Integrity Status and WorkPack Status.
        /// </summary>
        public async Task Run()
        {
            try
            {
                using (var scope = _provider.CreateScope())
                {
                    _logger.Debug($"[Start] importing SAP Notification into database.  ReadAllFiles: {allFiles}");

                    _fileexporter = scope.ServiceProvider.GetRequiredService<FileExporter>();
                    _unitofwork = scope.ServiceProvider.GetRequiredService<IUnitOfWork>();
                    string[] remoteFileNames = new string[] { };
                    string username = AIMSConfig.FtpUserName;
                    string password = AIMSConfig.FtpPassword;
                    string ftpDirectoryPath = Path.Combine(AIMSConfig.FtpImportDirectoryPath);
                    
                    IFtpClientWrapper ftp;
                    if (AIMSConfig.FtpUri.ToString().StartsWith("ftp"))
                    {
                        string uri = AIMSConfig.FtpUri.ToString();

                        ftp = new FtpClientWrapper(uri, username, password);

                        //string[] remoteFileNames = new string[] {
                        //    "HM02-20211108-REL.csv"
                        //    //"Notifikasi-HM02-REL.csv",
                        //    //"Notifikasi-HM02-TECO.csv",
                        //    //"Notifikasi-PM02-REL.csv",
                        //    //"Notifikasi-PM02-TECO.csv"

                        //};
                        remoteFileNames = ftp.ListFiles("/" + ftpDirectoryPath, allFiles);
                        
                        string _localPathDir = Path.Combine(Directory.GetCurrentDirectory(), AIMSConfig.FilesDir,
                            AIMSConfig.SapNotificationDir);
                        string[] _remoteFilesToDownload =
                            remoteFileNames.Select(filename => $"/{ftpDirectoryPath}/" + filename).ToArray();
                        
                        _logger.Debug($"Downloading file(s): {string.Join(',', _remoteFilesToDownload)}.");
                        await ftp.DownloadFileAsync(_remoteFilesToDownload, _localPathDir, true);
                        _logger.Debug($"Downloading file(s) done.");
                    }
                    else
                    {
                        remoteFileNames = Directory.GetFiles(ftpDirectoryPath); //LOCALLY
                    }

                    string localPathDir = Path.Combine(Directory.GetCurrentDirectory(), AIMSConfig.FilesDir,
                        AIMSConfig.SapNotificationDir);
                    // string[] remoteFilesToDownload =
                    //     remoteFileNames.Select(filename => $"/{ftpDirectoryPath}/" + filename).ToArray();

               

                    Dictionary<string, IEnumerable<SapNotification>> notifications = new Dictionary<string, IEnumerable<SapNotification>>();
                    _logger.Debug($"Starting bulk import SAP Notification files {string.Join(',', remoteFileNames)} into database.");

                    foreach (string filename in remoteFileNames)
                    {
                        string localFilePath = Path.Combine(localPathDir, filename);
                        _logger.Debug($"Reading file {localFilePath} locally.");
                        IEnumerable<SapNotification> records;
                        var config = new CsvConfiguration(CultureInfo.InvariantCulture)
                        {
                            Delimiter = ";",
                            BadDataFound = null
                        };
                        using (var reader = new StreamReader(localFilePath))
                        using (var csv = new CsvReader(reader, config))
                        {
                            try
                            {
                                records = csv.GetRecords<SapNotification>();
                                var sync = new SyncOperation() { CreatedOn = DateTime.Now, HostName = "localhost", SapNotifications = records.ToArray(), FileName = filename };
                                _unitofwork.SyncOperation.Insert(sync);

                                notifications.Add(filename, sync.SapNotifications);
                                //_unitofwork.SapNotification.Insert(records.ToArray());
                            }
                            catch (ValidationException ex)
                            {
                                _logger.Error(ex, $"Header Validation Error : {filename}");

                            }
                            catch (Exception ex)
                            {
                                _logger.Error(ex, $"Error : {filename}");
                            }
                        }



                    }

                    await _unitofwork.SapNotification.AddOrUpdateAssetIntegrity(notifications, scope);
                    //_unitofwork.Save();

                    _logger.Debug("[Finish] importing SAP Notification into database.");
                }
            }
            catch (Exception ex)
            {
                _logger.Error(ex, "Error ");
            }
        }


    }

}
