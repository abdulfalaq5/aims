using Aims.Application.Repositories;
using AutoMapper;
using HCML.Pipeline.ViewModels;
using Microsoft.AspNetCore.Mvc;

namespace HCML.Web.Controllers;

public class PipelineSectionsRLController : BaseController
{
    public PipelineSectionsRLController(IUnitOfWork unitofwork, IMapper mapper, IHttpContextAccessor accessor = null) :
        base(unitofwork, mapper, accessor)
    {
    }

    public IActionResult Details(int pipelinesectionId)
    {
        var pv = _unitofwork.PipelineSectionRepository.GetByID(pipelinesectionId);
        return PartialView(pv);
    }

    public IActionResult Edit(int pipelinesectionId)
    {
        var pv = _unitofwork.PipelineSectionRepository.GetByID(pipelinesectionId);
        var model = new PipelineSectionRLViewModel();
        _mapper.Map(pv, model);
        return View(model);
    }

    [HttpPost]
    public IActionResult Edit(int pipelinesectionId, PipelineSectionRLViewModel model)
    {
        if (ModelState.IsValid)
        {
            var pv = _unitofwork.PipelineSectionRepository.UpdateSection(pipelinesectionId, model);
            return Ok(new { status = true });
        }

        return View(model);
    }
}