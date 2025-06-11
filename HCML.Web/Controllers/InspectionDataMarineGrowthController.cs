using Aims.Application.Repositories;
using AutoMapper;
using HCML.Structure.ViewModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using st = HCML.Structure.Models;

namespace HCML.Web.Controllers;

public class InspectionDataMarineGrowthController : BaseController
{
    public InspectionDataMarineGrowthController(IUnitOfWork unitofwork, IMapper mapper) : base(unitofwork, mapper)
    {
    }

    // GET: InspectionDataMarineGrowth
    public IActionResult Index()
    {
        return View(
            _unitofwork.InspectionDataMarineGrowthRepository.Get().ToList());
    }

    // GET: InspectionDataMarineGrowth/Details/5
    public async Task<IActionResult> Details(int? id)
    {
        if (id == null) return NotFound();

        var inspectionDataMarineGrowth =
            await _unitofwork.InspectionDataMarineGrowthRepository.GetByIdAsync(id.Value);

        if (inspectionDataMarineGrowth == null) return NotFound();

        return View(inspectionDataMarineGrowth);
    }

    // GET: InspectionDataMarineGrowth/Create
    public IActionResult Create(int inspectionDataID)
    {
        var model = new InspectionDataMarineGrowthDto { InspectionDataID = inspectionDataID };
        var inspection = _unitofwork.InspectionDataRepository.GetById(inspectionDataID);
        var levels = _unitofwork.MarineGrowthRepository.Get(d => d.PlatformId == inspection.PlatformId).ToList();
        ViewBag.Levels = new SelectList(levels, "Level", "Level");
        return View(model);
    }

    public IActionResult CreateNew()
    {
        var model = new InspectionDataMarineGrowthDto();
        return View();
    }

    // POST: InspectionDataMarineGrowth/Create
    // To protect from overposting attacks, please enable the specific properties you want to bind to, for
    // more details see http://go.microsoft.com/fwlink/?LinkId=317598.
    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Create(
        [Bind("ID,Elevation,AllowableLevel,OC9,OC6,OC3,OC12,InspectionDataID")]
        InspectionDataMarineGrowthDto inspectionDataMarineGrowth)
    {
        if (ModelState.IsValid)
        {
            var model = new st.InspectionDataMarineGrowth();
            _mapper.Map(inspectionDataMarineGrowth, model);
            _unitofwork.InspectionDataMarineGrowthRepository.Insert(model);
            _unitofwork.Save();
            return Ok(new { status = true });
        }

        return View(inspectionDataMarineGrowth);
    }

    // GET: InspectionDataMarineGrowth/Edit/5
    public async Task<IActionResult> Edit(int? id)
    {
        if (id == null) return NotFound();

        var inspectionDataMarineGrowth =
            await _unitofwork.InspectionDataMarineGrowthRepository.GetByIdAsync(id.Value);
        var model = new InspectionDataMarineGrowthDto();
        _mapper.Map(inspectionDataMarineGrowth, model);

        var inspection = _unitofwork.InspectionDataRepository.GetById(model.InspectionDataID);
        var levels = _unitofwork.MarineGrowthRepository.Get(d => d.PlatformId == inspection.PlatformId).ToList();
        ViewBag.Levels = new SelectList(levels, "Level", "Level");

        if (inspectionDataMarineGrowth == null) return NotFound();
        return View(model);
    }

    // POST: InspectionDataMarineGrowth/Edit/5
    // To protect from overposting attacks, please enable the specific properties you want to bind to, for
    // more details see http://go.microsoft.com/fwlink/?LinkId=317598.
    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Edit(int id,
        [Bind("ID,Elevation,AllowableLevel,OC9,OC6,OC3,OC12,InspectionDataID")]
        InspectionDataMarineGrowthDto inspectionDataMarineGrowth)
    {
        if (id != inspectionDataMarineGrowth.ID) return NotFound();

        if (ModelState.IsValid)
        {
            try
            {
                var model = new st.InspectionDataMarineGrowth();
                _mapper.Map(inspectionDataMarineGrowth, model);
                _unitofwork.InspectionDataMarineGrowthRepository.Update(model);
                _unitofwork.Save();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!InspectionDataMarineGrowthExists(inspectionDataMarineGrowth.ID))
                    return NotFound();
                throw;
            }

            return Ok(new { status = true });
        }

        return View(inspectionDataMarineGrowth);
    }

    // GET: InspectionDataMarineGrowth/Delete/5
    public async Task<IActionResult> Delete(int? id)
    {
        if (id == null) return NotFound();

        var inspectionDataMarineGrowth = await _unitofwork.InspectionDataMarineGrowthRepository.GetByIdAsync(id.Value);

        if (inspectionDataMarineGrowth == null) return NotFound();

        return View(inspectionDataMarineGrowth);
    }

    // POST: InspectionDataMarineGrowth/Delete/5
    [HttpPost]
    [ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var inspectionDataMarineGrowth = await _unitofwork.InspectionDataMarineGrowthRepository.GetByIdAsync(id);
        _unitofwork.InspectionDataMarineGrowthRepository.Delete(inspectionDataMarineGrowth);
        await _unitofwork.SaveAsync();

        return RedirectToAction(nameof(Index));
    }

    private bool InspectionDataMarineGrowthExists(int id)
    {
        return _unitofwork.InspectionDataMarineGrowthRepository.Get(e => e.ID == id).Any();
    }
}