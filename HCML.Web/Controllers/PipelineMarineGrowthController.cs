using Aims.Application.Repositories;
using AutoMapper;
using HCML.Pipeline.ViewModels;
using Microsoft.AspNetCore.Mvc;
using Serilog;

namespace HCML.Web.Controllers;

public class PipelineMarineGrowthController : BaseController
{
    // GET
    public PipelineMarineGrowthController(IUnitOfWork ofWork, IMapper mapper) : base(ofWork, mapper)
    {
    }

    public IActionResult Remove(int id)
    {
        _unitofwork.PipelineMarineGrowthRepo.Delete(id);
        _unitofwork.Save();
        return Ok();
    }

    public IActionResult GetData(int sectionId)
    {
        var data = _unitofwork.PipelineMarineGrowthRepo.Get(d => d.PipelineSection.PipelineSectionID == sectionId);
        var model = new List<MarineGrowthViewModel>();
        _mapper.Map(data, model);
        return Ok(model);
    }

    public IActionResult Edit(int id)
    {
        var vm = _unitofwork.PipelineMarineGrowthRepo.GetData(id);
        return View(vm);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Edit(int id, MarineGrowthViewModel model)
    {
        if (ModelState.IsValid)
            try
            {
                var res = _unitofwork.PipelineMarineGrowthRepo.Update(model);
                return Ok(new { status = true });
            }
            catch (Exception ex)
            {
                Log.Error(ex, "Error : {0}");
                throw;
            }

        return View(model);
    }

    public IActionResult Create(int sectionId)
    {
        var vm = new MarineGrowthViewModel { PipelineSectionID = sectionId };
        return View(vm);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Create(int sectionId, MarineGrowthViewModel model)
    {
        if (ModelState.IsValid)
            try
            {
                var res = _unitofwork.PipelineMarineGrowthRepo.Create(model);
                return Ok(new { status = true });
            }
            catch (Exception ex)
            {
                Log.Error(ex, "Error : {0}");
                throw;
            }

        return View(model);
    }
}