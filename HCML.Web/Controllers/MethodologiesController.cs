using Aims.Application.Repositories;
using AutoMapper;
using HCML.Data.ViewModels;
using HCML.Structure.Constants;
using HCML.Structure.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace HCML.Web.Controllers;

public class MethodologiesController : BaseController
{
    public MethodologiesController(IUnitOfWork unitOfWork, IMapper mapper, IHttpContextAccessor accessor) : base(
        unitOfWork, mapper, accessor)
    {
    }

    #region Platform

    public IActionResult RCM()
    {
        return View();
    }

    // GET: Methodologies
    public IActionResult Platform()
    {
        return View(_unitofwork.PlatformMethodologyRepository.Get().ToList());
    }

    // GET: Methodologies/Details/5
    public IActionResult DetailsPlatform(int? id)
    {
        if (id == null) return NotFound();

        var platformMethodology = _unitofwork.PlatformMethodologyRepository.GetById(id.Value);
        if (platformMethodology == null) return NotFound();

        return View(platformMethodology);
    }

    // GET: Methodologies/Create
    public IActionResult Create()
    {
        return View();
    }

    // POST: Methodologies/Create
    // To protect from overposting attacks, please enable the specific properties you want to bind to, for
    // more details see http://go.microsoft.com/fwlink/?LinkId=317598.
    [HttpPost]
    [ValidateAntiForgeryToken]
    [Authorize(Roles = RoleStatic.AdminSuperAdmin)]
    public IActionResult Create([Bind("MethodologyName")] PlatformMethodology platformMethodology)
    {
        if (ModelState.IsValid)
        {
            _unitofwork.PlatformMethodologyRepository.Insert(platformMethodology);
            _unitofwork.Save();
            _unitofwork.PlatformMethodologyRepository.InitScores(platformMethodology, Scores.PlatformScoreWeigths,
                Scores.RbiAssesmentScores);
            _unitofwork.Save();
            return RedirectToAction(nameof(Platform));
        }

        return View(platformMethodology);
    }

    // GET: Methodologies/Edit/5
    [Authorize(Roles = RoleStatic.AdminSuperAdmin)]
    public IActionResult Edit(int? id)
    {
        if (id == null) return NotFound();

        var platformMethodology = _unitofwork.PlatformMethodologyRepository.GetById(id);
        if (platformMethodology == null) return NotFound();
        return View(platformMethodology);
    }

    // POST: Methodologies/Edit/5
    // To protect from overposting attacks, please enable the specific properties you want to bind to, for
    // more details see http://go.microsoft.com/fwlink/?LinkId=317598.
    [HttpPost]
    [ValidateAntiForgeryToken]
    [Authorize(Roles = RoleStatic.AdminSuperAdmin)]
    public IActionResult Edit(int id,
        [Bind(
            "PlatformMethodologyID,MethodologyName,CreatedOn,CreatedBy,ModifiedOn,ModifiedBy,PlatformScoreWeights,RBIAssesmentScores")]
        PlatformMethodology platformMethodology)
    {
        if (id != platformMethodology.PlatformMethodologyID) return NotFound();

        if (ModelState.IsValid)
        {
            try
            {
                //_context.Update(platformMethodology);
                //await _context.SaveChangesAsync();
                _unitofwork.PlatformMethodologyRepository.Update(platformMethodology);
                foreach (var item in platformMethodology.PlatformScoreWeights)
                    _unitofwork.PlatformScoreWeight.Update(item);
                foreach (var item in platformMethodology.RBIAssesmentScores)
                    _unitofwork.AssesmentScoreRepository.Update(item);
                _unitofwork.Save();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!PlatformMethodologyExists(platformMethodology.PlatformMethodologyID))
                    return NotFound();
                throw;
            }

            return RedirectToAction(nameof(Platform));
        }

        return View(platformMethodology);
    }

    // GET: Methodologies/Delete/5
    [Authorize(Roles = RoleStatic.AdminSuperAdmin)]
    public IActionResult Delete(int? id)
    {
        if (id == null) return NotFound();

        var platformMethodology = _unitofwork.PlatformMethodologyRepository.GetById(id);
        if (platformMethodology == null) return NotFound();

        return View(platformMethodology);
    }

    // POST: Methodologies/Delete/5
    [HttpPost]
    [ActionName("Delete")]
    [ValidateAntiForgeryToken]
    [Authorize(Roles = RoleStatic.AdminSuperAdmin)]
    public IActionResult DeleteConfirmed(int id)
    {
        var platformMethodology = _unitofwork.PlatformMethodologyRepository.GetById(id);
        _unitofwork.PlatformMethodologyRepository.Delete(platformMethodology);
        _unitofwork.Save();
        return RedirectToAction(nameof(Platform));
    }

    private bool PlatformMethodologyExists(int id)
    {
        return _unitofwork.PlatformMethodologyRepository.Get(e => e.PlatformMethodologyID == id).Any();
    }

    #endregion
}