using Aims.Application.Repositories;
using Aims.Application.Services.Contracts;
using Aims.DataPersistence;
using AutoMapper;
using HCML.Mechanical.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace HCML.Web.Controllers;

public class RcmAssetMaintenanceTasksController : BaseController
{
    private readonly AimsDb _context;
    private readonly IRCMAssetTaskRepository _repository;

    public RcmAssetMaintenanceTasksController(AimsDb context, IRCMAssetTaskRepository repository, IUnitOfWork work,
        IMapper mapper) : base(work, mapper)
    {
        _context = context;
        _repository = repository;
    }

    public IActionResult GetData(int rcmassetid)
    {
        var data = _repository.GetMaintenanceTasks(rcmassetid);
        return Ok(data);
    }

    // GET: RcmAssetMaintenanceTasks
    public async Task<IActionResult> Index()
    {
        var aIMSDB = _context.RCMAssetMaintenanceTasks.Include(r => r.RCMAsset);
        return View(await aIMSDB.ToListAsync());
    }

    private void setViewBags()
    {
        var intervals = _unitofwork.RcmMaintenanceTaskListRepository.Get().OrderBy(x => x.IntervalReliabilityBased)
            .Select(x => x.IntervalReliabilityBased).Distinct().ToList();
        ViewBag.Intervals = new SelectList(intervals);
    }

    // GET: RcmAssetMaintenanceTasks/Details/5
    public async Task<IActionResult> Details(int? id)
    {
        if (id == null) return NotFound();

        var rCMAssetMaintenanceTask = await _context.RCMAssetMaintenanceTasks
            .Include(r => r.RCMAsset)
            .FirstOrDefaultAsync(m => m.ID == id);
        if (rCMAssetMaintenanceTask == null) return NotFound();

        return View(rCMAssetMaintenanceTask);
    }

    // GET: RcmAssetMaintenanceTasks/Create
    public IActionResult Create()
    {
        ViewData["RCMAssetID"] = new SelectList(_context.Set<RCMAsset>(), "ID", "ID");
        return View();
    }

    // POST: RcmAssetMaintenanceTasks/Create
    // To protect from overposting attacks, enable the specific properties you want to bind to, for 
    // more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(
        [Bind("ID,RCMAssetID,PMTask,IntervalReliabilityBased,Code,EquiptmentType")]
        RCMAssetMaintenanceTask rCMAssetMaintenanceTask)
    {
        if (ModelState.IsValid)
        {
            _context.Add(rCMAssetMaintenanceTask);
            await _context.SaveChangesAsync();
            return Ok(new { status = true });

            // return RedirectToAction(nameof(Index));
        }

        ViewData["RCMAssetID"] =
            new SelectList(_context.Set<RCMAsset>(), "ID", "ID", rCMAssetMaintenanceTask.RCMAssetID);
        return View(rCMAssetMaintenanceTask);
    }

    // GET: RcmAssetMaintenanceTasks/Edit/5
    public async Task<IActionResult> Edit(int? id)
    {
        if (id == null) return NotFound();

        var rCMAssetMaintenanceTask = await _context.RCMAssetMaintenanceTasks.FindAsync(id);
        if (rCMAssetMaintenanceTask == null) return NotFound();
        ViewData["RCMAssetID"] =
            new SelectList(_context.Set<RCMAsset>(), "ID", "ID", rCMAssetMaintenanceTask.RCMAssetID);
        setViewBags();
        return View(rCMAssetMaintenanceTask);
    }

    // POST: RcmAssetMaintenanceTasks/Edit/5
    // To protect from overposting attacks, enable the specific properties you want to bind to, for 
    // more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id,
        [Bind("ID,RCMAssetID,PMTask,IntervalReliabilityBased,Code,EquiptmentType")]
        RCMAssetMaintenanceTask rCMAssetMaintenanceTask)
    {
        if (id != rCMAssetMaintenanceTask.ID) return NotFound();

        if (ModelState.IsValid)
        {
            try
            {
                _context.Update(rCMAssetMaintenanceTask);
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!RCMAssetMaintenanceTaskExists(rCMAssetMaintenanceTask.ID))
                    return NotFound();
                throw;
            }

            return Ok(new { status = true });
            // return RedirectToAction(nameof(Index));
        }

        ViewData["RCMAssetID"] =
            new SelectList(_context.Set<RCMAsset>(), "ID", "ID", rCMAssetMaintenanceTask.RCMAssetID);
        return View(rCMAssetMaintenanceTask);
    }

    // GET: RcmAssetMaintenanceTasks/Delete/5
    public async Task<IActionResult> Delete(int? id)
    {
        if (id == null) return NotFound();

        var rCMAssetMaintenanceTask = await _context.RCMAssetMaintenanceTasks
            .Include(r => r.RCMAsset)
            .FirstOrDefaultAsync(m => m.ID == id);
        if (rCMAssetMaintenanceTask == null) return NotFound();

        return View(rCMAssetMaintenanceTask);
    }

    // POST: RcmAssetMaintenanceTasks/Delete/5
    [HttpDelete]
    [ActionName("Delete")]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var rCMAssetMaintenanceTask = await _context.RCMAssetMaintenanceTasks.FindAsync(id);
        _context.RCMAssetMaintenanceTasks.Remove(rCMAssetMaintenanceTask);
        await _context.SaveChangesAsync();
        // return RedirectToAction(nameof(Index));
        return Ok(new { status = true });
    }

    private bool RCMAssetMaintenanceTaskExists(int id)
    {
        return _context.RCMAssetMaintenanceTasks.Any(e => e.ID == id);
    }
}