using Aims.Application.Repositories;
using AutoMapper;
using HCML.Data.ViewModels;
using Microsoft.AspNetCore.Authorization;

namespace HCML.Web.Controllers;

[Authorize(Roles = RoleStatic.Platform + "," + RoleStatic.SuperAdmin)]
public class PlatformUserBaseController : BaseController
{
    public PlatformUserBaseController(IUnitOfWork ofWork, IMapper mapper) : base(ofWork, mapper)
    {
    }


    public PlatformUserBaseController(IUnitOfWork unitofwork, IMapper mapper, IHttpContextAccessor accessor = null) :
        base(unitofwork, mapper, accessor)
    {
    }
}