using System.Globalization;
using Aims.Application.Repositories;
using AutoMapper;
using CsvHelper;
using HCML.Data.Models;
using HCML.Data.ViewModels;
using HCML.Utility;
using HCML.Web.Models;
using Microsoft.AspNetCore.Mvc;
using Serilog;
using ILogger = Serilog.ILogger;

namespace HCML.Web.Controllers;

public class ItpmAdminController : AdminController
{
    private readonly ILogger _logger;
    private readonly FileUploadHelper _uploader;

    public ItpmAdminController(FileUploadHelper fileUploadHelper, IUnitOfWork unitofwork, IMapper mapper,
        IHttpContextAccessor accessor = null) : base(unitofwork, mapper, accessor)
    {
        _uploader = fileUploadHelper;
        _logger = Log.ForContext<ItpmAdminController>();
    }

    public IActionResult ItpmAllAsset()
    {
        var data = _unitofwork.ItpmAllAsset.Get().ToList();
        return PartialView("_itpmallasset", data);
    }

    public IActionResult DownloadTemplateAllAsset()
    {
        var path = Path.Combine(
            Directory.GetCurrentDirectory(),
            AIMSConfig.FilesDir, AIMSConfig.TemplatesDir, "upload_itpmallasset.csv");
        var memory = new MemoryStream();
        using (var stream = new FileStream(path, FileMode.Open))
        {
            stream.CopyTo(memory);
        }

        memory.Position = 0;

        return File(memory, GetContentType(path), Path.GetFileName(path));
    }

    [HttpDelete]
    public IActionResult DeleteAllAsset(int id)
    {
        var c = _unitofwork.ItpmAllAsset.Remove(id);
        return Ok();
    }

    public IActionResult EditAllAsset(int id)
    {
        var data = _unitofwork.ItpmAllAsset.GetById(id);
        return View(data);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult EditAllAsset(int id, ItpmAllAsset data)
    {
        if (ModelState.IsValid)
            try
            {
                _unitofwork.ItpmAllAsset.Edit(data);
                return RedirectToAction(nameof(AllAsset));
            }
            catch (Exception ex)
            {
                _logger.Error(ex, "Error ");
                throw;
            }

        return View();
    }

    public IActionResult AllAsset()
    {
        var m = new ItpmUploadViewModel();
        return View(m);
    }


    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult UploadAllAsset(ItpmUploadViewModel model)
    {
        if (ModelState.IsValid)
            try
            {
                var filePath = Path.Combine(Directory.GetCurrentDirectory(), AIMSConfig.FilesDir,
                    AIMSConfig.EquipmentsDir);
                var newfilename = _uploader.GetFileName(model.ItpFile.FileName);
                var pathOfTheFile =
                    _uploader.SaveFile(model.ItpFile.OpenReadStream(), filePath, newfilename);

                IEnumerable<ItpmFileDetail> records = new List<ItpmFileDetail>();
                using (var reader = new StreamReader(pathOfTheFile))
                using (var csv = new CsvReader(reader, CultureInfo.InvariantCulture))
                {
                    records = csv.GetRecords<ItpmFileDetail>().ToList();
                    _unitofwork.ItpmAllAsset.BulkCreate(records);
                }
            }
            catch (Exception ex)
            {
                _logger.Error(ex, "Error :");
                throw;
            }

        return RedirectToAction(nameof(AllAsset));
    }

    #region fpso

    [HttpDelete]
    public IActionResult Delete(int id)
    {
        var c = _unitofwork.ItpmFpso.Remove(id);
        return Ok();
    }

    public IActionResult DownloadTemplateFpso()
    {
        var path = Path.Combine(
            Directory.GetCurrentDirectory(),
            AIMSConfig.FilesDir, AIMSConfig.TemplatesDir, "upload_itpmfpso.csv");
        var memory = new MemoryStream();
        using (var stream = new FileStream(path, FileMode.Open))
        {
            stream.CopyTo(memory);
        }

        memory.Position = 0;

        return File(memory, GetContentType(path), Path.GetFileName(path));
    }

    public IActionResult Edit(int id)
    {
        var data = _unitofwork.ItpmFpso.GetById(id);
        return View(data);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Edit(int id, ItpmFpso data)
    {
        if (ModelState.IsValid)
            try
            {
                _unitofwork.ItpmFpso.Edit(data);
                return RedirectToAction(nameof(Fpso));
            }
            catch (Exception ex)
            {
                _logger.Error(ex, "Error ");
                throw;
            }

        return View();
    }

    public IActionResult Itpmfpso()
    {
        var data = _unitofwork.ItpmFpso.Get().ToList();
        return PartialView("_itpm", data);
    }

    public IActionResult Fpso()
    {
        var m = new ItpmUploadViewModel();
        return View(m);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult UploadFpso(ItpmUploadViewModel model)
    {
        if (ModelState.IsValid)
            try
            {
                var filePath = Path.Combine(Directory.GetCurrentDirectory(), AIMSConfig.FilesDir,
                    AIMSConfig.EquipmentsDir);
                var newfilename = _uploader.GetFileName(model.ItpFile.FileName);
                var pathOfTheFile =
                    _uploader.SaveFile(model.ItpFile.OpenReadStream(), filePath, newfilename);

                IEnumerable<ItpmFileDetail> records = new List<ItpmFileDetail>();
                using (var reader = new StreamReader(pathOfTheFile))
                using (var csv = new CsvReader(reader, CultureInfo.InvariantCulture))
                {
                    records = csv.GetRecords<ItpmFileDetail>().ToList();
                    _unitofwork.ItpmFpso.BulkCreate(records);
                }
            }
            catch (Exception ex)
            {
                _logger.Error(ex, "Error :");
                throw;
            }

        return RedirectToAction(nameof(Fpso));
    }

    #endregion
}