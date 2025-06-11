using Aims.Application.Repositories;
using AutoMapper;
using HCML.Pipeline.Models;
using HCML.Pipeline.ViewModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using Serilog;

namespace HCML.Web.Controllers;

public class PipelineSectionsController : PipelineUserBaseController
{
    public PipelineSectionsController(IUnitOfWork unitOfWork, IMapper mapper) : base(unitOfWork, mapper)
    {
    }

    // GET: PipelineSections
    public IActionResult Index()
    {
        var data = _unitofwork.PipelineSectionRepository.Get().ToList();
        var m = new List<PipelineSectionViewModel>();
        _mapper.Map(data, m);
        return View(m);
    }

    public IActionResult Render(string type, int pipelinesectionId)
    {
        var pipeline = _unitofwork.PipelineSectionRepository.GetById(pipelinesectionId);
        var viewmodel = new PipelineSectionViewModel();
        _mapper.Map(pipeline, viewmodel);
        SetViewBags();
        return PartialView("_" + type, viewmodel);
    }

    // GET: PipelineSections/Details/5
    public IActionResult Details(int? id)
    {
        if (id == null) return NotFound();

        var pipelineSection = _unitofwork.PipelineSectionRepository.GetByID(id.Value);


        return View(pipelineSection);
    }

    public IActionResult Rbi(int id)
    {
        var section = _unitofwork.PipelineSectionRepository.GetByID(id);
        if (section != null)
            return Ok(section.RbiAssesment);
        return NotFound("Data not found.");
    }

    public void SetViewBags()
    {
        ViewBag.PipelineTypes = new SelectList(PipeLineDropdownList.PipelineTypes);
        ViewBag.CathodicProtectionSystems = new SelectList(PipeLineDropdownList.CathodicProtectionSystem);
        ViewBag.InternalCorrosionPrevention = new SelectList(PipeLineDropdownList.InternalCorrosionPrevention);
        ViewBag.SafetySystem = new SelectList(PipelinePofCriteria.SafetySystem, "Key", "Key");
        ViewBag.Cover = new SelectList(PipelinePofCriteria.CoverOffShore);
    }

    // GET: PipelineSections/Create
    public IActionResult Create(int pipeId)
    {
        SetViewBags();
        var d = new PipelineSectionDataViewModel { PipelineId = pipeId };
        return View(d);
    }

    // POST: PipelineSections/Create
    // To protect from overposting attacks, please enable the specific properties you want to bind to, for
    // more details see http://go.microsoft.com/fwlink/?LinkId=317598.
    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Create(int pipeId, PipelineSectionDataViewModel pipelineSection)
    {
        if (ModelState.IsValid)
            try
            {
                _unitofwork.PipelineSectionRepository.Create(pipelineSection);
                return RedirectToAction("Details", "Pipeline", new { id = pipelineSection.PipelineId });
            }
            catch (Exception e)
            {
                Log.Error(e, "Error when creating PipelineSection {0}");

                throw;
            }

        SetViewBags();
        return View(pipelineSection);
    }

