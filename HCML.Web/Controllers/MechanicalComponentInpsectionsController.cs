using Aims.Application.Repositories;
using AutoMapper;
using HCML.Mechanical.ViewModels;
using Microsoft.AspNetCore.Mvc;

namespace HCML.Web.Controllers;

public class MechanicalComponentInspectionsController : MechanicalUserBaseController
{
    public MechanicalComponentInspectionsController(IUnitOfWork unitOfWork, IMapper mapper,
        IHttpContextAccessor httpContextAccessor)
        : base(unitOfWork, mapper, httpContextAccessor)
    {
    }

    [HttpPost]
    public IActionResult SetActive(int ID)
    {
        var data = _unitofwork.MechanicalComponentInspectionRepository.SetActive(ID);

        return Ok(data);
    }

    private void SetViewBags()
    {
    }

    [HttpPost]
    public IActionResult Delete(int ID)
    {
        _unitofwork.MechanicalComponentInspectionRepository.Remove(ID);
        return Ok();
    }

    public IActionResult List(int componentid)
    {
        var data = _unitofwork.MechanicalComponentInspectionRepository.GetByComponentId(componentid);
        return Ok(data);
    }

    public IActionResult Details(int id)
    {
        var data = _unitofwork.MechanicalComponentInspectionRepository.GetData(id);

        return PartialView("ComponentInspectionDetails", data);
    }

    public IActionResult Create(int StaticComponentID)
    {
        SetViewBags();
        var model = new MechanicalComponentInspectionViewModel { StaticComponentID = StaticComponentID };
        return View(model);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Create(MechanicalComponentInspectionViewModel model)
    {
        if (ModelState.IsValid)
        {
            model.CreatedBy = User.Identity.Name;
            model.CreatedOn = DateTime.Now;
            var res = _unitofwork.MechanicalComponentInspectionRepository.Create(model);


            if (res > 0)
                return RedirectToAction("Details", "MechanicalComponents", new { id = model.StaticComponentID });
        }

        return View(model);
    }

    public IActionResult Edit(int id)
    {
        var model = _unitofwork.MechanicalComponentInspectionRepository.GetData(id);
        return View(model);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Edit(int id, MechanicalComponentInspectionViewModel model)
    {
        if (ModelState.IsValid)
        {
            model.ModifiedBy = User.Identity.Name;
            model.ModifiedOn = DateTime.Now;
            var res = _unitofwork.MechanicalComponentInspectionRepository.Edit(model);
            if (res > 0)
            {
                if (model.IsActive) _unitofwork.MechanicalComponentInspectionRepository.SetActive(model.ID);

                return RedirectToAction("Details", "MechanicalComponents", new { id = model.StaticComponentID });
            }
        }

        return View(model);
    }

    public IActionResult InspectionView(int id)
    {
        var model = _unitofwork.MechanicalComponentInspectionRepository.GetData(id);

        return PartialView("_InspectionView", model);
    }
}