using Aims.Application.Repositories;
using Aims.Application.ViewModels;
using AutoMapper;
using HCML.Data.ViewModels;
using HCML.Utility;
using HCML.Web.Hubs;
using HCML.Web.Models;
using HCML.Web.Providers;
using HCML.Web.Providers.QuartzJobs;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Quartz;
using Serilog;
using ILogger = Serilog.ILogger;

namespace HCML.Web.Controllers;

public class WorkPackController : BaseController
{
    private readonly ExportWorkPack _exportWorkPack;
    private readonly FileExporter _fileExporter;
    private readonly ImportSapNotification _importSapNotification;
    private readonly NotificationHub _NotificationHub;
    private readonly ISchedulerFactory _sch;
    private readonly IWorkpackGenerator _workpackGenerator;
    private readonly IWorkPackRawSqlRepository _wpRepository;
    private readonly ILogger logger;

    public WorkPackController(IUnitOfWork ofWork, IMapper mapper,
        NotificationHub notificationHub,
        FileExporter exporter,
        IWorkpackGenerator workpackGenerator,
        ExportWorkPack exportWorkPack,
        //IBackgroundJobClient calc,
        ImportSapNotification importSapNotification,
        ISchedulerFactory sch,
        IWorkPackRawSqlRepository wpRepository) : base(ofWork, mapper)
    {
        _fileExporter = exporter;
        logger = Log.ForContext<WorkPackController>();
        _NotificationHub = notificationHub;
        _workpackGenerator = workpackGenerator;
        //BackgroundJob = calc;
        _exportWorkPack = exportWorkPack;
        _importSapNotification = importSapNotification;
        _sch = sch;
        _wpRepository = wpRepository;
    }

    public IActionResult AllData(DateTime dtstart, DateTime dtend, string assetType)
    {
        if (dtstart == DateTime.MinValue)
            dtstart = DateTime.Now;
        if (dtend == DateTime.MinValue)
            dtend = DateTime.Now;
        var request = MapDataTableRequest();
        var data = _wpRepository.Query(request, dtstart, dtend, assetType);
        return Ok(data);
    }

    public IActionResult Index()
    {
        var data = new WorkPackList();
        SetViewBags();
        return View(data);
    }

    private void SetViewBags()
    {
        ViewBag.AssetTypes = new SelectList(WorkPackAssetTypes.All);
    }

    public IActionResult Edit(int id)
    {
        var data = _unitofwork.WorkPack.GetOne(id);
        SetViewBags();
        return View(data);
    }


    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Edit(int id,
        [Bind("InstructionRemarks,InspectionScope,StartDate,TargetDate,NumberOfCapacities,Duration,Work")]
        WorkPackViewModel data)
    {
        if (ModelState.IsValid)
        {
            int newid;
            data.ModifiedBy = User.Identity.Name;
            data.ModifiedOn = DateTime.Now;

            var res = _unitofwork.WorkPack.Edit(id, data, out newid);
            return RedirectToAction("Details", new { id = newid });
        }

        return View(data);
    }

    public IActionResult Delete(int id)
    {
        var data = _unitofwork.WorkPack.GetOne(id);
        return View(data);
    }

