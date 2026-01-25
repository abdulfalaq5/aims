using Aims.Application.Repositories;
using AutoMapper;
using HCML.Data.ViewModels;
using HCML.Mechanical.ViewModels;
using HCML.Pipeline.ViewModels;
using HCML.Structure.ViewModels;
using HCML.Web.Hubs;
using HCML.Web.Models.Pipes;
using HCML.Web.Providers.QuartzJobs;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Quartz;
using Serilog;
using cl = Aims.Application.Services;
using ILogger = Serilog.ILogger;
using st = HCML.Structure.Models;

namespace HCML.Web.Controllers;

public class RiskCalculatorController : BaseController
{
    private readonly NotificationHub _hub;
    private readonly ILogger _logger;
    private readonly ISchedulerFactory _sch;

    public RiskCalculatorController(IUnitOfWork unitOfWork, IMapper mapper, IHttpContextAccessor accessor,
        ISchedulerFactory sch,
        NotificationHub hub) : base(unitOfWork, mapper, accessor)
    {
        _sch = sch;
        _logger = Log.ForContext<RiskCalculatorController>();
        _hub = hub;
    }

    private IEnumerable<st.Platform> EligiblePlatforms()
    {
        var platformnames = _unitofwork.PlatformRepository.Get(d => d.NumOfPeopleOnBoardDescription != null &&
                                                                    d.BusinessReputationImpact != null
                                                                    && d.EnvironmentalImpact != null
            //&& d.FinancialLossImpact != null
        ).OrderBy(d => d.Name).Select(d => new st.Platform { Name = d.Name, PlatformId = d.PlatformId }).ToList();
        return platformnames;
    }

    private void SetViewBags()
    {
        var platformnames = EligiblePlatforms().ToList();
        var methodologies = _unitofwork.PlatformMethodologyRepository.Get().OrderBy(d => d.MethodologyName).ToList();

        platformnames.Insert(0, new st.Platform { Name = "All", PlatformId = 0 });
        ViewBag.PlatformNames = new SelectList(platformnames, "PlatformId", "Name");
        ViewBag.Methodologies = new SelectList(methodologies, "PlatformMethodologyID", "MethodologyName");
    }

