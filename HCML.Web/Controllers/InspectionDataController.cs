using Aims.Application.Repositories;
using AutoMapper;
using HCML.Data.ViewModels;
using HCML.Structure.Impacts;
using HCML.Structure.ViewModels;
using HCML.Web.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using st = HCML.Structure.Models;

namespace HCML.Web.Controllers;

[Route("[controller]/[action]")]
[Authorize(Roles = RoleStatic.UserAdmin)]
public class InspectionDataController : BaseController
{
    public InspectionDataController(IUnitOfWork unitofwork, IMapper mapper, IHttpContextAccessor httpContext) : base(
        unitofwork, mapper, httpContext)
    {
    }

    public IActionResult List(int platformId)
    {
        var res = _unitofwork.InspectionDataRepository.Get(d => d.PlatformId == platformId).ToList();
        return Ok(res);
    }

    public IActionResult Edit(int id)
    {
        var model = _unitofwork.InspectionDataRepository.GetById(id);
        var data = new InspectionDataDto();
        var platform = _unitofwork.PlatformRepository.GetById(model.PlatformId);
        _mapper.Map(model, data);
        data.PlatformName = platform.Name;
        return View(data);
    }

    [HttpPost]
    public IActionResult Edit(InspectionDataDto inspectionData)
    {
        if (ModelState.IsValid)
        {
            var data = new st.InspectionData();
            _mapper.Map(inspectionData, data);
            if (inspectionData.NoData)
                data.NumOfFloodedMembers = 10;

            if (data.NumOfCrack == 0)
                data.Crack = FatiqueLife.NoCrackFound;
            else
                data.Crack = FatiqueLife.CrackFound;
            var pl = _unitofwork.PlatformRepository.GetById(data.PlatformId);
            data.Platform = pl;
            _unitofwork.InspectionDataRepository.Update(data);
            _unitofwork.Save();

            return RedirectToAction("Details", "Platform", new { id = inspectionData.PlatformId });
        }

        return View(inspectionData);
    }

    public IActionResult Create(int platformId)
    {
        var data = new InspectionDataDto { PlatformId = platformId };
        var platform = _unitofwork.PlatformRepository.GetById(platformId);
        data.PlatformName = platform.Name;

        return View(data);
    }

    [HttpPost]
    public IActionResult Create(int platformId, InspectionDataDto inspectionData)
    {
        if (ModelState.IsValid)
        {
            var pl = _unitofwork.PlatformRepository.GetById(platformId);
            var data = new st.InspectionData();
            _mapper.Map(inspectionData, data);
            data.Platform = pl;
            // if (data.NumOfCrack == 0)
            //     data.Crack = FatiqueLife.NoCrackFound;
            // else
            //     data.Crack = FatiqueLife.CrackFound;

            _unitofwork.InspectionDataRepository.Insert(data);
            _unitofwork.Save();

            return RedirectToAction("Details", "Platform", new { id = inspectionData.PlatformId });
        }

        return View(inspectionData);
    }

    public IActionResult Details(int inspectiondataId)
    {
        var model = _unitofwork.InspectionDataRepository.GetById(inspectiondataId);
        var data = new InspectionDataDto();
        _mapper.Map(model, data);
        return Ok(data);
    }

    [HttpPost]
    public IActionResult SetActive(int inspectiondataId)
    {
        _unitofwork.InspectionDataRepository.SetActive(inspectiondataId);
        return Ok();
    }

    [HttpPost]
    public IActionResult Delete(int inspectiondataId)
    {
        var insp = _unitofwork.InspectionDataRepository.GetById(inspectiondataId);
        if (insp != null)
        {
            _unitofwork.InspectionDataRepository.Delete(insp);
            _unitofwork.Save();
            return Ok("delete success");
        }

        return NotFound($"Inspection {inspectiondataId} not found");
    }


    #region inspection_data_items

    [HttpDelete]
    public IActionResult DeleteMarineGrowth(int id)
    {
        _unitofwork.InspectionDataMarineGrowthRepository.Delete(id);
        var res = _unitofwork.Save();
        if (res > 0)
            return Ok();
        throw new Exception("Delete tidak berhasil");
    }

    public IActionResult MarineGrowth(int inspectiondataId)
    {
        var model = _unitofwork.InspectionDataMarineGrowthRepository.Get(d => d.InspectionDataID == inspectiondataId)
            .ToList();
        var data = new List<InspectionDataMarineGrowthDto>();
        if (model.Any())
            _mapper.Map(model, data);
        return Ok(data);
    }

    public IActionResult MarineGrowthRatio(int inspectiondataId)
    {
        var model = _unitofwork.InspectionDataMarineGrowthRepository.Ratios(inspectiondataId);
        var data = new List<st.MarineGrowthDataMeasurement>();
        if (model != null)
            _mapper.Map(model, data);
        return Ok(data);
    }


