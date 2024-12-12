using Aims.Application.Repositories;
using AutoMapper;
using HCML.Structure.ViewModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using st = HCML.Structure.Models;

namespace HCML.Web.Controllers;

public class InspectionDataAnodeSurveyController : BaseController
{
    // private readonly AimsDb _context;

    public InspectionDataAnodeSurveyController(IUnitOfWork unitofwork, IMapper mapper) : base(unitofwork, mapper)
    {
    }

    // GET: InspectionDataAnodeSuvey
    public IActionResult Index()
    {
        IEnumerable<InspectionDataAnodeSurveyDto> dtos = new List<InspectionDataAnodeSurveyDto>();
        var data = _unitofwork.InspectionAnodeSurveyRepository.Get().ToList();
        _mapper.Map(data, dtos);
        return View(dtos);
    }

    // GET: InspectionDataAnodeSuvey/Details/5
    public async Task<IActionResult> Details(int? id)
    {
        if (id == null) return NotFound();

        var inspectionDataAnodeSuvery = await _unitofwork.InspectionAnodeSurveyRepository.GetByIdAsync(id.Value);

        if (inspectionDataAnodeSuvery == null) return NotFound();
        var dto = new InspectionDataAnodeSurveyDto();
        _mapper.Map(inspectionDataAnodeSuvery, dto);
        return View(dto);
    }

    // GET: InspectionDataAnodeSuvey/Create
    public IActionResult Create(int inspectiondataid)
    {
        var model = new InspectionDataAnodeSurveyDto { InspectionDataID = inspectiondataid };

        return View(model);
    }

    // POST: InspectionDataAnodeSuvey/Create
    // To protect from overposting attacks, please enable the specific properties you want to bind to, for
    // more details see http://go.microsoft.com/fwlink/?LinkId=317598.
    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Create(
        [Bind("ID,ComponentId,Location,Condition,PercentDepletion,InspectionDataID")]
        InspectionDataAnodeSurveyDto inspectionDataAnodeSuvery)
    {
        if (ModelState.IsValid)
        {
            var model = new st.InspectionDataAnodeSurvey();
            _mapper.Map(inspectionDataAnodeSuvery, model);
            _unitofwork.InspectionAnodeSurveyRepository.Insert(model);
            _unitofwork.Save();
            return Ok(new { status = true });
        }

        return View(inspectionDataAnodeSuvery);
    }

    // GET: InspectionDataAnodeSuvey/Edit/5
    public async Task<IActionResult> Edit(int? id)
    {
        if (id == null) return NotFound();

        var inspectionDataAnodeSuvery = await _unitofwork.InspectionAnodeSurveyRepository.GetByIdAsync(id.Value);
        var model = new InspectionDataAnodeSurveyDto();
        _mapper.Map(inspectionDataAnodeSuvery, model);
        if (inspectionDataAnodeSuvery == null) return NotFound();
        return View(model);
    }

    // POST: InspectionDataAnodeSuvey/Edit/5
    // To protect from overposting attacks, please enable the specific properties you want to bind to, for
    // more details see http://go.microsoft.com/fwlink/?LinkId=317598.
    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Edit(int id,
        [Bind("ID,ComponentId,Location,Condition,PercentDepletion,InspectionDataID")]
        InspectionDataAnodeSurveyDto inspectionDataAnodeSuvery)
    {
        if (id != inspectionDataAnodeSuvery.ID) return NotFound();

        if (ModelState.IsValid)
        {
            try
            {
                //var model = new st.InspectionDataAnodeSurvey();
                //_mapper.Map(inspectionDataAnodeSuvery, model);
                //_unitofwork.InspectionAnodeSurveyRepository.Update(model);
                //_unitofwork.Save();

                _unitofwork.InspectionAnodeSurveyRepository.Edit(inspectionDataAnodeSuvery);
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!InspectionDataAnodeSuveryExists(inspectionDataAnodeSuvery.ID))
                    return NotFound();
                throw;
            }

            return Ok(new { status = true });
        }

        return View(inspectionDataAnodeSuvery);
    }

    // GET: InspectionDataAnodeSuvey/Delete/5
    public async Task<IActionResult> Delete(int? id)
    {
        if (id == null) return NotFound();

        var inspectionDataAnodeSuvery = await _unitofwork.InspectionAnodeSurveyRepository.GetByIdAsync(id.Value);

        if (inspectionDataAnodeSuvery == null) return NotFound();
        var dto = new InspectionDataAnodeSurveyDto();
        _mapper.Map(inspectionDataAnodeSuvery, dto);
        return View(dto);
    }

    // POST: InspectionDataAnodeSuvey/Delete/5
    [HttpPost]
    [ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var inspectionDataAnodeSuvery = await _unitofwork.InspectionAnodeSurveyRepository.GetByIdAsync(id);
        _unitofwork.InspectionAnodeSurveyRepository.Delete(inspectionDataAnodeSuvery);
        await _unitofwork.SaveAsync();

        return RedirectToAction(nameof(Index));
    }

    private bool InspectionDataAnodeSuveryExists(int id)
    {
        return _unitofwork.InspectionAnodeSurveyRepository.Get(e => e.ID == id).Any();
    }
}