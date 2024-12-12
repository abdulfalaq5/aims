using Aims.Application.Repositories;
using AutoMapper;
using HCML.Structure.ViewModels;
using Microsoft.AspNetCore.Mvc;

namespace HCML.Web.Controllers;

public class StructureAnalysisController : BaseController
{
    public StructureAnalysisController(IUnitOfWork unitOfWork, IMapper mapper) : base(unitOfWork, mapper)
    {
    }

    public IActionResult Edit(int platformid)
    {
        var pl = _unitofwork.PlatformRepository.GetById(platformid);
        var model = new StructureDataDto
        {
            PlatformId = platformid, IsEdit = true, StructureAnalysisRemarks = pl.StructureAnalysisRemarks,
            PlatformName = pl.Name
        };
        return View(model);
    }

    [HttpPost]
    public IActionResult Edit(StructureDataDto structureData)
    {
        if (ModelState.IsValid)
        {
            var model = _unitofwork.PlatformRepository.GetById(structureData.PlatformId);

            //_mapper.Map(structureData, model);
            model.StructureAnalysisRemarks = structureData.StructureAnalysisRemarks;
            _unitofwork.PlatformRepository.Update(model);
            var res = _unitofwork.Save();
            if (res > 0)
                return RedirectToAction("Details", "platform", new { id = model.PlatformId });
        }

        return View(structureData);
    }

    #region structure_data

    public IActionResult PileCapacityAnalysis(int platformId)
    {
        var data = _unitofwork.PileCapacityAnalysisRepository.Get(d => d.PlatformId == platformId).ToList();
        var model = new List<PileCapacityAnalysisDto>();
        _mapper.Map(data, model);
        return Ok(model);
    }

    [HttpDelete]
    public IActionResult DeletePileCapacityAnalysis(int id)
    {
        _unitofwork.PileCapacityAnalysisRepository.Delete(id);
        var res = _unitofwork.Save();
        if (res > 0)
            return Ok();

        return BadRequest();
    }


    public IActionResult FatiqueLifeAnalysis(int platformId)
    {
        var data = _unitofwork.FatiqueLifeAnalysisRepository.Get(d => d.PlatformId == platformId).ToList();
        var model = new List<FatiqueLifeAnalysisDto>();
        _mapper.Map(data, model);
        return Ok(model);
    }

    [HttpDelete]
    public IActionResult DeleteFatiqueLifeAnalysis(int id)
    {
        _unitofwork.FatiqueLifeAnalysisRepository.Delete(id);
        var res = _unitofwork.Save();
        if (res > 0)
            return Ok();

        return BadRequest();
    }

    public IActionResult PlatformWeightChange(int platformId)
    {
        var data = _unitofwork.PlatformWeightChangeRepository.Get(d => d.PlatformId == platformId).ToList();
        var model = new List<PlatformWeightChangeDto>();
        _mapper.Map(data, model);
        return Ok(model);
    }

    [HttpDelete]
    public IActionResult DeletePlatformWeightChange(int id)
    {
        _unitofwork.PlatformWeightChangeRepository.Delete(id);
        var res = _unitofwork.Save();
        if (res > 0)
            return Ok();

        return BadRequest();
    }

    public IActionResult WaveInDeck(int platformid)
    {
        var data = _unitofwork.WaveInDeckRepository.GetWaveInDecks(platformid);
        return Ok(data);
    }

    public IActionResult LifeExtension(int platformid)
    {
        var data = _unitofwork.PlatformRepository.LifeExtension(platformid);
        return Ok(data);
    }

    #endregion
}