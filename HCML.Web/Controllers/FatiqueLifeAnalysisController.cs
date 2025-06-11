using Aims.Application.Repositories;
using AutoMapper;
using HCML.Structure.ViewModels;
using Microsoft.AspNetCore.Mvc;
using st = HCML.Structure.Models;

namespace HCML.Web.Controllers;

public class FatiqueLifeAnalysisController : BaseController
{
    public FatiqueLifeAnalysisController(IUnitOfWork unitofwork, IMapper mapper) : base(unitofwork, mapper)
    {
    }

    public IActionResult Edit(int id)
    {
        var data = _unitofwork.FatiqueLifeAnalysisRepository.GetById(id);
        var model = new FatiqueLifeAnalysisDto();
        _mapper.Map(data, model);
        //new FatiqueLifeAnalysisDto() { PlatformId=platformId };
        return View(model);
    }

    [HttpPost]
    public IActionResult Edit(int id, FatiqueLifeAnalysisDto analysisDto)
    {
        if (ModelState.IsValid)
        {
            var model = new st.FatiqueLifeAnalysis();
            _mapper.Map(analysisDto, model);

            _unitofwork.FatiqueLifeAnalysisRepository.Update(model);
            _unitofwork.Save();
            return Ok(new { status = true });
        }

        return View();
    }

    public IActionResult Create(int platformId)
    {
        var model = new FatiqueLifeAnalysisDto { PlatformId = platformId };
        return View(model);
    }

    [HttpPost]
    public IActionResult Create(FatiqueLifeAnalysisDto analysisDto)
    {
        if (ModelState.IsValid)
        {
            var model = new st.FatiqueLifeAnalysis();
            _mapper.Map(analysisDto, model);
            _unitofwork.FatiqueLifeAnalysisRepository.Insert(model);
            _unitofwork.Save();
            return Ok(new { status = true });
        }

        return View();
    }
}