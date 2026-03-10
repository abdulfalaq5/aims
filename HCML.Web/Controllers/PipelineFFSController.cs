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
using Aims.DataPersistence;
using Microsoft.EntityFrameworkCore;
using HCML.Pipeline.Models;




namespace HCML.Web.Controllers
{
    public class PipelineFFSController : BaseController
    {
        
        private readonly AimsDb _context; // ✅ tambahkan ini agar _context dikenali

        // ✅ Panggil constructor BaseController & simpan context
        public PipelineFFSController(AimsDb context, IUnitOfWork work, IMapper mapper)
            : base(work, mapper)
        {
            _context = context;
        }


        // 🔹 Index - tampilkan semua
        public IActionResult Index()
        {
            var ffsData = _context.Pipeline_FFS
                .AsNoTracking()
                .OrderByDescending(x => x.CreatedOn)
                .ToList();
                
            var pipelines = _unitofwork.PipelineRepository.GetData().ToList();


            var joined = (from ffs in ffsData
                        join comp in pipelines on ffs.PipelineId equals comp.PipelineId into gj
                        from comp in gj.DefaultIfEmpty()                // LEFT JOIN biar tidak error kalau ada null
                        select new                     
                        {
                            Id = ffs.Id,
                            PipelineId = ffs.PipelineId,
                            PipelineName = comp?.PipelineName ?? "-",
                            pit_int_conc = ffs.pit_int_conc,
                            eval_w_ori = ffs.eval_w_ori,
                            eval_w_mod = ffs.eval_w_mod,
                            eval2 = ffs.eval2,
                            CreatedOn = ffs.CreatedOn
                        }).ToList();


            // // 5️⃣ Kirim hasil join ke view
            ViewBag.Data = joined;
            return View();

        }

        // 🔹 Create form
        public IActionResult Create()
        {
            var pipelines = _unitofwork.PipelineRepository.GetData().ToList();
            ViewBag.Pipelines = new SelectList(pipelines, "PipelineId", "PipelineName");
            return View();
        }

        // 🔹 Simpan data baru
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create(HCML.Pipeline.Models.PipelineFFS model)
        {
            System.Diagnostics.Debug.WriteLine("🔥 MASUK ke Create POST (pakai ENTITY langsung)");

            if (!ModelState.IsValid)
            {
                foreach (var key in ModelState.Keys)
                {
                    var state = ModelState[key];
                    foreach (var error in state.Errors)
                    {
                        Console.WriteLine($"❌ ModelState error on {key}: {error.ErrorMessage}");
                    }
                }
            }


            try
            {
                model.CreatedOn = GetIndonesiaNow();
                model.CreatedBy ??= User?.Identity?.Name ?? "system";
                _context.Pipeline_FFS.Add(model);
                _context.SaveChanges();

                Console.WriteLine($"✅ Data FFS berhasil disimpan ID={model.Id}");
                TempData["Success"] = "Data FFS berhasil disimpan.";
                return RedirectToAction(nameof(Index));
            }
            catch (Exception ex)
            {
                Console.WriteLine($"❌ ERROR Create: {ex.Message}");
                ModelState.AddModelError("", "Gagal menyimpan data: " + ex.Message);
            }

            var pipelines = _context.Pipelines.ToList();
            ViewBag.Pipelines = new SelectList(pipelines, "PipelineId", "PipelineName", model.PipelineId);

            return View(model);
        }



        // // 🔹 Edit form
        // public IActionResult Edit(int id)
        // {
        //     var data = _context.Pipeline_FFS.Find(id);
        //     if (data == null) return NotFound();
        //     return View(data);
        // }

        // // 🔹 Simpan update
        // [HttpPost]
        // [ValidateAntiForgeryToken]
        // public IActionResult Edit(PipelineFFS model)
        // {
        //     if (ModelState.IsValid)
        //     {
        //         _context.Pipeline_FFS.Update(model);
        //         _context.SaveChanges();
        //         return RedirectToAction(nameof(Index));
        //     }

        //     return View(model);
        // }

        // 🔹 Detail data
        public IActionResult Details(int id)
        {
            // 1️⃣ Ambil data FFS
            var data = _context.Pipeline_FFS
                .AsNoTracking()
                .FirstOrDefault(x => x.Id == id);

            if (data == null)
                return NotFound();

            // 2️⃣ Ambil pipeline list dari repository (client side)
            var pipelines = _unitofwork.PipelineRepository
                .GetData()
                .ToDictionary(x => x.PipelineId);

            // 3️⃣ Manual join (tidak melalui EF)
            var comp = pipelines.ContainsKey(data.PipelineId)
                ? pipelines[data.PipelineId]
                : null;

            ViewBag.PipelineName = comp?.PipelineName ?? "-";

            // Reuse Create view so detail layout is identical to Create.
            var pipelineList = _unitofwork.PipelineRepository.GetData().ToList();
            ViewBag.Pipelines = new SelectList(pipelineList, "PipelineId", "PipelineName", data.PipelineId);
            ViewBag.IsDetail = true;

            // 4️⃣ kirim data utama ke Create view dalam mode readonly
            return View("Create", data);
        }


        // 🔹 Hapus data
        public IActionResult Delete(int id)
        {
            var data = _context.Pipeline_FFS.Find(id);
            if (data == null) return NotFound();
            return View(data);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public IActionResult DeleteConfirmed(int id)
        {
            var data = _context.Pipeline_FFS.Find(id);
            if (data != null)
            {
                _context.Pipeline_FFS.Remove(data);
                _context.SaveChanges();
            }
            return RedirectToAction(nameof(Index));
        }

        private static DateTime GetIndonesiaNow()
        {
            try
            {
                var tz = TimeZoneInfo.FindSystemTimeZoneById("Asia/Jakarta");
                return TimeZoneInfo.ConvertTimeFromUtc(DateTime.UtcNow, tz);
            }
            catch (TimeZoneNotFoundException)
            {
                var tz = TimeZoneInfo.FindSystemTimeZoneById("SE Asia Standard Time");
                return TimeZoneInfo.ConvertTimeFromUtc(DateTime.UtcNow, tz);
            }
        }
    }
}