    public IActionResult EditConsequence(int? id)
    {
        if (id == null) return NotFound();

        var data = _unitofwork.PipelineSectionRepository.GetConsequence(id.Value);

        return View(data);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult EditConsequence(int id, PipelineSectionConsequenceViewModel viewModel)
    {
        if (ModelState.IsValid)
            try
            {
                var data = _unitofwork.PipelineSectionRepository.UpdateSection(id, viewModel);
                return RedirectToAction("Details", new { id = viewModel.PipelineSectionID });
            }
            catch (Exception e)
            {
                Log.Error(e, "{0}");
                throw;
            }

        return View(viewModel);
    }

    // GET: PipelineSections/Edit/5
    public IActionResult Edit(int? id)
    {
        if (id == null) return NotFound();


        var data = _unitofwork.PipelineSectionRepository.GetById(id);
        var pipelineSection = new PipelineSectionDataViewModel();
        _mapper.Map(data, pipelineSection);
        //await _context.Pipeline_Sections.FindAsync(id);
        if (pipelineSection == null) return NotFound();
        SetViewBags();
        return View(pipelineSection);
    }

    // POST: PipelineSections/Edit/5
    // To protect from overposting attacks, please enable the specific properties you want to bind to, for
    // more details see http://go.microsoft.com/fwlink/?LinkId=317598.
    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Edit(int id, PipelineSectionDataViewModel pipelineSection)
    {
        if (id != pipelineSection.PipelineSectionID) return NotFound();

        if (ModelState.IsValid)
        {
            try
            {
                var res = _unitofwork.PipelineSectionRepository.UpdateSection(id, pipelineSection);
            }
            catch (DbUpdateConcurrencyException e)
            {
                Log.Error(e, "Error {0}");
                if (!PipelineSectionExists(pipelineSection.PipelineSectionID))
                    return NotFound();
                throw;
            }
            catch (Exception ex)
            {
                Log.Error(ex, "Error {0}");
                throw;
            }

            return RedirectToAction("Details", new { id = pipelineSection.PipelineSectionID });
        }

        return View(pipelineSection);
    }

    // GET: PipelineSections/Delete/5
    public IActionResult Delete(int? id)
    {
        if (id == null) return NotFound();

        var pipelineSection = _unitofwork.PipelineSectionRepository.GetById(id);
        if (pipelineSection == null) return NotFound();

        return View(pipelineSection);
    }

    // POST: PipelineSections/Delete/5
    [HttpPost]
    [ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public IActionResult DeleteConfirmed(int id)
    {
        var pipelineSection =
            _unitofwork.PipelineSectionRepository.GetById(id); // await _context.Pipeline_Sections.FindAsync(id);
        _unitofwork.PipelineSectionRepository.Delete(pipelineSection);
        _unitofwork.Save();
        return RedirectToAction(nameof(Index));
    }

    private bool PipelineSectionExists(int id)
    {
        return _unitofwork.PipelineSectionRepository.GetByID(id) != null;
    }

    #region offshore

    public IActionResult EditOffsOperation(int id)
    {
        var viewmodel = new PipelineSectionOperationViewModel();
        var data = _unitofwork.PipelineSectionRepository.GetByID(id);
        _mapper.Map(data, viewmodel);
        return View(viewmodel);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult EditOffsOperation(int id, PipelineSectionOperationViewModel viewmodel)
    {
        //PipelineSectionOperationViewModel viewmodel = new PipelineSectionOperationViewModel();
        //var data = _unitofwork.PipelineSectionRepository.GetByID(id);
        //_mapper.Map(data, viewmodel);
        if (ModelState.IsValid)
            try
            {
                var res = _unitofwork.PipelineSectionRepository.UpdateSection(id, viewmodel);
                return RedirectToAction(nameof(Details), new { id });
            }
            catch (Exception ex)
            {
                Log.Error(ex, "Error : {0}");
                throw;
            }

        return View(viewmodel);
    }

    public IActionResult EditOffsCondition(int id)
    {
        var pipelineSection = new PipelineSectionConditionViewModel();

        var data = _unitofwork.PipelineSectionRepository.GetById(id);
        _mapper.Map(data, pipelineSection);

        return View(pipelineSection);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult EditOffsCondition(int id, PipelineSectionConditionViewModel pipelineSection)
    {
        if (ModelState.IsValid)
            try
            {
                var res = _unitofwork.PipelineSectionRepository.UpdateSection(id, pipelineSection);
                //_mapper.Map(data, pipelineSection);
                return RedirectToAction(nameof(Details), new { id });
            }
            catch (Exception ex)
            {
                Log.Error(ex, "Error {0}");
                throw;
            }

        return View(pipelineSection);
    }

    #endregion

    #region onshore

    public IActionResult EditOnsOperation(int id)
    {
        var vm = new PipelineSectionOperationViewModel();
        var data = _unitofwork.PipelineSectionRepository.GetByID(id);
        _mapper.Map(data, vm);
        return View(vm);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult EditOnsOperation(int id,
        PipelineSectionOperationViewModel sectionCondition)
    {
        if (ModelState.IsValid)
            try
            {
                // var vm = new PipelineSectionOperationViewModel();
                // var data = _unitofwork.PipelineSectionRepository.GetByID(id);
                // _mapper.Map(data, vm);
                var data = _unitofwork.PipelineSectionRepository.UpdateSection(id, sectionCondition);
                return RedirectToAction(nameof(Details), new { id });
            }
            catch (Exception e)
            {
                Log.Error(e, "Error {0}");
                throw;
            }

        return View(sectionCondition);
    }

    public IActionResult EditOnsCondition(int id)
    {
        var vm = new PipelineSectionConditionViewModel();
        var data = _unitofwork.PipelineSectionRepository.GetByID(id);
        _mapper.Map(data, vm);
        return View(vm);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult EditOnsCondition(int id, PipelineSectionConditionViewModel sectionCondition)
    {
        if (ModelState.IsValid)
            try
            {
                var data = _unitofwork.PipelineSectionRepository.UpdateSection(id, sectionCondition);
                return RedirectToAction(nameof(Details), new { id });
            }
            catch (Exception e)
            {
                Log.Error(e, "Error {0}");
                throw;
            }

        return View(sectionCondition);
    }

    #endregion

    #region riser

    public IActionResult EditRiserOperation(int id)
    {
        var vm = new PipelineSectionOperationViewModel();
        var data = _unitofwork.PipelineSectionRepository.GetByID(id);
        _mapper.Map(data, vm);
        return View(vm);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult EditRiserOperation(int id, PipelineSectionOperationViewModel sectionCondition)
    {
        if (ModelState.IsValid)
            try
            {
                var data = _unitofwork.PipelineSectionRepository.UpdateSection(id, sectionCondition);
                return RedirectToAction(nameof(Details), new { id });
            }
            catch (Exception e)
            {
                Log.Error(e, "Error {0}");
                throw;
            }

        return View(sectionCondition);
    }

    public IActionResult EditRiserCondition(int id)
    {
        var vm = new PipelineSectionConditionViewModel();
        var data = _unitofwork.PipelineSectionRepository.GetByID(id);
        _mapper.Map(data, vm);
        return View(vm);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult EditRiserCondition(int id, PipelineSectionConditionViewModel sectionCondition)
    {
        if (ModelState.IsValid)
            try
            {
                var data = _unitofwork.PipelineSectionRepository.UpdateSection(id, sectionCondition);
                return RedirectToAction(nameof(Details), new { id });
            }
            catch (Exception e)
            {
                Log.Error(e, "Error {0}");
                throw;
            }

        return View(sectionCondition);
    }

    #endregion
}