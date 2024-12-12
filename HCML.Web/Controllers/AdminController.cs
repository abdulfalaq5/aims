using Aims.Application.Repositories;
using AutoMapper;
using HCML.Data.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace HCML.Web.Controllers;

[Authorize(Roles = RoleStatic.AdminSuperAdmin)]
public class AdminController : Controller
{
    protected IHttpContextAccessor _accessor;
    protected IMapper _mapper;
    protected IUnitOfWork _unitofwork;

    public AdminController(IUnitOfWork unitofwork, IMapper mapper, IHttpContextAccessor accessor = null)
    {
        _unitofwork = unitofwork;

        if (accessor != null)
        {
            _unitofwork.CurrentUser = accessor.HttpContext.User.Identity.Name;
            _accessor = accessor;
        }

        _mapper = mapper;
    }

    protected string GetContentType(string path)
    {
        var types = GetMimeTypes();
        var ext = Path.GetExtension(path).ToLowerInvariant();
        return types[ext];
    }


    protected Dictionary<string, string> GetMimeTypes()
    {
        return new Dictionary<string, string>
        {
            { ".txt", "text/plain" },
            { ".pdf", "application/pdf" },
            { ".doc", "application/vnd.ms-word" },
            { ".docx", "application/vnd.ms-word" },
            { ".xls", "application/vnd.ms-excel" },
            { ".xlsx", "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet" },
            { ".png", "image/png" },
            { ".jpg", "image/jpeg" },
            { ".jpeg", "image/jpeg" },
            { ".gif", "image/gif" },
            { ".csv", "text/csv" }
        };
    }
}