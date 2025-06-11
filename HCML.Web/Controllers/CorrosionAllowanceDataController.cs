using Aims.Application.Repositories;
using AutoMapper;
using HCML.Structure.ViewModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using st = HCML.Structure.Models;

namespace HCML.Web.Controllers;

public class CorrosionAllowanceDataController : BaseController
{
    public CorrosionAllowanceDataController(IUnitOfWork unitOfWork, IMapper mapper) : base(unitOfWork, mapper)
    {
    }


    // GET: CorrosionAllowanceData
    public IActionResult Index()
    {
        return View(_unitofwork.CorrosionAllowanceRepository.Get().ToList());
    }

    // GET: CorrosionAllowanceData/Details/5
    public IActionResult Details(int? id)
    {
        if (id == null) return NotFound();

        var corrosionAllowanceData = _unitofwork.CorrosionAllowanceRepository.GetById(id);

        if (corrosionAllowanceData == null) return NotFound();

        return View(corrosionAllowanceData);
    }

    // GET: CorrosionAllowanceData/Create
    public IActionResult Create(int platformId)
    {
        var marine = new CorrosionAllowanceDataDto { PlatformId = platformId };
        return View(marine);
    }

    // POST: CorrosionAllowanceData/Create
    // To protect from overposting attacks, please enable the specific properties you want to bind to, for
    // more details see http://go.microsoft.com/fwlink/?LinkId=317598.
    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Create(
        [Bind("ID,Elevation,CorrosionAllowance,PlatformId")] CorrosionAllowanceDataDto corrosionAllowanceData)
    {
        if (ModelState.IsValid)
        {
            var corrosion = new st.CorrosionAllowanceData();
            _mapper.Map(corrosionAllowanceData, corrosion);
            _unitofwork.CorrosionAllowanceRepository.Insert(corrosion);
            _unitofwork.Save();

            return Ok(new { status = true });
        }

        return View(corrosionAllowanceData);
    }

    // GET: CorrosionAllowanceData/Edit/5
    public async Task<IActionResult> Edit(int? id)
    {
        if (id == null) return NotFound();

        var corrosionAllowanceData = await _unitofwork.CorrosionAllowanceRepository.GetByIdAsync(id);
        if (corrosionAllowanceData == null) return NotFound();
        return View(corrosionAllowanceData);
    }

    // POST: CorrosionAllowanceData/Edit/5
    // To protect from overposting attacks, please enable the specific properties you want to bind to, for
    // more details see http://go.microsoft.com/fwlink/?LinkId=317598.
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id,
        [Bind("ID,Elevation,CorrosionAllowance")] st.CorrosionAllowanceData corrosionAllowanceData)
    {
        if (id != corrosionAllowanceData.ID) return NotFound();

        if (ModelState.IsValid)
        {
            try
            {
                _unitofwork.CorrosionAllowanceRepository.Update(corrosionAllowanceData);
                await _unitofwork.SaveAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!CorrosionAllowanceDataExists(corrosionAllowanceData.ID))
                    return NotFound();
                throw;
            }

            return RedirectToAction(nameof(Index));
        }

        return View(corrosionAllowanceData);
    }

    // GET: CorrosionAllowanceData/Delete/5
    public async Task<IActionResult> Delete(int? id)
    {
        if (id == null) return NotFound();

        var corrosionAllowanceData = await _unitofwork.CorrosionAllowanceRepository.GetByIdAsync(id.Value);

        if (corrosionAllowanceData == null) return NotFound();

        return View(corrosionAllowanceData);
    }

    // POST: CorrosionAllowanceData/Delete/5
    [HttpPost]
    [ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var corrosionAllowanceData = await _unitofwork.CorrosionAllowanceRepository.GetByIdAsync(id);
        _unitofwork.CorrosionAllowanceRepository.Delete(corrosionAllowanceData);
        await _unitofwork.SaveAsync();

        return RedirectToAction(nameof(Index));
    }

    private bool CorrosionAllowanceDataExists(int id)
    {
        return _unitofwork.CorrosionAllowanceRepository.Get(e => e.ID == id).Any();
    }
}