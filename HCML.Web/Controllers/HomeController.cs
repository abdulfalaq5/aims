using System.Diagnostics;
using Aims.Application.Repositories;
using Aims.Application.Services.GetDashboardBoxes;
using AutoMapper;
using HCML.Pipeline.ViewModels;
using HCML.Proto;
using HCML.Structure.Models;
using HCML.Structure.ViewModels;
using HCML.Web.Models;
using MediatR;
using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using Serilog;
using ILogger = Serilog.ILogger;

namespace HCML.Web.Controllers;

public class HomeController : BaseController
{
    private readonly IMediator _mediator;
    private readonly ILogger logger;

    public HomeController(IUnitOfWork unitOf, IMapper mapper, IMediator mediator) : base(unitOf, mapper)
    {
        logger = Log.ForContext<HomeController>();
        logger.Information("ini home controller.");
        _mediator = mediator;
    }

    public IActionResult Index()
    {
        //return RedirectToAction("RiskSummary", "Home");
        var data = SetViewBag();
        return View("RiskSummary", data);
    }

    public IActionResult Privacy()
    {
        return View();
    }

    [HttpGet]
    [ActionName("dashboard-boxes")]
    public async Task<IActionResult> DashboardBoxes()
    {
        var data = new GetDashboardBoxesRequest();
        var dt = await _mediator.Send(data);
        var model = new DashboardBoxesViewModel(dt);
        return PartialView("_DashboardBoxes", model);
    }

    //private DashboardBoxesViewModel GetDashboardBoxes()
    //{
    //    int integrityStatus = _unitofwork.AssetIntegrity.GetTotalIntegrityByDate(DateTimeUtil.CurrentMonthStartDate, DateTimeUtil.CurrentMonthEndDate);
    //    int anomalies = _unitofwork.AnomalyRegisterRepository.GetTotalOpen();
    //    var res = new DashboardBoxesViewModel(integrityStatus, anomalies, 0 );

    //    var closed = _unitofwork.AssetIntegrity.GetTotalIntegrityByDateClosed(DateTimeUtil.CurrentMonthStartDate.AddMonths(-1), DateTimeUtil.CurrentMonthEndDate);
    //    var inprogress = _unitofwork.AssetIntegrity.GetTotalIntegrityByDateInProgress( DateTimeUtil.CurrentMonthEndDate);
    //    var open = _unitofwork.AssetIntegrity.GetTotalIntegrityByDateOpen( DateTimeUtil.CurrentMonthEndDate);

    //    res.SetIntegrituStatuses(open,inprogress, closed);

    //    return res;
    //}

    public IActionResult RiskSummary()
    {
        var data = SetViewBag();
        return View(data);
    }

    private Summaries SetViewBag()
    {
        var latestplatform = _unitofwork.AssesmentDataRepository.AssetOverviewOnLatestAssesment();
        var latestpipeline = _unitofwork.PipelineRbiRunItemRepository.LatestAssesment();
        var latestCrane = _unitofwork.CraneRbiResultRepository.LatestAssesment();

        var data = new Summaries();
        data.PlatformSummary = GetPlatformSummary(latestplatform);
        data.PipelineSummary = GetPipelineSummary(latestpipeline);
        data.CraneSummary = GetCraneSummary(latestCrane);
        return data;
    }

    private IEnumerable<CraneSummaryDashboardViewModel> GetCraneSummary(
        IEnumerable<CraneRbiSummaryViewModel> latestCrane)
    {
        var cranes = new List<CraneSummaryDashboardViewModel>();
        logger.Information("Mapping crane.");
        //_mapper.Map(latestCrane, cranes);
        cranes = latestCrane.Select(x => new CraneSummaryDashboardViewModel
        {
            ItemNo = x.ItemNo,
            CraneId = x.CraneID,
            InspectionDataDetails = x.InspectionDataDetails,
            NextInspectionDate = x.NextInspectionDate,
            NextInspectionPlan = x.NextInspectionPlan,
            PlatformName = x.PlatformName,
            RiskProfile = x.RiskProfile
        }).ToList();
        return cranes;
    }

    private IEnumerable<PlatformSummaryDashboardViewModel> GetPlatformSummary(IEnumerable<RiskSummaryDto> data)
    {
        var result = new List<PlatformSummaryDashboardViewModel>();
        logger.Information("Mapping platform.");

        foreach (var item in data)
        {
            var inspection = item.AssesmentDataInspectionDetails.Where(d => d.Inspected == false)
                .OrderByDescending(d => d.Year)
                .Select(d => new PlatformInspectionSummary(d.Year.ToString(), d.InspectionLevel))
                .ToList();
            //if (inspection.Any())
            //{
                string scope = inspection.Any() ? inspection.First().Scope : "-";
                // Use default or reasonable fallback if inspection is empty
                string interval = inspection.Any() ? inspection.First().InspectionInterval : item.InspectionPlan.ToString(); 
                
                var p = new PlatformSummaryDashboardViewModel(scope,
                    interval, new RiskRanking(item.PlatformRisk),
                    item.PlatformName, item.AreaName, item.PlatformId);
                p.InspectionDataDetails = inspection;
                result.Add(p);
            //}
        }

        return result;
    }

    private IEnumerable<PipelineSummaryDashboardViewModel> GetPipelineSummary(
        IEnumerable<PipelineRbiSummaryViewModel> data)
    {
        var result = new List<PipelineSummaryDashboardViewModel>();
        logger.Information("Mapping pipeline.");
        
        var pipes = _unitofwork.PipelineRepository.GetData()?.ToList();

        foreach (var item in data)
        {
            // Dynamically evaluate Pipeline MaximumRisk, ensuring Dashboard matches Pipeline Calculator accurately
            var pvm = pipes?.FirstOrDefault(p => p.PipelineId == item.PipelineId);
            string actualRiskRank = item.RiskProfile;
            if (pvm != null && pvm.MaximumRisk != null && pvm.MaximumRisk.Ranking != null && !string.IsNullOrEmpty(pvm.MaximumRisk.Ranking.Rank))
            {
                actualRiskRank = pvm.MaximumRisk.Ranking.Rank;
            }

            var sing = new PipelineSummaryDashboardViewModel(item.NextInspectionPlan,
                item.NextInspectionDate, new RiskRanking(actualRiskRank),
                item.PipelineName, item.PipelineId);
            sing.InspectionDataDetails = item.InspectionDataDetails;

            result.Add(sing);
        }

        return result;
    }

    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error()
    {
        var error = HttpContext
            .Features
            .Get<IExceptionHandlerFeature>();
        return View(new ErrorViewModel
            { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier, Error = error.Error });
    }
}