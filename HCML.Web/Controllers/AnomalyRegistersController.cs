using System.Drawing;
using Aims.Application.Repositories;
using Aims.Application.Repositories.Platforms;
using Aims.Application.ViewModels;
using AutoMapper;
using HCML.Data.ViewModels;
using HCML.Structure.ViewModels;
using HCML.Web.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using OfficeOpenXml;
using OfficeOpenXml.Style;

namespace HCML.Web.Controllers;

public class AnomalyRegistersController : BaseController
{
    private readonly IAnomalyRawSqlRepository _anomalyRawSql;

    public AnomalyRegistersController(
        IAnomalyRawSqlRepository anomalyRawSql,
        IUnitOfWork unitOfWork, IMapper mapper, IHttpContextAccessor httpContextAccessor) : base(unitOfWork, mapper,
        httpContextAccessor)
    {
        _anomalyRawSql = anomalyRawSql;
    }

    // GET: AnomalyRegisters
    public IActionResult Search(string daterange)
    {
        IEnumerable<AnomalyRegisterDto> asli = new List<AnomalyRegisterDto>();
        DateTime dtstart, dtend;

        if (string.IsNullOrEmpty(daterange))
        {
            dtstart = DateTime.Now;
            dtend = DateTime.Now.AddDays(1);
            //var data = _unitofwork.AnomalyRegisterRepository.Get(d => d.CreatedOn >= dtstart && d.CreatedOn <= dtend).ToList();
            //_mapper.Map(data, asli);
            asli = _unitofwork.AnomalyRegisterRepository.SearchByDate(dtstart, dtend);
        }
        else if (daterange.Contains('-'))
        {
            var dates = daterange.Split('-');
            if (DateTime.TryParse(dates[0], out dtstart) && DateTime.TryParse(dates[1], out dtend))
                //var  data = _unitofwork.AnomalyRegisterRepository.Get(d=> d.CreatedOn>=dtstart && d.CreatedOn<= dtend).ToList();
                //  _mapper.Map(data, asli);
                asli = _unitofwork.AnomalyRegisterRepository.SearchByDate(dtstart, dtend);
        }

        return PartialView("_SearchResults", asli);
    }

    [HttpPost]
    public IActionResult AllData(DateTime dtstart, DateTime dtend)
    {
        if (dtstart == DateTime.MinValue)
            dtstart = DateTime.Now;
        if (dtend == DateTime.MinValue)
            dtend = DateTime.Now;
        var request = MapDataTableRequest();
        var data = _anomalyRawSql.Query(request, dtstart, dtend);

        return Ok(data);
    }

    public IActionResult Index()
    {
        var asli = new AnomalyRegisterDateRangeVm();

        return View(asli);
    }

    public IActionResult PlatformAnomalies(int? platformid, bool? isedit)
    {
        if (platformid == null)
            return NotFound();

        var data = LoadEdit(platformid.Value, isedit);
        if (data.AnomalyRegisterDtos == null) return NotFound();

        return PartialView(data);
    }

    // GET: AnomalyRegisters/Create
    [Authorize(Roles = RoleStatic.AdminSuperAdmin)]
    public IActionResult Create()
    {
        var dto = new AnomalyRegisterDto();

        SetViewBags();
        return View(dto);
    }

    private void SetViewBags()
    {
        var priorities = new SelectList(AnomalyPriority.items, "Value", "Value");
        ViewBag.Priorities = priorities;
        var equipments = _unitofwork.Equipment.Get(orderBy: x => x.OrderBy(d => d.FuncLoc)).ToList();
        ViewBag.Equipments = new SelectList(equipments, "ID", "FuncLoc");
        ViewBag.Status = new SelectList(Enum.GetValues(typeof(AnomalyRegisterStatus)));
    }

    // POST: AnomalyRegisters/Create
    // To protect from over posting attacks, please enable the specific properties you want to bind to, for
    // more details see http://go.microsoft.com/fwlink/?LinkId=317598.
    [HttpPost]
    [ValidateAntiForgeryToken]
    [Authorize(Roles = RoleStatic.AdminSuperAdmin)]
    public IActionResult Create(
        [Bind(
            "ID,RecommendationNo,LastInspectionDate,LastInspectionYear,EquipmentType,ProcessComponent,TagNumber,EquipmentId,Findings,Recommendation,Priority")]
        AnomalyRegisterDto anomalyRegister)
    {
        if (ModelState.IsValid)
        {
            anomalyRegister.CreatedOn = DateTime.Now;
            anomalyRegister.CreatedBy = User.Identity.Name;
            anomalyRegister.Status = AnomalyRegisterStatus.Open.ToString();
            var res = _unitofwork.AnomalyRegisterRepository.Create(anomalyRegister); // _unitofwork.Save();
            if (res > 0) return Ok(new { status = true });
        }

        SetViewBags();

        return View(anomalyRegister);
    }

