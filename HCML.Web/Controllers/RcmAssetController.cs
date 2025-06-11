using Aims.Application.Repositories;
using Aims.Application.Services.Contracts;
using AutoMapper;
using HCML.Data.ViewModels;
using HCML.Mechanical.Calculator;
using HCML.Mechanical.ViewModels;
using HCML.Utility;
using HCML.Web.Models;
using HCML.Web.Providers;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using NPOI.SS.UserModel;

namespace HCML.Web.Controllers;

public class RcmAssetController : BaseController
{
    private readonly IRcmRepository _rcmRepository;
    private readonly IRCMAssetTaskRepository _taskRepository;

    private readonly FileUploadHelper _uploader;

    public RcmAssetController(FileUploadHelper uploader, IUnitOfWork unitofwork, IMapper mapper
        , IRCMAssetTaskRepository taskRepository,
        IRcmRepository rcmRepository,
        IHttpContextAccessor accessor = null) : base(unitofwork, mapper, accessor)
    {
        _uploader = uploader;
        _taskRepository = taskRepository;
        _rcmRepository = rcmRepository;
    }

    // GET
    public IActionResult Index()
    {
        return View();
    }

    private void SetViewBags(RCMAssetViewModel data = null)
    {
        var areas = _unitofwork.AreaRepository.Get().Select(d => new { d.ID, d.Name }).ToList();
        ViewBag.Areas = new SelectList(areas, "ID", "Name");
    }

