using Aims.Application.Repositories;
using AutoMapper;
using HCML.Data.ViewModels;
using HCML.Web.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using da = HCML.Data.Models;

namespace HCML.Web.Controllers;

[Authorize(Roles = RoleStatic.UserAdmin)]
public class AreaController : BaseController
{
    public AreaController(IUnitOfWork unitofwork, IMapper mapper) : base(unitofwork, mapper)
    {
    }

    public ActionResult Index()
    {
        var data = _unitofwork.AreaRepository.Get().OrderBy(d => d.Name);
        var toview = new List<AreaDto>();
        _mapper.Map(data, toview);

        return View(toview);
    }

    [Authorize(Roles = RoleStatic.AdminSuperAdmin)]
    public ActionResult Create()
    {
        return View();
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    [Authorize(Roles = RoleStatic.AdminSuperAdmin)]
    public ActionResult Create(AreaDto area)
    {
        var data = new da.Area();
        _mapper.Map(area, data);

        var res = _unitofwork.AreaRepository.Create(data);
        if (res > 0)
            return RedirectToAction("Index");
        return View(area);
    }


    [Authorize(Roles = RoleStatic.AdminSuperAdmin)]
    public ActionResult Delete(int areaId, AreaDto area)
    {
        var res = _unitofwork.AreaRepository.Remove(areaId);
        if (res > 0)
            return RedirectToAction("Index");

        return View();
    }

    [Authorize(Roles = RoleStatic.AdminSuperAdmin)]
    public ActionResult Edit(int areaId)
    {
        var areaDto = new AreaDto();
        var data = _unitofwork.AreaRepository.GetById(areaId);
        _mapper.Map(data, areaDto);

        return View(areaDto);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    [Authorize(Roles = RoleStatic.AdminSuperAdmin)]
    public ActionResult Edit(int areaId, AreaDto area)
    {
        var are = new da.Area();
        _mapper.Map(area, are);
        var res = _unitofwork.AreaRepository.Edit(are);

        if (res > 0)
            return RedirectToAction("Index");

        return View(area);
    }

    public ActionResult Details(int areaId)
    {
        var data = _unitofwork.AreaRepository.GetById(areaId);
        var areaDto = new AreaDto();
        _mapper.Map(data, areaDto);


        return View(areaDto);
    }
}