    private AnomalyRegisterEditingDto LoadEdit(int platformId, bool? isEdit)
    {
        var anomalyRegister = _unitofwork.AnomalyRegisterRepository.Get().ToList();
        var data = new List<AnomalyRegisterDto>();
        _mapper.Map(anomalyRegister, data);


        var d = new AnomalyRegisterEditingDto(data.ToArray());
        d.IsEdit = isEdit ?? false;
        return d;
    }

    public IActionResult Summary()
    {
        var d = GetAnomalies();

        return View(d);
    }

    [Authorize(Roles = RoleStatic.AdminSuperAdmin)]
    public IActionResult EditMode(int? platformid)
    {
        if (platformid == null)
            return NotFound();


        var d = new AnomalyRegisterEditingDto();

        d = LoadEdit(platformid.Value, true);

        if (d.AnomalyRegisterDtos == null)
            return NotFound();

        return View(d);
    }

    public IActionResult Details(int? id)
    {
        if (id == null) return NotFound();

        var anomalyRegister = _unitofwork.AnomalyRegisterRepository.GetById(id);
        var d = new AnomalyRegisterDto();
        _mapper.Map(anomalyRegister, d);
        if (anomalyRegister == null) return NotFound();

        return View(d);
    }

    // GET: AnomalyRegisters/Edit/5
    [Authorize(Roles = RoleStatic.AdminSuperAdmin)]
    public IActionResult Edit(int? id)
    {
        if (id == null) return NotFound();

        var anomalyRegister = _unitofwork.AnomalyRegisterRepository.GetById(id);
        var d = new AnomalyRegisterDto();
        _mapper.Map(anomalyRegister, d);
        // await _context.AnomalyRegisters.FindAsync(id);
        if (anomalyRegister == null) return NotFound();


        SetViewBags();
        return PartialView(d);
    }

    // POST: AnomalyRegisters/Edit/5
    // To protect from overposting attacks, please enable the specific properties you want to bind to, for
    // more details see http://go.microsoft.com/fwlink/?LinkId=317598.
    [HttpPost]
    [ValidateAntiForgeryToken]
    [Authorize(Roles = RoleStatic.AdminSuperAdmin)]
    public IActionResult Edit(int id,
        [Bind(
            "ID,RecommendationNo,LastInspectionDate,LastInspectionYear,EquipmentType,ProcessComponent,TagNumber,EquipmentId,Findings,Recommendation,Priority,Status,CloseDate,ReportFileId,PlatformId")]
        AnomalyRegisterDto anomalyRegister)
    {
        if (id != anomalyRegister.ID) return NotFound();

        if (ModelState.IsValid)
            try
            {
                anomalyRegister.ModifiedOn = DateTime.Now;
                anomalyRegister.ModifiedBy = User.Identity.Name;
                _unitofwork.AnomalyRegisterRepository.Edit(anomalyRegister);
                return Ok(new { status = true });
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!AnomalyRegisterExists(anomalyRegister.ID))
                    return NotFound();
                throw;
            }

        SetViewBags();

