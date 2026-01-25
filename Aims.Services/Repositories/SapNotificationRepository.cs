using System.Collections;
using AutoMapper;
using HCML.Data.Models;
using HCML.Data.Repositories.Platforms;
using HCML.Data.ViewModels;
using HCML.Structure.ViewModels;
using Serilog;
using System.Globalization;
using Aims.Application.Repositories.Platforms;
using Aims.Application.Services.Contracts;
using Aims.DataPersistence;
using System.Security.Cryptography;
using Aims.Application.Repositories.MechanicalStatics;
using Microsoft.EntityFrameworkCore.Internal;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Primitives;
using WorkPackStatus = HCML.Data.ViewModels.WorkPackStatus;

namespace Aims.Application.Repositories
{
    public sealed class SapNotificationRepository : GenericRepository<SapNotification>
    {
        private readonly WorkPackRepository WorkPack;
        private readonly ILogger _logger;
        private readonly AssetIntegrityRepository AssetIntegrity;
        private readonly IAnomalyRegisterRepository AnomalyRegister;
        private readonly IEquipmentRepository Equipment;
        // private  IServiceProvider _serviceProvider; // Unused field - removed to fix warning CS0169

        public SapNotificationRepository(AimsDb dbcontext, IMapper mapper, 
            WorkPackRepository workpack, AssetIntegrityRepository assetIntegrity,
            IAnomalyRegisterRepository anomalyRegister, IEquipmentRepository equipment) : base(dbcontext, mapper)
        {
            WorkPack = workpack;
            AssetIntegrity = assetIntegrity;
            AnomalyRegister = anomalyRegister;
            Equipment=equipment;
            _logger = Log.ForContext<SapNotificationRepository>();
        }
        
        public async Task AddOrUpdateAssetIntegrity(Dictionary<string, IEnumerable<SapNotification>> notifications, IServiceScope scope )
        {
            foreach (var f in notifications)
            {
                _logger.Debug($"Creating SAP Notification for file: {f.Key}.");
                var wps = f.Value.GroupBy(
                    p => p.ORDER_SYS_STATUS,
                    p => p,
                    (key, g) => new GroupedSapNotification(key, g.ToList()));// { ORDER_STATUS = key, WorkPackNumbers = g.ToList() });
                foreach (var w in wps)
                //Parallel.ForEach(wps, async w =>
                {
                ParseAnomalyRegister(w.WorkPackNumbers);

                    var workpacks = WorkPack.WPNumber(w.WorkPackNumbers.Select(x => x.ORDER_NUMBER).ToArray());
                    foreach (var r in workpacks)
                    {
                        string workpacknumber = r.WpNumber;

                        AssetIntegrityStatusViewModel? res = WorkPack.GetIntegrityStatus(r);
                        if (res == null)
                        {
                            _logger.Warning($"GetIntegrityStatus returned null for WorkPack {r.WpNumber}");
                            continue;
                        }
                        var woNumber =
                            w.WorkPackNumbers.FirstOrDefault(x => x.WORKPACK_NO == workpacknumber); //.ORDER_NUMBER;
                        if (woNumber != null)
                        {
                            res.WorkOrderNumber = woNumber.ORDER_NUMBER;
                        }

                        if (w.ORDER_STATUS.Contains("TECO", StringComparison.OrdinalIgnoreCase))
                        {
                            DateTime start, finish;
                            if (!DateTime.TryParseExact(w.WorkPackNumbers
                                        .FirstOrDefault(x => x.WORKPACK_NO == r.WpNumber)
                                        ?.ORDER_START_DATE, "yyyyMMdd", CultureInfo.InvariantCulture,
                                    DateTimeStyles.None,
                                    out start))
                            {
                                start = DateTime.Now;
                                _logger.Debug(
                                    $"failed to parse ORDER_FINISH_DATE where WORKPACK_NO={r.WpNumber}. Set finish date to = {start}.");

                            }

                            if (!DateTime.TryParseExact(w.WorkPackNumbers
                                        .FirstOrDefault(x => x.WORKPACK_NO == r.WpNumber)?
                                        .ORDER_FINISH_DATE, "yyyyMMdd", CultureInfo.InvariantCulture,
                                    DateTimeStyles.None,
                                    out finish))
                            {
                                finish = DateTime.Now.AddDays(1);
                                _logger.Debug(
                                    $"failed to parse ORDER_FINISH_DATE where WORKPACK_NO={r.WpNumber}. Set finish date to = {finish}.");
                            }


                            await CheckIntegrityDataRow(r, res);

                            int closedStatus = await AssetIntegrity.CloseIntegrityStatus(workpacknumber, start, finish);
                            _logger.Debug($"Closed {closedStatus} Asset Integrity Status.");
                        }
                        else if (w.ORDER_STATUS.Contains("CNF", StringComparison.OrdinalIgnoreCase) ||
                                 w.ORDER_STATUS.Contains("PCNF", StringComparison.OrdinalIgnoreCase))
                        {
                            await CheckIntegrityDataRow(r, res);

                            AssetIntegrity.UpdateStatus(AssetIntegrityStatuses.InProgress, res.ID);
                        }
                        else if (w.ORDER_STATUS.Contains("CRTD", StringComparison.OrdinalIgnoreCase) ||
                                 w.ORDER_STATUS.Contains("REL", StringComparison.OrdinalIgnoreCase)
                                )
                        {
                            await CheckIntegrityDataRow(r, res);
                            AssetIntegrity.UpdateStatus(AssetIntegrityStatuses.Open, res.ID);

                        }
                        else
                        {
                            _logger.Debug(
                                $"Notification {r.WpNumber} for {r.Equipment} doesn't have WORKPACK NUMBER.\nFailed to update Asset Integrity Status.");
                        }



                    }

                    if (!workpacks.Any())
                    {
                        _logger.Debug($"workpacks count = 0 !!!!");

                        List<WorkPackViewModel> list = new List<WorkPackViewModel>();
                        var equipments = Equipment.Get().ToList();

                        var wpsa = (from wp in f.Value
                            join eq in equipments on wp.FUNCTIONAL_LOCATION equals eq.FuncLoc
                            select new WorkPackViewModel
                            {
                                CreatedBy = "system import",
                                CreatedOn = DateTime.Now,
                                EquipmentId = eq.ID,
                                StartDate = ParseDateWithDefault(wp.ORDER_START_DATE, wp.ORDER_START_TIME),
                                TargetDate =
                                    ParseDateWithDefault(wp.ORDER_FINISH_DATE,
                                        "235900"), // DateTime.ParseExact($"{wp.ORDER_FINISH_DATE}", "yyyyMMdd", CultureInfo.InvariantCulture)
                                AssetType = eq.ObjectType,
                                WpNumber = wp.ORDER_NUMBER,
                                Status = orderStatus(wp.ORDER_USR_STATUS)
                            }).ToList<WorkPackViewModel>();
                        int res = await WorkPack.Create(wpsa.ToArray());
                        _logger.Debug($"created {res} workpacks!");
                    }

                    await Context.SaveChangesAsync();
                
                    
                    static DateTime ParseDateWithDefault(string orderDate, string orderTime)
                    {
                        if( DateTime.TryParseExact($"{orderDate} {orderTime}", "yyyyMMdd HHmmss", 
                               CultureInfo.InvariantCulture, DateTimeStyles.None, out DateTime res))
                        {
                            return res;
                        }
                        else
                            return DateTime.Now;
                    }
                
                }

            }

            
        }
        
