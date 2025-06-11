using Aims.Application.Repositories;
using Aims.Application.Services;
using AutoMapper;
using HCML.Data.ViewModels;
using HCML.Mechanical.Constant;
using HCML.Mechanical.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using Serilog;
using ILogger = Serilog.ILogger;

namespace HCML.Web.Controllers;

public class MechanicalComponentsController : MechanicalUserBaseController
{
    private readonly ILogger _logger;

    public MechanicalComponentsController(IUnitOfWork unitOfWork, IMapper mapper) : base(unitOfWork, mapper)
    {
        _logger = Log.ForContext<MechanicalComponentsController>();
    }

    public IActionResult ActiveComponent()
    {
        var data = _unitofwork.MechanicalStaticRepository.GetActiveComponent();
        return Ok(data);
    }

    public IActionResult ActiveComponentId(int equipmentId)
    {
        var mech = _unitofwork.MechanicalStaticRepository.Get(d => d.EquipmentId == equipmentId).FirstOrDefault();
        if (mech is null)
            return NotFound("Data not found.");
        var data = _unitofwork.MechanicalStaticRepository.GetData(mech.StaticComponentID);
        return Ok(data);
    }

    // GET: MechanicalComponents
    public IActionResult Index()
    {
        return View(_unitofwork.MechanicalStaticRepository.GetIndexData().ToList());
    }

    // GET: MechanicalComponents/Details/5
    public IActionResult Details(int? id)
    {
        if (id == null) return NotFound();

        var mechanicalComponent = new MechanicalComponentViewModel();
        mechanicalComponent = _unitofwork.MechanicalStaticRepository.GetData(id.Value);
        mechanicalComponent.RiskResult = new MechanicalStaticCalculator(mechanicalComponent, _logger).GetResult();
        SetViewBags();
        return View(mechanicalComponent);
    }

    // GET: MechanicalComponents/Create
    [Authorize(Roles = RoleStatic.AdminSuperAdmin)]
    public IActionResult Create()
    {
        SetViewBags();
        return View();
    }

    private void SetViewBags(string? funcloc = null)
    {
        var areas = _unitofwork.AreaRepository.Get().ToList();
        ViewBag.Areas = new SelectList(areas, "ID", "Name");
        var ComponentTypes = MEDropdownlist.ComponentTypes;
        ViewBag.ComponentTypes = new SelectList(ComponentTypes);
        ViewBag.ComponentCategories = new SelectList(MEDropdownlist.ComponentCategory);
        ViewBag.YesNo = new SelectList(MEDropdownlist.YesNo);

        var equipments = _unitofwork.Equipment.GetAllExcept(funcloc).ToList();
        ViewBag.Equipments = new SelectList(equipments, "FuncLoc", "FuncLoc");
    }

    // POST: MechanicalComponents/Create
    // To protect from overposting attacks, please enable the specific properties you want to bind to, for
    // more details see http://go.microsoft.com/fwlink/?LinkId=317598.
    [HttpPost]
    [ValidateAntiForgeryToken]
    [Authorize(Roles = RoleStatic.AdminSuperAdmin)]
    public IActionResult Create(MechanicalComponentViewModel mechanicalComponent)
    {
        if (ModelState.IsValid)
        {
            _unitofwork.MechanicalStaticRepository.Create(mechanicalComponent);
            return RedirectToAction("Mechanical", "AssetRegister");
        }

        SetViewBags();
        return View(mechanicalComponent);
    }

    // GET: MechanicalComponents/Edit/5
    [Authorize(Roles = RoleStatic.AdminSuperAdmin)]
    public IActionResult Edit(int? id)
    {
        if (id == null) return NotFound();

        var data = _unitofwork.MechanicalStaticRepository.GetById(id.Value);

        var mechanicalComponent = new MechanicalComponentViewModel();
        _mapper.Map(data, mechanicalComponent);
        if (data == null) return NotFound();
        SetViewBags(mechanicalComponent.FuncLoc);

        return View(mechanicalComponent);
    }

    // POST: MechanicalComponents/Edit/5
    // To protect from overposting attacks, please enable the specific properties you want to bind to, for
    // more details see http://go.microsoft.com/fwlink/?LinkId=317598.
    [HttpPost]
    [ValidateAntiForgeryToken]
    [Authorize(Roles = RoleStatic.AdminSuperAdmin)]
    public IActionResult Edit(int id, [Bind("")] MechanicalComponentViewModel mechanicalComponent)
    {
        if (id != mechanicalComponent.StaticComponentID) return NotFound();

        if (ModelState.IsValid)
        {
            try
            {
                _unitofwork.MechanicalStaticRepository.Edit(mechanicalComponent);
            }
            catch (DbUpdateConcurrencyException ex)
            {
                _logger.Error("error :", ex);
                if (!MechanicalComponentExists(mechanicalComponent.StaticComponentID))
                    return NotFound();
                throw;
            }

            return RedirectToAction(nameof(Details), new { id = mechanicalComponent.StaticComponentID });
        }

        SetViewBags();

        return View(mechanicalComponent);
    }

    // GET: MechanicalComponents/Delete/5
    public IActionResult Delete(int? id)
    {
        if (id == null) return NotFound();


        var mechanicalComponent = _unitofwork.MechanicalStaticRepository.GetData(id.Value);
        if (mechanicalComponent == null) return NotFound();
        return View(mechanicalComponent);
    }

    // POST: MechanicalComponents/Delete/5
    [HttpPost]
    [ActionName("Delete")]
    [ValidateAntiForgeryToken]
    [Authorize(Roles = RoleStatic.AdminSuperAdmin)]
    public IActionResult DeleteConfirmed(int id)
    {
        var res = _unitofwork.MechanicalStaticRepository.Remove(id);
        return RedirectToAction("Mechanical", "AssetRegister");
    }

    private bool MechanicalComponentExists(int id)
    {
        var d = _unitofwork.MechanicalStaticRepository.Get(e => e.StaticComponentID == id).Any();
        return d;
    }
}