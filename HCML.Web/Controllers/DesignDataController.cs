using Aims.Application.Repositories;
using AutoMapper;
using HCML.Data.ViewModels;
using HCML.Structure.Models;
using HCML.Structure.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace HCML.Web.Controllers;

[Route("[controller]/[action]")]
[Authorize(Roles = RoleStatic.UserAdmin)]
public class DesignDataController : BaseController
{
    public DesignDataController(IUnitOfWork unitofwork, IMapper mapper, IHttpContextAccessor httpContext) : base(
        unitofwork, mapper, httpContext)
    {
    }

    // public IActionResult Index()
    // {
    //     return View();
    // }
    public IActionResult Edit(int platformId)
    {
        var model = _unitofwork.PlatformRepository.GetById(platformId);
        var designdata = new DesignDataDto { IsEdit = true };
        var waterdepth = _unitofwork.WaterDepthRepository.Get(d => d.PlatformId == platformId).ToList();
        model.WaterDepth = waterdepth;

        var waverecord = _unitofwork.WaveRecordRepository.Get(d => d.PlatformId == platformId).ToList();
        model.WaveRecord = waverecord;

        _mapper.Map(model, designdata);
        designdata.IsEdit = true;
        return View(designdata);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Edit(
        [Bind("PlatformId,ScourDepth,ScourDepthRemarks,WaveRecord,WaterDepth,DesignRemarks")] DesignDataDto designData)
    {
        if (ModelState.IsValid)
        {
            var platform = _unitofwork.PlatformRepository.GetById(designData.PlatformId);

            platform.ScourDepth = designData.ScourDepth;
            platform.ScourDepthRemarks = designData.ScourDepthRemarks;
            platform.DesignRemarks = designData.DesignRemarks;

            _unitofwork.PlatformRepository.Update(platform);

            var liswave = new List<DesignWaveRecord>();
            _mapper.Map(designData.WaveRecord, liswave);
            foreach (var item in designData.WaveRecord) _unitofwork.WaveRecordRepository.Update(item);

            var listwaterdepth = new List<DesignWaterDepth>();
            _mapper.Map(designData.WaterDepth, listwaterdepth);
            foreach (var item in designData.WaterDepth) _unitofwork.WaterDepthRepository.Update(item);

            _unitofwork.Save();

            return RedirectToAction("Details", "Platform", new { id = designData.PlatformId });
        }

        return View(designData);
    }


    public IActionResult MarineGrowthData(int platformId)
    {
        var data = _unitofwork.MarineGrowthRepository.Get(d => d.PlatformId == platformId).ToList();
        return Ok(data); //await _context.MarineGrowthDatas.ToListAsync());
    }

    [HttpDelete]
    public IActionResult DeleteMarineGrowth(int id)
    {
        _unitofwork.MarineGrowthRepository.Delete(id);
        var res = _unitofwork.Save();
        if (res > 0)
            return Ok();
        throw new Exception("Delete tidak berhasil");
    }


    public IActionResult CorrosionAllowance(int platformId)
    {
        var mentah = _unitofwork.CorrosionAllowanceRepository.Get(d => d.PlatformId == platformId).ToList();
        var data = new List<CorrosionAllowanceDataDto>();
        _mapper.Map(mentah, data);
        return Ok(data);
    }

    [HttpDelete]
    public IActionResult DeleteCorrosionAllowance(int id)
    {
        _unitofwork.CorrosionAllowanceRepository.Delete(id);
        var res = _unitofwork.Save();
        if (res > 0)
            return Ok();
        throw new Exception("Delete tidak berhasil");
    }

    public IActionResult WaterDepth(int platformId)
    {
        var mentah = _unitofwork.WaterDepthRepository.Get(d => d.PlatformId == platformId).ToList();
        var data = new List<DesignWaterDepthDto>();
        _mapper.Map(mentah, data);
        return Ok(data);
    }

    [HttpDelete]
    public IActionResult DeleteWaterDepth(int id)
    {
        _unitofwork.WaterDepthRepository.Delete(id);
        var res = _unitofwork.Save();
        if (res > 0)
            return Ok();
        throw new Exception("Delete tidak berhasil");
    }

    public IActionResult WaveRecord(int platformId)
    {
        var mentah = _unitofwork.WaveRecordRepository.Get(d => d.PlatformId == platformId).ToList();
        var data = new List<DesignWaveRecordDto>();
        _mapper.Map(mentah, data);
        return Ok(data);
    }

    [HttpDelete]
    public IActionResult DeleteWaveRecord(int id)
    {
        _unitofwork.WaveRecordRepository.Delete(id);
        var res = _unitofwork.Save();
        if (res > 0)
            return Ok();
        throw new Exception("Delete tidak berhasil");
    }

    public IActionResult SeismicData(int platformId)
    {
        var mentah = _unitofwork.SeismicDataRepository.Get(d => d.PlatformId == platformId).ToList();
        var data = new List<DesignSeismicDataDto>();
        _mapper.Map(mentah, data);
        return Ok(data);
    }

    [HttpDelete]
    public IActionResult DeleteSeismicData(int id)
    {
        _unitofwork.SeismicDataRepository.Delete(id);
        var res = _unitofwork.Save();
        if (res > 0)
            return Ok();
        throw new Exception("Delete tidak berhasil");
    }

    public IActionResult PileCapacity(int platformId)
    {
        var mentah = _unitofwork.PileCapacityRepository.Get(d => d.PlatformId == platformId).ToList();
        var data = new List<PileCapacityDataDto>();
        _mapper.Map(mentah, data);
        return Ok(data);
    }

    [HttpDelete]
    public IActionResult DeletePileCapacity(int id)
    {
        _unitofwork.PileCapacityRepository.Delete(id);
        var res = _unitofwork.Save();
        if (res > 0)
            return Ok();
        throw new Exception("Delete tidak berhasil");
    }
}