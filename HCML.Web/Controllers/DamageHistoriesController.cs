using Aims.Application.Repositories;
using AutoMapper;
using HCML.Pipeline.ViewModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace HCML.Web.Controllers;

public class DamageHistoriesController : BaseController
{
    public DamageHistoriesController(IUnitOfWork work, IMapper mapper) : base(work, mapper)
    {
    }

    // GET: DamageHistories
    public IActionResult Index()
    {
        return View(_unitofwork.DamageHistoryRepository.Get().ToList());
    }

    // GET: DamageHistories/Details/5
    public async Task<IActionResult> Details(int? id)
    {
        if (id == null) return NotFound();

        var damageHistory = await _unitofwork.DamageHistoryRepository.GetByIdAsync(id.Value);

        if (damageHistory == null) return NotFound();

        return View(damageHistory);
    }

    // GET: DamageHistories/Create
    public IActionResult Create(int pipelineSectionID)
    {
        var data = new DamageHistoryViewModel { PipelineSectionID = pipelineSectionID };
        return View(data);
    }

    // POST: DamageHistories/Create
    // To protect from overposting attacks, enable the specific properties you want to bind to, for 
    // more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Create(
        [Bind("DamageHistoryID,PipelineSectionID,KP,Dent,DentDiameter")] DamageHistoryViewModel damageHistory)
    {
        if (ModelState.IsValid)
        {
            _unitofwork.DamageHistoryRepository.Create(damageHistory);
            return Ok(new { status = true });
        }

        return View(damageHistory);
    }

    // GET: DamageHistories/Edit/5
    public IActionResult Edit(int? id)
    {
        if (id == null) return NotFound();

        var damageHistoryViewModel =
            _unitofwork.DamageHistoryRepository.GetData(id.Value); // new DamageHistoryViewModel();
        if (damageHistoryViewModel == null) return NotFound();
        return View(damageHistoryViewModel);
    }

    public IActionResult GetData(int sectionId)
    {
        var data = _unitofwork.DamageHistoryRepository.Get(d => d.PipelineSection.PipelineSectionID == sectionId);
        return Ok(data);
    }

    // POST: DamageHistories/Edit/5
    // To protect from overposting attacks, enable the specific properties you want to bind to, for 
    // more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Edit(int id,
        [Bind("DamageHistoryID,PipelineSectionID,KP,Dent,DentDiameter")] DamageHistoryViewModel damageHistory)
    {
        if (id != damageHistory.DamageHistoryID) return NotFound();

        if (ModelState.IsValid)
        {
            try
            {
                var res = _unitofwork.DamageHistoryRepository.Update(damageHistory);
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!DamageHistoryExists(damageHistory.DamageHistoryID))
                    return NotFound();
                throw;
            }

            //return RedirectToAction(nameof(Index));
            return Ok(new { status = true });
        }

        return View(damageHistory);
    }

    // GET: DamageHistories/Delete/5
    public async Task<IActionResult> Delete(int? id)
    {
        if (id == null) return NotFound();

        var damageHistory = await _unitofwork.DamageHistoryRepository.GetByIdAsync(id.Value);
        //  await _context.Pipeline_DamageHistories
        //     .FirstOrDefaultAsync(m => m.DamageHistoryID == id);
        if (damageHistory == null) return NotFound();

        return View(damageHistory);
    }

    [HttpDelete]
    public IActionResult Remove(int id)
    {
        //DeleteConfirmed(id);
        _unitofwork.DamageHistoryRepository.Delete(id);
        _unitofwork.Save();
        return Ok();
    }

    // POST: DamageHistories/Delete/5
    [HttpPost]
    [ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var damageHistory = await _unitofwork.DamageHistoryRepository.GetByIdAsync(id);
        _unitofwork.DamageHistoryRepository.Delete(damageHistory);
        await _unitofwork.SaveAsync();

        // await _context.Pipeline_DamageHistories.FindAsync(id);
        // _context.Pipeline_DamageHistories.Remove(damageHistory);
        // await _context.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }

    private bool DamageHistoryExists(int id)
    {
        return _unitofwork.DamageHistoryRepository.Get(d => d.DamageHistoryID == id).Any();
    }
}