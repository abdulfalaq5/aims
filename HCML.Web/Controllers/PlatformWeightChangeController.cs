using Aims.Application.Repositories;
using AutoMapper;
using HCML.Structure.ViewModels;
using Microsoft.AspNetCore.Mvc;
using st = HCML.Structure.Models;

namespace HCML.Web.Controllers;

public class PlatformWeightChangeController : BaseController
{
    public PlatformWeightChangeController(IUnitOfWork unitOfWork, IMapper mapper) : base(unitOfWork, mapper)
    {
    }

    public IActionResult Edit(int id)
    {
        var data = _unitofwork.PlatformWeightChangeRepository.GetById(id);
        var model = new PlatformWeightChangeDto();
        _mapper.Map(data, model);
        return View(model);
    }

    [HttpPost]
    public IActionResult Edit(int id, PlatformWeightChangeDto analysisDto)
    {
        if (ModelState.IsValid)
        {
            var model = new st.PlatformWeightChange();
            _mapper.Map(analysisDto, model);
            _unitofwork.PlatformWeightChangeRepository.Update(model);
            _unitofwork.Save();
            return Ok(new { status = true });
        }

        return View();
    }

    public IActionResult Create(int platformId)
    {
        var model = new PlatformWeightChangeDto { PlatformId = platformId };
        return View(model);
    }

    [HttpPost]
    public IActionResult Create(PlatformWeightChangeDto analysisDto)
    {
        if (ModelState.IsValid)
        {
            var model = new st.PlatformWeightChange();
            _mapper.Map(analysisDto, model);
            _unitofwork.PlatformWeightChangeRepository.Insert(model);
            _unitofwork.Save();
            return Ok(new { status = true });
        }

        return View();
    }
}