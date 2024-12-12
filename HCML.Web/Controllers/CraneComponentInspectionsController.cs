using Aims.Application.Repositories;
using AutoMapper;
using HCML.Structure.ViewModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using Serilog;

namespace HCML.Web.Controllers;

public class CraneComponentInspectionsController : BaseController
{
    public CraneComponentInspectionsController(IUnitOfWork unitofwork, IMapper mapper,
        IHttpContextAccessor accessor = null) : base(unitofwork, mapper, accessor)
    {
    }

    public IActionResult Index(int id)
    {
        var data = _unitofwork.CraneComponentInspectionRepository.Get(d => d.CraneId == id);

        return PartialView(data);
    }

    public IActionResult GetData(int craneid)
    {
        var data = _unitofwork.CraneComponentInspectionRepository.Get(d =>
            d.CraneId == craneid);
        return Ok(data);
    }

    public IActionResult Edit(int id)
    {
        if (id == 0) return NotFound();

        var model = _unitofwork.CraneComponentInspectionRepository
            .GetById(id); // await _context.MarineGrowthDatas.FindAsync(id);
        if (model == null) return NotFound();

        SetViewBags();
        return View(model);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Edit(int id,
        [Bind("ID,ComponentName,WallThickness,Condition,Note,CraneID")] CraneCriticalComponentInspectionViewModel model)
    {
        if (id != model.ID) return NotFound();

        if (ModelState.IsValid)
        {
            try
            {
                var res = _unitofwork.CraneComponentInspectionRepository.Update(id, model);
            }
            catch (DbUpdateConcurrencyException ex)
            {
                Log.Error(ex, "{0}");
                throw;
            }

            return Ok(new { status = true });
        }

        SetViewBags();
        return View(model);
    }

    private void SetViewBags()
    {
        ViewBag.WallThickness = new SelectList(CraneLofCategory.WallThickness, "Key", "Key");
        ViewBag.Condition = new SelectList(CraneLofCategory.Condition, "Key", "Key");
    }
}