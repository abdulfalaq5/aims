using Aims.Application.Repositories;
using AutoMapper;
using Microsoft.AspNetCore.Mvc;

namespace HCML.Web.Controllers;

public class ImrController : BaseController
{
    public ImrController(IUnitOfWork unitofwork, IMapper mapper, IHttpContextAccessor accessor = null) : base(
        unitofwork, mapper, accessor)
    {
    }

    public IActionResult All()
    {
        var pwd = _unitofwork.AssesmentRunRepository.GetActiveAssesment();


        return View();
    }
}