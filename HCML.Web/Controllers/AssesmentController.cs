using Aims.Application.Repositories;
using AutoMapper;
using HCML.Data.ViewModels;
using HCML.Structure.Constants;
using HCML.Structure.Models;
using HCML.Structure.ViewModels;
using HCML.Web.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Rotativa.AspNetCore;
using Serilog;
using rc = Aims.Application.Services;

namespace HCML.Web.Controllers;

[Route("[controller]/[action]")]
[Authorize(Roles = RoleStatic.UserAdmin)]
public class AssesmentController : BaseController
{
    public AssesmentController(IUnitOfWork unitofwork, IMapper mapper, IHttpContextAccessor httpContext) : base(
        unitofwork, mapper, httpContext)
    {
    }

    private RiskGrouping GetRiskGrouping(AssesmentDataViewModel data)
    {
        // Null check for data
        if (data == null)
        {
            return new RiskGrouping { Cof = "E", Lof = 1, TotalPl = 0, PlatformNames = "" };
        }

        // Null check for PlatformId
        if (data.PlatformId <= 0)
        {
            return new RiskGrouping { Cof = "E", Lof = 1, TotalPl = 0, PlatformNames = "" };
        }

        var platform = _unitofwork.PlatformRepository.GetOne(data.PlatformId);
        
        // Null check for platform
        if (platform == null)
        {
            return new RiskGrouping { Cof = "E", Lof = 1, TotalPl = 0, PlatformNames = "" };
        }

        var _riskCalculator = rc.RiskCalculator.GetInstance(platform, _unitofwork, _mapper);

        // Null check for riskCalculator
        if (_riskCalculator == null)
        {
            return new RiskGrouping { Cof = "E", Lof = 1, TotalPl = 0, PlatformNames = platform.Name ?? "" };
        }

        var minCofScore = _unitofwork.AssessmentDataDetailRepository.GetMinimalCofScore(data.AssesmentDataID);
        
        // Null check for AssesmentRunID
        if (data.AssesmentRunID <= 0)
        {
            return new RiskGrouping { Cof = "E", Lof = 1, TotalPl = 0, PlatformNames = platform.Name ?? "" };
        }

        var run = _unitofwork.AssesmentRunRepository.GetOne(data.AssesmentRunID);
        
        // Null check for run
        if (run == null)
        {
            return new RiskGrouping { Cof = "E", Lof = 1, TotalPl = 0, PlatformNames = platform.Name ?? "" };
        }

        var cofscore = _riskCalculator.CalcCofScore(data, minCofScore, run.PlatformMethodologyID);
        var lofscore = _riskCalculator.CalcLofScore(data, run);
        
        // Null check for cofscore and lofscore
        string cofBinLetter = cofscore?.BinLetter ?? "E";
        int lofBin = lofscore?.Bin ?? 1;
        
        var riskGrouping = new RiskGrouping
        {
            Cof = cofBinLetter,
            Lof = lofBin,
            TotalPl = 1,
            PlatformNames = platform.Name ?? ""
        };
        
        return riskGrouping;
    }

    public IActionResult InspectionLevel(string level)
    {
        var l = level.Split(',');
        var activities = new PlatformInspectionActivity[l.Length];
        var p = new PlatformInspectionActivity();
        for (var i = 0; i < l.Length; i++) activities[i] = (PlatformInspectionActivity)p.GetActivities(l[i]);

        return View(activities);
    }

    public IActionResult ActiveAssesment()
    {
        var data = _unitofwork.AssesmentDataRepository.ActiveAssesment();
        return Ok(data);
    }

    public IActionResult ActiveAssesmentForPlatform(int equipmentId)
    {
        var data = _unitofwork.AssesmentDataRepository.ActiveAssesment(equipmentId);
        return Ok(data);
    }

    public IActionResult LastAssesment(int platformid)
    {
        var data = _unitofwork.AssesmentDataRepository.LastAssesment(platformid);
        if (data != null)
        {
            Log.Debug(
                $"Platform :{data.PlatformId} - AssesmentData {data.AssesmentDataID} - RiskLevel {data.RiskLevel}");
            if (data != null)
            {
                var riskGrouping = GetRiskGrouping(data);
                return Ok(riskGrouping);
            }
        }

        return Ok();
    }

    public IActionResult MatrixData(int assesmentid)
    {
        var data = _unitofwork.AssesmentDataRepository.GetAll(assesmentid);
        var riskGrouping = GetRiskGrouping(data);
        return Ok(riskGrouping);
    }


    public IActionResult LOFCharacteristic(int assesmentid)
    {
        var data = _unitofwork.AssesmentDataRepository.GetAll(assesmentid);
        var platform = _unitofwork.PlatformRepository.GetOne(data.PlatformId);


        var riskCalculator = rc.RiskCalculator.GetInstance(platform, _unitofwork, _mapper);


        var character = riskCalculator.GetCharacteristic(data);

        return PartialView(character);
    }

