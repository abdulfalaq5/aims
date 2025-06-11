using Aims.Application.Repositories;
using AutoMapper;
using HCML.Structure.ViewModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using st = HCML.Structure.Models;

namespace HCML.Web.Controllers;

public class InspectionDataCathodicProtectionController : BaseController
{
    public InspectionDataCathodicProtectionController(IUnitOfWork unitOfWork, IMapper mapper) : base(unitOfWork, mapper)
    {
    }

    // GET: InspectionDataCathodicProtection
    public IActionResult Index()
    {
        return View(_unitofwork.InspectionCathodicProtectionRepository.Get().ToList());
    }

    // GET: InspectionDataCathodicProtection/Details/5
    public async Task<IActionResult> Details(int? id)
    {
        if (id == null) return NotFound();

        var inspectionDataCathodicProtection =
            await _unitofwork.InspectionCathodicProtectionRepository.GetByIdAsync(id.Value);

        if (inspectionDataCathodicProtection == null) return NotFound();

        return View(inspectionDataCathodicProtection);
    }

    // GET: InspectionDataCathodicProtection/Create
    public IActionResult Create(int inspectiondataid)
    {
        var model = new InspectionDataCathodicProtectionDto { InspectionDataID = inspectiondataid };
        return View(model);
    }

    // POST: InspectionDataCathodicProtection/Create
    // To protect from overposting attacks, please enable the specific properties you want to bind to, for
    // more details see http://go.microsoft.com/fwlink/?LinkId=317598.
    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Create(
        [Bind("ID,ComponentId,Location,RPReadingMin,RPReadingMax,InspectionDataID")]
        InspectionDataCathodicProtectionDto inspectionDataCathodicProtection)
    {
        if (ModelState.IsValid)
        {
            //_context.Add(inspectionDataCathodicProtection);
            //await _context.SaveChangesAsync();
            //return RedirectToAction(nameof(Index));
            var model = new st.InspectionDataCathodicProtection();
            _mapper.Map(inspectionDataCathodicProtection, model);
            _unitofwork.InspectionCathodicProtectionRepository.Insert(model);
            _unitofwork.Save();
            return Ok(new { status = true });
        }

        return View(inspectionDataCathodicProtection);
    }

    // GET: InspectionDataCathodicProtection/Edit/5
    public IActionResult Edit(int? id)
    {
        if (id == null) return NotFound();

        var inspectionDataCathodicProtection = _unitofwork.InspectionCathodicProtectionRepository.GetById(id);
        var model = new InspectionDataCathodicProtectionDto();
        _mapper.Map(inspectionDataCathodicProtection, model);
        if (inspectionDataCathodicProtection == null) return NotFound();
        return View(model);
    }

    // POST: InspectionDataCathodicProtection/Edit/5
    // To protect from overposting attacks, please enable the specific properties you want to bind to, for
    // more details see http://go.microsoft.com/fwlink/?LinkId=317598.
    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Edit(int id,
        [Bind("ID,ComponentId,Location,RPReadingMin,RPReadingMax,InspectionDataID")]
        InspectionDataCathodicProtectionDto inspectionDataCathodicProtection)
    {
        if (id != inspectionDataCathodicProtection.ID) return NotFound();

        if (ModelState.IsValid)
        {
            try
            {
                var model = new st.InspectionDataCathodicProtection();
                _mapper.Map(inspectionDataCathodicProtection, model);
                _unitofwork.InspectionCathodicProtectionRepository.Update(model);
                _unitofwork.Save();
                //_context.Update(inspectionDataCathodicProtection);
                //await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!InspectionDataCathodicProtectionExists(inspectionDataCathodicProtection.ID))
                    return NotFound();
                throw;
            }

            return Ok(new { status = true });
        }

        return View(inspectionDataCathodicProtection);
    }

    // GET: InspectionDataCathodicProtection/Delete/5
    public async Task<IActionResult> Delete(int? id)
    {
        if (id == null) return NotFound();

        var inspectionDataCathodicProtection =
            await _unitofwork.InspectionCathodicProtectionRepository.GetByIdAsync(id.Value);

        if (inspectionDataCathodicProtection == null) return NotFound();

        return View(inspectionDataCathodicProtection);
    }

    // POST: InspectionDataCathodicProtection/Delete/5
    [HttpPost]
    [ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var inspectionDataCathodicProtection =
            await _unitofwork.InspectionCathodicProtectionRepository.GetByIdAsync(id);
        _unitofwork.InspectionCathodicProtectionRepository.Delete(inspectionDataCathodicProtection);
        await _unitofwork.SaveAsync();

        return RedirectToAction(nameof(Index));
    }

    private bool InspectionDataCathodicProtectionExists(int id)
    {
        return _unitofwork.InspectionCathodicProtectionRepository.Get(e => e.ID == id).Any();
    }
}