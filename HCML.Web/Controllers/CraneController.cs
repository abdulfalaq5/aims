using Aims.Application.Repositories;
using AutoMapper;
using HCML.Structure.ViewModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace HCML.Web.Controllers;

public class CraneController : BaseController
{
    public CraneController(IUnitOfWork unitofwork, IMapper mapper, IHttpContextAccessor accessor = null) : base(
        unitofwork, mapper, accessor)
    {
    }

    public IActionResult Create()
    {
        SetViewBags();
        var data = new CraneViewModel();
        return View(data);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Create(CraneViewModel model)
    {
        if (ModelState.IsValid)
        {
            var res = _unitofwork.CraneRepository.Create(model);
            if (res > 0)
                return RedirectToAction("Crane", "AssetRegister");
        }

        SetViewBags();
        return View(model);
    }

    public IActionResult Details(int id)
    {
        SetViewBags();
        var data = _unitofwork.CraneRepository.GetById(id);
        return View(data);
    }

    public IActionResult Edit(int id)
    {
        var data = _unitofwork.CraneRepository.GetById(id);

        SetViewBags(data.FuncLoc);
        return View(data);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Edit(int id, CraneViewModel model)
    {
        if (ModelState.IsValid)
        {
            var data = _unitofwork.CraneRepository.Update(id, model);

            return RedirectToAction(nameof(Details), new { id });
        }

        SetViewBags();
        return View(model);
    }

    private void SetViewBags(string funcloc = null)
    {
        ViewBag.TypeOfInstallation = new SelectList(CraneLofCategory.TypeOfInstallation, "Key", "Key");
        ViewBag.EnvironmentalData = new SelectList(CraneLofCategory.EnvironmentalData, "Key", "Key");
        ViewBag.WallThickness = new SelectList(CraneLofCategory.WallThickness, "Key", "Key");
        ViewBag.Condition = new SelectList(CraneLofCategory.Condition, "Key", "Key");
        ViewBag.CraneCapacity = new SelectList(CraneLofCategory.CraneCapacity, "Key", "Key");
        ViewBag.Consequence = new SelectList(CraneCofCategory.Categories, "Key", "Key");
        ViewBag.Damages = new SelectList(CraneCofCategory.Damages, "Key", "Key");

        var _Platforms = _unitofwork.PlatformRepository.Get().ToList();
        ViewBag.Platforms = new SelectList(_Platforms, "PlatformId", "Name");

        var equipments = _unitofwork.Equipment.GetAllExcept(funcloc).ToList();
        ViewBag.Equipments = new SelectList(equipments, "FuncLoc", "FuncLoc");
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Delete(int id)
    {
        var data = _unitofwork.CraneRepository.GetById(id);
        if (data != null) _unitofwork.CraneRepository.Remove(id);
        return RedirectToAction("Crane", "AssetRegister");
    }

    public IActionResult Result(int assesmentid)
    {
        var data = _unitofwork.CraneRbiResultRepository.GetOne(assesmentid);
        return PartialView("_CraneResult", data);
    }

    public IActionResult ResultList(int craneid)
    {
        var data = _unitofwork.CraneRbiResultRepository.GetRbiRun(craneid);

        return Ok(data.OrderByDescending(d => d.ID));
    }

    public IActionResult MatrixData(int assesmentid)
    {
        var riskgrouping = _unitofwork.CraneRbiResultRepository.GetMatrixData(assesmentid);
        if (riskgrouping == null)
            return NotFound();

        return Ok(riskgrouping);
    }

    public IActionResult ActiveAssesment()
    {
        var data = _unitofwork.CraneRbiResultRepository.GetActiveAssesment();
        return Ok(data);
    }

    public IActionResult ActiveAssesmentForCrane(int equipmentid)
    {
        var data = _unitofwork.CraneRbiResultRepository.GetActiveAssesment(equipmentid);
        return Ok(data);
    }
}