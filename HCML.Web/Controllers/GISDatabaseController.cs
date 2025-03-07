using Aims.Application.Repositories;
using AutoMapper;
using Microsoft.AspNetCore.Mvc;

namespace HCML.Web.Controllers;

public class GISDatabaseController : BaseController
{
    
    public GISDatabaseController(IUnitOfWork work, IMapper mapper) : base(work, mapper)
    {
    }

    // GET: GISDatabase
    public IActionResult Index()
    {
        return View();
    }
}