    public IActionResult CathodicProtection(int inspectiondataId)
    {
        var model = _unitofwork.InspectionCathodicProtectionRepository.Get(d => d.InspectionDataID == inspectiondataId)
            .ToList();
        var data = new List<InspectionDataCathodicProtectionDto>();
        _mapper.Map(model, data);
        return Ok(data);
    }

    public IActionResult CathodicProtectionAvg(int inspectiondataId)
    {
        var model = _unitofwork.InspectionCathodicProtectionRepository.Get(d => d.InspectionDataID == inspectiondataId)
            .ToList();
        var data = new List<InspectionDataCathodicProtectionDto>();
        _mapper.Map(model, data);
        if (data.Any())
            return Ok(new { avg = Math.Round(data.Average(d => d.AvgReading), 2) });
        return Ok(new { Avg = 0 });
    }

    [HttpDelete]
    public IActionResult DeleteCathodicProtection(int id)
    {
        _unitofwork.InspectionCathodicProtectionRepository.Delete(id);
        var res = _unitofwork.Save();
        if (res > 0)
            return Ok();
        throw new Exception("Delete tidak berhasil");
    }

    public IActionResult AnodeSurvey(int inspectiondataId)
    {
        var model = _unitofwork.InspectionAnodeSurveyRepository.Get(d => d.InspectionDataID == inspectiondataId)
            .ToList();
        var data = new List<InspectionDataAnodeSurveyDto>();
        _mapper.Map(model, data);
        return Ok(data);
    }

    public IActionResult AnodeSurveyAvg(int inspectiondataId)
    {
        var model = _unitofwork.InspectionAnodeSurveyRepository.Get(d => d.InspectionDataID == inspectiondataId)
            .ToList();
        var data = new List<InspectionDataAnodeSurveyDto>();
        _mapper.Map(model, data);
        if (data.Any())
            return Ok(new { Avg = Math.Round(data.Average(d => d.PercentDepletion), 2) });
        return Ok(new { Avg = 0 });
    }

    [HttpDelete]
    public IActionResult DeleteAnodeSurvey(int id)
    {
        _unitofwork.InspectionAnodeSurveyRepository.Delete(id);
        var res = _unitofwork.Save();
        if (res > 0)
            return Ok();
        throw new Exception("Delete tidak berhasil");
    }

    public IActionResult WallThickness(int inspectiondataId)
    {
        var model = _unitofwork.InspectionDataWallThicknesRepository.Get(d => d.InspectionDataID == inspectiondataId)
            .ToList();
        var data = new List<InspectionDataWallThicknesDto>();
        _mapper.Map(model, data);
        return Ok(data);
    }

    public IActionResult WallThicknessMin(int inspectiondataId)
    {
        var model = _unitofwork.InspectionDataWallThicknesRepository.Get(d => d.InspectionDataID == inspectiondataId)
            .ToList();
        var data = new List<InspectionDataWallThicknesDto>();
        _mapper.Map(model, data);
        if (data.Any())
            return Ok(new { Min = Math.Round(data.Min(d => d.RatioMeasurementNominal ?? 0), 3) });
        return Ok(new { Min = 0 });
    }

    [HttpDelete]
    public IActionResult DeleteWallThickness(int id)
    {
        _unitofwork.InspectionDataWallThicknesRepository.Delete(id);
        var res = _unitofwork.Save();
        if (res > 0)
            return Ok();
        throw new Exception("Delete tidak berhasil");
    }

    public IActionResult ScourSurvey
        (int inspectiondataId)
    {
        var model = _unitofwork.InspectionDataScourSurveyRepository.Get(d => d.InspectionDataID == inspectiondataId)
            .ToList();
        var data = new List<InspectionDataScourSurveyDto>();
        _mapper.Map(model, data);
        return Ok(data);
    }

    public IActionResult ScourSurveyMax
        (int inspectiondataId)
    {
        var model = _unitofwork.InspectionDataScourSurveyRepository.Get(d => d.InspectionDataID == inspectiondataId)
            .ToList();
        var data = new List<InspectionDataScourSurveyDto>();
        _mapper.Map(model, data);
        if (data.Any()) return Ok(new { Max = Math.Round(data.Max(d => d.Depth), 2) });
        return Ok(new { Max = 0 });
    }

    [HttpDelete]
    public IActionResult DeleteScourSurvey(int id)
    {
        _unitofwork.InspectionDataScourSurveyRepository.Delete(id);
        var res = _unitofwork.Save();
        if (res > 0)
            return Ok();
        throw new Exception("Delete tidak berhasil");
    }

    #endregion
}