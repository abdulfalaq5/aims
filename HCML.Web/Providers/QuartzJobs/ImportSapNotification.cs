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
using System.IO;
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
                        var config = new CsvConfiguration(CultureInfo.InvariantCulture)
                        {
                            Delimiter = ";",
                            BadDataFound = null,
                            HeaderValidated = null,
                            MissingFieldFound = null
                        };
                        using (var reader = new StreamReader(localFilePath))
                        using (var csv = new CsvReader(reader, config))
                        {
                            try
                            {
                                var recordsList = csv.GetRecords<SapNotification>().ToList();
                                // Post-process: isi kolom dari format FTP/extended jika kosong (agar sama dengan import CSV)
                                foreach (var r in recordsList)
                                {
                                    if (string.IsNullOrEmpty(r.Type)) r.Type = r.ORDER_TYPE ?? string.Empty;
                                    if (string.IsNullOrEmpty(r.OrderNo)) r.OrderNo = r.ORDER_NUMBER ?? string.Empty;
                                    if (string.IsNullOrEmpty(r.Description)) r.Description = r.NOTIF_DESCRIPTION ?? r.ORDER_DESCRIPTION ?? string.Empty;
                                    if (string.IsNullOrEmpty(r.MAT)) r.MAT = r.PM_ACT_TYPE ?? string.Empty;
                                    if (string.IsNullOrEmpty(r.ActStart)) r.ActStart = r.ORDER_ACT_STRT_DATE ?? string.Empty;
                                    if (string.IsNullOrEmpty(r.ActStartTime)) r.ActStartTime = r.ORDER_ACT_STRT_TIME ?? string.Empty;
                                    if (string.IsNullOrEmpty(r.ActualEnd)) r.ActualEnd = r.ORDER_ACT_FIN_DATE ?? string.Empty;
                                    if (string.IsNullOrEmpty(r.ActFinish)) r.ActFinish = r.ORDER_ACT_FIN_TIME ?? string.Empty;
                                    if (string.IsNullOrEmpty(r.BscStart)) r.BscStart = r.ORDER_START_DATE ?? string.Empty;
                                    if (string.IsNullOrEmpty(r.BasicFin)) r.BasicFin = r.ORDER_FINISH_DATE ?? string.Empty;
                                }
                                var sync = new SyncOperation() { CreatedOn = DateTime.Now, HostName = "localhost", SapNotifications = recordsList.ToArray(), FileName = filename };
                                _unitofwork.SyncOperation.Insert(sync);
                                await _unitofwork.SaveAsync();

                                notifications.Add(filename, sync.SapNotifications);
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

        /// <summary>
        /// Simulasi sync dari file CSV lokal (tanpa FTP). 
        /// Membaca file, parse ke SapNotification, insert ke SyncOperation + SapNotifications, lalu AddOrUpdateAssetIntegrity.
        /// Digunakan untuk testing agar data tampil di /ReliabilityStatus.
        /// </summary>
        /// <param name="localFilePath">Path absolut ke file CSV (mis. /Users/.../4. -20250101-DEV.csv)</param>
        public async Task ImportFromLocalFileAsync(string localFilePath)
        {
            if (string.IsNullOrWhiteSpace(localFilePath) || !File.Exists(localFilePath))
            {
                throw new FileNotFoundException("File tidak ditemukan.", localFilePath);
            }

            using (var scope = _provider.CreateScope())
            {
                _unitofwork = scope.ServiceProvider.GetRequiredService<IUnitOfWork>();
                var fileName = Path.GetFileName(localFilePath);
                _logger.Debug($"[Simulate] importing SAP Notification from local file: {localFilePath}");

                var config = new CsvConfiguration(CultureInfo.InvariantCulture)
                {
                    Delimiter = ";",
                    BadDataFound = null,
                    HeaderValidated = null,
                    MissingFieldFound = null
                };

                List<SapNotification> recordsList;
                using (var reader = new StreamReader(localFilePath))
                using (var csv = new CsvReader(reader, config))
                {
                    recordsList = csv.GetRecords<SapNotification>().ToList();
                }

                _logger.Debug($"[Simulate] Parsed {recordsList.Count} records from CSV");

                // Post-process: isi kolom dari format FTP/extended jika kosong (agar sama dengan import CSV)
                int processedCount = 0;
                foreach (var r in recordsList)
                {
                    // Map kolom utama yang digunakan oleh ReliabilityStatus
                    // Type: dari ORDER_TYPE atau NOTIF_TYPE (jika ada di CSV)
                    if (string.IsNullOrEmpty(r.Type)) 
                    {
                        r.Type = r.ORDER_TYPE ?? string.Empty;
                        // Jika masih kosong, coba ambil dari NOTIF_TYPE (jika ada property-nya)
                        // Catatan: NOTIF_TYPE tidak ada di model, jadi kita hanya pakai ORDER_TYPE
                    }
                    
                    // OrderNo: dari ORDER_NUMBER
                    if (string.IsNullOrEmpty(r.OrderNo)) r.OrderNo = r.ORDER_NUMBER ?? string.Empty;
                    
                    // Description: dari NOTIF_DESCRIPTION atau ORDER_DESCRIPTION
                    if (string.IsNullOrEmpty(r.Description)) r.Description = r.NOTIF_DESCRIPTION ?? r.ORDER_DESCRIPTION ?? string.Empty;
                    
                    // MAT: dari PM_ACT_TYPE
                    if (string.IsNullOrEmpty(r.MAT)) r.MAT = r.PM_ACT_TYPE ?? string.Empty;
                    
                    // Date fields
                    if (string.IsNullOrEmpty(r.ActStart)) r.ActStart = r.ORDER_ACT_STRT_DATE ?? string.Empty;
                    if (string.IsNullOrEmpty(r.ActStartTime)) r.ActStartTime = r.ORDER_ACT_STRT_TIME ?? string.Empty;
                    if (string.IsNullOrEmpty(r.ActualEnd)) r.ActualEnd = r.ORDER_ACT_FIN_DATE ?? string.Empty;
                    if (string.IsNullOrEmpty(r.ActFinish)) r.ActFinish = r.ORDER_ACT_FIN_TIME ?? string.Empty;
                    if (string.IsNullOrEmpty(r.BscStart)) r.BscStart = r.ORDER_START_DATE ?? string.Empty;
                    if (string.IsNullOrEmpty(r.BasicFin)) r.BasicFin = r.ORDER_FINISH_DATE ?? string.Empty;
                    
                    // Pastikan kolom yang digunakan untuk query terisi
                    // SystemStatus dan UserStatus dari NOTIF_SYSTEM_STATUS dan NOTIF_USER_STATUS (sudah ter-map otomatis)
                    // Priority dari CSV header PRIORITY (harus ter-map otomatis)
                    // FunctionalLocation dari FUNCTIONAL_LOCATION (sudah ter-map otomatis)
                    // MnWkCtr dari MAIN_WORK_CTR (harus ter-map otomatis dengan [Name("MAIN_WORK_CTR")])
                    
                    processedCount++;
                    if (processedCount <= 3)
                    {
                        _logger.Debug($"[Simulate] Sample record {processedCount}: NOTIF_NUMBER={r.NOTIF_NUMBER}, Type={r.Type}, OrderNo={r.OrderNo}, Description={r.Description?.Substring(0, Math.Min(50, r.Description?.Length ?? 0))}, FUNCTIONAL_LOCATION={r.FUNCTIONAL_LOCATION}, ORDER_SYS_STATUS={r.ORDER_SYS_STATUS}, MnWkCtr={r.MnWkCtr}, Priority={r.Priority}");
                    }
                }
                
                _logger.Debug($"[Simulate] Post-processed {processedCount} records");

                var sync = new SyncOperation
                {
                    CreatedOn = DateTime.Now,
                    HostName = "localhost",
                    FileName = fileName.Length > 230 ? fileName.Substring(0, 230) : fileName,
                    SapNotifications = recordsList
                };
                _unitofwork.SyncOperation.Insert(sync);
                await _unitofwork.SaveAsync();
                
                _logger.Debug($"[Simulate] Inserted SyncOperation ID={sync.ID} with {recordsList.Count} SapNotifications");

                var notifications = new Dictionary<string, IEnumerable<SapNotification>>
                {
                    { fileName, recordsList }
                };
                await _unitofwork.SapNotification.AddOrUpdateAssetIntegrity(notifications, scope);

                // Verifikasi: cek apakah data benar-benar ter-insert
                var countAfterInsert = _unitofwork.SapNotification.Get().Count();
                _logger.Debug($"[Simulate] Total SapNotifications in DB after insert: {countAfterInsert}");
                
                if (countAfterInsert == 0)
                {
                    _logger.Warning("[Simulate] PERINGATAN: Tidak ada data SapNotification di database setelah insert!");
                }
                else
                {
                    var sampleData = _unitofwork.SapNotification.Get().Take(3).ToList();
                    foreach (var sample in sampleData)
                    {
                        _logger.Debug($"[Simulate] Sample DB record: ID={sample.ID}, NOTIF_NUMBER={sample.NOTIF_NUMBER}, Type={sample.Type}, OrderNo={sample.OrderNo}, FUNCTIONAL_LOCATION={sample.FUNCTIONAL_LOCATION}");
                    }
                }

                _logger.Debug($"[Simulate] selesai. {recordsList.Count} notifikasi diimport dari {fileName}");
            }
        }

    }

}
