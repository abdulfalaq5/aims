using Aims.Application.Repositories;
using AutoMapper;
using HCML.Data.Models;
using HCML.Web.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Globalization;
using Microsoft.AspNetCore.Http;
using CsvHelper;
using CsvHelper.Configuration;
using Serilog;
using ILogger = Serilog.ILogger;
using Microsoft.Extensions.DependencyInjection;

namespace HCML.Web.Controllers;

public class ReliabilityStatusController : BaseController
{
    private readonly IServiceProvider _serviceProvider;
    private readonly ILogger _logger;

    public ReliabilityStatusController(
        IUnitOfWork unitOfWork, 
        IMapper mapper, 
        IHttpContextAccessor httpContextAccessor,
        IServiceProvider serviceProvider) 
        : base(unitOfWork, mapper, httpContextAccessor)
    {
        _serviceProvider = serviceProvider;
        _logger = Log.ForContext<ReliabilityStatusController>();
    }

    public IActionResult Index()
    {
        return View();
    }

    [HttpPost]
    public IActionResult GetWorkOrders(
        string? assetCategory,
        string? workCenter,
        string? pmCmType,
        string? status,
        string? priority,
        string? startDate,
        string? endDate)
    {
        var request = MapDataTableRequest();
        
        // Query dari SapNotification
        var allNotifications = _unitofwork.SapNotification.Get();
        var query = allNotifications.AsQueryable();

        // Apply filters
        if (!string.IsNullOrEmpty(assetCategory))
        {
            // Filter berdasarkan asset category jika ada mapping
        }

        if (!string.IsNullOrEmpty(workCenter))
        {
            // Filter berdasarkan work center
        }

        if (!string.IsNullOrEmpty(pmCmType))
        {
            // PM_ACT_TYPE untuk membedakan PM/CM
            if (pmCmType == "PM")
            {
                query = query.Where(x => x.PM_ACT_TYPE != null && x.PM_ACT_TYPE.Contains("PM"));
            }
            else if (pmCmType == "CM")
            {
                query = query.Where(x => x.PM_ACT_TYPE != null && x.PM_ACT_TYPE.Contains("CM"));
            }
        }

        if (!string.IsNullOrEmpty(status))
        {
            query = query.Where(x => x.ORDER_SYS_STATUS != null && x.ORDER_SYS_STATUS.Contains(status));
        }

        DateTime? startDateParsed = null;
        DateTime? endDateParsed = null;
        
        if (!string.IsNullOrEmpty(startDate) && DateTime.TryParse(startDate, out var start))
        {
            startDateParsed = start;
        }

        if (!string.IsNullOrEmpty(endDate) && DateTime.TryParse(endDate, out var end))
        {
            endDateParsed = end;
        }

        // Search
        if (!string.IsNullOrEmpty(request.SearchValue))
        {
            var searchValue = request.SearchValue.ToLower();
            query = query.Where(x => 
                (x.ORDER_NUMBER != null && x.ORDER_NUMBER.ToLower().Contains(searchValue)) ||
                (x.ORDER_DESCRIPTION != null && x.ORDER_DESCRIPTION.ToLower().Contains(searchValue)) ||
                (x.FUNCTIONAL_LOCATION != null && x.FUNCTIONAL_LOCATION.ToLower().Contains(searchValue)) ||
                (x.FUNCTLOC_DESCRP != null && x.FUNCTLOC_DESCRP.ToLower().Contains(searchValue))
            );
        }

        // Apply date filters after converting to list (because TryParseExact with out parameter can't be used in expression tree)
        var allData = query.ToList();
        
        if (startDateParsed.HasValue)
        {
            allData = allData.Where(x => 
            {
                if (x.ORDER_ACT_STRT_DATE != null && DateTime.TryParseExact(x.ORDER_ACT_STRT_DATE, "yyyyMMdd", CultureInfo.InvariantCulture, DateTimeStyles.None, out var dt))
                {
                    if (dt >= startDateParsed.Value) return true;
                }
                if (x.ORDER_START_DATE != null && DateTime.TryParseExact(x.ORDER_START_DATE, "yyyyMMdd", CultureInfo.InvariantCulture, DateTimeStyles.None, out var dt2))
                {
                    if (dt2 >= startDateParsed.Value) return true;
                }
                return false;
            }).ToList();
        }

        if (endDateParsed.HasValue)
        {
            allData = allData.Where(x => 
            {
                if (x.ORDER_ACT_FIN_DATE != null && DateTime.TryParseExact(x.ORDER_ACT_FIN_DATE, "yyyyMMdd", CultureInfo.InvariantCulture, DateTimeStyles.None, out var dt))
                {
                    if (dt <= endDateParsed.Value) return true;
                }
                if (x.ORDER_FINISH_DATE != null && DateTime.TryParseExact(x.ORDER_FINISH_DATE, "yyyyMMdd", CultureInfo.InvariantCulture, DateTimeStyles.None, out var dt2))
                {
                    if (dt2 <= endDateParsed.Value) return true;
                }
                return false;
            }).ToList();
        }

        // Get total count before pagination
        var totalRecords = allData.Count;

        // Sorting
        IEnumerable<SapNotification> sortedData = allData;
        if (!string.IsNullOrEmpty(request.SortColumn))
        {
            sortedData = request.SortColumnDirection == "desc" 
                ? allData.OrderByDescending(x => x.ORDER_NUMBER)
                : allData.OrderBy(x => x.ORDER_NUMBER);
        }
        else
        {
            sortedData = allData.OrderByDescending(x => x.ORDER_NUMBER);
        }

        // Pagination
        var data = sortedData
            .Skip(request.Start)
            .Take(request.PageSize)
            .ToList();

        // Map to ViewModel
        var result = data.Select(x => new WorkOrderViewModel
        {
            Id = x.ID,
            OrderNumber = x.ORDER_NUMBER ?? string.Empty,
            OrderDescription = x.ORDER_DESCRIPTION ?? string.Empty,
            FunctionalLocation = x.FUNCTIONAL_LOCATION ?? string.Empty,
            FlocDescription = x.FUNCTLOC_DESCRP ?? string.Empty,
            WorkCenter = ExtractWorkCenter(x.FUNCTIONAL_LOCATION),
            Priority = ExtractPriority(x.ORDER_DESCRIPTION),
            PmActType = x.PM_ACT_TYPE ?? string.Empty,
            ActivityCode = string.Empty, // Tidak ada di SapNotification
            ActivityText = x.ORDER_DESCRIPTION ?? string.Empty,
            ActualStartDateTime = ParseDateTime(x.ORDER_ACT_STRT_DATE, x.ORDER_ACT_STRT_TIME),
            ActualFinishDateTime = ParseDateTime(x.ORDER_ACT_FIN_DATE, x.ORDER_ACT_FIN_TIME),
            SystemStatus = x.ORDER_SYS_STATUS ?? string.Empty,
            UserStatus = x.ORDER_USR_STATUS ?? string.Empty
        }).ToList();

        var response = new DataTableResponse<WorkOrderViewModel>
        {
            Draw = request.Draw,
            RecordsTotal = totalRecords,
            RecordsFiltered = totalRecords,
            Data = result
        };

        return Ok(response);
    }

