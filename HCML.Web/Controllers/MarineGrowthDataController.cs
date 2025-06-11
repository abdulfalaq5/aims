using Aims.Application.Repositories;
using AutoMapper;
using HCML.Structure.ViewModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using st = HCML.Structure.Models;

namespace HCML.Web.Controllers;

public class MarineGrowthDataController : BaseController
{
    public MarineGrowthDataController(IUnitOfWork unitofwork, IMapper mapper) : base(unitofwork, mapper)
    {
    }

    // GET: MarineGrowthData
    public IActionResult Index()
    {
        return View(_unitofwork.MarineGrowthRepository.Get().ToList());
    }

    // GET: MarineGrowthData/Details/5
    public async Task<IActionResult> Details(int? id)
    {
        if (id == null) return NotFound();

        var marineGrowthData = await _unitofwork.MarineGrowthRepository.GetByIdAsync(id.Value);
        if (marineGrowthData == null) return NotFound();

        return View(marineGrowthData);
    }

    // GET: MarineGrowthData/Create
    public IActionResult Create(int platformId)
    {
        var marine = new MarineGrowthDataDto { PlatformId = platformId };
        return View(marine);
    }

    // POST: MarineGrowthData/Create
    // To protect from overposting attacks, please enable the specific properties you want to bind to, for
    // more details see http://go.microsoft.com/fwlink/?LinkId=317598.
    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Create([Bind("ID,Level,Elevation,Thickness,PlatformId")] MarineGrowthDataDto marineGrowthData)
    {
        if (ModelState.IsValid)
        {
            var marine = new st.MarineGrowthData();
            _mapper.Map(marineGrowthData, marine);
            _unitofwork.MarineGrowthRepository.Insert(marine);
            _unitofwork.Save();
            //await _context.SaveChangesAsync();
            return Ok(new { status = true });
        }

        return View(marineGrowthData);
    }

    // GET: MarineGrowthData/Edit/5
    public IActionResult Edit(int? id)
    {
        if (id == null) return NotFound();

        var marineGrowthData =
            _unitofwork.MarineGrowthRepository.GetById(id); // await _context.MarineGrowthDatas.FindAsync(id);
        var model = new MarineGrowthDataDto();
        _mapper.Map(marineGrowthData, model);
        if (marineGrowthData == null) return NotFound();
        return View(model);
    }

    // POST: MarineGrowthData/Edit/5
    // To protect from overposting attacks, please enable the specific properties you want to bind to, for
    // more details see http://go.microsoft.com/fwlink/?LinkId=317598.
    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Edit(int id,
        [Bind("ID,Level,Elevation,Thickness,PlatformId")] MarineGrowthDataDto marineGrowthData)
    {
        if (id != marineGrowthData.ID) return NotFound();

        if (ModelState.IsValid)
        {
            try
            {
                //_context.Update(marineGrowthData);
                //await _context.SaveChangesAsync();
                var model = new st.MarineGrowthData();
                _mapper.Map(marineGrowthData, model);
                _unitofwork.MarineGrowthRepository.Update(model);
                _unitofwork.Save();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!MarineGrowthDataExists(marineGrowthData.ID))
                    return NotFound();
                throw;
            }

            return Ok(new { status = true });
        }

        return View(marineGrowthData);
    }

    // GET: MarineGrowthData/Delete/5
    public async Task<IActionResult> Delete(int? id)
    {
        if (id == null) return NotFound();

        var marineGrowthData = await _unitofwork.MarineGrowthRepository.GetByIdAsync(id.Value);

        if (marineGrowthData == null) return NotFound();

        return View(marineGrowthData);
    }

    // POST: MarineGrowthData/Delete/5
    [HttpPost]
    [ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var marineGrowthData = await _unitofwork.MarineGrowthRepository.GetByIdAsync(id);
        _unitofwork.MarineGrowthRepository.Delete(marineGrowthData);
        await _unitofwork.SaveAsync();

        return RedirectToAction(nameof(Index));
    }

    private bool MarineGrowthDataExists(int id)
    {
        return
            _unitofwork.MarineGrowthRepository.Get(e => e.ID == id).Any();
    }
}