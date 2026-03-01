using Aims.Application.Repositories;
using AutoMapper;
using HCML.Mechanical.ViewModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace HCML.Web.Controllers;

public class ComponentCofController : BaseController
{
    public ComponentCofController(IUnitOfWork uow, IMapper mapper) : base(uow, mapper)
    {
    }

    public IActionResult Edit(int? id)
    {
        if (id == null) return NotFound();

        var componentcof = new ComponentCofViewModel();
        var vm = new MechanicalComponentViewModel();
        var data = _unitofwork.MechanicalStaticRepository.GetById(id.Value);
        _mapper.Map(data, vm);
        _mapper.Map(vm, componentcof);
        return View(componentcof);
    }

    // POST: ComponentPof/Edit/5
    // To protect from overposting attacks, please enable the specific properties you want to bind to, for
    // more details see http://go.microsoft.com/fwlink/?LinkId=317598.
    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Edit(int id,
        [Bind(
            "StaticComponentID,HSE_COF_FluidCategory_Flammability,HSE_COF_FluidCategory_Toxicity,DaysToRepair,DailyProductionLost,RepairCost,PopulationDensityFactor,ConsequenceArea")]
        ComponentCofViewModel componentPof)
    {
        if (id != componentPof.StaticComponentID) return NotFound();

        if (ModelState.IsValid)
        {
            try
            {
                var data = _unitofwork.MechanicalStaticRepository.GetById(id);
                data.HSE_COF_FluidCategory_Flammability = componentPof.HSE_COF_FluidCategory_Flammability;
                data.HSE_COF_FluidCategory_Toxicity = componentPof.HSE_COF_FluidCategory_Toxicity;
                data.DaysToRepair = componentPof.DaysToRepair;
                data.DailyProductionLost = componentPof.DailyProductionLost;
                data.RepairCost = componentPof.RepairCost;
                data.PopulationDensityFactor = componentPof.PopulationDensityFactor;
                data.ConsequenceArea = componentPof.ConsequenceArea;
                _unitofwork.MechanicalStaticRepository.Update(data);
                _unitofwork.Save();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!ComponentCofExists(componentPof.StaticComponentID))
                    return NotFound();
                throw;
            }

            return RedirectToAction("Details", "MechanicalComponents", new { id = componentPof.StaticComponentID });
        }

        return View(componentPof);
    }

    private bool ComponentCofExists(int staticComponentID)
    {
        return _unitofwork.MechanicalStaticRepository.GetById(staticComponentID) == null;
    }
}