    [HttpGet]
    public IActionResult GetKPIData(
        string? assetCategory,
        string? workCenter,
        string? pmCmType,
        string? status,
        string? priority,
        string? startDate,
        string? endDate)
    {
        var allNotifications = _unitofwork.SapNotification.Get();
        var query = allNotifications.AsQueryable();

        // Apply same filters as GetWorkOrders
        if (!string.IsNullOrEmpty(pmCmType))
        {
            if (pmCmType == "PM")
            {
                query = query.Where(x => x.PM_ACT_TYPE != null && x.PM_ACT_TYPE.Contains("PM"));
            }
            else if (pmCmType == "CM")
            {
                query = query.Where(x => x.PM_ACT_TYPE != null && x.PM_ACT_TYPE.Contains("CM"));
            }
        }

        if (!string.IsNullOrEmpty(status))
        {
            query = query.Where(x => x.ORDER_SYS_STATUS != null && x.ORDER_SYS_STATUS.Contains(status));
        }

        var totalPM = query.Count(x => x.PM_ACT_TYPE != null && x.PM_ACT_TYPE.Contains("PM"));
        var totalCM = query.Count(x => x.PM_ACT_TYPE != null && x.PM_ACT_TYPE.Contains("CM"));
        var openCM = query.Count(x => 
            (x.PM_ACT_TYPE != null && x.PM_ACT_TYPE.Contains("CM")) &&
            (x.ORDER_SYS_STATUS != null && (x.ORDER_SYS_STATUS.Contains("CRTD") || x.ORDER_SYS_STATUS.Contains("REL")))
        );
        var closedCM = query.Count(x => 
            (x.PM_ACT_TYPE != null && x.PM_ACT_TYPE.Contains("CM")) &&
            (x.ORDER_SYS_STATUS != null && (x.ORDER_SYS_STATUS.Contains("TECO") || x.ORDER_SYS_STATUS.Contains("CLSD")))
        );

        var kpiData = new ReliabilityStatusKPIData
        {
            TotalPM = totalPM,
            TotalCM = totalCM,
            OpenCM = openCM,
            ClosedCM = closedCM
        };

        return Ok(kpiData);
    }

