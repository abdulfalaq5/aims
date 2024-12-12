using Aims.Application.Repositories;
using AutoMapper;
using HCML.Data.ViewModels;
using HCML.Utility;
using HCML.Web.Models;
using Microsoft.AspNetCore.Mvc;
using Serilog;
using ILogger = Serilog.ILogger;

namespace HCML.Web.Controllers;

public class ReportController : BaseController
{
    private readonly IAssetIntegrityRawSqlRepository _assetIntegrityRawSql;
    private readonly ILogger logger;
    private readonly FileUploadHelper uploadHelper;

    public ReportController(IAssetIntegrityRawSqlRepository assetIntegrityRawSql, IUnitOfWork ofWork, IMapper mapper,
        FileUploadHelper fileUploadHelper) : base(ofWork, mapper)
    {
        _assetIntegrityRawSql = assetIntegrityRawSql;
        uploadHelper = fileUploadHelper;
        logger = Log.ForContext<ReportController>();
    }

    public IActionResult LoadData(DateTime dtstart, DateTime dtend)
    {
        var m = MapDataTableRequest();

        var res = _assetIntegrityRawSql.Query(m, dtstart, dtend);
        res.Draw = m.Draw;
        return Ok(res);
    }

    public IActionResult AssetIntegrity(string daterange)
    {
        var data = new AssetIntegrityStatusesList();
        DateTime dtstart, dtend;
        if (daterange != null && daterange.Contains('-'))
        {
            var dates = daterange.Split('-');
            if (DateTime.TryParse(dates[0], out dtstart) && DateTime.TryParse(dates[1], out dtend))
            {
                //data.Data = _unitofwork.AssetIntegrity.GetIntegrityByDate(dtstart, dtend);
            }
        }

        return View(data);
    }

    public IActionResult IMR(string daterange = null)
    {
        var data = new List<ImrViewModel>();
        return View(data);
    }

    public IActionResult Inspection()
    {
        return View();
    }

    public IActionResult Anomalies()
    {
        return View();
    }

    public IActionResult WellIntegrity()
    {
        return View();
    }

    public IActionResult MechanicalComponent()
    {
        return View();
    }

    public IActionResult GetReports()
    {
        var data = _unitofwork.HcmlDocumentRepository.Get();
        var res = new List<HcmlDocumentViewModel>();
        _mapper.Map(data, res);
        return Ok(res);
    }

    [HttpDelete]
    public IActionResult Delete(int id)
    {
        var data = _unitofwork.HcmlDocumentRepository.GetById(id);
        var r = uploadHelper.DeleteFile(data.DownloadUrl);
        if (r)
        {
            var res = _unitofwork.HcmlDocumentRepository.Remove(id);
        }

        return Ok(new { status = true });
    }

    public IActionResult Create()
    {
        return View();
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Create(HcmlDocumentDto model)
    {
        if (ModelState.IsValid)
        {
            var vm = new HcmlDocumentViewModel();

            _mapper.Map(model, vm);
            var filePath = Path.Combine(Directory.GetCurrentDirectory(), AIMSConfig.FilesDir, AIMSConfig.RepositoryDir);
            var imgurl = uploadHelper.SaveFile(model.ReportFile.OpenReadStream(), filePath,
                uploadHelper.GetFileName(model.ReportFile.FileName));
            if (!string.IsNullOrEmpty(imgurl))
            {
                vm.DownloadUrl = imgurl;
                vm.CreatedBy = User.Identity.Name;
                vm.CreatedOn = DateTime.Now;

                var res = _unitofwork.HcmlDocumentRepository.Create(vm);
                return RedirectToAction(nameof(DocumentRepository));
            }

            ModelState.AddModelError("Error", "Fail to upload File, check the log file for more info.");
        }

        return View(model);
    }

    public async Task<IActionResult> Download(int id)
    {
        var data = _unitofwork.HcmlDocumentRepository.GetById(id);

        var path = Path.Combine(
            Directory.GetCurrentDirectory(),
            data.DownloadUrl);

        var memory = new MemoryStream();
        using (var stream = new FileStream(path, FileMode.Open))
        {
            await stream.CopyToAsync(memory).ConfigureAwait(true);
        }

        memory.Position = 0;
        return File(memory, uploadHelper.GetContentType(path), Path.GetFileName(path));
    }

    public IActionResult DocumentRepository()
    {
        var dat = _unitofwork.HcmlDocumentRepository.GetAll();
        return View(dat);
    }

    public async Task<IActionResult> Edit(int id)
    {
        var model = _unitofwork.HcmlDocumentRepository.GetOne(id);
        var dto = new HcmlDocumentDto();
        _mapper.Map(model, dto);
        if (System.IO.File.Exists(model.DownloadUrl))
        {
            var memory = new MemoryStream();
            using (var stream = new FileStream(model.DownloadUrl, FileMode.Open))
            {
                await stream.CopyToAsync(memory).ConfigureAwait(true);
            }

            dto.ReportFile = new FormFile(memory, 0, memory.Length, null, Path.GetFileName(model.DownloadUrl));
            logger.Information("Setter ReportFile for " + model.DownloadUrl);
        }

        return PartialView(dto);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Edit(HcmlDocumentDto model)
    {
        if (ModelState.IsValid)
        {
            var vm = new HcmlDocumentViewModel();

            _mapper.Map(model, vm);
            if (model.ReportFile != null)
            {
                var filePath = Path.Combine(Directory.GetCurrentDirectory(), AIMSConfig.FilesDir,
                    AIMSConfig.RepositoryDir);
                var imgurl = uploadHelper.SaveFile(model.ReportFile.OpenReadStream(), filePath,
                    uploadHelper.GetFileName(model.ReportFile.FileName));
                if (!string.IsNullOrEmpty(imgurl)) vm.DownloadUrl = imgurl;
            }

            vm.ModifiedBy = User.Identity.Name;
            vm.ModifiedOn = DateTime.Now;

            var res = _unitofwork.HcmlDocumentRepository.Update(vm);
            if (res > 0)
                return RedirectToAction(nameof(DocumentRepository));
            ModelState.AddModelError("Error", "Fail to upload File, check the log file for more info.");
        }

        return PartialView(model);
    }

    public IActionResult Export()
    {
        return View();
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Export(string assettype)
    {
        return View();
    }
}