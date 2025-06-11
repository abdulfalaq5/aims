using Aims.Application.Repositories;
using AutoMapper;
using HCML.Structure.ViewModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using st = HCML.Structure.Models;

namespace HCML.Web.Controllers;

public class InspectionDataScourSurveyController : BaseController
{
    public InspectionDataScourSurveyController(IUnitOfWork unitOfWork, IMapper mapper) : base(unitOfWork, mapper)
    {
    }

    // GET: InspectionDataScourSurvey
    public IActionResult Index()
    {
        return View(_unitofwork.InspectionDataScourSurveyRepository.Get().ToList());
    }

    // GET: InspectionDataScourSurvey/Details/5
    public async Task<IActionResult> Details(int? id)
    {
        if (id == null) return NotFound();

        var inspectionDataScourSurvey =
            await _unitofwork.InspectionDataScourSurveyRepository.GetByIdAsync(id.Value);

        if (inspectionDataScourSurvey == null) return NotFound();

        return View(inspectionDataScourSurvey);
    }

    // GET: InspectionDataScourSurvey/Create
    public IActionResult Create(int inspectiondataid)
    {
        var model = new InspectionDataScourSurveyDto { InspectionDataID = inspectiondataid };

        return View(model);
    }

    // POST: InspectionDataScourSurvey/Create
    // To protect from overposting attacks, please enable the specific properties you want to bind to, for
    // more details see http://go.microsoft.com/fwlink/?LinkId=317598.
    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Create(
        [Bind("ID,Leg,Depth,InspectionDataID")] InspectionDataScourSurveyDto inspectionDataScourSurvey)
    {
        if (ModelState.IsValid)
        {
            //_context.Add(inspectionDataScourSurvey);
            //await _context.SaveChangesAsync();
            //return RedirectToAction(nameof(Index));
            var model = new st.InspectionDataScourSurvey();
            _mapper.Map(inspectionDataScourSurvey, model);
            _unitofwork.InspectionDataScourSurveyRepository.Insert(model);
            _unitofwork.Save();
            return Ok(new
            {
                status
                    = true
            });
        }

        return View(inspectionDataScourSurvey);
    }

    // GET: InspectionDataScourSurvey/Edit/5
    public async Task<IActionResult> Edit(int? id)
    {
        if (id == null) return NotFound();

        var inspectionDataScourSurvey = await _unitofwork.InspectionDataScourSurveyRepository.GetByIdAsync(id.Value);
        var model = new InspectionDataScourSurveyDto();
        _mapper.Map(inspectionDataScourSurvey, model);
        if (inspectionDataScourSurvey == null) return NotFound();
        return View(model);
    }

    // POST: InspectionDataScourSurvey/Edit/5
    // To protect from overposting attacks, please enable the specific properties you want to bind to, for
    // more details see http://go.microsoft.com/fwlink/?LinkId=317598.
    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Edit(int id,
        [Bind("ID,Leg,Depth,InspectionDataID")] InspectionDataScourSurveyDto inspectionDataScourSurvey)
    {
        if (id != inspectionDataScourSurvey.ID) return NotFound();

        if (ModelState.IsValid)
        {
            try
            {
                //_context.Update(inspectionDataScourSurvey);
                //await _context.SaveChangesAsync();
                var model = new st.InspectionDataScourSurvey();
                _mapper.Map(inspectionDataScourSurvey, model);
                _unitofwork.InspectionDataScourSurveyRepository.Update(model);
                _unitofwork.Save();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!InspectionDataScourSurveyExists(inspectionDataScourSurvey.ID))
                    return NotFound();
                throw;
            }

            return Ok(new { status = true });
        }

        return View(inspectionDataScourSurvey);
    }

    // GET: InspectionDataScourSurvey/Delete/5
    public async Task<IActionResult> Delete(int? id)
    {
        if (id == null) return NotFound();

        var inspectionDataScourSurvey = await _unitofwork.InspectionDataScourSurveyRepository.GetByIdAsync(id.Value);
        if (inspectionDataScourSurvey == null) return NotFound();

        return View(inspectionDataScourSurvey);
    }

    // POST: InspectionDataScourSurvey/Delete/5
    [HttpPost]
    [ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var inspectionDataScourSurvey = await _unitofwork.InspectionDataScourSurveyRepository.GetByIdAsync(id);
        _unitofwork.InspectionDataScourSurveyRepository.Delete(inspectionDataScourSurvey);
        await _unitofwork.SaveAsync();

        return RedirectToAction(nameof(Index));
    }

    private bool InspectionDataScourSurveyExists(int id)
    {
        return
            _unitofwork.InspectionDataScourSurveyRepository.Get(d => d.ID == id).Any();
    }
}