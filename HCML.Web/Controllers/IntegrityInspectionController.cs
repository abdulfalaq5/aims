using Aims.Application.Repositories;
using AutoMapper;
using Microsoft.AspNetCore.Mvc;

namespace HCML.Web.Controllers;

public class IntegrityInspectionController : BaseController
{
    
    public IntegrityInspectionController(IUnitOfWork work, IMapper mapper) : base(work, mapper)
    {
    }

    public IActionResult Index()
    {
        return View();
    }
}
