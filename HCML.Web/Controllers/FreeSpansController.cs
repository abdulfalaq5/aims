using Aims.Application.Repositories;
using AutoMapper;
using HCML.Pipeline.ViewModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace HCML.Web.Controllers;

public class FreeSpansController : BaseController
{
    public FreeSpansController(IUnitOfWork work, IMapper mapper) : base(work, mapper)
    {
    }

    // GET: FreeSpans
    public IActionResult Index()
    {
        return View(_unitofwork.FreeSpanRepository.Get().ToList());
    }

    public IActionResult GetData(int sectionId)
    {
        var data = _unitofwork.FreeSpanRepository.GetData(sectionId);
        return Ok(data);
    }

    // GET: FreeSpans/Details/5
    public async Task<IActionResult> Details(int? id)
    {
        if (id == null) return NotFound();

        var freeSpan = await _unitofwork.FreeSpanRepository.GetByIdAsync(id.Value);

        if (freeSpan == null) return NotFound();

        return View(freeSpan);
    }

    // GET: FreeSpans/Create
    public IActionResult Create(int pipelineSectionID)
    {
        var vm = new FreeSpanViewModel { PipelineSectionID = pipelineSectionID };
        return View(vm);
    }

    // POST: FreeSpans/Create
    // To protect from overposting attacks, enable the specific properties you want to bind to, for
    // more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Create(
        [Bind("FreeSpanID,PipelineSectionID,KP,SpanLength,AllowableSpan")] FreeSpanViewModel freeSpan)
    {
        if (ModelState.IsValid)
        {
            //_context.Add(freeSpan);
            //await _context.SaveChangesAsync();
            var res = _unitofwork.FreeSpanRepository.Create(freeSpan);
            if (res > 0)
                return Ok(new { status = true });
            //return RedirectToAction(nameof(Index));
        }

        return View(freeSpan);
    }

    // GET: FreeSpans/Edit/5
    public IActionResult Edit(int? id)
    {
        if (id == null) return NotFound();


        var freeSpan = _unitofwork.FreeSpanRepository.GetDataById(id.Value);

        if (freeSpan == null) return NotFound();
        return View(freeSpan);
    }

    // POST: FreeSpans/Edit/5
    // To protect from overposting attacks, enable the specific properties you want to bind to, for
    // more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Edit(int id,
        [Bind("FreeSpanID,PipelineSectionID,KP,SpanLength,AllowableSpan")] FreeSpanViewModel freeSpan)
    {
        if (id != freeSpan.FreeSpanID) return NotFound();

        if (ModelState.IsValid)
        {
            try
            {
                var res = _unitofwork.FreeSpanRepository.Update(id, freeSpan);

                //_context.Update(freeSpan);
                //await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!FreeSpanExists(freeSpan.FreeSpanID))
                    return NotFound();
                throw;
            }

            return Ok(new { status = true });

            //return RedirectToAction(nameof(Index));
        }

        return View(freeSpan);
    }

    // GET: FreeSpans/Delete/5
    public async Task<IActionResult> Delete(int? id)
    {
        if (id == null) return NotFound();

        var freeSpan = await _unitofwork.FreeSpanRepository.GetByIdAsync(id.Value);
        // await _context.Pipeline_FreeSpans
        //     .FirstOrDefaultAsync(m => m.FreeSpanID == id);
        if (freeSpan == null) return NotFound();

        return View(freeSpan);
    }

    [HttpDelete]
    public IActionResult Remove(int id)
    {
        //DeleteConfirmed(id);
        _unitofwork.FreeSpanRepository.Delete(id);
        _unitofwork.Save();
        return Ok();
    }

    // POST: FreeSpans/Delete/5
    [HttpPost]
    [ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var freeSpan = await _unitofwork.FreeSpanRepository.GetByIdAsync(id);
        _unitofwork.FreeSpanRepository.Delete(freeSpan);
        await _unitofwork.SaveAsync();
        //  await _context.Pipeline_FreeSpans.FindAsync(id);
        // _context.Pipeline_FreeSpans.Remove(freeSpan);
        // await _context.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }

    private bool FreeSpanExists(int id)
    {
        return _unitofwork.FreeSpanRepository.Get(d => d.FreeSpanID == id).Any();
        //_context.Pipeline_FreeSpans.Any(e => e.FreeSpanID == id);
    }
}