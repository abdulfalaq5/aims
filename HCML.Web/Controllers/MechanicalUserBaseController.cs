using Aims.Application.Repositories;
using AutoMapper;
using HCML.Data.ViewModels;
using Microsoft.AspNetCore.Authorization;

namespace HCML.Web.Controllers;

[Authorize(Roles = RoleStatic.MechanicalUser + "," + RoleStatic.SuperAdmin)]
public class MechanicalUserBaseController : BaseController
{
    public MechanicalUserBaseController(IUnitOfWork ofWork, IMapper mapper) : base(ofWork, mapper)
    {
    }

    //public MechanicalUserBaseController(IUnitOfWork ofWork, IMapper mapper, ISearchManager searchManager) : base(ofWork, mapper, searchManager)
    //{
    //}

    public MechanicalUserBaseController(IUnitOfWork unitofwork, IMapper mapper, IHttpContextAccessor accessor = null) :
        base(unitofwork, mapper, accessor)
    {
    }

    //public MechanicalUserBaseController(IUnitOfWork ofWork, IMapper mapper, ISearchManager searchManager, IViewRenderer viewRenderer) : base(ofWork, mapper, searchManager, viewRenderer)
    //{
    //}

    //public MechanicalUserBaseController(IUnitOfWork unitofwork, IMapper mapper, ISearchManager searchManager, IHttpContextAccessor accessor = null) : base(unitofwork, mapper, searchManager, accessor)
    //{
    //}

    //public MechanicalUserBaseController(IUnitOfWork unitofwork, IMapper mapper, ISearchManager searchManager, IViewRenderer viewRenderer, IHttpContextAccessor accessor = null) : base(unitofwork, mapper, searchManager, viewRenderer, accessor)
    //{
    //}
}