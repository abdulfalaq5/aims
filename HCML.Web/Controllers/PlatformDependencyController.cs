using Aims.Application.Repositories;
using AutoMapper;
using HCML.Structure.ViewModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using st = HCML.Structure.Models;

namespace HCML.Web.Controllers;

public class PlatformDependencyController : BaseController
{
    public PlatformDependencyController(IUnitOfWork unitOfWork, IMapper mapper) : base(unitOfWork, mapper)
    {
    }


    // GET: PlatformDependency
    public IActionResult Index()
    {
        return View(_unitofwork.PlatformDependencyRepository.Get().ToList());
    }

    // GET: PlatformDependency/Details/5
    public async Task<IActionResult> Details(int? id)
    {
        if (id == null) return NotFound();

        var platformDependency = await _unitofwork.PlatformDependencyRepository.GetByIdAsync(id.Value);
        if (platformDependency == null) return NotFound();

        return View(platformDependency);
    }

    // GET: PlatformDependency/Create
    public IActionResult Create(int platformId)
    {
        var model = new PlatformDependencyDto { PlatformId = platformId };
        var platforms = _unitofwork.PlatformRepository.Get(d => d.PlatformId != platformId).OrderBy(d => d.Name)
            .ToList();
        ViewBag.Platforms = new SelectList(platforms, "PlatformId", "Name");
        return View(model);
    }

    // POST: PlatformDependency/Create
    // To protect from overposting attacks, please enable the specific properties you want to bind to, for
    // more details see http://go.microsoft.com/fwlink/?LinkId=317598.
    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Create(
        [Bind("ID,PlatformId,DependantPlatformId,HasOil,HasGas")] PlatformDependencyDto platformDependency)
    {
        if (ModelState.IsValid)
        {
            var model = new st.PlatformDependency();
            _mapper.Map(platformDependency, model);
            var pl = _unitofwork.PlatformRepository.GetById(platformDependency.DependantPlatformId);

            if (platformDependency.HasOil)
                model.OilProduction = pl.OilProduction;
            if (platformDependency.HasGas)
                model.GasProduction = pl.GasProduction - pl.GasLift;

            _unitofwork.PlatformDependencyRepository.Insert(model);
            _unitofwork.Save();
            return Ok(new { status = true });
        }

        return View(platformDependency);
    }

    // GET: PlatformDependency/Edit/5
    public async Task<IActionResult> Edit(int? id)
    {
        if (id == null) return NotFound();

        var platformDependency = await _unitofwork.PlatformDependencyRepository.GetByIdAsync(id);
        if (platformDependency == null) return NotFound();
        return View(platformDependency);
    }

    // POST: PlatformDependency/Edit/5
    // To protect from overposting attacks, please enable the specific properties you want to bind to, for
    // more details see http://go.microsoft.com/fwlink/?LinkId=317598.
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id,
        [Bind("ID,ConsequenceOfFailureID,PlatformId")] st.PlatformDependency platformDependency)
    {
        if (id != platformDependency.ID) return NotFound();

        if (ModelState.IsValid)
        {
            try
            {
                _unitofwork.PlatformDependencyRepository.Update(platformDependency);
                await _unitofwork.SaveAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!PlatformDependencyExists(platformDependency.ID))
                    return NotFound();
                throw;
            }

            return RedirectToAction(nameof(Index));
        }

        return View(platformDependency);
    }

    // GET: PlatformDependency/Delete/5
    public async Task<IActionResult> Delete(int? id)
    {
        if (id == null) return NotFound();

        var platformDependency = await _unitofwork.PlatformDependencyRepository.GetByIdAsync(id);
        if (platformDependency == null) return NotFound();

        return View(platformDependency);
    }

    // POST: PlatformDependency/Delete/5
    [HttpPost]
    [ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var platformDependency = await _unitofwork.PlatformDependencyRepository.GetByIdAsync(id);
        _unitofwork.PlatformDependencyRepository.Delete(platformDependency);
        await _unitofwork.SaveAsync();

        return RedirectToAction(nameof(Index));
    }

    private bool PlatformDependencyExists(int id)
    {
        return
            _unitofwork.PlatformDependencyRepository.Get(e => e.ID == id).Any();
    }
}