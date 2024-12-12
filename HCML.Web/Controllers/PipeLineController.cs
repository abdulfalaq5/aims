using Aims.Application.Repositories;
using AutoMapper;
using HCML.Pipeline.ViewModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Serilog;
using pipe = HCML.Pipeline.Models;

namespace HCML.Web.Controllers;

public class PipeLineController : PipelineUserBaseController
{
    public PipeLineController(IUnitOfWork ofWork, IMapper mapper) : base(ofWork, mapper)
    {
    }


    public IActionResult RbiRuns(int id)
    {
        var data = _unitofwork.PipelineRbiRunRepository.GetByPipelineId(id).ToList();
        data = data.OrderByDescending(d => d.ID).ToList();
        if (data.Any())
            data.Insert(0,
                new PipelineRbiRunItemViewModel { PipelineRbiRun = new PipelineRbiRunViewModel { Title = "" } });
        return Ok(data);
    }

    public IActionResult GetSections(int id)
    {
        var data = _unitofwork.PipelineSectionRepository.GetSections(id);
        return PartialView("_PipeSections", data);
    }

    public IActionResult EditCof(int id)
    {
        SetViewBags();
        var data = _unitofwork.PipelineRepository.GetViewModelById(id);
        return View(data);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult EditCof(int id, PipelineConsequenceViewModel pipelineViewModel)
    {
        if (ModelState.IsValid)
        {
            _unitofwork.PipelineRepository.EditCof(pipelineViewModel);
            _unitofwork.Save();
            return RedirectToAction("Details", new { id });
        }

        SetViewBags();
        return View(pipelineViewModel);
    }

    public IActionResult Edit(int id)
    {
        var data = _unitofwork.PipelineRepository.GetViewModelById(id);

        SetViewBags(data.FuncLoc);
        return View(data);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Edit(int id, PipelineViewModel pipelineViewModel)
    {
        if (ModelState.IsValid)
        {
            var res = _unitofwork.PipelineRepository.Update(pipelineViewModel);

            return RedirectToAction("Details", "Pipeline", new { id });
        }

        SetViewBags();
        return View(pipelineViewModel);
    }

    public IActionResult Details(int id)
    {
        var data = _unitofwork.PipelineRepository.GetViewModelById(id);
        return View(data);
    }

    private void SetViewBags(string funcloc = null)
    {
        var areas = _unitofwork.AreaRepository.Get().ToList();
        ViewBag.Areas = new SelectList(areas, "ID", "Name");
        ViewBag.MaterialGrades = new SelectList(pipe.PipeLineDropdownList.MaterialGrade, "Key", "Key");
        ViewBag.People = new SelectList(PipelineCofCriteria.People, "Key", "Key");
        ViewBag.Asset_Production = new SelectList(PipelineCofCriteria.Asset_Production, "Key", "Key");
        ViewBag.Environment = new SelectList(PipelineCofCriteria.Environment, "Key", "Key");
        ViewBag.Reputation = new SelectList(PipelineCofCriteria.Reputation, "Key", "Key");

        var equipments = _unitofwork.Equipment.GetAllExcept(funcloc).ToList();
        ViewBag.Equipments = new SelectList(equipments, "FuncLoc", "FuncLoc");
    }

    public IActionResult Create()
    {
        SetViewBags();
        return View();
    }

    [ValidateAntiForgeryToken]
    [HttpPost]
    public IActionResult Create(PipelineViewModel data)
    {
        if (ModelState.IsValid)
        {
            _unitofwork.PipelineRepository.Insert(data);
            return RedirectToAction("Pipeline", "AssetRegister");
        }

        SetViewBags();
        return View(data);
    }

    [HttpPost]
    public IActionResult Delete(int id)
    {
        try
        {
            var data = _unitofwork.PipelineRepository.GetById(id);
            var dto = new PipelineViewModel();
            _mapper.Map(data, dto);

            _unitofwork.PipelineRepository.Delete(id);
            _unitofwork.Save();

            return RedirectToAction("Pipeline", "AssetRegister");
        }
        catch (Exception ex)
        {
            Log.Error(ex, "{0}");
            return StatusCode(500, ex);
        }
    }

    public IActionResult ActiveAssesment()
    {
        var data = _unitofwork.PipelineRbiRunItemRepository.GetActiveAssesments();
        return Ok(data);
    }

    public IActionResult ActiveAssesmentForPipeline(int equipmentId)
    {
        var data = _unitofwork.PipelineRbiRunItemRepository.GetActiveAssesments(equipmentId);
        return Ok(data);
    }
}