    public IActionResult ResultPdf(int assesmentid)
    {
        AssesmentDataDto dataDto;
        Result(assesmentid, out dataDto);
        return new ViewAsPdf("~/Views/Assesment/ResultPdf.cshtml", dataDto);
    }

    public IActionResult Result(int assesmentid)
    {
        AssesmentDataDto dataDto;
        Result(assesmentid, out dataDto);
        ViewBag.PlatformMethodology = _unitofwork.PlatformMethodologyRepository.GetById(dataDto.PlatformMethodology);
        Log.Warning($"methodology ID : {dataDto.PlatformMethodology}");
        return PartialView(dataDto);
    }

    private void Result(int assesmentid, out AssesmentDataDto dataDto)
    {
        dataDto = new AssesmentDataDto();
        var model = _unitofwork.AssesmentDataRepository.GetAll(assesmentid);
        _mapper.Map(model, dataDto);

        var run = _unitofwork.AssesmentRunRepository.GetById(model.AssesmentRunID);
        dataDto.OilPrice = run.OilPrice;
        dataDto.GasPrice = run.GasPrice;

        dataDto.PlatformMethodology = run.PlatformMethodologyID;

        var platform = _unitofwork.PlatformRepository.GetOne(model.PlatformId);
        var platformDto = new PlatformDto();
        _mapper.Map(platform, platformDto);
        dataDto.Platform = platformDto;
        dataDto.PlatformName = platform.Name;
        var field = _unitofwork.AreaRepository.GetById(platform.AreaId);
        dataDto.Field = field.Name;

        var riskCalculator = rc.RiskCalculator.GetInstance(platform, _unitofwork, _mapper);
        var inspdetails = _unitofwork.AssesmentDataInspectionDetailRepository.Get(d => d.AssesmentDataID == assesmentid)
            .ToArray();
        var inspdetailsdto =
            inspdetails.OrderBy(d => d.Year).Select(d => new AssesmentDataInspectionDetailDto
            {
                AssesmentDataID = d.AssesmentDataID,
                ID = d.ID,
                Inspected = d.Inspected,
                InspectionLevel = d.InspectionLevel,
                Year = d.Year
            }).ToArray();


        dataDto.PlatformCharacteristic = riskCalculator.GetCharacteristic(model);
        dataDto.PlatformPresentCondition = riskCalculator.GetPresentCondition(model, dataDto.PlatformCharacteristic);
        dataDto.PlatformLoadingSusceptibility = riskCalculator.GetLoadingSusceptibilityCriteria(model);
        dataDto.ConsequenceCriteria = riskCalculator.GetConsequenceCriteria(model);
        dataDto.AssesmentDataInspectionDetails = inspdetailsdto;
        var grp = GetRiskGrouping(model);
        dataDto.LofBin = grp.Lof;
        dataDto.CofBin = grp.Cof;
    }

    [HttpPost]
    public IActionResult UpdateInspectionLevel(
        [Bind("AssesmentDataID,PlatformId,L1,L2,L3,L4,AssesmentRemarks,AssesmentDataInspectionDetails")]
        AssesmentDataViewModel assesmentData)
    {
        var model = new AssesmentData();
        assesmentData.L1 = true;
        assesmentData.L2 = true;
        model.AssesmentRemarks = assesmentData.AssesmentRemarks;
        _mapper.Map(assesmentData, model);

        if (assesmentData.AssesmentDataInspectionDetails.Length > 0)
        {
            var inspdetail = assesmentData.AssesmentDataInspectionDetails.Select(d => new AssesmentDataInspectionDetail
            {
                AssesmentDataID = d.AssesmentDataID,
                ID = d.ID,
                Inspected = d.Inspected,
                InspectionLevel = d.InspectionLevel,
                Year = d.Year
            }).ToArray();
            for (var i = 0; i < inspdetail.Length; i++)
                if (i == inspdetail.Length - 1)
                    inspdetail[i].InspectionLevel = assesmentData.FinalInspectionLevel;


            foreach (var item in inspdetail) _unitofwork.AssesmentDataInspectionDetailRepository.Update(item);

            model.AssesmentDataInspectionDetails = inspdetail.ToList();
        }

        _unitofwork.AssesmentDataRepository.UpdateInspectionLevel(model);
        _unitofwork.Save();

        return RedirectToAction("Details", "Platform", new { id = assesmentData.PlatformId });
    }

    public IActionResult List(int platformid = 0)
    {
        var model = new List<PostProcessingData>();

        if (platformid == 0)
        {
            var d = _unitofwork.AssesmentDataRepository.List();
            _mapper.Map(d, model);
            return Ok(model);
        }

        var data = _unitofwork.AssesmentDataRepository.List(platformid);

        _mapper.Map(data, model);
        return Ok(model);
    }
}