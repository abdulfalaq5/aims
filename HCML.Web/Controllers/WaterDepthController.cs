using Aims.Application.Repositories;
using AutoMapper;
using HCML.Structure.Models;
using HCML.Structure.ViewModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace HCML.Web.Controllers;

public class WaterDepthController : BaseController
{
    public WaterDepthController(IUnitOfWork unitOfWork, IMapper mapper) : base(unitOfWork, mapper)
    {
    }

    // GET: DesignWaterDepth
    public IActionResult Index()
    {
        return View(_unitofwork.WaterDepthRepository.Get().ToList());
    }

    // GET: DesignWaterDepth/Details/5
    public async Task<IActionResult> Details(int? id)
    {
        if (id == null) return NotFound();

        var designWaterDepth = await _unitofwork.WaterDepthRepository.GetByIdAsync(id);
        if (designWaterDepth == null) return NotFound();

        return View(designWaterDepth);
    }

    // GET: DesignWaterDepth/Create
    public IActionResult Create(int platformId)
    {
        var model = new DesignWaterDepthDto { PlatformId = platformId };
        ViewBag.Descriptions = new SelectList(DesignWaterDepthDto.Options);
        return View(model);
    }

    // POST: DesignWaterDepth/Create
    // To protect from overposting attacks, please enable the specific properties you want to bind to, for
    // more details see http://go.microsoft.com/fwlink/?LinkId=317598.
    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Create(
        [Bind("ID,Description,Year5,Year10,Year100,Year1000,PlatformId")] DesignWaterDepthDto designWaterDepth)
    {
        if (ModelState.IsValid)
        {
            //var water = new DesignWaterDepth();
            //_mapper.Map(designWaterDepth, water);
            //_unitofwork.WaterDepthRepository.Insert(water);
            //_unitofwork.Save();

            var res = _unitofwork.WaterDepthRepository.Create(designWaterDepth);
            return Ok(new { status = true });
        }

        return View(designWaterDepth);
    }

    // GET: DesignWaterDepth/Edit/5
    public async Task<IActionResult> Edit(int? id)
    {
        if (id == null) return NotFound();

        var designWaterDepth = await _unitofwork.WaterDepthRepository.GetByIdAsync(id);
        if (designWaterDepth == null) return NotFound();
        return View(designWaterDepth);
    }

    // POST: DesignWaterDepth/Edit/5
    // To protect from overposting attacks, please enable the specific properties you want to bind to, for
    // more details see http://go.microsoft.com/fwlink/?LinkId=317598.
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id,
        [Bind("ID,Description,Year5,Year10,Year100,Year1000")] DesignWaterDepth designWaterDepth)
    {
        if (id != designWaterDepth.ID) return NotFound();

        if (ModelState.IsValid)
        {
            try
            {
                //_unitofwork.WaterDepthRepository.Update(designWaterDepth);
                //await _unitofwork.SaveAsync();
                await _unitofwork.WaterDepthRepository.Edit(designWaterDepth);
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!DesignWaterDepthExists(designWaterDepth.ID))
                    return NotFound();
                throw;
            }

            return RedirectToAction(nameof(Index));
        }

        return View(designWaterDepth);
    }

    // GET: DesignWaterDepth/Delete/5
    public async Task<IActionResult> Delete(int? id)
    {
        if (id == null) return NotFound();

        var designWaterDepth = await _unitofwork.WaterDepthRepository.GetByIdAsync(id);
        if (designWaterDepth == null) return NotFound();

        return View(designWaterDepth);
    }

    // POST: DesignWaterDepth/Delete/5
    [HttpPost]
    [ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var designWaterDepth = await _unitofwork.WaterDepthRepository.GetByIdAsync(id);
        _unitofwork.WaterDepthRepository.Delete(designWaterDepth);
        await _unitofwork.SaveAsync();

        return RedirectToAction(nameof(Index));
    }

    private bool DesignWaterDepthExists(int id)
    {
        return
            _unitofwork.WaterDepthRepository.Get(e => e.ID == id).Any();
    }
}