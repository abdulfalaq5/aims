using Aims.Application.Repositories;
using AutoMapper;
using HCML.Structure.Models;
using HCML.Utility;
using HCML.Web.Models;
using Microsoft.AspNetCore.Mvc;

namespace HCML.Web.Controllers;

public class ReportFilesController : BaseController
{
    private readonly FileUploadHelper _uploadHelper;

    public ReportFilesController(IUnitOfWork unitOfWork, IMapper mapper, FileUploadHelper uploadHelper) : base(
        unitOfWork, mapper)
    {
        _uploadHelper = uploadHelper;
    }

    public IActionResult Index()
    {
        return View();
    }

    public IActionResult Edit(int platformId)
    {
        var d = new ReportFileDto { PlatformId = platformId };
        var report = _unitofwork.PlatformRepository.GetById(platformId);
        if (report != null) d.ReportFilesRemarks = report.ReportFilesRemarks;
        return View(d);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Edit(ReportFileDto platform)
    {
        var res = _unitofwork.PlatformRepository.EditReportRemarks(platform);
        if (res > 0) return RedirectToAction("Details", "Platform", new { id = platform.PlatformId });

        return View(platform);
    }

    public IActionResult Create(string category, int platformid)
    {
        var model = new ReportFileDto { ReportCategory = category, PlatformId = platformid };

        return View(model);
    }

    [HttpPost]
    public IActionResult Create(ReportFileDto dto)
    {
        if (ModelState.IsValid)
        {
            var model = new ReportFile();

            var filePath = Path.Combine(Directory.GetCurrentDirectory(), AIMSConfig.FilesDir, AIMSConfig.ReportsDir);
            var imgurl = _uploadHelper.SaveFile(dto.ReportFile.OpenReadStream(), filePath,
                _uploadHelper.GetFileName(dto.ReportFile.FileName));

            // _mapper.Map(dto, model);
            // model.DownloadUrl = imgurl;
            //
            dto.DownloadUrl = imgurl;

            _unitofwork.ReportFileRepository.Create(dto);
            //_unitofwork.Save();

            return RedirectToAction("Edit", "ReportFiles", new { platformId = dto.PlatformId });
        }

        return View(dto);
    }

    public async Task<IActionResult> Download(int id)
    {
        var data = _unitofwork.ReportFileRepository.GetById(id);

        var path = Path.Combine(
            Directory.GetCurrentDirectory(),
            data.DownloadUrl);

        var memory = new MemoryStream();
        using (var stream = new FileStream(path, FileMode.Open))
        {
            await stream.CopyToAsync(memory).ConfigureAwait(true);
        }

        memory.Position = 0;
        return File(memory, _uploadHelper.GetContentType(path), Path.GetFileName(path));
    }

    [HttpDelete]
    public IActionResult DeleteFile(int id)
    {
        var data = _unitofwork.ReportFileRepository.GetById(id);
        var res = _unitofwork.ReportFileRepository.Remove(id);
        if (res > 0)
        {
            _uploadHelper.DeleteFile(data.DownloadUrl);
            return Ok();
        }

        throw new Exception("Delete tidak berhasil");
    }

    public IActionResult GetReports(int platformid)
    {
        var data = _unitofwork.ReportFileRepository.Get(d => d.PlatformId == platformid);

        return Ok(data);
    }
}