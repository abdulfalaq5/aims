using Aims.Application.Repositories;
using AutoMapper;
using HCML.Structure.Models;
using HCML.Structure.ViewModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace HCML.Web.Controllers;

public class WaveRecordController : BaseController
{
    public WaveRecordController(IUnitOfWork unitOfWork, IMapper mapper) : base(unitOfWork, mapper)
    {
        // _context = context;
    }

    // GET: DesignWaveRecord
    public IActionResult Index()
    {
        return View(_unitofwork.WaveRecordRepository.Get().ToList());
    }

    // GET: DesignWaveRecord/Details/5
    public IActionResult Details(int? id)
    {
        if (id == null) return NotFound();

        var designWaveRecord = _unitofwork.WaveRecordRepository.GetById(id);
        // .Platform_WaveRecords
        // .FirstOrDefaultAsync(m => m.ID == id);
        if (designWaveRecord == null) return NotFound();

        return View(designWaveRecord);
    }

    // GET: DesignWaveRecord/Create
    public IActionResult Create(int platformId)
    {
        var data = new DesignWaveRecordDto { PlatformId = platformId };
        ViewBag.Descriptions = new SelectList(DesignWaveRecordDto.Optios);
        return View(data);
    }

    // POST: DesignWaveRecord/Create
    // To protect from overposting attacks, please enable the specific properties you want to bind to, for
    // more details see http://go.microsoft.com/fwlink/?LinkId=317598.
    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Create(
        [Bind("ID,Description,Year5,Year10,Year100,Year1000,PlatformId")] DesignWaveRecordDto designWaveRecord)
    {
        if (ModelState.IsValid)
        {
            var model = new DesignWaveRecord();
            _mapper.Map(designWaveRecord, model);
            _unitofwork.WaveRecordRepository.Insert(model);
            _unitofwork.Save();
            return new JsonResult(new { status = true });
        }

        return View(designWaveRecord);
    }

    // GET: DesignWaveRecord/Edit/5
    public IActionResult Edit(int? id)
    {
        if (id == null) return NotFound();

        var designWaveRecord = _unitofwork.WaveRecordRepository.GetById(id);
        if (designWaveRecord == null) return NotFound();
        return View(designWaveRecord);
    }

    // POST: DesignWaveRecord/Edit/5
    // To protect from overposting attacks, please enable the specific properties you want to bind to, for
    // more details see http://go.microsoft.com/fwlink/?LinkId=317598.
    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Edit(int id,
        [Bind("ID,Description,Year5,Year10,Year100,Year1000,PlatformId")] DesignWaveRecord designWaveRecord)
    {
        if (id != designWaveRecord.ID) return NotFound();

        if (ModelState.IsValid)
        {
            try
            {
                _unitofwork.WaveRecordRepository.Update(designWaveRecord);
                _unitofwork.Save();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!DesignWaveRecordExists(designWaveRecord.ID))
                    return NotFound();
                throw;
            }

            return RedirectToAction(nameof(Index));
        }

        return View(designWaveRecord);
    }

    // GET: DesignWaveRecord/Delete/5
    public IActionResult Delete(int? id)
    {
        if (id == null) return NotFound();

        var designWaveRecord = _unitofwork.WaveRecordRepository.GetById(id);
        // await _context.Platform_WaveRecords
        // .FirstOrDefaultAsync(m => m.ID == id);
        if (designWaveRecord == null) return NotFound();

        return View(designWaveRecord);
    }

    // POST: DesignWaveRecord/Delete/5
    [HttpPost]
    [ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public IActionResult DeleteConfirmed(int id)
    {
        var designWaveRecord = _unitofwork.WaveRecordRepository.GetById(id);
        _unitofwork.WaveRecordRepository.Delete(designWaveRecord);
        _unitofwork.Save();
        return RedirectToAction(nameof(Index));
    }

    private bool DesignWaveRecordExists(int id)
    {
        return _unitofwork.WaveRecordRepository.Get(e => e.ID == id).Any();
    }
}