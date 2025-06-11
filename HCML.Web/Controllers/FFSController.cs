using Aims.Application.Repositories;
using AutoMapper;
using Microsoft.AspNetCore.Mvc;
using HCML.Mechanical.ViewModels;
using HCML.Mechanical.Constant;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Quartz;
using Serilog;
using cl = Aims.Application.Services;
using ILogger = Serilog.ILogger;
using st = HCML.Structure.Models;
using HCML.Web.Providers.QuartzJobs;
using HCML.Web.Hubs;
using HCML.Web.Models.Pipes;

namespace HCML.Web.Controllers;

public class FFSController : BaseController
{
    
    public FFSController(IUnitOfWork work, IMapper mapper) : base(work, mapper)
    {
    }

    public IActionResult Pipeline()
    {
        var pipelines = _unitofwork.PipelineRepository.GetData().ToList();
        ViewBag.Pipelines = new SelectList(pipelines, "PipelineId", "PipelineName");
        return View();
    }

    public IActionResult Piping()
    {
        IEnumerable<MechanicalComponentListItem> mech;
        string[] categories;
        categories = new[]
        {
                    ComponentCategories.Piping10Inch,
                    ComponentCategories.Piping12Inch,
                    ComponentCategories.Piping16Inch,
                    ComponentCategories.Piping1Inch,
                    ComponentCategories.Piping2Inch,
                    ComponentCategories.Piping4Inch,
                    ComponentCategories.Piping6Inch,
                    ComponentCategories.Piping8Inch,
                    ComponentCategories.PipingMoreThan16Inch
        };


        var compoentns = _unitofwork.MechanicalStaticRepository.GetIndexDataCategory(categories).ToList();
        ViewBag.MechanicalComponents = new SelectList(compoentns, "StaticComponentID", "PipingTagNo");
        return View();
    }

    public IActionResult PipingLocal()
    {
        return View();
    }

    public IActionResult PVGeneral()
    {
        return View();
    }

    public IActionResult PVLocal()
    {

        IEnumerable<MechanicalComponentListItem> mech;
        string[] categories;
        categories = new[]
        {
                    ComponentCategories.Column,
                    ComponentCategories.PressureVessel,
                    ComponentCategories.Filter,
                    ComponentCategories.FinFanCooler,
                    ComponentCategories.HeatExchangerShellSide,
                    ComponentCategories.HeatExchangerTubeSide,
                    ComponentCategories.AtmosphericCorrosion,
                    ComponentCategories.AtmosphericStorageTankFloor,
                    ComponentCategories.CUI,
                    ComponentCategories.NA
        };


        var compoentns = _unitofwork.MechanicalStaticRepository.GetIndexDataCategory(categories).ToList();
        ViewBag.MechanicalComponents = new SelectList(compoentns, "StaticComponentID", "PipingTagNo");
        return View();
    }

    public IActionResult tagdetail(int componentid)
    {

        var data = _unitofwork.MechanicalStaticRepository.GetIndexDataCom(componentid);

        if (data == null)
            return NotFound();

        return Ok(data);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult CreatePV(int tag_number, string GresultLvl1Ass, string GresultLvl2Ass)
    {
        var summary = $"Level 1: {GresultLvl1Ass} \n Level 2: {GresultLvl2Ass}";
        _unitofwork.MechanicalStaticRepository.UpdateFssSummary(tag_number, summary);
        int affectedRows = _unitofwork.Save();
        if (affectedRows > 0)
        {
            // Berhasil update, redirect atau berikan respon sukses
            return RedirectToAction(nameof(PVLocal));
        }
        else
        {
            // Gagal update, bisa tampilkan pesan error atau kembali ke view dengan error
            ModelState.AddModelError("", "Update gagal, tidak ada perubahan yang disimpan.");
            return View(); // atau Redirect ke halaman error dll
        }
    }

      [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult CreatePiping(int tag_number, string GresultLvl1Ass, string GresultLvl2Ass)
    {
        var summary = $"Level 1: {GresultLvl1Ass} \n Level 2: {GresultLvl2Ass}";
        _unitofwork.MechanicalStaticRepository.UpdateFssSummary(tag_number, summary);
        int affectedRows = _unitofwork.Save();
        if (affectedRows > 0)
        {
            // Berhasil update, redirect atau berikan respon sukses
            return RedirectToAction(nameof(Piping));
        }
        else
        {
            // Gagal update, bisa tampilkan pesan error atau kembali ke view dengan error
            ModelState.AddModelError("", "Update gagal, tidak ada perubahan yang disimpan.");
            return View(); // atau Redirect ke halaman error dll
        }
    }



    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult CreatePipeline(int pipeline, string pit_int_conc, string eval_w_ori, string eval_w_mod,string eval2)
    {
        var summary = $"Level 0: {pit_int_conc} \n Level 1: {eval_w_ori},{eval_w_mod} \n Level 2: {eval2}";
        int latestId =  _unitofwork.PipelineRbiRunRepository.GetLatestIdByPipelineMethodologyId(pipeline);
        _unitofwork.PipelineRbiRunRepository.UpdateFssSummary(latestId, summary);
        int affectedRows = _unitofwork.Save();
        if (affectedRows > 0)
        {
            // Berhasil update, redirect atau berikan respon sukses
            return RedirectToAction(nameof(Pipeline));
        }
        else
        {
            // Gagal update, bisa tampilkan pesan error atau kembali ke view dengan error
            ModelState.AddModelError("", "Update gagal, tidak ada perubahan yang disimpan.");
            return View(); // atau Redirect ke halaman error dll
        }
    }



    
}