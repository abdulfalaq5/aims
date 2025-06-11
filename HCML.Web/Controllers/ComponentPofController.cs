using Aims.Application.Repositories;
using AutoMapper;
using HCML.Mechanical.ViewModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using me = HCML.Mechanical.Models;

namespace HCML.Web.Controllers;

public class ComponentPofController : BaseController
{
    public ComponentPofController(IUnitOfWork uow, IMapper mapper) : base(uow, mapper)
    {
    }

    // GET: ComponentPof
    public IActionResult Index()
    {
        var data = _unitofwork.ComponentPofRepository.Get().ToList();
        var pofs = new List<ComponentPofViewModel>();
        _mapper.Map(data, pofs);
        return View(pofs);
    }

    //public IActionResult PofView(int id)
    //{
    //    var model = _unitofwork.MechanicalStaticRepository.GetData(id);
    //    ComponentPofViewModel pof = new ComponentPofViewModel(model);

    //    return PartialView(pof);
    //}

    // GET: ComponentPof/Details/5
    public IActionResult Details(int? id)
    {
        if (id == null) return NotFound();
        var data = _unitofwork.ComponentPofRepository.GetById(id);
        var componentPof = new ComponentPofViewModel();

        _mapper.Map(data, componentPof);

        if (componentPof == null) return NotFound();

        return View(componentPof);
    }

    // GET: ComponentPof/Create
    public IActionResult Create()
    {
        return View();
    }

    // POST: ComponentPof/Create
    // To protect from overposting attacks, please enable the specific properties you want to bind to, for
    // more details see http://go.microsoft.com/fwlink/?LinkId=317598.
    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Create(
        [Bind(
            "ID,InternalThinning,ExternalThinning,MechanicalFatique,StaticComponentID,Cracking,GFF,InternalThinningMechanism,CRMethod,CalculatedCR,LastInspectionDate,NoOfInspection,InspectionEffectiveness")]
        ComponentPofViewModel componentPof)
    {
        if (ModelState.IsValid)
        {
            // _context.Add(componentPof);
            // await _context.SaveChangesAsync();
            var data = new me.ComponentPof();
            _mapper.Map(componentPof, data);
            data.StaticComponent = new me.MechanicalComponent { StaticComponentID = componentPof.StaticComponentID };
            _unitofwork.ComponentPofRepository.Insert(data);
            _unitofwork.Save();
            return RedirectToAction("Details", "MechanicalComponents", new { id = componentPof.StaticComponentID });
        }

        return View(componentPof);
    }

    // GET: ComponentPof/Edit/5
    public IActionResult Edit(int? id)
    {
        if (id == null) return NotFound();

        //var componentPof = await _context.ME_ComponentPofs.FindAsync(id);
        var componentPof = _unitofwork.MechanicalStaticRepository.GetById(id.Value);

        if (componentPof == null) return NotFound();
        var model = new MechanicalComponentViewModel();
        _mapper.Map(componentPof, model);
        var dto = new ComponentPofViewModel(model);
        _mapper.Map(componentPof, dto);

        dto.SetComponentViewModel(model);
        return View(dto);
    }

    // POST: ComponentPof/Edit/5
    // To protect from overposting attacks, please enable the specific properties you want to bind to, for
    // more details see http://go.microsoft.com/fwlink/?LinkId=317598.
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id,
        [Bind(
            @"StaticComponentID,ID,InternalThinning, ExternalThinning,MechanicalFatique,Cracking
,Internal_Thinning_MeasuredThickness,Internal_Thinning_Min_NoOfInspection,Internal_Thinning_Min_InspectionEffectiveness
,External_Thinning_Min_NoOfInspection,External_Thinning_Min_InspectionEffectiveness
,Cracking_Min_NoOfInspection,Cracking_Min_InspectionEffectiveness")]
        ComponentPofViewModel componentPof)
    {
        if (id != componentPof.ID) return NotFound();

        if (ModelState.IsValid)
        {
            try
            {
                // _context.Update(componentPof);
                var mech = _unitofwork.MechanicalStaticRepository.GetById(id);
                mech!.InternalThinning = componentPof.InternalThinning;
                mech!.Cracking = componentPof.Cracking;
                mech!.ExternalThinning = componentPof.ExternalThinning;
                mech!.MechanicalFatique = componentPof.MechanicalFatique;
                mech!.Internal_Thinning_MeasuredThickness = componentPof.Internal_Thinning_MeasuredThickness;
                
                mech!.Internal_Thinning_Min_InspectionEffectiveness = componentPof.Internal_Thinning_Min_InspectionEffectiveness;
                mech!.Internal_Thinning_Min_NoOfInspection= componentPof.Internal_Thinning_Min_NoOfInspection;
                mech!.External_Thinning_Min_InspectionEffectiveness = componentPof.External_Thinning_Min_InspectionEffectiveness;
                mech!.External_Thinning_Min_NoOfInspection = componentPof.External_Thinning_Min_NoOfInspection;
                mech!.Cracking_Min_InspectionEffectiveness = componentPof.Cracking_Min_InspectionEffectiveness;
                mech!.Cracking_Min_NoOfInspection = componentPof.Cracking_Min_NoOfInspection;


                _unitofwork.MechanicalStaticRepository.Update(mech);
                await _unitofwork.SaveAsync();
                // await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!ComponentPofExists(componentPof.ID))
                    return NotFound();
                throw;
            }

//                return RedirectToAction(nameof(Index));
            return RedirectToAction("Details", "MechanicalComponents", new { id });
        }

        return View(componentPof);
    }

    // GET: ComponentPof/Delete/5
    public async Task<IActionResult> Delete(int? id)
    {
        if (id == null) return NotFound();

        var componentPof = await _unitofwork.ComponentPofRepository.GetByIdAsync(id);
        //  await _context.ME_ComponentPofs
        //     .FirstOrDefaultAsync(m => m.ID == id);
        if (componentPof == null) return NotFound();
        var dto = new ComponentPofViewModel();
        _mapper.Map(componentPof, dto);
        return View(dto);
    }

    // POST: ComponentPof/Delete/5
    [HttpPost]
    [ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var componentPof = _unitofwork.ComponentPofRepository.GetById(id);
        //await _context.ME_ComponentPofs.FindAsync(id);
        //_context.ME_ComponentPofs.Remove(componentPof);
        _unitofwork.ComponentPofRepository.Delete(componentPof);
        await _unitofwork.SaveAsync();
        //await _context.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }

    private bool ComponentPofExists(int id)
    {
        return _unitofwork.ComponentPofRepository.Get(e => e.ID == id).Any();
    }
}