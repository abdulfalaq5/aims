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
        var platform = _unitofwork.PlatformRepository.GetOne(data.PlatformId);
        var run = _unitofwork.AssesmentRunRepository.GetOne(data.AssesmentRunID);
        var riskGrouping = new RiskGrouping
        {
            Cof = data.CofBin ?? string.Empty,
            Lof = data.LofBin,
            TotalPl = 1,
            PlatformNames = platform?.Name ?? string.Empty
        };

        if (platform == null || run == null)
        {
            return riskGrouping;
        }

        var riskCalculator = rc.RiskCalculator.GetInstance(platform, _unitofwork, _mapper);
        var minCofScore = _unitofwork.AssessmentDataDetailRepository.GetMinimalCofScore(data.AssesmentDataID);

        var cofscore = riskCalculator.CalcCofScore(data, minCofScore, run.PlatformMethodologyID);
        var lofscore = riskCalculator.CalcLofScore(data, run);

        if (cofscore != null)
        {
            riskGrouping.Cof = cofscore.BinLetter;
        }

        if (lofscore != null)
        {
            riskGrouping.Lof = lofscore.Bin;
        }

        return riskGrouping;
    }

    private object ToPlatformMatrixResponse(RiskGrouping riskGrouping)
    {
        return new
        {
            lof = PlatformAssessmentBinMapper.ToLofLetter(riskGrouping.Lof),
            cof = riskGrouping.Cof == null ? 0 : PlatformAssessmentBinMapper.ToCofNumber(riskGrouping.Cof),
            totalPl = riskGrouping.TotalPl,
            platformNames = riskGrouping.PlatformNames
        };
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
                return Ok(ToPlatformMatrixResponse(riskGrouping));
            }
        }

        return Ok();
    }

    public IActionResult MatrixData(int assesmentid)
    {
        var data = _unitofwork.AssesmentDataRepository.GetAll(assesmentid);
        var riskGrouping = GetRiskGrouping(data);
        return Ok(ToPlatformMatrixResponse(riskGrouping));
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
