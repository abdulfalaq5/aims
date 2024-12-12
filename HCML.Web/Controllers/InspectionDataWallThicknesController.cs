using Aims.Application.Repositories;
using AutoMapper;
using HCML.Structure.ViewModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using st = HCML.Structure.Models;

namespace HCML.Web.Controllers;

public class InspectionDataWallThicknesController : BaseController
{
    public InspectionDataWallThicknesController(IUnitOfWork unitOfWork, IMapper mapper) : base(unitOfWork, mapper)
    {
    }

    // GET: InspectionDataWallThicknes
    public IActionResult Index()
    {
        return View(_unitofwork.InspectionDataWallThicknesRepository.Get().ToList());
    }

    // GET: InspectionDataWallThicknes/Details/5
    public async Task<IActionResult> Details(int? id)
    {
        if (id == null) return NotFound();

        var inspectionDataWallThicknes =
            await _unitofwork.InspectionDataWallThicknesRepository.GetByIdAsync(id.Value);
        if (inspectionDataWallThicknes == null) return NotFound();

        return View(inspectionDataWallThicknes);
    }

    // GET: InspectionDataWallThicknes/Create
    public IActionResult Create(int inspectiondataid)
    {
        var model = new InspectionDataWallThicknesDto { InspectionDataID = inspectiondataid };

        return View(model);
    }

    // POST: InspectionDataWallThicknes/Create
    // To protect from overposting attacks, please enable the specific properties you want to bind to, for
    // more details see http://go.microsoft.com/fwlink/?LinkId=317598.
    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Create(
        [Bind("ID,ComponentId,Location,Position,Measurement,Nominal,InspectionDataID")]
        InspectionDataWallThicknesDto inspectionDataWallThicknes)
    {
        if (ModelState.IsValid)
        {
            //_context.Add(inspectionDataWallThicknes);
            //await _context.SaveChangesAsync();
            //return RedirectToAction(nameof(Index));

            var model = new st.InspectionDataWallThicknes();
            _mapper.Map(inspectionDataWallThicknes, model);
            _unitofwork.InspectionDataWallThicknesRepository.Insert(model);
            _unitofwork.Save();
            return Ok(new { status = true });
        }

        return View(inspectionDataWallThicknes);
    }

    // GET: InspectionDataWallThicknes/Edit/5
    public IActionResult Edit(int? id)
    {
        if (id == null) return NotFound();

        var inspectionDataWallThicknes = _unitofwork.InspectionDataWallThicknesRepository.GetById(id);
        var model = new InspectionDataWallThicknesDto();
        _mapper.Map(inspectionDataWallThicknes, model);
        if (inspectionDataWallThicknes == null) return NotFound();
        return View(model);
    }

    // POST: InspectionDataWallThicknes/Edit/5
    // To protect from overposting attacks, please enable the specific properties you want to bind to, for
    // more details see http://go.microsoft.com/fwlink/?LinkId=317598.
    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Edit(int id,
        [Bind("ID,ComponentId,Location,Measurement,Position,Nominal,InspectionDataID")]
        InspectionDataWallThicknesDto inspectionDataWallThicknes)
    {
        if (id != inspectionDataWallThicknes.ID) return NotFound();

        if (ModelState.IsValid)
        {
            try
            {
                //_context.Update(inspectionDataWallThicknes);
                //await _context.SaveChangesAsync();
                var model = new st.InspectionDataWallThicknes();
                _mapper.Map(inspectionDataWallThicknes, model);
                _unitofwork.InspectionDataWallThicknesRepository.Update(model);
                _unitofwork.Save();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!InspectionDataWallThicknesExists(inspectionDataWallThicknes.ID))
                    return NotFound();
                throw;
            }

            return Ok(new { status = true });
        }

        return View(inspectionDataWallThicknes);
    }

    // GET: InspectionDataWallThicknes/Delete/5
    public async Task<IActionResult> Delete(int? id)
    {
        if (id == null) return NotFound();

        var inspectionDataWallThicknes =
            await _unitofwork.InspectionDataWallThicknesRepository.GetByIdAsync(id.Value);
        if (inspectionDataWallThicknes == null) return NotFound();

        return View(inspectionDataWallThicknes);
    }

    // POST: InspectionDataWallThicknes/Delete/5
    [HttpPost]
    [ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var inspectionDataWallThicknes = await _unitofwork.InspectionDataWallThicknesRepository.GetByIdAsync(id);
        _unitofwork.InspectionDataWallThicknesRepository.Delete(inspectionDataWallThicknes);
        await _unitofwork.SaveAsync();

        return RedirectToAction(nameof(Index));
    }

    private bool InspectionDataWallThicknesExists(int id)
    {
        return
            _unitofwork.InspectionDataWallThicknesRepository.Get(d => d.ID == id).Any();
    }
}