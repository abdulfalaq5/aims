using Aims.Application.Repositories;
using AutoMapper;
using HCML.Structure.ViewModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using st = HCML.Structure.Models;

namespace HCML.Web.Controllers;

public class PileCapacityDataController : BaseController
{
    public PileCapacityDataController(IUnitOfWork unitOfWork, IMapper mapper) : base(unitOfWork, mapper)
    {
    }

    // GET: PileCapacityData
    public IActionResult Index()
    {
        return View(_unitofwork.PileCapacityRepository.Get().ToList());
    }

    // GET: PileCapacityData/Details/5
    public async Task<IActionResult> Details(int? id)
    {
        if (id == null) return NotFound();

        var pileCapacityData = await _unitofwork.PileCapacityRepository.GetByIdAsync(id.Value);

        if (pileCapacityData == null) return NotFound();

        return View(pileCapacityData);
    }

    // GET: PileCapacityData/Create
    public IActionResult Create(int platformId)
    {
        var data = new PileCapacityDataDto { PlatformId = platformId };
        return View(data);
    }

    // POST: PileCapacityData/Create
    // To protect from overposting attacks, please enable the specific properties you want to bind to, for
    // more details see http://go.microsoft.com/fwlink/?LinkId=317598.
    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Create(
        [Bind("ID,Description,Depth,UltimatePileCapacity,PlatformId")] PileCapacityDataDto pileCapacityData)
    {
        if (ModelState.IsValid)
        {
            var model = new st.PileCapacityData();
            _mapper.Map(pileCapacityData, model);
            _unitofwork.PileCapacityRepository.Insert(model);
            _unitofwork.Save();

            return Ok(new { status = true });
        }

        return View(pileCapacityData);
    }

    // GET: PileCapacityData/Edit/5
    public async Task<IActionResult> Edit(int? id)
    {
        if (id == null) return NotFound();

        var pileCapacityData = await _unitofwork.PileCapacityRepository.GetByIdAsync(id.Value);
        if (pileCapacityData == null) return NotFound();
        return View(pileCapacityData);
    }

    // POST: PileCapacityData/Edit/5
    // To protect from overposting attacks, please enable the specific properties you want to bind to, for
    // more details see http://go.microsoft.com/fwlink/?LinkId=317598.
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id,
        [Bind("ID,Description,Depth,UltimatePileCapacity,PlatformId")] st.PileCapacityData pileCapacityData)
    {
        if (id != pileCapacityData.ID) return NotFound();

        if (ModelState.IsValid)
        {
            try
            {
                _unitofwork.PileCapacityRepository.Update(pileCapacityData);
                await _unitofwork.SaveAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!PileCapacityDataExists(pileCapacityData.ID))
                    return NotFound();
                throw;
            }

            return RedirectToAction(nameof(Index));
        }

        return View(pileCapacityData);
    }

    // GET: PileCapacityData/Delete/5
    public async Task<IActionResult> Delete(int? id)
    {
        if (id == null) return NotFound();

        var pileCapacityData = await _unitofwork.PileCapacityRepository.GetByIdAsync(id.Value);

        if (pileCapacityData == null) return NotFound();

        return View(pileCapacityData);
    }

    // POST: PileCapacityData/Delete/5
    [HttpPost]
    [ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var pileCapacityData = await _unitofwork.PileCapacityRepository.GetByIdAsync(id);
        _unitofwork.PileCapacityRepository.Delete(pileCapacityData);
        await _unitofwork.SaveAsync();

        return RedirectToAction(nameof(Index));
    }

    private bool PileCapacityDataExists(int id)
    {
        return
            _unitofwork.PileCapacityRepository.Get(e => e.ID == id).Any();
    }
}