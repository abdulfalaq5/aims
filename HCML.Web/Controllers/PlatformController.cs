using Aims.Application.Repositories;
using AutoMapper;
using ClosedXML.Excel;
using HCML.Data.ViewModels;
using HCML.Structure.Criteria;
using HCML.Structure.ViewModels;
using HCML.Utility;
using HCML.Web.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Serilog;
//using OfficeOpenXml;
//using OfficeOpenXml.Style;
using st = HCML.Structure.Models;

namespace HCML.Web.Controllers;

public class PlatformController : PlatformUserBaseController
{
    private readonly FileUploadHelper _uploadHelper;

    public PlatformController(ILogger<PlatformController> logger, IMapper mapper, IUnitOfWork unitOfWork,
        FileUploadHelper uploadHelper
    ) : base(unitOfWork, mapper)
    {
        _uploadHelper = uploadHelper;
    }

    public IActionResult JsonData(int id)
    {
        var data = _unitofwork.PlatformRepository.GetById(id);
        return Ok(data);
    }

    public ActionResult AssetOverview(int runid = 0)
    {
        return View();
    }

    public ActionResult OverviewTable(string runid = "0")
    {
        var _runid = 0;
        IEnumerable<st.RiskSummaryDto> m;
        if (!int.TryParse(runid, out _runid))
        {
            m = _unitofwork.AssesmentDataRepository.AssetOverviewOnLatestAssesment();
            return PartialView("OverviewTable", m);
        }

        if (_runid == 0)
            m = _unitofwork.AssesmentDataRepository.AssetOverview(_unitofwork.AssesmentRunRepository);
        else
            m = _unitofwork.AssesmentDataRepository.AssetOverview(_runid);
        return PartialView("OverviewTable", m);
    }

    public ActionResult Summary()
    {
        return View();
    }

    // GET: Platform
    public ActionResult Index()
    {
        var data = _unitofwork.PlatformRepository.Get().OrderBy(d => d.Name);
        var platforms = new List<PlatformDto>();
        _mapper.Map(data.ToList(), platforms);

        return View(platforms);
    }

    private void SetViewBags(string? funcloc = null)
    {
        var _areas = _unitofwork.AreaRepository.Get().ToList();
        ViewBag.Areas = new SelectList(_areas, "ID", "Name");

        var equipments = _unitofwork.Equipment.GetAllExcept(funcloc ?? "").ToList();
        ViewBag.Equipments = new SelectList(equipments, "FuncLoc", "FuncLoc");
    }

    // GET: Platform/Details/5
    public ActionResult Details(int id)
    {
        SetViewBags();
        var p = _unitofwork.PlatformRepository.GetOne(id);
        var data = new PlatformDto();
        if (p != null)
        {
            //_mapper.Map(p, data);
            //data = (PlatformDto)p;
            data.FromViewModel(p);
            var platformviewmodel = new PlatformViewModel();
            _mapper.Map(p, platformviewmodel);
            var plProduction = new PlatformProductionCalculation(p);
            
            // Initialize DesignData if null before mapping
            if (data.DesignData == null)
            {
                data.DesignData = new DesignDataDto();
            }
            data.DesignData = _mapper.Map(p, data.DesignData) ?? new DesignDataDto();

            var waterdepth = _unitofwork.WaterDepthRepository.Get(d => d.PlatformId == id).ToList();
            var calculatedMaxWaterDepth = _unitofwork.WaterDepthRepository.CalculateMaxWaterDepth(waterdepth, id);
            if (calculatedMaxWaterDepth != null)
            {
                waterdepth.Add(calculatedMaxWaterDepth);
            }
            
            if (data.DesignData != null)
            {
                data.DesignData.WaterDepth = _mapper.Map(waterdepth, new List<DesignWaterDepthDto>());

                var waverecord = _unitofwork.WaveRecordRepository.Get(d => d.PlatformId == id).ToList();
                data.DesignData.WaveRecord = _mapper.Map(waverecord, new List<DesignWaveRecordDto>());
            }

            // Initialize ConsequenceData if null
            if (data.ConsequenceData == null)
            {
                data.ConsequenceData = new ConsequenceOfFailureDto();
            }
            
            data.ConsequenceData.ConsequenceRemarks = p.ConsequenceRemarks ?? "";
            data.ConsequenceData.TotalProductionNDependencies = plProduction.TotalProductionIncDependants;
            //_unitofwork.ConsequenceOfFailure.TotalProductionIncDependants(id);

            var inspectiondtos = _unitofwork.InspectionDataRepository.GetByPlatformId(id);

            data.InspectionDatas = inspectiondtos?.ToList() ?? new List<InspectionDataViewModel>();
            
            // Initialize StructureData if null
            if (data.StructureData == null)
            {
                data.StructureData = new StructureDataDto();
            }
            
            data.StructureData = _mapper.Map(p, data.StructureData) ?? new StructureDataDto();
            
            var weightchange = _unitofwork.PlatformWeightChangeRepository.CalculateWeightChange(data.PlatformId);
            var seismic = _unitofwork.SeismicDataRepository.MaxSeismicData(data.PlatformId);
            data.SeismicZone = seismic;
            data.TotalModificationWeight = weightchange?.Item1 ?? 0;
            return View(data);
        }

        return View();
    }

