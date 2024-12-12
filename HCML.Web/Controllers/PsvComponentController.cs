using Aims.Application.Repositories;
using Aims.Application.Services;
using AutoMapper;
using HCML.Mechanical.Calculator;
using HCML.Mechanical.ViewModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Serilog;
using ILogger = Serilog.ILogger;

namespace HCML.Web.Controllers;

public class PsvComponentController : BaseController
{
    private readonly ILogger _logger;

    public PsvComponentController(IUnitOfWork ofWork, IMapper mapper) : base(ofWork, mapper)
    {
        _logger = Log.ForContext<PsvComponentController>();
    }

    public IActionResult ActiveComponent()
    {
        var data = _unitofwork.PsvComponentRepository.GetActiveComponent();
        return Ok(data);
    }

    public IActionResult ActiveComponentId(int equipmentId)
    {
        var mech = _unitofwork.PsvComponentRepository.GetByEquipmentId(equipmentId);
        if (mech.PSVComponentID == 0)
            return NotFound("Data not found.");
        return Ok(mech);
    }

    public IActionResult Index()
    {
        var data = _unitofwork.PsvComponentRepository.List();

        return PartialView("Index", data);
    }

    // GET: MechanicalComponents/Delete/5
    public IActionResult Delete(int? id)
    {
        if (id == null) return NotFound();

        var mechanicalComponent = _unitofwork.PsvComponentRepository.GetByID(id.Value);
        if (mechanicalComponent.PSVComponentID == 0) return NotFound();

        return View(mechanicalComponent);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult DeleteConfirmed(int? id)
    {
        if (id.HasValue)
        {
            var mechanicalComponent = _unitofwork.PsvComponentRepository.Remove(id.Value);
            return RedirectToAction("Mechanical", "AssetRegister");
        }

        return NotFound("PSV Component not found.");
    }

    public IActionResult Details(int id)
    {
        var data = _unitofwork.PsvComponentRepository.GetByID(id);
        var mechanical = _unitofwork.MechanicalStaticRepository.GetByEquipmentId(data.EquipmentId);
        mechanical.RiskResult = new MechanicalStaticCalculator(mechanical, _logger).GetResult();
        data.SetCalculation(new PsvCalculation(data, mechanical));

        return View(data);
    }

    public IActionResult Create()
    {
        var data = new PSVComponentViewModel();
        SetViewBags();
        return View(data);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Create(PSVComponentViewModel model)
    {
        if (ModelState.IsValid)
            try
            {
                var res = _unitofwork.PsvComponentRepository.Create(model);
                if (res > 0)
                    return RedirectToAction("Mechanical", "AssetRegister");
            }
            catch (Exception e)
            {
                Log.Error(e, "Error creating PSV Component");
                throw;
            }

        SetViewBags();
        return View(model);
    }

    public IActionResult Edit(int id)
    {
        var data = _unitofwork.PsvComponentRepository.GetByID(id);
        SetViewBags(data.FuncLoc);
        return View(data);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Edit(int id, PSVComponentViewModel model)
    {
        if (ModelState.IsValid)
            try
            {
                var res = _unitofwork.PsvComponentRepository.Edit(model);
                if (res > 0)
                    return RedirectToAction(nameof(Details), new { id });
            }
            catch (Exception ex)
            {
                Log.Error(ex, "Error editing PSV Component");
                throw;
            }

        SetViewBags();
        return View(model);
    }

    private void SetViewBags(string? funcloc = null)
    {
        var areas = _unitofwork.AreaRepository.Get().ToList();
        ViewBag.Areas = new SelectList(areas, "ID", "Name");
        if (funcloc != null)
        {
            var equipments = _unitofwork.Equipment.GetAllExcept(funcloc).ToList();
            ViewBag.Equipments = new SelectList(equipments, "FuncLoc", "FuncLoc");
        }
    }
}