        return View(anomalyRegister);
    }

    private AnomalyRegisterEditingDto GetAnomalies()
    {
        var anomalyRegister = _unitofwork.AnomalyRegisterRepository.Get();
        var reportFiles = _unitofwork.ReportFileRepository.Get().ToList();
        var platforms = _unitofwork.PlatformRepository.Get().ToList();
        var areaIds = platforms.Select(da => da.AreaId).ToArray();
        var areas = _unitofwork.AreaRepository.Get(da => areaIds.Contains(da.ID)).ToList();

        var data = new List<AnomalyRegisterDto>();
        _mapper.Map(anomalyRegister, data);
        if (data.Count > 0) data.ForEach(da => { da.Field = areas.SingleOrDefault(ds => ds.ID == da.FieldId).Name; });

        var d = new AnomalyRegisterEditingDto(data.ToArray());
        d.IsEdit = false;
        return d;
    }

    [HttpPost]
    public IActionResult DownloadAnomalies()
    {
        byte[] file;

        var d = GetAnomalies();

        using (var pkg = new ExcelPackage())
        {
            var ws = pkg.Workbook.Worksheets.Add("Anomalies");
            ws.Cells[1, 1].Value = nameof(AnomalyRegisterDto.RecommendationNo);
            //ws.Cells[1, 2].Value = nameof(AnomalyRegisterDto.PlatformName);
            ws.Cells[1, 3].Value = nameof(AnomalyRegisterDto.Field);
            ws.Cells[1, 4].Value = nameof(AnomalyRegisterDto.LastInspectionDate);
            ws.Cells[1, 5].Value = nameof(AnomalyRegisterDto.LastInspectionYear);
            //ws.Cells[1, 6].Value = nameof(AnomalyRegisterDto.EquipmentType);

            //ws.Cells[1, 7].Value = nameof(AnomalyRegisterDto.ProcessComponent);
            //ws.Cells[1, 8].Value = nameof(AnomalyRegisterDto.TagNumber);
            //ws.Cells[1, 9].Value = nameof(AnomalyRegisterDto.EquipmentDescription);
            ws.Cells[1, 10].Value = nameof(AnomalyRegisterDto.Findings);
            ws.Cells[1, 11].Value = nameof(AnomalyRegisterDto.Recommendation);
            ws.Cells[1, 12].Value = "Detailed Findings";

            ws.Cells[1, 13].Value = nameof(AnomalyRegisterDto.Priority);
            ws.Cells[1, 14].Value = nameof(AnomalyRegisterDto.Status);
            ws.Cells[1, 15].Value = nameof(AnomalyRegisterDto.CloseDate);

            var i = 1;
            foreach (var item in d.AnomalyRegisterDtos)
            {
                ws.Cells[i + 1, 1].Value = item.RecommendationNo;
                //ws.Cells[i + 1, 2].Value = item.PlatformName;
                ws.Cells[i + 1, 3].Value = item.Field;
                ws.Cells[i + 1, 4].Value = item.LastInspectionDate.HasValue
                    ? item.LastInspectionDate.Value.ToString("yyyy-MM-dd")
                    : "";
                ws.Cells[i + 1, 5].Value = item.LastInspectionYear;
                //ws.Cells[i + 1, 6].Value = item.EquipmentType;

                //ws.Cells[i + 1, 7].Value = item.ProcessComponent;
                //ws.Cells[i + 1, 8].Value = item.TagNumber;
                //ws.Cells[i + 1, 9].Value = item.EquipmentDescription;
                ws.Cells[i + 1, 10].Value = item.Findings;
                ws.Cells[i + 1, 11].Value = item.Recommendation;
                //ws.Cells[i + 1, 12].Value = item.ReportFileName;

                var priorityColor = Color.FromName(AnomalyPriority.GetColor(item.Priority));
                ws.Cells[i + 1, 13].Style.Fill.PatternType = ExcelFillStyle.Solid;
                ws.Cells[i + 1, 13].Style.Fill.BackgroundColor.SetColor(priorityColor);
                ws.Cells[i + 1, 13].Value = item.Priority;

                ws.Cells[i + 1, 14].Value = item.Status;
                ws.Cells[i + 1, 15].Value = item.CloseDate.HasValue ? item.CloseDate.Value.ToString("yyyy-MM-dd") : "";

                i++;
            }

            file = pkg.GetAsByteArray();
        }

        return new FileContentResult(file, "application/ms-excel")
        {
            FileDownloadName = "anomaly_summary.xlsx"
        };
    }


    // POST: AnomalyRegisters/Delete/5
    [HttpDelete]
    [ActionName("Delete")]
    //[ValidateAntiForgeryToken]
    [Authorize(Roles = RoleStatic.AdminSuperAdmin)]
    public IActionResult DeleteConfirmed(int id)
    {
        var anomalyRegister = _unitofwork.AnomalyRegisterRepository.GetById(id);
        if (anomalyRegister != null)
        {
            _unitofwork.AnomalyRegisterRepository.Delete(anomalyRegister);
            _unitofwork.Save();
            return RedirectToAction("Index"); //, new { platformid = anomalyRegister.PlatformId, isedit = true });
        }

        return NotFound("Delete fail, Anomaly Register not found.");
    }

    private bool AnomalyRegisterExists(int id)
    {
        return _unitofwork.AnomalyRegisterRepository.Get(e => e.ID == id).Any();
    }
}