    [Authorize(Roles = RoleStatic.AdminSuperAdmin)]
    public ActionResult Create()
    {
        SetViewBags();
        var data = new PlatformDto();

        return View(data);
    }

    private void UploadFile(PlatformViewModel platform, IFormFile file)
    {
        var filePath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "img", "platforms");
        var imgUrl = _uploadHelper.SaveFile(file.OpenReadStream(), filePath, _uploadHelper.GetFileName(file.FileName));
        platform.ImageUrl = imgUrl;
        _unitofwork.PlatformRepository.UpdateImageUrl(platform);
    }

    // POST: Platform/Create
    [Authorize(Roles = RoleStatic.AdminSuperAdmin)]
    [HttpPost]
    public ActionResult Create(PlatformDto data)
    {
        SetViewBags();
        try
        {
            if (ModelState.IsValid)
            {
                var platform = new PlatformViewModel();
                _mapper.Map(data, platform);
                //platform.YearOperation = DateTime.Now.Year - platform.YearBuild;
                //platform.ServiceLife = platform.DesignLife + platform.YearBuild;
                //platform.NextRequalification = platform.YearRequalification + platform.ServiceLifeExtension;

                //_unitofwork.PlatformRepository.Insert(platform);
                //var res = _unitofwork.Save();

                var res = _unitofwork.PlatformRepository.Create(platform);
                if (res > 0)
                {
                    //_unitofwork.PlatformRepository.InitWaterDepthWaveRecord(platform.PlatformId);
                    //res = _unitofwork.Save();


                    if (data.file != null)
                        UploadFile(platform, data.file);

                    //var searchable= new SearchablePlatform(data,_viewRenderer);
                    _mapper.Map(platform, data);
                    return RedirectToAction("Platform", "AssetRegister", new { areaid = platform.AreaId });
                }

                return BadRequest("Fail to add platform");
            }

            ModelState.AddModelError("Error", "Invalid input");
            return View(data);
        }
        catch
        {
            return View(data);
        }
    }

    // GET: Platform/Edit/5
    [Authorize(Roles = RoleStatic.AdminSuperAdmin)]
    public ActionResult Edit(int id)
    {
        var data = _unitofwork.PlatformRepository.GetById(id);
        if (data == null)
        {
            return NotFound();
        }
        var dto = new PlatformDto();
        _mapper.Map(data, dto);

        SetViewBags(data.FuncLoc ?? "");

        return View(dto);
    }

    // POST: Platform/Edit/5
    [HttpPost]
    [Authorize(Roles = RoleStatic.AdminSuperAdmin)]
    public ActionResult Edit(int id, PlatformDto collection)
    {
        try
        {
            SetViewBags();
            if (ModelState.IsValid)
            {
                var vm = new PlatformViewModel();
                _mapper.Map(collection, vm);

                _unitofwork.PlatformRepository.Edit(id, vm);
                if (collection.file != null) UploadFile(vm, collection.file);

                return RedirectToAction("Details", new { id });
            }

            return View(collection);
        }
        catch (Exception ex)
        {
            Log.Error(ex, "{0}");
            return View(collection);
        }
    }

    [HttpPost]
    [Authorize(Roles = RoleStatic.AdminSuperAdmin)]
    public ActionResult EditDesignData(int id, DesignDataDto collection)
    {
        try
        {
            if (ModelState.IsValid) return RedirectToAction("Details", new { id });
            return BadRequest();
        }
        catch (Exception ex)
        {
            return StatusCode(500, ex);
        }
    }

    // GET: Platform/Delete/5
    //[Authorize(Roles = RoleStatic.AdminSuperAdmin)]
    //public ActionResult Delete(int id)
    //{
    //    return View();
    //}
    [Authorize(Roles = RoleStatic.AdminSuperAdmin)]
    public ActionResult DeleteConfirm(int id)
    {
        try
        {
            _unitofwork.PlatformRepository.Delete(id);
            var res = _unitofwork.Save();
            if (res > 0)
                return RedirectToAction("Index");

            throw new Exception("Delete failed.");
        }
        catch (Exception ex)
        {
            return StatusCode(500, ex);
        }
    }

    // POST: Platform/Delete/5
    [HttpPost]
    [Authorize(Roles = RoleStatic.AdminSuperAdmin)]
    public ActionResult Delete(int id)
    {
        try
        {
            var datamodel = _unitofwork.PlatformRepository.GetById(id);
            if (datamodel == null)
            {
                return NotFound();
            }
            var dto = new PlatformDto();
            _mapper.Map(datamodel, dto);

            _unitofwork.PlatformRepository.Delete(id);
            var res = _unitofwork.Save();

            if (res > 0)
                return RedirectToAction("Platform", "AssetRegister");

            return Ok();
        }
        catch (Exception ex)
        {
            return StatusCode(500, ex);
        }
    }

    public IActionResult Productiondetail(int id)
    {
        var plat = _unitofwork.PlatformRepository.GetById(id);
        if (plat == null)
        {
            return NotFound();
        }
        var platform = plat;
        platform.GasProduction = plat.GasProduction - plat.GasLift;
        return Ok(platform);
    }

    [HttpGet]
    [Route("ListPlatform")]
    public IActionResult ListPlatform()
    {
        var data = _unitofwork.PlatformRepository.Get().ToList();
        return Ok(data);
    }

    [HttpGet]
    public IActionResult Fields()
    {
        var data = _unitofwork.AreaRepository.Get().OrderBy(d => d.Name).ToList();
        return Ok(data);
    }

    [HttpGet]
    [Route("risksummary")]
    public IActionResult RiskSummary(int areaid = 0)
    {
        var summaries = _unitofwork.AssesmentDataRepository.AssetOverview(_unitofwork.AssesmentRunRepository);
        return Ok(summaries);
    }

    [HttpPost]
    public IActionResult DownloadRiskSummary(string runidvalue = "0")
    {
        byte[] file;
        var runId = 0;
        IEnumerable<st.RiskSummaryDto> summaries;
        st.AssessmentRun rbiRun;
        var yearNow = DateTime.Now.Year;
        if (!int.TryParse(runidvalue, out runId))
        {
            summaries = _unitofwork.AssesmentDataRepository.AssetOverviewOnLatestAssesment();
            rbiRun = new st.AssessmentRun
                { Title = "Latest" }; // _unitofwork.AssesmentRunRepository.GetByID(runidvalue);
        }
        else if (runId == 0)
        {
            summaries = _unitofwork.AssesmentDataRepository.AssetOverview(_unitofwork.AssesmentRunRepository);
            var lastrun =
                _unitofwork.AssesmentDataRepository.LastAssesmentOnPlatforms().FirstOrDefault();
            if (lastrun != null)
            {
                rbiRun = _unitofwork.AssesmentRunRepository.GetById(lastrun.Item2) ?? new st.AssessmentRun { Title = "Latest" };
            }
            else
            {
                rbiRun = new st.AssessmentRun { Title = "Latest" };
            }
        }
        else
        {
            summaries = _unitofwork.AssesmentDataRepository.AssetOverview(runId);
            rbiRun = _unitofwork.AssesmentRunRepository.GetById(runId) ?? new st.AssessmentRun { Title = "Latest" };
        }

        var stream = new MemoryStream();
        using (var pkg = new XLWorkbook())
        {
            var ws = pkg.Worksheets.Add("Overview");
            ws.Cell(1, "A").Value = nameof(st.RiskSummaryDto.PlatformName);
            ws.Cell(1, "B").Value = nameof(st.RiskSummaryDto.AreaName);
            ws.Cell(1, "C").Value = nameof(st.RiskSummaryDto.WaterDepth);
            ws.Cell(1, "D").Value = nameof(st.RiskSummaryDto.YearDesign);
            ws.Cell(1, "E").Value = nameof(st.RiskSummaryDto.ServiceYears);
            ws.Cell(1, "F").Value = nameof(st.RiskSummaryDto.NextRequal);


            ws.Cell(1, "G").Value = nameof(st.RiskSummaryDto.NumOfLegs);
            ws.Cell(1, "H").Value = nameof(st.RiskSummaryDto.DesignScore);
            ws.Cell(1, "I").Value = nameof(st.RiskSummaryDto.ConditionScore);
            ws.Cell(1, "J").Value = nameof(st.RiskSummaryDto.LoadingScore);
            ws.Cell(1, "K").Value = nameof(st.RiskSummaryDto.TotalLofScore);
            ws.Cell(1, "L").Value = nameof(st.RiskSummaryDto.LOFSummary);

            ws.Cell(1, "M").Value = nameof(st.RiskSummaryDto.PeopleScore);
            // ws.Cells[1, 14].Value = nameof(st.RiskSummaryDto.SafetyScore);
            ws.Cell(1, "N").Value = nameof(st.RiskSummaryDto.ProductionScore);
            ws.Cell(1, "O").Value = nameof(st.RiskSummaryDto.EnvironmentalScore);

            // ws.Cells[1, 17].Value = nameof(st.RiskSummaryDto.FacilityScore);
            ws.Cell(1, "P").Value = nameof(st.RiskSummaryDto.BusinessReputationScore);
            ws.Cell(1, "Q").Value = nameof(st.RiskSummaryDto.COFSummary);
            ws.Cell(1, "R").Value = nameof(st.RiskSummaryDto.PlatformRisk);
            ws.Cell(1, "S").Value = nameof(st.RiskSummaryDto.InspectionPlan);
            ws.Cell(1, "T").Value = nameof(st.RiskSummaryDto.LastInspectionYear);
            ws.Cell(1, "U").Value = nameof(st.RiskSummaryDto.LastInspectionLevel);
            var min = summaries.Min(d => d.LastInspectionYear);
            var max = summaries.Max(d => d.LastInspectionYear);
            var maxInterval = summaries.Max(d => d.InspectionPlan);
            var col = 23;
            for (var ij = min; ij <= max + maxInterval; ij++)
            {
                col++;
                //< th > @i </ th >
                ws.Cell(1, col.ToString()).Value = ij;
            }

            //ws.Cells[1, 22].Value = nameof(RiskSummaryDto.);
            var i = 1;
            foreach (var item in summaries)
            {
                ws.Cell(i + 1, 1).Value = item.PlatformName;
                ws.Cell(i + 1, 2).Value = item.AreaName;
                ws.Cell(i + 1, 3).Value = item.WaterDepth;
                ws.Cell(i + 1, 4).Value = item.YearDesign;
                ws.Cell(i + 1, 5).Value = item.YearOperation;
                ws.Cell(i + 1, 6).Value = item.NextRequal;

                ws.Cell(i + 1, 7).Value = item.NumOfLegs;
                ws.Cell(i + 1, 8).Value = item.DesignScore;
                ws.Cell(i + 1, 9).Value = item.ConditionScore;
                ws.Cell(i + 1, 10).Value = item.LoadingScore;
                ws.Cell(i + 1, 11).Value = item.TotalLofScore;
                ws.Cell(i + 1, 12).Value = item.LOFSummary;

                ws.Cell(i + 1, 13).Value = item.PeopleScore;
                // ws.Cells[i + 1, 14].Value = item.SafetyScore;
                ws.Cell(i + 1, 15).Value = item.ProductionScore;
                ws.Cell(i + 1, 16).Value = item.EnvironmentalScore;
                // ws.Cells[i + 1, 17].Value = item.FacilityScore;
                ws.Cell(i + 1, 18).Value = item.BusinessReputationScore;
                ws.Cell(i + 1, 19).Value = item.COFSummary;
                ws.Cell(i + 1, 20).Value = item.PlatformRisk;
                ws.Cell(i + 1, 21).Value = item.InspectionPlan;
                ws.Cell(i + 1, 22).Value = item.LastInspectionYear;
                ws.Cell(i + 1, 23).Value = item.LastInspectionLevel;

                col = 23;
                var itemMax = item.LastInspectionYear + item.InspectionPlan;

                for (var ij = min; ij <= max + maxInterval; ij++)
                {
                    col++;
                    var valuyo = ij.ToString();
                    var backcolor = XLColor.Transparent;

                    var itemlist = item.AssesmentDataInspectionDetails.FirstOrDefault(d => d.Year == ij);
                    if (itemlist != null)
                    {
                        if (!itemlist.Inspected && itemlist.Year == yearNow)
                            backcolor = XLColor.Yellow;
                        else if (itemlist.Inspected && itemlist.Year == yearNow)
                            backcolor = XLColor.Green;
                        else if (!itemlist.Inspected && itemlist.Year < yearNow)
                            backcolor = XLColor.Red;
                        else if (itemlist.Inspected && itemlist.Year < yearNow) backcolor = XLColor.Green;

                        valuyo = itemlist.InspectionLevel;
                    }
                    else
                    {
                        valuyo = "";
                    }

                    ws.Cell(i + 1, col).Style.Fill.PatternType = XLFillPatternValues.Solid;
                    ws.Cell(i + 1, col).Style.Fill.BackgroundColor = backcolor; // .SetColor(backcolor);
                    ws.Cell(i + 1, col).Value = valuyo;
                }

                i++;
            }

            pkg.SaveAs(stream);
        }

        return new FileContentResult(stream.GetBuffer(), "application/ms-excel")
        {
            FileDownloadName = $"{(rbiRun == null ? "PlatformSummary" : rbiRun.Title)}.xlsx"
        };
    }
}