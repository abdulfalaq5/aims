using Aims.Application.Repositories;
using AutoMapper;
using HCML.Structure.ViewModels;
using Microsoft.AspNetCore.Mvc;

namespace HCML.Web.Controllers;

public class CraneMethodologyController : BaseController
{
    public CraneMethodologyController(IUnitOfWork unitofwork, IMapper mapper, IHttpContextAccessor accessor = null) :
        base(unitofwork, mapper, accessor)
    {
    }

    public IActionResult Index()
    {
        var data = _unitofwork.CraneMethodologyRepository.Get();
        return View(data);
    }

    public IActionResult Details(int id)
    {
        var data = _unitofwork.CraneMethodologyRepository.Get(d => d.ID == id, null, "CraneMethodologyScore")
            .FirstOrDefault();

        return View(data);
    }

    public IActionResult Edit(int id)
    {
        var data = _unitofwork.CraneMethodologyRepository.Get(d => d.ID == id, null, "CraneMethodologyScore")
            .FirstOrDefault();
        return View(data);
    }


    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Edit(int id, CraneMethodologyViewModel model)
    {
        if (ModelState.IsValid)
        {
            _unitofwork.CraneMethodologyRepository.Update(id, model);
            return RedirectToAction(nameof(Details), new { id });
        }

        return View(model);
    }

    public IActionResult Delete(int id)
    {
        var data = _unitofwork.CraneMethodologyRepository.Get(d => d.ID == id, null, "CraneMethodologyScore")
            .FirstOrDefault();
        return View(data);
    }

    [HttpPost]
    [ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public IActionResult DeleteConfirmed(int id)
    {
        var data = _unitofwork.CraneMethodologyRepository.Remove(id);
        return RedirectToAction(nameof(Index));
    }

    public IActionResult Create()
    {
        return View();
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Create([Bind("Name")] CraneMethodologyViewModel model)
    {
        if (ModelState.IsValid)
        {
            model = model.Init(model.Name, User.Identity.Name);
            _unitofwork.CraneMethodologyRepository.Create(model);
            return RedirectToAction(nameof(Details), new { id = model.ID });
        }

        return View();
    }
}