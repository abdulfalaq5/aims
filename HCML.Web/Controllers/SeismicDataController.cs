using Aims.Application.Repositories;
using AutoMapper;
using HCML.Structure.Models;
using HCML.Structure.ViewModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace HCML.Web.Controllers;

public class SeismicDataController : BaseController
{
    public SeismicDataController(IUnitOfWork unitOfWork, IMapper mapper) : base(unitOfWork, mapper)
    {
    }

    // GET: SeismicData
    public IActionResult Index()
    {
        return View(
            _unitofwork.SeismicDataRepository.Get().ToList()
        );
    }

    // GET: SeismicData/Details/5
    public async Task<IActionResult> Details(int? id)
    {
        if (id == null) return NotFound();

        var designSeismicData = await _unitofwork.SeismicDataRepository.GetByIdAsync(id);
        if (designSeismicData == null) return NotFound();

        return View(designSeismicData);
    }

    // GET: SeismicData/Create
    public IActionResult Create(int platformId)
    {
        var plat = new DesignSeismicDataDto { PlatformId = platformId };
        return View(plat);
    }

    // POST: SeismicData/Create
    // To protect from overposting attacks, please enable the specific properties you want to bind to, for
    // more details see http://go.microsoft.com/fwlink/?LinkId=317598.
    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Create([Bind("ID,Condition,PGA,PlatformId")] DesignSeismicDataDto designSeismicData)
    {
        if (ModelState.IsValid)
        {
            var model = new DesignSeismicData();
            _mapper.Map(designSeismicData, model);
            _unitofwork.SeismicDataRepository.Insert(model);
            _unitofwork.Save();

            return Ok(new { status = true });
        }

        return View(designSeismicData);
    }

    // GET: SeismicData/Edit/5
    public IActionResult Edit(int? id)
    {
        if (id == null) return NotFound();

        var designSeismicData =
            _unitofwork.SeismicDataRepository.GetById(id); // await _context.SeismicDatas.FindAsync(id);
        var model = new DesignSeismicDataDto();
        _mapper.Map(designSeismicData, model);
        if (designSeismicData == null) return NotFound();
        return View(model);
    }

    // POST: SeismicData/Edit/5
    // To protect from overposting attacks, please enable the specific properties you want to bind to, for
    // more details see http://go.microsoft.com/fwlink/?LinkId=317598.
    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Edit(int id, [Bind("ID,Condition,PGA,PlatformId")] DesignSeismicDataDto designSeismicData)
    {
        if (id != designSeismicData.ID) return NotFound();

        if (ModelState.IsValid)
        {
            try
            {
                var model = new DesignSeismicData();
                _mapper.Map(designSeismicData, model);
                _unitofwork.SeismicDataRepository.Update(model);
                _unitofwork.Save();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!DesignSeismicDataExists(designSeismicData.ID))
                    return NotFound();
                throw;
            }

            return Ok(new { status = true });
        }

        return View(designSeismicData);
    }

    // GET: SeismicData/Delete/5
    public async Task<IActionResult> Delete(int? id)
    {
        if (id == null) return NotFound();

        var designSeismicData = await _unitofwork.SeismicDataRepository.GetByIdAsync(id);
        if (designSeismicData == null) return NotFound();

        return View(designSeismicData);
    }

    // POST: SeismicData/Delete/5
    [HttpPost]
    [ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var designSeismicData = await _unitofwork.SeismicDataRepository.GetByIdAsync(id);
        _unitofwork.SeismicDataRepository.Delete(designSeismicData);
        await _unitofwork.SaveAsync();

        return RedirectToAction(nameof(Index));
    }

    private bool DesignSeismicDataExists(int id)
    {
        return _unitofwork.SeismicDataRepository.Get(e => e.ID == id).Any();
    }
}