          public void ParseAnomalyRegister(List<SapNotification> sapNotifications)
        {
            foreach (var item in sapNotifications)
            {
                //string[] remarks = item.NOTIF_LONGTXT.Split('#');
                string remarks = item.NOTIF_LONGTXT;
                if (remarks.Length > 1)
                {
                    var equipment = Equipment.Get(x => x.SAPNumber == item.EQUIPMENT.TrimStart('0')).FirstOrDefault();
                    if (equipment != null)
                    {
                        if (!AnomalyRegister.Get(x => x.RecommendationNo == item.NOTIF_NUMBER).Any())
                        {
                            int max = remarks.Length;
                            if (remarks.Length > 500)
                                max = 499;
                            DateTime inspectiondate;
                            if (!DateTime.TryParseExact(item.ORDER_FINISH_DATE, "yyyyMMdd", CultureInfo.InvariantCulture, DateTimeStyles.None, out inspectiondate))
                            {
                                inspectiondate = DateTime.Now;

                            }
                            var anomaly = new AnomalyRegisterDto()
                            {
                                Findings = remarks.Substring(0, max),
                                EquipmentId = equipment.ID,
                                LastInspectionDate = inspectiondate,
                                LastInspectionYear = inspectiondate.Year,
                                Funcloc = equipment.FuncLoc,
                                RecommendationNo = item.NOTIF_NUMBER,
                                Status = AnomalyRegisterStatus.Open.ToString(),
                                CreatedOn = DateTime.Now,
                                CreatedBy = "system"
                            };
                            AnomalyRegister.Create(anomaly);
                        }

                    }

                }
            }
        }
            private string orderStatus(string wpstatus)
            {/*
              Kolom ORDER_SYS_STATUS ini nanti bisa isinya
                CRTD - initially created
                REL - in process
                CNF - confirmed (sudah dikonfirmasi pekerjaan selesai oleh orang lapangan)
                TECO - Technically complete (Order sudah selesai secara pekerjaan lapangan + sudah ditutup di sistem)
              */
                string res= WorkPackStatus.Scheduled;
                if (wpstatus.Contains("TECO", StringComparison.OrdinalIgnoreCase))
                {
                    res=WorkPackStatus.Closed;
                }
                else if (wpstatus.Contains("CNF", StringComparison.OrdinalIgnoreCase) ||
                         wpstatus.Contains("PCNF", StringComparison.OrdinalIgnoreCase))
                {
                    res = WorkPackStatus.Scheduled;

                }
                else if (wpstatus.Contains("CRTD", StringComparison.OrdinalIgnoreCase) ||
                         wpstatus.Contains("REL", StringComparison.OrdinalIgnoreCase)
                        )
                {
                    res = WorkPackStatus.Scheduled;
                }

                return res;
            }

            private Task CheckIntegrityDataRow(WorkPackViewModel r, AssetIntegrityStatusViewModel? res)
            {
                if (res == null)
                {
                    _logger.Warning($"CheckIntegrityDataRow called with null res for WorkPack {r.ID}");
                    return Task.CompletedTask;
                }
                var d = AssetIntegrity.Get(x => x.WorkPackId == r.ID).FirstOrDefault();
                if (d == null)
                {
                    var created =  AssetIntegrity.Create(res);
                    res.ID = int.Parse(created.Item2.ToString());
                }
                else
                    res.ID = d.ID;
                return Task.CompletedTask;
            }

        
    }
    record GroupedSapNotification(string ORDER_STATUS, List<SapNotification> WorkPackNumbers);
    
}

