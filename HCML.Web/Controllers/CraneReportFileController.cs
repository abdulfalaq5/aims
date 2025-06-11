using Aims.Application.Repositories;
using AutoMapper;
using HCML.Structure.ViewModels;
using HCML.Utility;
using HCML.Web.Models;
using Microsoft.AspNetCore.Mvc;

namespace HCML.Web.Controllers;

public class CraneReportFileController : BaseController
{
    private readonly FileUploadHelper _fileuploadhelper;

    public CraneReportFileController(IUnitOfWork unitofwork, IMapper mapper, FileUploadHelper fileUploadHelper,
        IHttpContextAccessor accessor = null) : base(unitofwork, mapper, accessor)
    {
        _fileuploadhelper = fileUploadHelper;
    }

    [HttpDelete]
    public IActionResult DeleteFile(int id)
    {
        var data = _unitofwork.CraneReportFileRepository.GetById(id);
        var res = _unitofwork.CraneReportFileRepository.Remove(id);

        if (res > 0)
        {
            _fileuploadhelper.DeleteFile(data.DownloadUrl);
            return Ok();
        }

        throw new Exception("Delete tidak berhasil");
    }

    public IActionResult GetReports(int craneid)
    {
        var data = _unitofwork.CraneReportFileRepository.Get(d => d.CraneId == craneid).ToList();

        return Ok(data);
    }

    public IActionResult Edit(int craneid)
    {
        var model = new CraneReportFileViewModel { CraneID = craneid };
        return View(model);
    }

    public async Task<IActionResult> Download(int id)
    {
        var data = _unitofwork.CraneReportFileRepository.GetById(id);

        var path = Path.Combine(
            Directory.GetCurrentDirectory(),
            data.DownloadUrl);

        var memory = new MemoryStream();
        using (var stream = new FileStream(path, FileMode.Open))
        {
            await stream.CopyToAsync(memory).ConfigureAwait(true);
        }

        memory.Position = 0;
        return File(memory, _fileuploadhelper.GetContentType(path), Path.GetFileName(path));
    }

    public IActionResult Create(int craneid)
    {
        var model = new CraneReportFileDto { CraneID = craneid };
        return View(model);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Create(CraneReportFileDto model)
    {
        if (ModelState.IsValid)
        {
            var filePath = Path.Combine(Directory.GetCurrentDirectory(), "files", "cranereports");
            var imgurl = _fileuploadhelper.SaveFile(model.ReportFile.OpenReadStream(), filePath,
                _fileuploadhelper.GetFileName(model.ReportFile.FileName));

            var viewmodel = new CraneReportFileViewModel();
            _mapper.Map(model, viewmodel);
            viewmodel.DownloadUrl = imgurl;
            viewmodel.ReportCategory = "ReportFile";
            var res = _unitofwork.CraneReportFileRepository.Create(viewmodel);


            return RedirectToAction("Edit", "CraneReportFile", new { craneid = model.CraneID });
        }

        return View(model);
    }
}