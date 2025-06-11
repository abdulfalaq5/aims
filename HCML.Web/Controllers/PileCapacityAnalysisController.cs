using Aims.Application.Repositories;
using AutoMapper;
using HCML.Structure.ViewModels;
using Microsoft.AspNetCore.Mvc;
using st = HCML.Structure.Models;

namespace HCML.Web.Controllers;

public class PileCapacityAnalysisController : BaseController
{
    public PileCapacityAnalysisController(IUnitOfWork unitOfWork, IMapper mapper) : base(unitOfWork, mapper)
    {
    }

    public IActionResult Edit(int id)
    {
        var m = _unitofwork.PileCapacityAnalysisRepository.GetById(id);
        var model = new PileCapacityAnalysisDto();
        _mapper.Map(m, model);
        return View(model);
    }

    [HttpPost]
    public IActionResult Edit(int id,
        [Bind("DesignCapacity,TotalImposedLoad,Leg,PilePenetration,PlatformId")]
        PileCapacityAnalysisDto pileCapacityAnalysis)
    {
        if (ModelState.IsValid)
        {
            var m = _unitofwork.PileCapacityAnalysisRepository.GetById(id);
            //_mapper.Map(m, model);

            m.DesignCapacity = pileCapacityAnalysis.DesignCapacity;
            m.Leg = pileCapacityAnalysis.Leg;
            m.PilePenetration = pileCapacityAnalysis.PilePenetration;
            m.PlatformId = pileCapacityAnalysis.PlatformId;
            m.TotalImposedLoad = pileCapacityAnalysis.TotalImposedLoad;

            _unitofwork.PileCapacityAnalysisRepository.Update(m);
            _unitofwork.Save();
            return Ok(new { status = true });
        }

        return View();
    }

    public IActionResult Create(int platformId)
    {
        var model = new PileCapacityAnalysisDto();
        return View(model);
    }

    [HttpPost]
    public IActionResult Create(PileCapacityAnalysisDto analysisDto)
    {
        if (ModelState.IsValid)
        {
            var model = new st.PileCapacityAnalysis();
            _mapper.Map(analysisDto, model);
            _unitofwork.PileCapacityAnalysisRepository.Insert(model);
            _unitofwork.Save();
            return Ok(new { status = true });
        }

        return View();
    }
}