using Aims.Application.Repositories;
using AutoMapper;
using HCML.Mechanical.ViewModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using Serilog;
using ILogger = Serilog.ILogger;

namespace HCML.Web.Controllers;

public class FluidHMBDatasController : BaseController
{
    private readonly ILogger _logger;

    public FluidHMBDatasController(IUnitOfWork unitOfWork, IMapper mapper) : base(unitOfWork, mapper)
    {
        _logger = Log.ForContext<FluidHMBDatasController>();
    }

    // GET: FluidHMBData
    public IActionResult Index()
    {
        var k = _unitofwork.FluidHmbDataRepository.Get();
        return View(k);
    }

    // GET: FluidHMBData/Details/5
    public IActionResult Details(int? id)
    {
        if (id == null) return NotFound();

        var fluidHMBData = _unitofwork.FluidHmbDataRepository.GetByID(id.Value);
        if (fluidHMBData == null) return NotFound();

        return View(fluidHMBData);
    }

    private void SetViewBags()
    {
        var areas = _unitofwork.AreaRepository.Get().ToList();
        ViewBag.Areas = new SelectList(areas, "ID", "Name");
    }

    // GET: FluidHMBData/Create
    public IActionResult Create()
    {
        SetViewBags();
        return View();
    }

    // POST: FluidHMBData/Create
    // To protect from overposting attacks, please enable the specific properties you want to bind to, for
    // more details see http://go.microsoft.com/fwlink/?LinkId=317598.
    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Create(
        [Bind(
            "ID,AreaId,StreamNo,StreamDesc,Temperature,Pressure,MassFlow,MW,MassDensity,PCO2,PH2S,H2S,CO2,H2O,RepFluid,Phase")]
        FluidHMBDataViewModel fluidHMBData)
    {
        if (ModelState.IsValid)
            try
            {
                _unitofwork.FluidHmbDataRepository.Create(fluidHMBData);
                return RedirectToAction(nameof(Index));
            }
            catch (Exception ex)
            {
                _logger.Error(ex, "{0}");
            }

        SetViewBags();
        return View(fluidHMBData);
    }

    // GET: FluidHMBData/Edit/5
    public IActionResult Edit(int? id)
    {
        if (id == null) return NotFound();

        var fluidHMBData = _unitofwork.FluidHmbDataRepository.GetByID(id.Value);
        if (fluidHMBData == null) return NotFound();
        SetViewBags();
        return View(fluidHMBData);
    }

    // POST: FluidHMBData/Edit/5
    // To protect from overposting attacks, please enable the specific properties you want to bind to, for
    // more details see http://go.microsoft.com/fwlink/?LinkId=317598.
    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Edit(int id,
        [Bind(
            "ID,AreaId,StreamNo,StreamDesc,Temperature,Pressure,MassFlow,MW,MassDensity,PCO2,PH2S,H2S,CO2,H2O,RepFluid,Phase")]
        FluidHMBDataViewModel fluidHMBData)
    {
        if (id != fluidHMBData.ID) return NotFound();

        if (ModelState.IsValid)
        {
            try
            {
                _unitofwork.FluidHmbDataRepository.Update(fluidHMBData);
            }
            catch (DbUpdateConcurrencyException ex)
            {
                _logger.Error(ex, "{0}");

                if (!FluidHMBDataExists(fluidHMBData.ID))
                    return NotFound();
                throw;
            }
            catch (Exception ex)
            {
                _logger.Error(ex, "{0}");
            }

            return RedirectToAction(nameof(Index));
        }

        return View(fluidHMBData);
    }

    // GET: FluidHMBData/Delete/5
    public IActionResult Delete(int? id)
    {
        if (id == null) return NotFound();

        var fluidHMBData = _unitofwork.FluidHmbDataRepository.GetByID(id.Value);


        if (fluidHMBData == null) return NotFound();

        return View(fluidHMBData);
    }

    // POST: FluidHMBData/Delete/5
    [HttpPost]
    [ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public IActionResult DeleteConfirmed(int id)
    {
        var res = _unitofwork.FluidHmbDataRepository.Delete(id);
        return RedirectToAction(nameof(Index));
    }

    private bool FluidHMBDataExists(int id)
    {
        return _unitofwork.FluidHmbDataRepository.Get(e => e.ID == id).Any();
    }
}