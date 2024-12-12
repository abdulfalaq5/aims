using Aims.Application.Repositories;
using AutoMapper;
using HCML.Data.ViewModels;
using HCML.Utility;
using HCML.Web.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using st = HCML.Structure.Models;

namespace HCML.Web.Controllers;

public class UserManualController : BaseController
{
    private readonly FileUploadHelper _uploadHelper;

    public UserManualController(IUnitOfWork unitofwork, IMapper mapper, FileUploadHelper uploadHelper,
        IHttpContextAccessor httpContext)
        : base(unitofwork, mapper, httpContext)
    {
        _uploadHelper = uploadHelper;
    }

    [Authorize(Roles = RoleStatic.AdminSuperAdmin)]
    public IActionResult Index()
    {
        var da = _unitofwork.UserManualRepository.Get().ToList();
        var data = new List<UserManualDto>();
        _mapper.Map(da, data);

        return View(data);
    }

    [Authorize(Roles = RoleStatic.AdminSuperAdmin)]
    [HttpPost]
    public IActionResult Delete(int id)
    {
        _unitofwork.UserManualRepository.Delete(id);
        var res = _unitofwork.Save();
        if (res > 0)
            return RedirectToActionPermanent("Index");

        return NotFound("User manual not found.");
    }

    [Authorize(Roles = RoleStatic.UserAdmin + "," + RoleStatic.SuperAdmin)]
    public async Task<IActionResult> Download(int? id)
    {
        var data = _unitofwork.UserManualRepository.GetLastUserManual(id);
        if (data != null)
        {
            var dto = new UserManualDto();
            var path = Path.Combine(
                Directory.GetCurrentDirectory(),
                data.FileUrl);
            var ext = Path.GetExtension(path);
            using (var memory = new MemoryStream())
            {
                using (var stream = new FileStream(path, FileMode.Open))
                {
                    await stream.CopyToAsync(memory).ConfigureAwait(true);
                }

                memory.Position = 0;
                return File(memory, _uploadHelper.GetContentType(path), $"{data.Title}.{ext}");
            }
        }

        return NotFound("User manual not found");
    }

    [Authorize(Roles = RoleStatic.AdminSuperAdmin)]
    public IActionResult UploadFile()
    {
        var model = new st.UserManual();

        return View();
    }

    [Authorize(Roles = RoleStatic.AdminSuperAdmin)]
    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult UploadFile(UserManualDto dto)
    {
        if (ModelState.IsValid)
        {
            var model = new st.UserManual();
            var filePath = Path.Combine(Directory.GetCurrentDirectory(), "files", "manuals");
            var imgurl = _uploadHelper.SaveFile(dto.DocumentFile.OpenReadStream(), filePath,
                _uploadHelper.GetFileName(dto.DocumentFile.FileName));

            _mapper.Map(dto, model);
            model.FileUrl = imgurl;
            model.Status = true;

            _unitofwork.UserManualRepository.AddDocument(model);
            _unitofwork.Save();

            return RedirectToAction("index"); //, "ReportFiles", new { platformId = dto.PlatformId });
        }

        return View(dto);
    }
}