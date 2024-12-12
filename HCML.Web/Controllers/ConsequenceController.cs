using Aims.Application.Repositories;
using AutoMapper;
using HCML.Structure.Criteria;
using HCML.Structure.Impacts;
using HCML.Web.Models;
using Microsoft.AspNetCore.Mvc;

namespace HCML.Web.Controllers;

public class ConsequenceController : BaseController
{
    public ConsequenceController(IUnitOfWork unitofwork, IMapper mapper, IHttpContextAccessor httpContext) : base(
        unitofwork, mapper, httpContext)
    {
    }


    // GET: Consequence/Edit/5
    public ActionResult Edit(int platformid)
    {
        var model = new ConsequenceOfFailureDto { PlatformId = platformid, IsEdit = true };
        var platf = _unitofwork.PlatformRepository.GetById(platformid);
        _mapper.Map(platf, model);

        return View(model);
    }

    // POST: Consequence/Edit/5
    [HttpPost]
    [ValidateAntiForgeryToken]
    public ActionResult Edit(int platformid, ConsequenceOfFailureDto collection)
    {
        try
        {
            var model = _unitofwork.PlatformRepository.GetOne(platformid);

            model.BusinessReputationImpact = collection.BusinessReputationImpact;
            model.BusinessReputationImpactDescription = collection.BusinessReputationImpactDescription;

            model.NumOfPeopleOnBoard = collection.NumOfPeopleOnBoard;
            model.NumOfPeopleOnBoardDescription = collection.NumOfPeopleOnBoardDescription;

            model.SpillPeriod = collection.SpillPeriod;
            model.ReplacementPeriod = collection.ReplacementPeriod;
            model.ConsequenceRemarks = collection.ConsequenceRemarks;

            var BaseImpacts = new BaseImpacts();


            var cOFCategory = new CofCategory(model,
                BaseImpacts.People,
                BaseImpacts.Environmental,
                BaseImpacts.Production,
                BaseImpacts.BusinessReputation);

            model = cOFCategory.CalculateImpacts();

            var res = _unitofwork.PlatformRepository.EditCof(model);
            if (res > 0)
                return RedirectToAction("Details", "Platform", new { id = collection.PlatformId });
            return View(collection);
        }
        catch (Exception e)
        {
            ModelState.AddModelError("Error", e.Message);
        }

        return View(collection);
    }

    [HttpDelete]
    public IActionResult DeletePlatformDependency(int id)
    {
        _unitofwork.PlatformDependencyRepository.Delete(id);
        var res = _unitofwork.Save();
        if (res > 0)
            return Ok(new { status = true });
        return BadRequest("Error, faile to delete");
    }

    // POST: Consequence/Delete/5
    public ActionResult PlatformDependecy(int platformId)
    {
        try
        {
            var data = _unitofwork.PlatformRepository.GetDependants(platformId);

            return Ok(data);
        }
        catch (Exception ex)
        {
            return StatusCode(500, ex);
        }
    }

    public IActionResult TotalProductionAndDependecies(int platformId)
    {
        var platform = _unitofwork.PlatformRepository.GetOne(platformId);
        var production = new PlatformProductionCalculation(platform);
        var productions = 0M;
        productions += production.TotalProductionIncDependants;

        return Ok(new { totalproductiondependencies = productions });
    }

    public IActionResult ImpactDesc(string val, string type)
    {
        IConditionalImpact impacts;
        var baseImp = new BaseImpacts();
        switch (type)
        {
            case nameof(ConsequenceOfFailureDto.BusinessReputationImpact):
                impacts = baseImp.BusinessReputation;
                break;
            case nameof(baseImp.People):
                impacts = baseImp.People;
                break;
            default:
                impacts = baseImp.Production;
                break;
        }

        var result = impacts.GetDetail(val);
        if (result != null)
            return Ok(new { description = result.Item1 });
        return BadRequest("No type found.");
    }
}