    public IActionResult RunMechanical()
    {
        var compoentns = _unitofwork.MechanicalStaticRepository.GetIndexData().ToList();
        compoentns.Insert(0, new MechanicalComponentListItem { StaticComponentID = 0, PipingTagNo = "All" });
        ViewBag.MechanicalComponents = new SelectList(compoentns, "StaticComponentID", "PipingTagNo");
        return View();
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> RunMechanical([Bind("ComponentIds")] MechanicalAssesmentDto data)
    {
        if (ModelState.IsValid)
        {
            var scheduler = await _sch.GetScheduler();
            await scheduler.Start();


            IDictionary<string, object> d = new Dictionary<string, object>();
            //d.Add("run", run);
            //d.Add("methodologyId", data.PlatformMethodologyID);
            //d.Add("platformids", platforms);

            d.Add("componentIds", data.ComponentIds);
            var jm = new JobDataMap(d);

            var job = JobBuilder.Create<MechanicalRunner>()
                .WithIdentity("MechanicalRunner", "group1")
                .UsingJobData(jm)
                .Build();

            var trigger = TriggerBuilder.Create()
                .WithIdentity("MechanicalRunner", "group1")
                .StartNow()
                .Build();


            await scheduler.ScheduleJob(job, trigger);

            return RedirectToAction("Mechanical", "AssetRegister");
        }

        SetViewBags();
        return View(data);
    }


    public IActionResult Run()
    {
        var data = new AssesmentDataViewModel { Year = DateTime.Now.Year };
        SetViewBags();
        return View(data);
    }

    private async Task RunBackGround(AssesmentDataViewModel data)
    {
        var method = _unitofwork.PlatformMethodologyRepository.GetById(data.PlatformMethodology);
        var title = $"{method.MethodologyName}/{data.Year}/{string.Format("{0:MMMddHH:mm:ss}", DateTime.Now)}";

        var run = new AssesmentRunViewModel
        {
            OilPrice = data.OilPrice ?? 0,
            GasPrice = data.GasPrice ?? 0,
            FabricationCost = data.FabricationCost ?? 0,
            PlatformMethodologyID = method.PlatformMethodologyID,
            Title = title,
            CreatedBy = User.Identity.Name,
            Year = data.Year
        };


        Dictionary<int, string> platforms;
        //_calc.Enqueue<Runner>(x => x.RunCalc(data.Platforms, method.PlatformMethodologyID, run));
        if (data.Platforms.Contains(0))
            platforms = _unitofwork.PlatformRepository.EligiblePlatforms().Select(d => new { d.PlatformId, d.Name })
                .ToDictionary(d => d.PlatformId, d => d.Name);
        else
            platforms = _unitofwork.PlatformRepository.Get(d => data.Platforms.Contains(d.PlatformId))
                .Select(d => new { d.PlatformId, d.Name }).ToDictionary(d => d.PlatformId, d => d.Name);


        var scheduler = await _sch.GetScheduler();
        await scheduler.Start();

        IDictionary<string, object> d = new Dictionary<string, object>();
        d.Add("run", run);
        d.Add("methodologyId", method.PlatformMethodologyID);
        d.Add("platformids", platforms);
        var jm = new JobDataMap(d);

        var job = JobBuilder.Create<Runner>()
            .WithIdentity("Runner", "group1")
            .UsingJobData(jm)
            .Build();

        var trigger = TriggerBuilder.Create()
            .WithIdentity("Runner", "group1")
            .StartNow()
            .WithSimpleSchedule(x => x
                .WithIntervalInHours(4)
            )
            .Build();


        await scheduler.ScheduleJob(job, trigger);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Run(
        [Bind("OilPrice,GasPrice,Year,PlatformMethodology,FabricationCost,Platforms")] AssesmentDataViewModel data)
    {
        if (ModelState.IsValid)
        {
            await RunBackGround(data);

            return RedirectToAction("PostProcessing");
        }

        SetViewBags();
        return View(data);
    }


    public IActionResult PostProcessing()
    {
        var run = _unitofwork.AssesmentRunRepository.Get()
            .OrderBy(d => d.ID)
            .ToList();
        var lis = new List<AssesmentRunViewModel>();
        _mapper.Map(run, lis);
        return View(lis);
    }

    public IActionResult PostProcessingDetail(int runid)
    {
        var run = _unitofwork.AssesmentRunRepository.GetById(runid);
        var data = _unitofwork.AssesmentDataRepository.GetPostProcessings(runid);
        var model = new AssesmentRunViewModel();
        _mapper.Map(run, model);
        _mapper.Map(data, model.PostProcessingDatas);

        return View(model);
    }

    [HttpPost]
    [Authorize(Roles = RoleStatic.AdminSuperAdmin)]
    public IActionResult DeleteAssesment(int AssesmentDataID, int ID)
    {
        _unitofwork.AssesmentDataRepository.DeleteById(AssesmentDataID);
        _unitofwork.Save();
        //return Ok(new { status = true });
        return RedirectToAction("PostProcessingDetail", new { runid = ID });
    }

    [HttpPost]
    [Authorize(Roles = RoleStatic.AdminSuperAdmin)]
    public IActionResult DeleteRun(int ID)
    {
        _unitofwork.AssesmentRunRepository.DeleteById(ID);
        _unitofwork.Save();
        return RedirectToAction("PostProcessing");
    }

    public IActionResult GroupingByRunId(string runid = "0", string? field = null)
    {
        var cal = new cl.RiskCalculator(_unitofwork, _mapper);
        IEnumerable<st.RiskGrouping> data;

        if (field != null && field.Equals("all", StringComparison.OrdinalIgnoreCase))
            field = null;

        int islatest;
        if (!int.TryParse(runid, out islatest))
        {
            data = cal.LatestRiskGroupings(field);
            return Ok(data);
        }

        data = cal.GetRiskGroupings(islatest, field);
        return Ok(data);
    }

    #region pipeline

    public IActionResult PipelinePostProcessing(int id)
    {
        var data = _unitofwork.PipelineRbiRunRepository.ListItemPipeline();
        return View(data);
    }

    public IActionResult RunPipeline()
    {
        var methodologies = _unitofwork.PipelineMethodologyRepository.List();
        var pipelines = _unitofwork.PipelineRepository.GetData().ToList();
        var data = new PipelineRbiRunViewModel();
        ViewBag.Methodologies = new SelectList(methodologies, "ID", "MethodologyName");
        ViewBag.Pipelines = new SelectList(pipelines, "PipelineId", "PipelineName");

        return View(data);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> RunPipeline(PipelineRbiRunViewModel data)
    {
        try
        {
            var CreatedBy = User.Identity?.Name ?? "System";
            //_calc.Enqueue<Runner>(x => x.CalculatePipelineAsync(data.PipelineMethodologyId, CreatedBy));


            var scheduler = await _sch.GetScheduler();
            await scheduler.Start();

            IDictionary<string, object> d = new Dictionary<string, object>();
            d.Add("methodologyId", data.PipelineMethodologyId);
            d.Add("createdBy", CreatedBy);
            var jm = new JobDataMap(d);

            var job = JobBuilder.Create<PipelineRunner>()
                .WithIdentity(nameof(PipelineRunner))
                .UsingJobData(jm)
                .Build();

            var trigger = TriggerBuilder.Create()
                .WithIdentity(nameof(PipelineRunner))
                .StartNow()
                .WithSimpleSchedule(x => x
                    .WithIntervalInHours(4)
                )
                .Build();


            await scheduler.ScheduleJob(job, trigger);


            return RedirectToAction(nameof(PipelinePostProcessing));
        }
        catch (Exception ex)
        {
            Log.Error(ex, "");
        }

        return View(data);
    }

    public IActionResult PipelineResult(int itemid)
    {
        var data = _unitofwork.PipelineRbiRunDataRepository.GetByItemId(itemid);
        return PartialView("_PipelineRbiResult", data);
    }

    public IActionResult PipelinePostProcessingDetail(int id)
    {
        var data = _unitofwork.PipelineRbiRunRepository.GetByID(id);
        return View(data);
    }

    [HttpPost]
    [Authorize(Roles = RoleStatic.AdminSuperAdmin)]
    public IActionResult DeletePipelineAssesment(int ID)
    {
        try
        {
            var res = _unitofwork.PipelineRbiRunRepository.DeleteById(ID);
            if (res > 0)
                //return Ok(res);
                return RedirectToAction("PipelinePostProcessing", new { id = ID });
            return BadRequest("Cannot delete Assesment.");
        }
        catch (Exception ex)
        {
            return StatusCode(500, ex.Message);
        }
    }

    [HttpPost]
    [Authorize(Roles = RoleStatic.AdminSuperAdmin)]
    public IActionResult DeletePipelineRunItem(int ID)
    {
        _unitofwork.PipelineRbiRunItemRepository.DeleteById(ID);
        var res = _unitofwork.Save();
        return RedirectToAction("PipelinePostProcessingDetail", new { id = ID });
    }

    #endregion

    #region Crane

    public IActionResult CranePostProcessing()
    {
        var data = _unitofwork.CraneRbiRunRepository.GetAll();
        return View(data);
    }

    public IActionResult CranePostProcessingDetail(int id)
    {
        var data = _unitofwork.CraneRbiRunRepository.GetOne(id);
        return View(data);
    }


    public IActionResult RunCrane()
    {
        var data = new CraneRbiRunViewModel();
        SetCraneViewBags();
        return View(data);
    }

    private void SetCraneViewBags()
    {
        var methods = _unitofwork.CraneMethodologyRepository.Get().ToList();
        ViewBag.CraneMethodologies = new SelectList(methods, "ID", "Name");
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> RunCrane([Bind("CraneMethodologyID")] CraneRbiRunViewModel model)
    {
        if (ModelState.IsValid)
        {
            var createdBy = User.Identity.Name;
            //_calc.Enqueue<Runner>(x => x.CalculateCraneAsync(model.CraneMethodologyID, createdBy));


            var scheduler = await _sch.GetScheduler();
            await scheduler.Start();

            IDictionary<string, object> d = new Dictionary<string, object>();
            d.Add("methodologyId", model.CraneMethodologyID);
            d.Add("createdBy", createdBy);
            var jm = new JobDataMap(d);

            var job = JobBuilder.Create<CraneRunner>()
                .WithIdentity(nameof(CraneRunner))
                .UsingJobData(jm)
                .Build();

            var trigger = TriggerBuilder.Create()
                .WithIdentity(nameof(CraneRunner))
                .StartNow()
                .WithSimpleSchedule(x => x
                    .WithIntervalInHours(4)
                )
                .Build();


            await scheduler.ScheduleJob(job, trigger);
            return RedirectToAction(nameof(CranePostProcessing));
        }

        return View(model);
    }

    [HttpPost]
    public IActionResult DeleteCraneRbiRun(int id)
    {
        var res = _unitofwork.CraneRbiRunRepository.Remove(id);
        return RedirectToAction(nameof(CranePostProcessing));
    }

    #endregion
}