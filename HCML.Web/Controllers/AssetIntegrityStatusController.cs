using Aims.Application.Repositories;
using AutoMapper;
using HCML.Data.ViewModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace HCML.Web.Controllers;

public class AssetIntegrityStatusController : BaseController
{
    private readonly IAssetIntegrityRawSqlRepository _assetIntegritySqlRepo;
    private readonly IWorkPackRawSqlRepository _workpack;

    public AssetIntegrityStatusController(IUnitOfWork ofWork, IMapper mapper,
        IWorkPackRawSqlRepository workPack,
        IAssetIntegrityRawSqlRepository assetIntegrityRaw) : base(ofWork, mapper)
    {
        _assetIntegritySqlRepo = assetIntegrityRaw;
        _workpack = workPack;
    }

    [HttpPost]
    public IActionResult LoadData(DateTime dtstart, DateTime dtend, string assetType, string? field,
        string? strategyType, string? status)
    {
        var m = MapDataTableRequest();
        var data = _assetIntegritySqlRepo.Query(field, m, dtstart, dtend, assetType, strategyType, status);

        return Ok(data);
    }

    public IActionResult Index(string field = null, string wkcenter = null)
    {
        ViewBag.Field = field;
        var data = new AssetIntegrityStatusesList();
        //_unitofwork.AssetIntegrity.GetByField(field, wkcenter);
        //var d = _assetIntegritySqlRepo.Query(field,wkcenter);
        SetViewBags();
        return View(data);
    }

    public IActionResult FieldSummary(string field, string platform)
    {
        var data = _unitofwork.Equipment.GetSummary(field, platform);

        return View(data);
    }

    public IActionResult ScheduledWorkPack(string q)
    {
        var data = _workpack.SearchWpNumber(q);
        return Ok(new { results = data, total_count = data.Count() });
    }

    private void SetViewBags(string workpackno = null)
    {
        //List<WorkPackViewModel> equipments = _unitofwork.WorkPack.GetScheduledWorkpack().ToList();
        //equipments.Insert(0,new WorkPackViewModel());
        //ViewBag.WorkPacks = new SelectList(equipments, "ID", "WpNumber");
        ViewBag.AssetTypes = new SelectList(WorkPackAssetTypes.All);
        ViewBag.StrategyTypes = new SelectList(EquipmentStrategyTypes.All);
        ViewBag.Statuses = new SelectList(AssetIntegrityStatuses.All);
    }

    public IActionResult Create()
    {
        SetViewBags();
        return View();
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(AssetIntegrityStatusViewModel model)
    {
        if (ModelState.IsValid)
        {
            var res = _unitofwork.AssetIntegrity.Create(model);
            var field = model.FuncLoc.Substring(11, 3);
            if (res.Item1 > 0)
                return RedirectToAction(nameof(Index), new { field });
        }

        SetViewBags();
        return View(model);
    }

    public IActionResult DetailsByWp(int workpackId)
    {
        var workpack = _unitofwork.WorkPack.GetOne(workpackId);
        if (workpack != null)
        {
            var data = _unitofwork.WorkPack.GetIntegrityStatus(workpack);
            return PartialView("DetailsWP", data);
        }

        return BadRequest($"Workpack id : {workpackId}not found.");
    }
}