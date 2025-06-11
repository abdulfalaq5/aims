using Aims.Application.Repositories;
using Aims.Application.Services.GetMechanicalDashboard;
using AutoMapper;
using HCML.Data.ViewModels;
using HCML.Mechanical.Constant;
using HCML.Mechanical.ViewModels;
using HCML.Proto;
using HCML.Utility;
using HCML.Web.Models;
using HCML.Web.Providers;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using NPOI.SS.UserModel;
using System.Text.Json;
using Serilog;
using ILogger = Serilog.ILogger;

namespace HCML.Web.Controllers;

public class AssetRegisterController : BaseController
{
    private readonly ICacheService _cache;
    private readonly IMediator _mediator;
    private readonly FileUploadHelper _uploader;
    private readonly ILogger _logger;

    public AssetRegisterController(IUnitOfWork ofWork, IMapper mapper,
        IMediator mediator,
        FileUploadHelper uplaoder, ICacheService cacheService) : base(ofWork,
        mapper)
    {
        _uploader = uplaoder;
        _cache = cacheService;
        _mediator = mediator;
        _logger = Log.ForContext<AssetRegisterController>();
    }

    public IActionResult UploadFuncloc()
    {
        return View();
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult UploadFuncloc(FuncLocUploadViewModel model)
    {
        if (ModelState.IsValid)
        {
            var filePath = Path.Combine(Directory.GetCurrentDirectory(), "files", "funclocs");
            var newfilename = _uploader.GetFileName(model.FuncLocFile.FileName);
            var pathOfTheFile = _uploader.SaveFile(model.FuncLocFile.OpenReadStream(), filePath, newfilename);

            var ares = _unitofwork.AreaRepository.Get().ToList();
            var fm = new List<FunctionalLocationViewModel>();

            var sFileExtension = Path.GetExtension(pathOfTheFile).ToLower();
            ISheet sheet;
            using (var stream = new FileStream(pathOfTheFile, FileMode.Open))
            {
                sheet = ExcelHelper.GetSheet(sFileExtension, stream);
                var headerRow = sheet.GetRow(0); //Get Header Row
                int cellCount = headerRow.LastCellNum;

                #region Read Excel File

                for (var i = sheet.FirstRowNum + 1; i <= sheet.LastRowNum; i++) //
                {
                    var row = sheet.GetRow(i);
                    if (row == null) continue;
                    if (row.Cells.All(d => d.CellType == CellType.Blank)) continue;

                    var funcloc = row.GetCell(0).ToString();
                    var desc = row.GetCell(1).ToString();
                    var areaname = row.GetCell(2).ToString();
                    var areaid = 0;
                    var ar = ares.FirstOrDefault(d => d.Name == areaname);
                    if (ar != null)
                        areaid = ar.ID;

                    fm.Add(new FunctionalLocationViewModel
                    {
                        AreaID = areaid,
                        FuncLoc = funcloc,
                        Description = desc
                    });
                }

                #endregion

                _unitofwork.FunctionalLocation.Insert(fm);
            }

            return RedirectToAction(nameof(Index));
        }

        return View(model);
    }


    public IActionResult DownloadTemplateEquipment()
    {
        var path = Path.Combine(
            Directory.GetCurrentDirectory(),
            "files", "template", "upload_equipment.xlsx");
        var memory = new MemoryStream();
        using (var stream = new FileStream(path, FileMode.Open))
        {
            stream.CopyTo(memory);
        }

        memory.Position = 0;

        return File(memory, GetContentType(path), Path.GetFileName(path));
    }


    public IActionResult UploadEquipment()
    {
        return View();
    }

    private EquipmentViewModel GetRow(IRow row)
    {
        var funcLoc = row.GetCell(0).ToString();
        var desc = row.GetCell(1).ToString();
        var sapNumber = row.GetCell(2) == null ? "" : row.GetCell(2).ToString();
        var _class = row.GetCell(3) == null ? "" : row.GetCell(3).ToString();
        var objectType = row.GetCell(4) == null ? "" : row.GetCell(4).ToString();
        var manufacturer = row.GetCell(5) == null ? "" : row.GetCell(5).ToString();
        var modelNumber = row.GetCell(6) == null ? "" : row.GetCell(6).ToString();
        var sinasNo = row.GetCell(7) == null ? "" : row.GetCell(7).ToString();
        var plannerGroup = row.GetCell(8) == null ? "" : row.GetCell(8).ToString();
        var mainWorkCenter = row.GetCell(9) == null ? "" : row.GetCell(9).ToString();
        var abcIndicator = row.GetCell(10) == null ? "" : row.GetCell(10).ToString();
        var strategyType = row.GetCell(11) == null ? "" : row.GetCell(11).ToString();

        var evm = new EquipmentViewModel
        {
            Installed = true,
            SAPNumber = sapNumber,
            Description = desc,
            FuncLoc = funcLoc,
            Class = _class,
            ObjectType = objectType,
            Manufacturer = manufacturer,
            ModelNumber = modelNumber,
            SinasNo = sinasNo,
            PlannerGroup = plannerGroup,
            MainWorkCenter = mainWorkCenter,
            AbcIndicator = abcIndicator,
            StrategyType = strategyType
        };

        return evm;
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult UploadEquipment(EquipmentUploadViewModel model)
    {
        if (ModelState.IsValid)
        {
            var logFilePath = Path.Combine(Directory.GetCurrentDirectory(), "logs", "error_log.txt");

            try
            {
                // Prepare file paths
                var filePath = Path.Combine(Directory.GetCurrentDirectory(), "files", "equipments");
                var newfilename = _uploader.GetFileName(model.EquipmentFile.FileName);
                var pathOfTheFile = _uploader.SaveFile(model.EquipmentFile.OpenReadStream(), filePath, newfilename);

                // Fetch data from database
                var ares = _unitofwork.FunctionalLocation.Get().ToList();
                var areas = _unitofwork.AreaRepository.Get().ToList();
                var fm = new List<EquipmentViewModel>();

                // Open and read Excel file
                var sFileExtension = Path.GetExtension(pathOfTheFile).ToLower();
                ISheet sheet;
                using (var stream = new FileStream(pathOfTheFile, FileMode.Open))
                {
                    sheet = ExcelHelper.GetSheet(sFileExtension, stream);
                    var headerRow = sheet.GetRow(0); // Get Header Row
                    int cellCount = headerRow.LastCellNum;

                    #region Read Excel File

                    for (var i = sheet.FirstRowNum + 1; i <= sheet.LastRowNum; i++)
                    {
                        var row = sheet.GetRow(i);
                        if (row == null || row.Cells.All(d => d.CellType == CellType.Blank))
                            continue;

                        try
                        {
                            var evm = GetRow(row);
                            var ar = ares.FirstOrDefault(d => d.FuncLoc == evm.FuncLoc);
                            if (ar != null)
                                evm.FunctionalLocationID = ar.ID;

                            fm.Add(evm);
                        }
                        catch (Exception ex)
                        {
                            _logger.Error("Error :", ex);
                        }
                    }

                    #endregion
                }

                // Insert processed data into the database
                var models = _unitofwork.Equipment.MapEquipments(fm);
                _unitofwork.Equipment.Insert(models.ToArray());

                // Update cache
                _cache.SetAssetRegisterMenus();

                // Redirect to main index
                return RedirectToAction(nameof(Index));
            }
            catch (Exception ex)
            {
                // Log file processing errors
                _logger.Error("Error :", ex);
            }
        }

        // Return the same view on error
        return View(model);
    }

    public IActionResult Equipment(int id)
    {
        var data = _unitofwork.Equipment.GetById(id);
        return View(data);
    }

    public IActionResult Index(string? field, string? wkCenter)
    {
        var data = _unitofwork.Equipment.Get(field ?? "", wkCenter ?? "");

        return View(data);
    }

    public IActionResult FieldSummary(string field, string platform)
    {
        var data = _unitofwork.Equipment.GetSummary(field, platform);

        return View(data);
    }

    public IActionResult Pipeline()
    {
        var data = _unitofwork.PipelineRepository.Get();

        return View(data);
    }

    public IActionResult Platform(int areaid)
    {
        var data = _unitofwork.PlatformRepository.GetByAreaId(areaid);

        return View(data);
    }


    public IActionResult Crane()
    {
        var data = _unitofwork.CraneRepository.Get();
        return View(data);
    }

    public IActionResult RCM(int areaid)
    {
        var data = _unitofwork.RcmRepository.GetByAreaId(areaid);

        return View(data);
    }

    public IActionResult RCMDashboard(string rank)
    {
        var r = new RiskRanking(rank);
        var data = _unitofwork.RcmRepository.GetByRank(r);

        return View("RCM", data);
    }

    public IActionResult Mechanical(int areaid)
    {
        IEnumerable<MechanicalComponentListItem> data;

        if (areaid != 0)
            data = _unitofwork.MechanicalStaticRepository.GetIndexData(areaid);
        else
            data = _unitofwork.MechanicalStaticRepository.GetIndexData();


        return View(data);
    }

    public IActionResult MechanicalCategory(int areaid, string category)
    {
        IEnumerable<MechanicalComponentListItem> mech;
        string[] categories;
        switch (category)
        {
            case "Pressure Vessel":
                categories = new[]
                {
                    ComponentCategories.Column,
                    ComponentCategories.PressureVessel,
                    ComponentCategories.Filter,
                    ComponentCategories.FinFanCooler,
                    ComponentCategories.HeatExchangerShellSide,
                    ComponentCategories.HeatExchangerTubeSide,
                    ComponentCategories.AtmosphericCorrosion,
                    ComponentCategories.AtmosphericStorageTankFloor,
                    ComponentCategories.CUI,
                    ComponentCategories.NA
                };
                break;
            case "Piping":
                categories = new[]
                {
                    ComponentCategories.Piping10Inch,
                    ComponentCategories.Piping12Inch,
                    ComponentCategories.Piping16Inch,
                    ComponentCategories.Piping1Inch,
                    ComponentCategories.Piping2Inch,
                    ComponentCategories.Piping4Inch,
                    ComponentCategories.Piping6Inch,
                    ComponentCategories.Piping8Inch,
                    ComponentCategories.PipingMoreThan16Inch
                };
                break;
            case "Psv":
                categories = new[]
                {
                    "Psv"
                };
                var datapsv = _unitofwork.PsvComponentRepository.List();
                return View("Psv", datapsv);
            default:
                return NotFound();
        }

        mech = _unitofwork.MechanicalStaticRepository.GetByAreaId(areaid, categories);

        return View("Mechanical", mech);
    }

    public async Task<IActionResult> MechanicalDashboard(string rank,string type)
    {
        var r = new RiskRanking(rank);
        var request = new GetMechanicalDashboardRequest(r,type);
        var res = await _mediator.Send(request);

        return View("Mechanical", res.Data);
    }
}