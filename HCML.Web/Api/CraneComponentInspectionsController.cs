using Aims.Application.Repositories;
using AutoMapper;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Serilog;
using ILogger = Serilog.ILogger;

namespace HCML.Web.Api
{
    public class CraneComponentInspectionsController : BaseAPIController
    {
        private ILogger log;

        public CraneComponentInspectionsController(IUnitOfWork unitofwork, IMapper mapper, IHttpContextAccessor accessor = null) : base(unitofwork, mapper)
        {
            log = Log.ForContext<CraneComponentInspectionsController>();
        }

        public IActionResult Index(int id)
        {
            var data = _unitofwork.CraneComponentInspectionRepository.Get(d => d.CraneId == id);

            return Ok(data);
        }

        public IActionResult GetData(int craneid)
        {
            var data = _unitofwork.CraneComponentInspectionRepository.Get(d =>
                d.CraneId == craneid);
            return Ok(data);
        }

        //public IActionResult Edit(int id)
        //{
        //    if (id == 0)
        //    {
        //        return NotFound();
        //    }

        //    var model = _unitofwork.CraneComponentInspectionRepository.GetById(id);// await _context.MarineGrowthDatas.FindAsync(id);
        //    if (model == null)
        //    {
        //        return NotFound();
        //    }

        //    return Ok(model);
        //}

        //[HttpPost]
        //[ValidateAntiForgeryToken]
        //public IActionResult Edit(int id, [Bind("ID,ComponentName,WallThickness,Condition,Note,CraneID")]
        //    CraneCriticalComponentInspectionViewModel model)
        //{
            
        //    if (id != model.ID)
        //    {
        //        return NotFound();
        //    }

        //    if (ModelState.IsValid)
        //    {
        //        try
        //        {
        //            int res= _unitofwork.CraneComponentInspectionRepository.Update(id,model);
        //        }
        //        catch (DbUpdateConcurrencyException ex)
        //        {
        //            log.Error(ex,"{0}");
        //            throw;
                    
        //        }
        //        return Ok(new{ status=true});
        //    }
        //    return Ok(model);
        //}

        // private void SetViewBags()
        // {
        //     ViewBag.WallThickness = new SelectList(CraneLofCategory.WallThickness, "Key", "Key");
        //     ViewBag.Condition = new SelectList(CraneLofCategory.Condition, "Key", "Key");
        //
        //
        // }
    }
}