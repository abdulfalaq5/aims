using Aims.Application.Repositories;
using AutoMapper;
using HCML.Mechanical.ViewModels;
using Microsoft.AspNetCore.Mvc;

namespace HCML.Web.Controllers;

public class HCFluidPropertyController : BaseController
{
    public HCFluidPropertyController(IUnitOfWork unitOfWork, IMapper mapper)
        : base(unitOfWork, mapper)
    {
    }

    private void SetViewBags()
    {
    }

    // GET
    public IActionResult Index()
    {
        var model = new List<HCFluidPropertiesViewModel>();
        var data = _unitofwork.HcFluidPropertiesRepository.Get().ToList();
        _mapper.Map(data, model);

        return View(model);
    }

    public IActionResult Create()
    {
        SetViewBags();
        return View();
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Create(HCFluidPropertiesViewModel data)
    {
        if (ModelState.IsValid)
        {
            _unitofwork.HcFluidPropertiesRepository.Create(data);
            return RedirectToAction(nameof(Index));
        }

        return View(data);
    }

    public IActionResult Details(int id)
    {
        var model = GetFluid(id);
        if (model == null)
            return NotFound("Data not found");
        return View(model);
    }

    public IActionResult Delete(int id)
    {
        var model = GetFluid(id);
        return View(model);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult PostDelete(int id)
    {
        var data = GetFluid(id);
        if (data == null)
            return NotFound("Data not found.");

        _unitofwork.HcFluidPropertiesRepository.Remove(id);

        return RedirectToAction(nameof(Index));
    }

    private HCFluidPropertiesViewModel GetFluid(int id)
    {
        var data = _unitofwork.HcFluidPropertiesRepository.GetById(id);
        var model = new HCFluidPropertiesViewModel();

        if (data != null)
        {
            _mapper.Map(data, model);

            return model;
        }

        return null;
    }

    public IActionResult Edit(int id)
    {
        var model = GetFluid(id);
        return View(model);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Edit(int id, HCFluidPropertiesViewModel model)
    {
        if (ModelState.IsValid)
            try
            {
                _unitofwork.HcFluidPropertiesRepository.Edit(model);

                return RedirectToAction(nameof(Index));
            }
            catch (Exception e)
            {
                ModelState.AddModelError(e.Message, e, null);
            }

        return View(model);
    }
}