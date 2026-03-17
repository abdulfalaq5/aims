using HCML.Web.Providers.QuartzJobs;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Quartz;
using Serilog;
using ILogger = Serilog.ILogger;

namespace HCML.Web.Controllers;

/// <summary>
/// Controller khusus untuk trigger Quartz cron jobs secara manual (untuk testing/simulasi).
/// Tidak memerlukan autentikasi agar dapat dipanggil langsung via curl.
/// </summary>
[ApiController]
[AllowAnonymous]
[Route("api/cron")]
public class CronTriggerController : ControllerBase
{
    private readonly ISchedulerFactory _schedulerFactory;
    private readonly ILogger _logger;

    public CronTriggerController(ISchedulerFactory schedulerFactory)
    {
        _schedulerFactory = schedulerFactory;
        _logger = Log.ForContext<CronTriggerController>();
    }

    /// <summary>
    /// Trigger ImportSapNotification job - ambil file hari ini saja (filter tanggal aktif).
    /// </summary>
    [HttpPost("import-sap")]
    public async Task<IActionResult> TriggerImportSap()
    {
        try
        {
            _logger.Information("[API] Manually triggering ImportSapNotification (allFiles=false)");
            var sch = await _schedulerFactory.GetScheduler();
            var dataMap = new JobDataMap();
            dataMap["allFiles"] = false;
            await sch.TriggerJob(new JobKey(nameof(ImportSapNotification)), dataMap);
            return Ok(new { message = "ImportSapNotification job triggered (allFiles=false)", timestamp = DateTime.Now });
        }
        catch (Exception ex)
        {
            _logger.Error(ex, "[API] Error triggering ImportSapNotification");
            return StatusCode(500, new { error = ex.Message });
        }
    }

    /// <summary>
    /// Trigger ImportSapNotification job - ambil SEMUA file di FTP (tanpa filter tanggal).
    /// Gunakan ini untuk simulasi / import file lama seperti HM02-20250101-DEV.csv.
    /// </summary>
    [HttpPost("import-sap-all")]
    public async Task<IActionResult> TriggerImportSapAllFiles()
    {
        try
        {
            _logger.Information("[API] Manually triggering ImportSapNotification (allFiles=true)");
            var sch = await _schedulerFactory.GetScheduler();
            var dataMap = new JobDataMap();
            dataMap["allFiles"] = true;
            await sch.TriggerJob(new JobKey(nameof(ImportSapNotification)), dataMap);
            return Ok(new { message = "ImportSapNotification job triggered (allFiles=true)", timestamp = DateTime.Now });
        }
        catch (Exception ex)
        {
            _logger.Error(ex, "[API] Error triggering ImportSapNotification allFiles");
            return StatusCode(500, new { error = ex.Message });
        }
    }

    /// <summary>
    /// Cek status Quartz scheduler saat ini.
    /// </summary>
    [HttpGet("status")]
    public async Task<IActionResult> GetStatus()
    {
        try
        {
            var sch = await _schedulerFactory.GetScheduler();
            var isStarted = sch.IsStarted;
            var isShutdown = sch.IsShutdown;

            var importSapStatus = await sch.GetTriggerState(new TriggerKey(nameof(ImportSapNotification)));
            var importSapTrigger = await sch.GetTrigger(new TriggerKey(nameof(ImportSapNotification)));

            return Ok(new
            {
                schedulerStarted = isStarted,
                schedulerShutdown = isShutdown,
                importSapNotification = new
                {
                    status = importSapTrigger != null ? importSapStatus.ToString() : "NOT_REGISTERED",
                    nextFireTime = importSapTrigger?.GetNextFireTimeUtc()?.AddHours(7).ToString("yyyy-MM-dd HH:mm:ss") ?? "N/A"
                }
            });
        }
        catch (Exception ex)
        {
            _logger.Error(ex, "[API] Error getting scheduler status");
            return StatusCode(500, new { error = ex.Message });
        }
    }
}