    [HttpGet]
    public IActionResult GetChartData(
        string? assetCategory,
        string? workCenter,
        string? pmCmType,
        string? status,
        string? priority,
        string? startDate,
        string? endDate)
    {
        var allNotifications = _unitofwork.SapNotification.Get();
        var query = allNotifications.AsQueryable();

        // Apply filters
        if (!string.IsNullOrEmpty(pmCmType))
        {
            if (pmCmType == "PM")
            {
                query = query.Where(x => x.PM_ACT_TYPE != null && x.PM_ACT_TYPE.Contains("PM"));
            }
            else if (pmCmType == "CM")
            {
                query = query.Where(x => x.PM_ACT_TYPE != null && x.PM_ACT_TYPE.Contains("CM"));
            }
        }

        // Distribution by Work Center
        var distributionData = query
            .Where(x => x.FUNCTIONAL_LOCATION != null)
            .GroupBy(x => ExtractWorkCenter(x.FUNCTIONAL_LOCATION))
            .Select(g => new { WorkCenter = g.Key, Count = g.Count() })
            .ToList();

        var distributionLabels = distributionData.Select(x => x.WorkCenter).ToList();
        var distributionCounts = distributionData.Select(x => x.Count).ToList();

        // Trend data (last 12 months) - convert to list first to avoid expression tree issues
        var allDataForTrend = query.ToList();
        var trendLabels = new List<string>();
        var trendData = new List<int>();
        
        for (int i = 11; i >= 0; i--)
        {
            var month = DateTime.Now.AddMonths(-i);
            var monthStart = new DateTime(month.Year, month.Month, 1);
            var monthEnd = monthStart.AddMonths(1).AddDays(-1);
            
            var cmCount = allDataForTrend.Count(x => 
            {
                if (x.PM_ACT_TYPE != null && x.PM_ACT_TYPE.Contains("CM") && x.ORDER_ACT_STRT_DATE != null)
                {
                    if (DateTime.TryParseExact(x.ORDER_ACT_STRT_DATE, "yyyyMMdd", CultureInfo.InvariantCulture, DateTimeStyles.None, out var dt))
                    {
                        return dt >= monthStart && dt <= monthEnd;
                    }
                }
                return false;
            });
            
            trendLabels.Add(month.ToString("MMM yyyy"));
            trendData.Add(cmCount);
        }

        var chartData = new ReliabilityStatusChartData
        {
            DistributionLabels = distributionLabels,
            DistributionData = distributionCounts,
            TrendLabels = trendLabels,
            TrendData = trendData
        };

        return Ok(chartData);
    }

