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
    
    private readonly ILogger logger;
    public FFSController(IUnitOfWork work, IMapper mapper) : base(work, mapper)
    {
        logger = Log.ForContext<FFSController>();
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
    public IActionResult CreatePV(PvViewModel model,string GresultLvl1Ass, string GresultLvl2Ass)
    {

    logger.Information("Attempting to create/update Piping entry. TagNumber: {TagNumber}", model.ComponentIds);
        if (ModelState.IsValid)
        { 
           var summary = $"Level 1: {model.GresultLvl1Ass} \n Level 2: {model.GresultLvl2Ass}";
            logger.Information(summary);
            _unitofwork.MechanicalStaticRepository.UpdateFssSummary(model.ComponentIds, summary); // Use model.TagNumber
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
                
                return RedirectToAction(nameof(Piping));// atau Redirect ke halaman error dll
            }
        }

        return RedirectToAction(nameof(PVLocal));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult CreatePiping(PipingViewModel model)
    {
    logger.Information("Attempting to create/update Piping entry. TagNumber: {TagNumber}", model.ComponentIds);
    logger.Information("Received model: {@Model}", model);
        if (ModelState.IsValid)
        { 
              var summary = $"Level 1: {model.GresultLvl1Ass} \n Level 2: {model.GresultLvl2Ass}";

            logger.Information(summary);
            _unitofwork.MechanicalStaticRepository.UpdateFssSummary(model.ComponentIds, summary); // Use model.TagNumber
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
                
                return RedirectToAction(nameof(Piping));// atau Redirect ke halaman error dll
            }
        }

        return RedirectToAction(nameof(Piping));
    }



    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult CreatePipeline(PipelineFFSViewModel model)
    {
        if (ModelState.IsValid)
        { 
            var summary = $"Level 0: {model.pit_int_conc} \n Level 1: {model.eval_w_ori},{model.eval_w_mod} \n Level 2: {model.eval2}";
            int latestId =  _unitofwork.PipelineRbiRunRepository.GetLatestIdByPipelineMethodologyId(model.PipelineId);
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
                
                return RedirectToAction(nameof(Pipeline)); // atau Redirect ke halaman error dll
            }
        }

        return RedirectToAction(nameof(Pipeline));
    }



    
}