    public IActionResult Create()
    {
        var dto = new RCMAssetViewModel();
        SetViewBags();
        return View(dto);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Create(RCMAssetViewModel dto)
    {
        if (ModelState.IsValid)
        {
            _rcmRepository.Create(dto);
            return RedirectToAction("RCM", "AssetRegister", new { areaid = dto.AreaID });
        }

        SetViewBags();

        return View(dto);
    }

    public IActionResult DownloadTemplateRcm(string templatename)
    {
        var tempfilename = string.Empty;
        switch (templatename)
        {
            case "rcm":
                tempfilename = "upload_rcm.xls";
                break;
            case "maintenance":
                tempfilename = "upload_tasklist_hcml.xls";
                break;
            case "recertification":
                tempfilename = "upload_tasklist_migas.xls";
                break;
            default:
                tempfilename = "upload_rcm.xlsx";
                break;
        }

        var path = Path.Combine(
            Directory.GetCurrentDirectory(),
            AIMSConfig.FilesDir, AIMSConfig.TemplatesDir, tempfilename);
        var memory = new MemoryStream();
        using (var stream = new FileStream(path, FileMode.Open))
        {
            stream.CopyTo(memory);
        }

        memory.Position = 0;

        return File(memory, GetContentType(path), Path.GetFileName(path));
    }

    [Authorize(Roles = RoleStatic.AdminSuperAdmin)]
    public IActionResult Upload(int areaId)
    {
        var vm = new RCMUploadFile { AreaId = areaId };
        return View(vm);
    }

    [Authorize(Roles = RoleStatic.AdminSuperAdmin)]
    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Upload(RCMUploadFile model)
    {
        if (ModelState.IsValid)
        {
            var filePath = Path.Combine(Directory.GetCurrentDirectory(), AIMSConfig.FilesDir, AIMSConfig.EquipmentsDir);
            var newfilename = _uploader.GetFileName(model.File.FileName);
            var pathOfTheFile =
                _uploader.SaveFile(model.File.OpenReadStream(), filePath, newfilename);

            var ares = _unitofwork.FunctionalLocation.Get().ToList();
            var areas = _unitofwork.AreaRepository.Get().ToList();
            var equipments = _unitofwork.Equipment.Get().ToList();

            var fm = new List<RCMAssetViewModel>();

            var sFileExtension = Path.GetExtension(pathOfTheFile).ToLower();
            ISheet sheet;
            using (var stream = new FileStream(pathOfTheFile, FileMode.Open))
            {
                sheet = ExcelHelper.GetSheet(sFileExtension, stream);
                var headerRow = sheet.GetRow(0); //Get Header Row
                int cellCount = headerRow.LastCellNum;

                for (var i = sheet.FirstRowNum + 1; i <= sheet.LastRowNum; i++) //Read Excel File
                {
                    var row = sheet.GetRow(i);
                    if (row == null) continue;
                    if (row.Cells.All(d => d.CellType == CellType.Blank)) continue;
                    var evm = GetRow(row);

                    var ar = areas.FirstOrDefault(d => d.Name == evm.AreaName);


                    if (ar != null)
                        evm.AreaID = ar.ID;

                    var eq = equipments.FirstOrDefault(d => d.FuncLoc == evm.FuncLoc);
                    if (eq != null)
                        evm.EquipmentId = eq.ID;

                    fm.Add(evm);
                }
            }

            _rcmRepository.Insert(fm);
            return RedirectToAction("RCM", "AssetRegister", new { areaid = fm.First().AreaID });
        }

        return View(model);
    }

    private RCMAssetViewModel GetRow(IRow row)
    {
        var area = row.GetCell(0).ToString();
        var funcloc = row.GetCell(2).ToString();
        var sapnumber = row.GetCell(3).ToString();
        var description = row.GetCell(4).ToString();

        var si = row.GetCell(5) == null ? "" : row.GetCell(5).ToString();
        var oi = row.GetCell(6) == null ? "" : row.GetCell(6).ToString();
        var di = row.GetCell(7) == null ? "" : row.GetCell(7).ToString();
        var rpni = row.GetCell(8) == null ? "" : row.GetCell(8).ToString();
        var riskcategory = row.GetCell(9) == null ? "" : row.GetCell(9).ToString();

        var safety = row.GetCell(10) == null ? "" : row.GetCell(10).ToString();
        var detectability = row.GetCell(11) == null ? "" : row.GetCell(11).ToString();
        var operational = row.GetCell(12) == null ? "" : row.GetCell(12).ToString();
        var economic = row.GetCell(13) == null ? "" : row.GetCell(13).ToString();
        var tasklisthcml = row.GetCell(14) == null ? "" : row.GetCell(14).ToString();
        var tasklistmigas = row.GetCell(15) == null ? "" : row.GetCell(15).ToString();

        var evm = new RCMAssetViewModel
        {
            AreaName = area,
            FuncLoc = funcloc,
            Description = description,

            RPNi = rpni,
            RiskCategory = riskcategory,

            RdaSafety = safety,
            RdaDetectability = detectability,
            RdaOperation = operational,
            RdaEconomic = economic,
            TaskListHCML = tasklisthcml,
            TaskListMigas = tasklistmigas
        };
        int siVal;
        if (int.TryParse(si, out siVal))
            evm.Si = siVal;

        int SAPNumberVal;
        if (int.TryParse(sapnumber, out SAPNumberVal))
            evm.SAPNumber = SAPNumberVal;

        int oiVal;
        if (int.TryParse(oi, out oiVal))
            evm.Oi = oiVal;
        int diVal;
        if (int.TryParse(di, out diVal))
            evm.Di = diVal;

        return evm;
    }

    public IActionResult Details(int id)
    {
        var data = _rcmRepository.GetDetails(id);

        if (data != null)
        {
            SetViewBags(data);
            return View(data);
        }

        return NotFound();
    }

    public IActionResult Edit(int id)
    {
        var data = _rcmRepository.GetDetails(id);
        SetViewBags();
        if (data != null) return View(data);
        return NotFound();
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Edit(int id,
        [Bind("ID,Si,Oi,Di,RdaSafety,RdaDetectability,RdaOperation,RdaEconomic")] RCMAssetViewModel dto)
    {
        if (ModelState.IsValid)
        {
            IRcmCalculation calculation = new RcmCalculation(dto);
            calculation.RPN(dto.Oi, dto.Di, dto.Si);

            _rcmRepository.Update(id, dto);

            return RedirectToAction("Details", new { id });
        }

        SetViewBags();

        return View(dto);
    }

    public IActionResult Delete(int id)
    {
        var area = _rcmRepository.GetDetails(id);
        var fm = _rcmRepository.Remove(id);
        if (fm != 0)
            //int res = _unitofwork.RcmRepository.Remove(id);
            return RedirectToAction("RCM", "AssetRegister", new { areaid = area.AreaID });

        return NotFound("Asset Not found.");
    }

    #region maintenance

    [Authorize(Roles = RoleStatic.AdminSuperAdmin)]
    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult UploadTaskHcml(RCMUploadFile taskfile)
    {
        if (ModelState.IsValid)
        {
            var filePath = Path.Combine(Directory.GetCurrentDirectory(), AIMSConfig.FilesDir, AIMSConfig.EquipmentsDir);
            var newfilename = _uploader.GetFileName(taskfile.File.FileName);
            var pathOfTheFile =
                _uploader.SaveFile(taskfile.File.OpenReadStream(), filePath, newfilename);
            if (pathOfTheFile != string.Empty)
            {
                var ares = _unitofwork.FunctionalLocation.Get().ToList();
                var areas = _unitofwork.AreaRepository.Get().ToList();

                var fm = new List<RCMMaintenanceTaskListViewModel>();

                var sFileExtension = Path.GetExtension(pathOfTheFile).ToLower();
                ISheet sheet;
                using (var stream = new FileStream(pathOfTheFile, FileMode.Open))
                {
                    sheet = ExcelHelper.GetSheet(sFileExtension, stream);
                    var headerRow = sheet.GetRow(0); //Get Header Row
                    int cellCount = headerRow.LastCellNum;

                    for (var i = sheet.FirstRowNum + 1; i <= sheet.LastRowNum; i++) //Read Excel File
                    {
                        var row = sheet.GetRow(i);
                        if (row == null) continue;
                        if (row.Cells.All(d => d.CellType == CellType.Blank)) continue;
                        var evm = GetMaintenanceTaskRow(row);


                        fm.Add(evm);
                    }
                }

                _unitofwork.RcmMaintenanceTaskListRepository.Insert(fm);
                var asets = _rcmRepository.GetByAreaId(taskfile.AreaId);
                _taskRepository.InsertMaintenanceTask(asets);
                //await  _unitofwork.AssetIntegrity.InsertRcmTaskAsync(fm);

                return RedirectToAction("RCM", "AssetRegister", new { areaid = taskfile.AreaId });
            }
        }

        return View("Upload", taskfile);
    }

    private RCMMaintenanceTaskListViewModel GetMaintenanceTaskRow(IRow row)
    {
        var pmtask = row.GetCell(0).ToString();
        var interval = row.GetCell(1).ToString();
        var type = row.GetCell(2).ToString();
        var code = row.GetCell(3).ToString();
        var vm = new RCMMaintenanceTaskListViewModel
            { PMTask = pmtask, IntervalReliabilityBased = interval, EquiptmentType = type, Code = code };
        return vm;
    }

    #endregion

    #region recertification

    [Authorize(Roles = RoleStatic.AdminSuperAdmin)]
    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult UploadTaskMigas(RCMUploadFile taskfile)
    {
        if (ModelState.IsValid)
        {
            var filePath = Path.Combine(Directory.GetCurrentDirectory(), AIMSConfig.FilesDir, AIMSConfig.EquipmentsDir);
            var newfilename = _uploader.GetFileName(taskfile.File.FileName);
            var pathOfTheFile =
                _uploader.SaveFile(taskfile.File.OpenReadStream(), filePath, newfilename);
            if (pathOfTheFile != string.Empty)
            {
                var ares = _unitofwork.FunctionalLocation.Get().ToList();
                var areas = _unitofwork.AreaRepository.Get().ToList();

                var fm = new List<RCMRecertificationTaskListViewModel>();

                var sFileExtension = Path.GetExtension(pathOfTheFile).ToLower();
                ISheet sheet;
                using (var stream = new FileStream(pathOfTheFile, FileMode.Open))
                {
                    sheet = ExcelHelper.GetSheet(sFileExtension, stream);
                    var headerRow = sheet.GetRow(0); //Get Header Row
                    int cellCount = headerRow.LastCellNum;

                    for (var i = sheet.FirstRowNum + 1; i <= sheet.LastRowNum; i++) //Read Excel File
                    {
                        var row = sheet.GetRow(i);
                        if (row == null) continue;
                        if (row.Cells.All(d => d.CellType == CellType.Blank)) continue;
                        var evm = GetRecertificationTaskRow(row);


                        fm.Add(evm);
                    }
                }

                _unitofwork.RcmRecertificationTaskListRepository.Insert(fm);
                var asets = _rcmRepository.GetByAreaId(taskfile.AreaId);
                _taskRepository.InsertRecertificationTask(asets);
                return RedirectToAction("RCM", "AssetRegister", new { areaid = taskfile.AreaId });
            }
        }

        return View("Upload", taskfile);
    }

    private RCMRecertificationTaskListViewModel GetRecertificationTaskRow(IRow row)
    {
        var activities = row.GetCell(0).ToString();
        var verifiedDoc = row.GetCell(1).ToString();
        var type = row.GetCell(2).ToString();
        var code = row.GetCell(3).ToString();
        var vm = new RCMRecertificationTaskListViewModel
        {
            Activities = activities,
            VerifiedDocument = verifiedDoc,
            EquiptmentType = type, Code = code
        };
        return vm;
    }

    #endregion
}