    [HttpGet]
    public IActionResult GetLastUpdatedTime()
    {
        // Get latest sync operation time
        var latestSync = _unitofwork.SyncOperation.Get()
            .OrderByDescending(x => x.ID)
            .FirstOrDefault();

        var lastUpdated = latestSync?.CreatedOn ?? DateTime.Now;

        return Ok(new { lastUpdated = lastUpdated.ToString("yyyy-MM-dd HH:mm:ss") });
    }

    private string ExtractWorkCenter(string? functionalLocation)
    {
        if (string.IsNullOrEmpty(functionalLocation))
            return "Unknown";

        // Extract work center from functional location
        // Format: Usually contains work center code
        if (functionalLocation.Contains("MECH", StringComparison.OrdinalIgnoreCase))
            return "Mech";
        if (functionalLocation.Contains("ELECT", StringComparison.OrdinalIgnoreCase))
            return "Elect";
        if (functionalLocation.Contains("INST", StringComparison.OrdinalIgnoreCase))
            return "Inst";

        return "Other";
    }

    private string ExtractPriority(string? orderDescription)
    {
        if (string.IsNullOrEmpty(orderDescription))
            return "Low";

        var desc = orderDescription.ToUpper();
        if (desc.Contains("HIGH") || desc.Contains("URGENT") || desc.Contains("CRITICAL"))
            return "HIGH";
        if (desc.Contains("MEDIUM") || desc.Contains("MED"))
            return "Medium";

        return "Low";
    }

    private string ParseDateTime(string? date, string? time)
    {
        if (string.IsNullOrEmpty(date))
            return string.Empty;

        if (DateTime.TryParseExact($"{date} {time ?? "000000"}", "yyyyMMdd HHmmss", 
            CultureInfo.InvariantCulture, DateTimeStyles.None, out var result))
        {
            return result.ToString("yyyy-MM-dd HH:mm:ss");
        }

        if (DateTime.TryParseExact(date, "yyyyMMdd", 
            CultureInfo.InvariantCulture, DateTimeStyles.None, out var result2))
        {
            return result2.ToString("yyyy-MM-dd");
        }

        return string.Empty;
    }

    /// <summary>
    /// Import CSV file dari SAP dan simpan ke SyncOperation (tanpa update data)
    /// </summary>
    [HttpPost]
    public async Task<IActionResult> ImportCsvFromSap(IFormFile csvFile)
    {
        try
        {
            if (csvFile == null || csvFile.Length == 0)
            {
                return BadRequest(new { success = false, message = "File CSV tidak ditemukan atau kosong." });
            }

            if (!csvFile.FileName.EndsWith(".csv", StringComparison.OrdinalIgnoreCase))
            {
                return BadRequest(new { success = false, message = "File harus berformat CSV." });
            }

            _logger.Information($"Memulai import CSV dari SAP: {csvFile.FileName}");

            // Parse CSV file
            var config = new CsvConfiguration(CultureInfo.InvariantCulture)
            {
                Delimiter = ";",
                BadDataFound = null,
                HeaderValidated = null,
                MissingFieldFound = null
            };

            List<SapNotification> records;
            using (var reader = new StreamReader(csvFile.OpenReadStream()))
            using (var csv = new CsvReader(reader, config))
            {
                try
                {
                    records = csv.GetRecords<SapNotification>().ToList();
                }
                catch (Exception ex)
                {
                    _logger.Error(ex, $"Error parsing CSV file: {csvFile.FileName}");
                    return BadRequest(new { success = false, message = $"Error parsing CSV: {ex.Message}" });
                }
            }

            if (records == null || !records.Any())
            {
                return BadRequest(new { success = false, message = "Tidak ada data yang ditemukan di file CSV." });
            }

            // Simpan ke SyncOperation
            var syncOperation = new SyncOperation
            {
                CreatedOn = DateTime.Now,
                HostName = HttpContext.Connection.RemoteIpAddress?.ToString() ?? "localhost",
                SapNotifications = records.ToArray(),
                FileName = csvFile.FileName
            };

            _unitofwork.SyncOperation.Insert(syncOperation);
            await _unitofwork.SaveAsync();

            _logger.Information($"Berhasil import {records.Count} records dari file {csvFile.FileName}");

            return Ok(new 
            { 
                success = true, 
                message = $"Berhasil import {records.Count} records dari file {csvFile.FileName}",
                recordsCount = records.Count,
                syncOperationId = syncOperation.ID
            });
        }
        catch (Exception ex)
        {
            _logger.Error(ex, $"Error importing CSV from SAP: {csvFile?.FileName}");
            return StatusCode(500, new { success = false, message = $"Error: {ex.Message}" });
        }
    }

