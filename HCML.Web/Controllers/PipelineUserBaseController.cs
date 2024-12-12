using Aims.Application.Repositories;
using AutoMapper;
using HCML.Data.ViewModels;
using Microsoft.AspNetCore.Authorization;

namespace HCML.Web.Controllers;

[Authorize(Roles = RoleStatic.Pipeline + "," + RoleStatic.SuperAdmin)]
public class PipelineUserBaseController : BaseController
{
    public PipelineUserBaseController(IUnitOfWork ofWork, IMapper mapper) : base(ofWork, mapper)
    {
    }


    public PipelineUserBaseController(IUnitOfWork unitofwork, IMapper mapper, IHttpContextAccessor accessor = null) :
        base(unitofwork, mapper, accessor)
    {
    }
}