    [HttpPost]
    [ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public IActionResult DeleteConfirmed(int id)
    {
        var data = _unitofwork.WorkPack.GetById(id);
        _unitofwork.WorkPack.Delete(data);
        _unitofwork.Save();
        return RedirectToAction(nameof(Index));
    }

    public IActionResult Details(int id)
    {
        var data = _unitofwork.WorkPack.GetOne(id);
        return View(data);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(WorkPackViewModel viewmodel)
    {
        if (ModelState.IsValid)
        {
            viewmodel.CreatedBy = User.Identity.Name;
            viewmodel.CreatedOn = DateTime.Now;

            int newid;
            var res = await _unitofwork.WorkPack.Create(viewmodel);
            newid = res.Item2;
            return RedirectToAction("Details", new { id = newid });
        }

        SetViewBags();
        return View(viewmodel);
    }

    public IActionResult Create()
    {
        var model = new WorkPackViewModel();
        SetViewBags();
        return View(model);
    }

    public IActionResult Schedule(string monthYear)
    {
        var ws = new WorkpackSchedule(monthYear);
        return View(ws);
    }


    public IActionResult Export(DateTime? startdate, DateTime? enddate)
    {
        var searchmodel = new WorkPackSearchViewModel();
        searchmodel.Data = new List<WorkPackViewModel>();
        if (startdate.HasValue && enddate.HasValue)
        {
            searchmodel.Data = _unitofwork.WorkPack.GetByDate(startdate.Value, enddate.Value, WorkPackStatus.Scheduled);
            searchmodel.StartDate = startdate.Value;
            searchmodel.EndDate = enddate.Value;
        }

        return View(searchmodel);
    }

    [HttpPost]
    [Authorize(Roles = RoleStatic.SuperAdmin)]
    public async Task<IActionResult> BulkCreateByTypes(DateTime? start, string[] types)
    {
        if (start == null)
            start = DateTime.Now;
        var scheduler = await _sch.GetScheduler();
        await scheduler.Start();
        var assettypes = string.Join(',', types);
        var job = JobBuilder.Create<GenerateWorkPack>()
            .WithIdentity(nameof(GenerateWorkPack))
            .UsingJobData("createdby", User.Identity.Name)
            .UsingJobData("start", start.ToString())
            .UsingJobData("assettypes", assettypes)
            .Build();
        var trigger = TriggerBuilder.Create()
            .WithIdentity(nameof(GenerateWorkPack))
            .StartNow()
            .WithSimpleSchedule(x => x
                .WithIntervalInHours(4)
            )
            .Build();


        await scheduler.ScheduleJob(job, trigger);
        return Ok();
    }

    [HttpPost]
    [Authorize(Roles = RoleStatic.SuperAdmin)]
    public async Task<IActionResult> BulkCreate(DateTime? start)
    {
        if (start == null)
            start = DateTime.Now;


        //BackgroundJob.Enqueue<GenerateWorkPack>(x =>

        //   x.Run(start, User.Identity.Name)

        //    );


        var scheduler = await _sch.GetScheduler();
        await scheduler.Start();

        var job = JobBuilder.Create<GenerateWorkPack>()
            .WithIdentity(nameof(GenerateWorkPack))
            .UsingJobData("createdby", User.Identity.Name)
            .UsingJobData("start", start.ToString())
            .Build();
        var trigger = TriggerBuilder.Create()
            .WithIdentity(nameof(GenerateWorkPack))
            .StartNow()
            .WithSimpleSchedule(x => x
                .WithIntervalInHours(4)
            )
            .Build();


        await scheduler.ScheduleJob(job, trigger);
        return Ok();
    }

    [HttpPost]
    public async Task<IActionResult> TestFtpAsync()
    {
        try
        {
            //ExportWorkPack exportWorkPack = new ExportWorkPack(_unitofwork, _fileExporter);

            await _exportWorkPack.Run();
            await _NotificationHub.SendSuccess("Export workpack", "Export workpack success.");
        }
        catch (Exception ex)
        {
            logger.Error(ex, "Error ");
            await _NotificationHub.SendError("Export workpack", $"Export workpack Error {ex}.");
        }

        return Ok();
    }

    [HttpPost]
    public async Task<IActionResult> ImportSapNotificationAsync([FromForm] bool readAllFiles)
    {
        try
        {
            //ImportSapNotification importSapNotification = new ImportSapNotification(_unitofwork, _fileExporter);
            //IDictionary<string, object> d = new Dictionary<string, object>();
            //d.Add("run", run);
            //d.Add("methodologyId", data.PlatformMethodologyID);
            //d.Add("platformids", platforms);

            //d.Add("allFiles", true);
            //JobDataMap jm = new JobDataMap(d);
            _importSapNotification.allFiles = readAllFiles;
            await _importSapNotification.Run();
            //await _NotificationHub.SendSuccess("Import SAP Notif ", "Import Notif success.");
        }
        catch (Exception ex)
        {
            logger.Error(ex, "Error ");
            await _NotificationHub.SendError("Import SAP Notif", $"Import Notif  Error {ex}.");
        }

        return Ok();
    }

    /// <summary>
    /// Simulasi sync SAP Notification dari file CSV lokal (tanpa FTP).
    /// Gunakan untuk testing: data dari CSV akan di-import ke SapNotifications dan tampil di /ReliabilityStatus.
    /// </summary>
    /// <param name="filePath">Path absolut ke file CSV (contoh: /Users/.../4. -20250101-DEV.csv)</param>
    [AllowAnonymous] // Sementara untuk testing - HAPUS di production!
    [HttpPost]
    public async Task<IActionResult> ImportSapNotificationSimulate([FromQuery] string filePath)
    {
        try
        {
            if (string.IsNullOrWhiteSpace(filePath))
            {
                return BadRequest(new { success = false, message = "filePath wajib diisi. Contoh: ?filePath=/path/ke/4. -20250101-DEV.csv" });
            }
            if (!System.IO.File.Exists(filePath))
            {
                return BadRequest(new { success = false, message = $"File tidak ditemukan: {filePath}" });
            }

            await _importSapNotification.ImportFromLocalFileAsync(filePath);
            if (_NotificationHub != null)
            {
                await _NotificationHub.SendSuccess("Import SAP Notif (Simulasi)", "Import dari file lokal berhasil. Data seharusnya tampil di /ReliabilityStatus.");
            }
            return Ok(new { success = true, message = "Import berhasil. Cek http://localhost:5001/ReliabilityStatus" });
        }
        catch (Exception ex)
        {
            logger.Error(ex, "ImportSapNotificationSimulate Error");
            if (_NotificationHub != null)
            {
                await _NotificationHub.SendError("Import SAP Notif (Simulasi)", $"Error: {ex.Message}");
            }
            return StatusCode(500, new { success = false, message = ex.Message });
        }
    }

    public IActionResult Download(DateTime? startdate, DateTime? enddate)
    {
        var searchmodel = new WorkPackSearchViewModel();

        if (startdate.HasValue && enddate.HasValue)
        {
            searchmodel.TemplateWP = _unitofwork.WorkPack.GetTemplateByDate(startdate.Value, enddate.Value);
            searchmodel.StartDate = startdate.Value;
            searchmodel.EndDate = enddate.Value;
        }


        byte[] file;

        var fileLoc = Path.Combine(Directory.GetCurrentDirectory(), AIMSConfig.FilesDir, AIMSConfig.WorkPackDir);

        //string wpFilename = $"WP-{startdate.Value.ToString("yyyyMMdd")}-{enddate.Value.ToString("yyyyMMdd")}.csv";
        //string[] path = new string[2];
        //path[0]=Path.Combine(Directory.GetCurrentDirectory(), AIMSConfig.FilesDir, AIMSConfig.WorkPackDir,
        //    wpFilename);
        //using (var writer = new StreamWriter(path[0]))
        //using (var csv = new CsvWriter(writer, CultureInfo.InvariantCulture))
        //{
        //    csv.Configuration.Delimiter = "|";
        //    csv.WriteRecords(searchmodel.TemplateWP);
        //}

        //string actFilename =  $"ACT-{startdate.Value.ToString("yyyyMMdd")}-{enddate.Value.ToString("yyyyMMdd")}.csv";
        //path[1]=Path.Combine(Directory.GetCurrentDirectory(), AIMSConfig.FilesDir, AIMSConfig.WorkPackDir,
        //    actFilename);
        //using (var writer = new StreamWriter(path[1]))
        //using (var csv = new CsvWriter(writer, CultureInfo.InvariantCulture))
        //{
        //    csv.Configuration.Delimiter = "|";
        //    csv.WriteRecords(searchmodel.Activities);
        //}


        var path = _fileExporter.ExportWorkPack(searchmodel);
        var zipFileName = $"WP-{startdate.Value.ToString("yyyyMMdd")}-{enddate.Value.ToString("yyyyMMdd")}.zip";
        var zipPath = Path.Combine(Directory.GetCurrentDirectory(), AIMSConfig.FilesDir, AIMSConfig.WorkPackDir,
            zipFileName);


        ZipUtility.CreateZip(zipPath, fileLoc, path.Select(d => d.Key).ToArray());
        file = System.IO.File.ReadAllBytes(zipPath);

        return new FileContentResult(file, "application/zip")
        {
            FileDownloadName =
                zipFileName
        };
    }
}