    /// <summary>
    /// Update data dari SyncOperation yang sudah di-import (proses update Asset Integrity, Work Pack, dll)
    /// </summary>
    [HttpPost]
    public async Task<IActionResult> UpdateDataFromSap(int? syncOperationId = null)
    {
        try
        {
            _logger.Information("Memulai proses update data dari SAP");

            using (var scope = _serviceProvider.CreateScope())
            {
                var unitOfWork = scope.ServiceProvider.GetRequiredService<IUnitOfWork>();

                Dictionary<string, IEnumerable<SapNotification>> notifications;

                if (syncOperationId.HasValue)
                {
                    // Update dari sync operation tertentu
                    var syncOperation = unitOfWork.SyncOperation.Get(x => x.ID == syncOperationId.Value).FirstOrDefault();
                    if (syncOperation == null)
                    {
                        return NotFound(new { success = false, message = $"SyncOperation dengan ID {syncOperationId.Value} tidak ditemukan." });
                    }

                    notifications = new Dictionary<string, IEnumerable<SapNotification>>
                    {
                        { syncOperation.FileName, syncOperation.SapNotifications }
                    };
                }
                else
                {
                    // Update dari semua sync operation yang belum diproses
                    // Ambil semua sync operation yang belum diproses (bisa ditambahkan flag IsProcessed jika diperlukan)
                    var allSyncOperations = unitOfWork.SyncOperation.Get()
                        .OrderByDescending(x => x.CreatedOn)
                        .ToList();

                    if (!allSyncOperations.Any())
                    {
                        return BadRequest(new { success = false, message = "Tidak ada data SyncOperation yang ditemukan." });
                    }

                    notifications = new Dictionary<string, IEnumerable<SapNotification>>();
                    foreach (var syncOp in allSyncOperations)
                    {
                        if (syncOp.SapNotifications != null && syncOp.SapNotifications.Any())
                        {
                            notifications.Add(syncOp.FileName, syncOp.SapNotifications);
                        }
                    }
                }

                if (!notifications.Any())
                {
                    return BadRequest(new { success = false, message = "Tidak ada data untuk diproses." });
                }

                // Proses update melalui repository
                await unitOfWork.SapNotification.AddOrUpdateAssetIntegrity(notifications, scope);

                _logger.Information($"Berhasil update data dari {notifications.Count} file(s)");

                var totalRecords = notifications.Values.Sum(x => x.Count());

                return Ok(new 
                { 
                    success = true, 
                    message = $"Berhasil update data dari {notifications.Count} file(s), total {totalRecords} records",
                    filesProcessed = notifications.Count,
                    totalRecords = totalRecords
                });
            }
        }
        catch (Exception ex)
        {
            _logger.Error(ex, "Error updating data from SAP");
            return StatusCode(500, new { success = false, message = $"Error: {ex.Message}" });
        }
    }
}

