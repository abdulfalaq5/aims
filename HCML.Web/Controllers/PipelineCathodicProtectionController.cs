using Aims.Application.Repositories;
using AutoMapper;
using HCML.Pipeline.ViewModels;
using Microsoft.AspNetCore.Mvc;
using Serilog;

namespace HCML.Web.Controllers;

public class PipelineCathodicProtectionController : BaseController
{
    public PipelineCathodicProtectionController(IUnitOfWork ofWork, IMapper mapper) : base(ofWork, mapper)
    {
    }

    public IActionResult Remove(int id)
    {
        _unitofwork.PipelineCathodicProtectionRepo.Delete(id);
        _unitofwork.Save();
        return Ok();
    }

    public IActionResult GetData(int sectionId)
    {
        var data = _unitofwork.PipelineCathodicProtectionRepo.GetDataBySectionId(sectionId);
        return Ok(data);
    }

    public IActionResult Edit(int id)
    {
        var vm = _unitofwork.PipelineCathodicProtectionRepo.GetData(id);
        return View(vm);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Edit(int id, PipelineCathodicProtectionViewModel model)
    {
        if (ModelState.IsValid)
            try
            {
                var res = _unitofwork.PipelineCathodicProtectionRepo.Update(model);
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
        var vm = new PipelineCathodicProtectionViewModel { PipelineSectionID = sectionId };
        return View(vm);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Create(int sectionId, PipelineCathodicProtectionViewModel model)
    {
        if (ModelState.IsValid)
            try
            {
                var res = _unitofwork.PipelineCathodicProtectionRepo.Create(model);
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