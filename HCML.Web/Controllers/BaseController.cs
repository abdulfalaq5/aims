using Aims.Application.Repositories;
using AutoMapper;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace HCML.Web.Controllers;

[Authorize]
public class BaseController : Controller
{
    private readonly IHttpContextAccessor _accessor;
    protected IMapper _mapper;
    protected IUnitOfWork _unitofwork;

    public BaseController(IUnitOfWork ofWork, IMapper mapper)
    {
        // LoggerFactory loggerFactory = new LoggerFactory();
        //    logger = loggerFactory.CreateLogger("Controller");
        _unitofwork = ofWork;
        _mapper = mapper;
    }


    public BaseController(IUnitOfWork unitofwork, IMapper mapper, IHttpContextAccessor? accessor)
    {
        _unitofwork = unitofwork;

        if (accessor != null)
        {
            _accessor = accessor;
            _unitofwork.CurrentUser = _accessor.HttpContext.User.Identity.Name;
        }

        _mapper = mapper;
    }

    protected DataTableRequest MapDataTableRequest()
    {
        var draw = 1;
        if (!int.TryParse(HttpContext.Request.Form["draw"].FirstOrDefault(), out draw))
            draw = 1
                ;
        var start = 0;
        if (!int.TryParse(Request.Form["start"].FirstOrDefault(), out start))
            start = 0;
        // Skiping number of Rows count  
        // Paging Length 10,20  
        var length = Request.Form["length"].FirstOrDefault();
        // Sort Column Name  
        var sortColumn = Request.Form["columns[" + Request.Form["order[0][column]"].FirstOrDefault() + "][name]"]
            .FirstOrDefault();
        // Sort Column Direction ( asc ,desc)  
        var sortColumnDirection = Request.Form["order[0][dir]"].FirstOrDefault();
        // Search Value from (Search box)  
        var searchValue = Request.Form["search[value]"].FirstOrDefault();

        //Paging Size (10,20,50,100)  
        var pageSize = length != null ? Convert.ToInt32(length) : 0;
        var skip = start;
        return new DataTableRequest(draw, skip, pageSize, sortColumn, sortColumnDirection, searchValue);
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