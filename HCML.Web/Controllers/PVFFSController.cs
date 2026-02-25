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
    public class PVFFSController : BaseController
    {
        
        private readonly AimsDb _context; // ✅ tambahkan ini agar _context dikenali

        // ✅ Panggil constructor BaseController & simpan context
        public PVFFSController(AimsDb context, IUnitOfWork work, IMapper mapper)
            : base(work, mapper)
        {
            _context = context;
        }


        // 🔹 Index - tampilkan semua
        public IActionResult Index()
        {
            // 1️⃣ Ambil data FFS
            var ffsData = _context.PV_FFS
                .AsNoTracking()
                .OrderByDescending(x => x.CreatedOn)
                .ToList();

            // 2️⃣ Kategori komponen
            string[] categories =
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

            // 3️⃣ Ambil data komponen
            var components = _unitofwork.MechanicalStaticRepository
                .GetIndexDataCategory(categories)
                .ToList();

            // 4️⃣ Join berdasarkan ComponentIds = StaticComponentID
            var joined = (from ffs in ffsData
                        join comp in components on ffs.ComponentIds equals comp.StaticComponentID into gj
                        from comp in gj.DefaultIfEmpty()                // LEFT JOIN biar tidak error kalau ada null
                        select new                     
                        {
                            ID = ffs.ID,
                            ComponentIds = ffs.ComponentIds,
                            ComponentName = comp?.PipingTagNo ?? "-",
                            lvl1asses = ffs.lvl1asses,
                            lvl2asses = ffs.lvl2asses,
                            CreatedOn = ffs.CreatedOn
                        }).ToList();


            // // 5️⃣ Kirim hasil join ke view
            ViewBag.Data = joined;
            return View();
        }

        // // 🔹 Create form
        public IActionResult Create()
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


        // // 🔹 Simpan data baru
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create(HCML.Pipeline.Models.PVFFS model)
        {
            Console.WriteLine("🔥 MASUK ke Create POST (pakai ENTITY langsung)");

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


            if (ModelState.IsValid)
            {
                try
                {
                    model.CreatedOn = DateTime.Now;
                    _context.PV_FFS.Add(model);
                    _context.SaveChanges();


                    Console.WriteLine($"✅ Data FFS berhasil disimpan ID={model.ID}");
                    TempData["Success"] = "Data FFS berhasil disimpan.";

                    return RedirectToAction(nameof(Index));
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"❌ ERROR Create: {ex.Message}");
                    ModelState.AddModelError("", "Gagal menyimpan data: " + ex.Message);
                }
            }
            else
            {
               Console.WriteLine("⚠️ ModelState invalid");
            }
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
            // Ambil data PVFFS
            var data = _context.PV_FFS
                .FirstOrDefault(x => x.ID == id);

            if (data == null)
                return NotFound();

            // 🔥 Ambil kategori sama seperti index
            string[] categories =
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

            // 🔥 Ambil data komponen sama seperti index (PASTI MATCH)
            var components = _unitofwork.MechanicalStaticRepository
                .GetIndexDataCategory(categories)
                .ToList();

            // 🔥 Join untuk ambil TAG NUMBER
            var comp = components
                .FirstOrDefault(x => x.StaticComponentID == data.ComponentIds);

            // Isi TagNumber ke model NON-MAPPED
            data.TagNumber = comp?.PipingTagNo ?? "-";

            return View(data);
        }


        // 🔹 Hapus data
        public IActionResult Delete(int ID)
        {
            var data = _context.PV_FFS.Find(ID);
            if (data == null) return NotFound();
            return View(data);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public IActionResult DeleteConfirmed(int ID)
        {
            var data = _context.PV_FFS.Find(ID);
            if (data != null)
            {
                _context.PV_FFS.Remove(data);
                _context.SaveChanges();
            }
            return RedirectToAction(nameof(Index));
        }
    }
}
