using Aims.Application.Repositories;
using AutoMapper;
using HCML.Data.ViewModels;
using HCML.Pipeline.Models;
using HCML.Pipeline.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace HCML.Web.Controllers;

public class PipelineMethodologiesController : PipelineUserBaseController
{
    public PipelineMethodologiesController(IUnitOfWork unitofwork, IMapper mapper, IHttpContextAccessor accessor = null)
        : base(unitofwork, mapper, accessor)
    {
    }

    public IActionResult Index()
    {
        var raw = _unitofwork.PipelineMethodologyRepository.Get().ToList();
        var data = new List<PipelineMethodologyViewModel>();
        _mapper.Map(raw, data);
        return View(data);
    }

    public IActionResult Create()
    {
        return View();
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    [Authorize(Roles = RoleStatic.AdminSuperAdmin)]
    public IActionResult Create(PipelineMethodologyViewModel model)
    {
        if (ModelState.IsValid)
        {
            var data = new PipelineMethodology();
            _mapper.Map(model, data);
            _unitofwork.PipelineMethodologyRepository.Create(model);
            _unitofwork.Save();
            return RedirectToAction(nameof(Index));
        }

        return View(model);
    }

    public IActionResult Edit(int id)
    {
        var model = _unitofwork.PipelineMethodologyRepository.GetByID(id);
        //var data = new PipelineMethodologyViewModel();
        //_mapper.Map(model, data);
        return View(model);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    [Authorize(Roles = RoleStatic.AdminSuperAdmin)]
    public IActionResult Edit(int id, PipelineMethodologyViewModel model)
    {
        if (ModelState.IsValid)
        {
            var data = new PipelineMethodology();
            _mapper.Map(model, data);
            _unitofwork.PipelineMethodologyRepository.Update(id, model);
            _unitofwork.Save();
            return RedirectToAction("Details", new { id });
        }

        return View(model);
    }

    [HttpPost]
    [ActionName("Delete")]
    [Authorize(Roles = RoleStatic.AdminSuperAdmin)]
    [ValidateAntiForgeryToken]
    public IActionResult DeleteConfirmed(int id)
    {
        _unitofwork.PipelineMethodologyRepository.Delete(id);
        var res = _unitofwork.Save();
        return RedirectToAction("Index");
    }

    public IActionResult Delete(int id)
    {
        var data = _unitofwork.PipelineMethodologyRepository.GetByID(id);

        return View(data);
    }

    public IActionResult Details(int id)
    {
        var data = _unitofwork.PipelineMethodologyRepository.GetByID(id);

        return View(data);
    }
}