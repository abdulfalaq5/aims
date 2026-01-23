using Aims.Application.Repositories;
using AutoMapper;
using HCML.Data.Models;
using HCML.Web.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Globalization;
using Microsoft.AspNetCore.Http;
using CsvHelper;
using CsvHelper.Configuration;
using Serilog;
using ILogger = Serilog.ILogger;
using Microsoft.Extensions.DependencyInjection;
using System.Text;

namespace HCML.Web.Controllers;

public class ReliabilityStatusController : BaseController
{
    private readonly IServiceProvider _serviceProvider;
    private readonly ILogger _logger;

    public ReliabilityStatusController(
        IUnitOfWork unitOfWork, 
        IMapper mapper, 
        IHttpContextAccessor httpContextAccessor,
        IServiceProvider serviceProvider) 
        : base(unitOfWork, mapper, httpContextAccessor)
    {
        _serviceProvider = serviceProvider;
        _logger = Log.ForContext<ReliabilityStatusController>();
    }

    public IActionResult Index()
    {
        return View();
    }

    public IActionResult UserGuideline()
    {
        return View();
    }

    [HttpPost]
    public IActionResult GetWorkOrders(
        string? assetCategory,
        string? workCenter,
        string? pmCmType,
        string? status,
        string? priority,
        string? startDate,
        string? endDate,
        string? keyword,
        string? assetType)
    {
        try
        {
        var request = MapDataTableRequest();
        
            // Query dari SapNotifications (format CSV V2 & lama)
            IQueryable<SapNotification> query;
            try
            {
                var allNotifications = _unitofwork.SapNotification.Get();
                query = allNotifications.AsQueryable();
            }
            catch (Exception ex)
            {
                _logger.Warning(ex, "Tabel SapNotifications belum ada atau error, mengembalikan data kosong");
                // Return empty result jika tabel belum ada
                var emptyResult = new DataTableResponse<WorkOrderViewModel>
                {
                    Draw = request.Draw,
                    RecordsTotal = 0,
                    RecordsFiltered = 0,
                    Data = new List<WorkOrderViewModel>()
                };
                return Ok(emptyResult);
            }

        // Apply filters
        if (!string.IsNullOrEmpty(assetCategory))
        {
            // Filter berdasarkan asset category (Mech, Elect, Inst) dari MnWkCtr atau ASSET_CLASS
            var assetCategoryLower = assetCategory.ToLower();
            query = query.Where(x => 
                (x.MnWkCtr != null && (
                    (assetCategoryLower == "mech" && (x.MnWkCtr.ToLower().Contains("mech") || x.MnWkCtr.ToLower().Contains("mechanical"))) ||
                    (assetCategoryLower == "elect" && (x.MnWkCtr.ToLower().Contains("elec") || x.MnWkCtr.ToLower().Contains("electrical"))) ||
                    (assetCategoryLower == "inst" && (x.MnWkCtr.ToLower().Contains("inst") || x.MnWkCtr.ToLower().Contains("instrument")))
                )) ||
                (x.ASSET_CLASS != null && (
                    (assetCategoryLower == "mech" && x.ASSET_CLASS.ToLower().Contains("mech")) ||
                    (assetCategoryLower == "elect" && x.ASSET_CLASS.ToLower().Contains("elec")) ||
                    (assetCategoryLower == "inst" && x.ASSET_CLASS.ToLower().Contains("inst"))
                ))
            );
        }

        if (!string.IsNullOrEmpty(workCenter))
        {
            // Filter berdasarkan work center dari MnWkCtr atau extract dari FUNCTIONAL_LOCATION
            var workCenterLower = workCenter.ToLower();
            var allDataForWorkCenter = query.ToList();
            allDataForWorkCenter = allDataForWorkCenter.Where(x => 
                (x.MnWkCtr != null && x.MnWkCtr.ToLower().Contains(workCenterLower)) ||
                (!string.IsNullOrEmpty(x.FUNCTIONAL_LOCATION) && ExtractWorkCenter(x.FUNCTIONAL_LOCATION).ToLower() == workCenterLower)
            ).ToList();
            query = allDataForWorkCenter.AsQueryable();
        }

        if (!string.IsNullOrEmpty(pmCmType))
        {
            // Filter PM/CM berdasarkan kombinasi Type dan MAT
            if (pmCmType == "PM")
            {
                // PM: Type = HM02 dan MAT = H03, H04, H05, H06, atau H07
                // Gunakan property database yang sebenarnya, bukan NotMapped
                query = query.Where(x => 
                    (x.Type != null && x.MAT != null &&
                    x.Type.ToUpper().Trim() == "HM02" &&
                    (x.MAT.ToUpper().Trim() == "H03" || x.MAT.ToUpper().Trim() == "H04" || 
                     x.MAT.ToUpper().Trim() == "H05" || x.MAT.ToUpper().Trim() == "H06" || 
                     x.MAT.ToUpper().Trim() == "H07")) ||
                    // Fallback ke ORDER_TYPE jika Type kosong
                    (string.IsNullOrEmpty(x.Type) && x.ORDER_TYPE != null && x.MAT != null &&
                    x.ORDER_TYPE.ToUpper().Trim() == "HM02" &&
                    (x.MAT.ToUpper().Trim() == "H03" || x.MAT.ToUpper().Trim() == "H04" || 
                     x.MAT.ToUpper().Trim() == "H05" || x.MAT.ToUpper().Trim() == "H06" || 
                     x.MAT.ToUpper().Trim() == "H07"))
                );
            }
            else if (pmCmType == "CM")
            {
                // CM: Type = HM01 dan MAT = H01, H02, H03, atau H05
                query = query.Where(x => 
                    (x.Type != null && x.MAT != null &&
                    x.Type.ToUpper().Trim() == "HM01" &&
                    (x.MAT.ToUpper().Trim() == "H01" || x.MAT.ToUpper().Trim() == "H02" || 
                     x.MAT.ToUpper().Trim() == "H03" || x.MAT.ToUpper().Trim() == "H05")) ||
                    // Fallback ke ORDER_TYPE jika Type kosong
                    (string.IsNullOrEmpty(x.Type) && x.ORDER_TYPE != null && x.MAT != null &&
                    x.ORDER_TYPE.ToUpper().Trim() == "HM01" &&
                    (x.MAT.ToUpper().Trim() == "H01" || x.MAT.ToUpper().Trim() == "H02" || 
                     x.MAT.ToUpper().Trim() == "H03" || x.MAT.ToUpper().Trim() == "H05"))
                );
            }
        }

        if (!string.IsNullOrEmpty(status))
        {
            query = query.Where(x => x.NOTIF_SYSTEM_STATUS != null && x.NOTIF_SYSTEM_STATUS.Contains(status) ||
                                     x.ORDER_SYS_STATUS != null && x.ORDER_SYS_STATUS.Contains(status));
        }

        // Filter berdasarkan Asset Type (BD, MBH, MDA) dari FunctionalLocation
        if (!string.IsNullOrEmpty(assetType))
        {
            var assetTypeLower = assetType.ToLower();
            query = query.Where(x => 
                (x.FUNCTIONAL_LOCATION != null && x.FUNCTIONAL_LOCATION.ToLower().Contains(assetTypeLower))
            );
        }

        DateTime? startDateParsed = null;
        DateTime? endDateParsed = null;
        
        if (!string.IsNullOrEmpty(startDate) && DateTime.TryParse(startDate, out var start))
        {
            startDateParsed = start;
        }

        if (!string.IsNullOrEmpty(endDate) && DateTime.TryParse(endDate, out var end))
        {
            endDateParsed = end;
        }

        // Search - use keyword parameter if provided, otherwise use DataTable search value
        var searchValue = !string.IsNullOrEmpty(keyword) ? keyword : request.SearchValue;
        if (!string.IsNullOrEmpty(searchValue))
        {
            var searchLower = searchValue.ToLower();
            // Search across all columns - gunakan property database yang sebenarnya sebelum ToList()
            query = query.Where(x => 
                (x.OrderNo != null && x.OrderNo.ToLower().Contains(searchLower)) ||
                (x.ORDER_NUMBER != null && x.ORDER_NUMBER.ToLower().Contains(searchLower)) ||
                (x.Description != null && x.Description.ToLower().Contains(searchLower)) ||
                (x.NOTIF_DESCRIPTION != null && x.NOTIF_DESCRIPTION.ToLower().Contains(searchLower)) ||
                (x.ORDER_DESCRIPTION != null && x.ORDER_DESCRIPTION.ToLower().Contains(searchLower)) ||
                (x.FUNCTIONAL_LOCATION != null && x.FUNCTIONAL_LOCATION.ToLower().Contains(searchLower)) ||
                (x.FUNCTLOC_DESCRP != null && x.FUNCTLOC_DESCRP.ToLower().Contains(searchLower)) ||
                (x.MnWkCtr != null && x.MnWkCtr.ToLower().Contains(searchLower)) ||
                (x.Priority != null && x.Priority.ToLower().Contains(searchLower)) ||
                (x.Type != null && x.Type.ToLower().Contains(searchLower)) ||
                (x.ORDER_TYPE != null && x.ORDER_TYPE.ToLower().Contains(searchLower)) ||
                (x.EnteredBy != null && x.EnteredBy.ToLower().Contains(searchLower)) ||
                (x.NOTIF_SYSTEM_STATUS != null && x.NOTIF_SYSTEM_STATUS.ToLower().Contains(searchLower)) ||
                (x.ORDER_SYS_STATUS != null && x.ORDER_SYS_STATUS.ToLower().Contains(searchLower)) ||
                (x.NOTIF_USER_STATUS != null && x.NOTIF_USER_STATUS.ToLower().Contains(searchLower)) ||
                (x.ORDER_USR_STATUS != null && x.ORDER_USR_STATUS.ToLower().Contains(searchLower)) ||
                (x.ActStart != null && x.ActStart.ToLower().Contains(searchLower)) ||
                (x.ORDER_ACT_STRT_DATE != null && x.ORDER_ACT_STRT_DATE.ToLower().Contains(searchLower)) ||
                (x.ActualEnd != null && x.ActualEnd.ToLower().Contains(searchLower)) ||
                (x.ORDER_ACT_FIN_DATE != null && x.ORDER_ACT_FIN_DATE.ToLower().Contains(searchLower)) ||
                (x.EQUIPMENT != null && x.EQUIPMENT.ToLower().Contains(searchLower)) ||
                (x.FAILURE_MODE != null && x.FAILURE_MODE.ToLower().Contains(searchLower)) ||
                (x.FAILURE_MODE_DESC != null && x.FAILURE_MODE_DESC.ToLower().Contains(searchLower)) ||
                (x.FAILURE_DETAIL != null && x.FAILURE_DETAIL.ToLower().Contains(searchLower)) ||
                (x.FAILURE_DETAIL_DESC != null && x.FAILURE_DETAIL_DESC.ToLower().Contains(searchLower)) ||
                (x.FAILURE_CAUSE != null && x.FAILURE_CAUSE.ToLower().Contains(searchLower)) ||
                (x.FAILURE_CAUSE_DESC != null && x.FAILURE_CAUSE_DESC.ToLower().Contains(searchLower)) ||
                (x.ASSET_CLASS != null && x.ASSET_CLASS.ToLower().Contains(searchLower)) ||
                (x.ASSET_REPLACED_REPAIR != null && x.ASSET_REPLACED_REPAIR.ToLower().Contains(searchLower))
            );
        }

        // Apply date filters after converting to list (because TryParseExact with out parameter can't be used in expression tree)
        var allData = query.ToList();
        
        if (startDateParsed.HasValue)
        {
            allData = allData.Where(x => 
            {
                // Cek ActStart terlebih dahulu
                var actStartDate = ParseDateFlexible(x.ActStart);
                if (actStartDate.HasValue && actStartDate.Value >= startDateParsed.Value)
                {
                    return true;
                }

                // Jika ActStart tidak valid, cek BscStart
                var bscStartDate = ParseDateFlexible(x.BscStart);
                if (bscStartDate.HasValue && bscStartDate.Value >= startDateParsed.Value)
                {
                    return true;
                }

                // Jika kedua kolom kosong atau tidak valid, tetap tampilkan data (jangan filter out)
                // Ini memungkinkan data tanpa tanggal tetap muncul
                if (!actStartDate.HasValue && !bscStartDate.HasValue)
                {
                    return true;
                }

                // Jika ada tanggal tapi tidak memenuhi kriteria, filter out
                return false;
            }).ToList();
        }

        if (endDateParsed.HasValue)
        {
            allData = allData.Where(x => 
            {
                // Cek ActualEnd terlebih dahulu
                var actualEndDate = ParseDateFlexible(x.ActualEnd);
                if (actualEndDate.HasValue && actualEndDate.Value <= endDateParsed.Value)
                {
                    return true;
                }

                // Jika ActualEnd tidak valid, cek BasicFin
                var basicFinDate = ParseDateFlexible(x.BasicFin);
                if (basicFinDate.HasValue && basicFinDate.Value <= endDateParsed.Value)
                {
                    return true;
                }

                // Jika kedua kolom kosong atau tidak valid, tetap tampilkan data (jangan filter out)
                // Ini memungkinkan data tanpa tanggal tetap muncul
                if (!actualEndDate.HasValue && !basicFinDate.HasValue)
                {
                    return true;
                }

                // Jika ada tanggal tapi tidak memenuhi kriteria, filter out
                return false;
            }).ToList();
        }

        // Get total count before pagination
        var totalRecords = allData.Count;

        // Sorting
        IEnumerable<SapNotification> sortedData = allData;
        if (!string.IsNullOrEmpty(request.SortColumn))
        {
            sortedData = request.SortColumnDirection == "desc" 
                ? allData.OrderByDescending(x => x.Order)
                : allData.OrderBy(x => x.Order);
        }
        else
        {
            sortedData = allData.OrderByDescending(x => x.Order);
        }

        // Pagination
        var data = sortedData
            .Skip(request.Start)
            .Take(request.PageSize)
            .ToList();

        // Map to ViewModel
        var result = data.Select(x => new WorkOrderViewModel
        {
            Id = x.ID,
            OrderNumber = x.Order ?? string.Empty,
            OrderDescription = x.Description ?? x.ORDER_DESCRIPTION ?? string.Empty,
            FunctionalLocation = x.FunctionalLocation ?? string.Empty,
            FlocDescription = x.FunctLocDescrip ?? string.Empty,
            WorkCenter = x.MnWkCtr ?? ExtractWorkCenter(x.FunctionalLocation), // Gunakan MnWkCtr dari CSV, fallback ke extract
            Priority = x.Priority ?? ExtractPriority(x.Description),
            PmActType = x.Type ?? string.Empty,
            ActivityCode = x.EnteredBy ?? string.Empty, // Entered by untuk ActivityCode
            ActivityText = x.Equipment ?? string.Empty, // Equipment untuk ActivityText
            ActualStartDateTime = ParseDateTimeV2(x.ActStart, x.ActStartTime),
            ActualFinishDateTime = ParseDateTimeV2(x.ActualEnd, x.ActFinish),
            SystemStatus = x.SystemStatus ?? string.Empty,
            UserStatus = x.UserStatus ?? string.Empty,
            // Field untuk format CSV V2
            FailureMode = x.FailureMode ?? string.Empty,
            FailureModeDesc = x.FailureModeDesc ?? string.Empty,
            FailureDetail = x.FailureDetail ?? string.Empty,
            FailureDetailDesc = x.FailureDetailDesc ?? string.Empty,
            FailureCause = x.FailureCause ?? string.Empty,
            FailureCauseDesc = x.FailureCauseDesc ?? string.Empty,
            AssetClass = x.AssetClass ?? string.Empty,
            AssetReplacedRepair = x.AssetReplacedRepair ?? string.Empty
        }).ToList();

        var response = new DataTableResponse<WorkOrderViewModel>
        {
            Draw = request.Draw,
            RecordsTotal = totalRecords,
            RecordsFiltered = totalRecords,
            Data = result
        };

        return Ok(response);
        }
        catch (Exception ex)
        {
            _logger.Error(ex, "Error di GetWorkOrders");
            var errorResponse = new DataTableResponse<WorkOrderViewModel>
            {
                Draw = 1,
                RecordsTotal = 0,
                RecordsFiltered = 0,
                Data = new List<WorkOrderViewModel>()
            };
            return Ok(errorResponse);
        }
    }

    [HttpGet]
    public IActionResult GetKPIData(
        string? assetCategory,
        string? workCenter,
        string? pmCmType,
        string? status,
        string? priority,
        string? startDate,
        string? endDate,
        string? assetType)
    {
        try
        {
            IQueryable<SapNotification> query;
            try
            {
                var allNotifications = _unitofwork.SapNotification.Get();
                query = allNotifications.AsQueryable();
            }
            catch (Exception ex)
            {
                _logger.Warning(ex, "Tabel SapNotifications belum ada, mengembalikan KPI kosong");
                return Ok(new ReliabilityStatusKPIData
                {
                    TotalPM = 0,
                    TotalCM = 0,
                    OpenCM = 0,
                    ClosedCM = 0
                });
            }

        // Apply same filters as GetWorkOrders
        // Filter berdasarkan Asset Category
        if (!string.IsNullOrEmpty(assetCategory))
        {
            var assetCategoryLower = assetCategory.ToLower();
            query = query.Where(x => 
                (x.MnWkCtr != null && (
                    (assetCategoryLower == "mech" && (x.MnWkCtr.ToLower().Contains("mech") || x.MnWkCtr.ToLower().Contains("mechanical"))) ||
                    (assetCategoryLower == "elect" && (x.MnWkCtr.ToLower().Contains("elec") || x.MnWkCtr.ToLower().Contains("electrical"))) ||
                    (assetCategoryLower == "inst" && (x.MnWkCtr.ToLower().Contains("inst") || x.MnWkCtr.ToLower().Contains("instrument")))
                )) ||
                (x.ASSET_CLASS != null && (
                    (assetCategoryLower == "mech" && x.ASSET_CLASS.ToLower().Contains("mech")) ||
                    (assetCategoryLower == "elect" && x.ASSET_CLASS.ToLower().Contains("elec")) ||
                    (assetCategoryLower == "inst" && x.ASSET_CLASS.ToLower().Contains("inst"))
                ))
            );
        }

        // Filter berdasarkan Work Center
        if (!string.IsNullOrEmpty(workCenter))
        {
            var workCenterLower = workCenter.ToLower();
            var allDataForWorkCenter = query.ToList();
            allDataForWorkCenter = allDataForWorkCenter.Where(x => 
                (x.MnWkCtr != null && x.MnWkCtr.ToLower().Contains(workCenterLower)) ||
                (!string.IsNullOrEmpty(x.FUNCTIONAL_LOCATION) && ExtractWorkCenter(x.FUNCTIONAL_LOCATION).ToLower() == workCenterLower)
            ).ToList();
            query = allDataForWorkCenter.AsQueryable();
        }

        // Filter PM/CM berdasarkan kombinasi Type dan MAT
        if (!string.IsNullOrEmpty(pmCmType))
        {
            if (pmCmType == "PM")
            {
                // PM: Type = HM02 dan MAT = H03, H04, H05, H06, atau H07
                query = query.Where(x => 
                    x.Type != null && x.MAT != null &&
                    x.Type.ToUpper().Trim() == "HM02" &&
                    (x.MAT.ToUpper().Trim() == "H03" || x.MAT.ToUpper().Trim() == "H04" || 
                     x.MAT.ToUpper().Trim() == "H05" || x.MAT.ToUpper().Trim() == "H06" || 
                     x.MAT.ToUpper().Trim() == "H07")
                );
            }
            else if (pmCmType == "CM")
            {
                // CM: Type = HM01 dan MAT = H01, H02, H03, atau H05
                query = query.Where(x => 
                    x.Type != null && x.MAT != null &&
                    x.Type.ToUpper().Trim() == "HM01" &&
                    (x.MAT.ToUpper().Trim() == "H01" || x.MAT.ToUpper().Trim() == "H02" || 
                     x.MAT.ToUpper().Trim() == "H03" || x.MAT.ToUpper().Trim() == "H05")
                );
            }
        }

        if (!string.IsNullOrEmpty(status))
        {
            query = query.Where(x => x.SystemStatus != null && x.SystemStatus.Contains(status));
        }

        // Filter berdasarkan Asset Type (BD, MBH, MDA) dari FUNCTIONAL_LOCATION
        if (!string.IsNullOrEmpty(assetType))
        {
            var assetTypeLower = assetType.ToLower();
            query = query.Where(x => 
                x.FUNCTIONAL_LOCATION != null && 
                x.FUNCTIONAL_LOCATION.ToLower().Contains(assetTypeLower)
            );
        }

        // Apply work center filter
        if (!string.IsNullOrEmpty(workCenter))
        {
            var workCenterLower = workCenter.ToLower();
            var allData = query.ToList();
            allData = allData.Where(x => 
                (x.MnWkCtr != null && x.MnWkCtr.ToLower().Contains(workCenterLower)) ||
                (!string.IsNullOrEmpty(x.FUNCTIONAL_LOCATION) && ExtractWorkCenter(x.FUNCTIONAL_LOCATION).ToLower() == workCenterLower)
            ).ToList();
            query = allData.AsQueryable();
        }

        // Apply priority filter
        if (!string.IsNullOrEmpty(priority))
        {
            query = query.Where(x => x.Priority != null && x.Priority.Contains(priority));
        }

        // Apply date filters
        DateTime? startDateParsed = null;
        DateTime? endDateParsed = null;
        
        if (!string.IsNullOrEmpty(startDate) && DateTime.TryParse(startDate, out var start))
        {
            startDateParsed = start;
        }

        if (!string.IsNullOrEmpty(endDate) && DateTime.TryParse(endDate, out var end))
        {
            endDateParsed = end;
        }

        var allDataForKPI = query.ToList();
        
        if (startDateParsed.HasValue)
        {
            allDataForKPI = allDataForKPI.Where(x => 
            {
                // Cek ActStart terlebih dahulu
                var actStartDate = ParseDateFlexible(x.ActStart);
                if (actStartDate.HasValue && actStartDate.Value >= startDateParsed.Value)
                {
                    return true;
                }

                // Jika ActStart tidak valid, cek BscStart
                var bscStartDate = ParseDateFlexible(x.BscStart);
                if (bscStartDate.HasValue && bscStartDate.Value >= startDateParsed.Value)
                {
                    return true;
                }

                // Jika kedua kolom kosong atau tidak valid, tetap tampilkan data (jangan filter out)
                if (!actStartDate.HasValue && !bscStartDate.HasValue)
                {
                    return true;
                }

                // Jika ada tanggal tapi tidak memenuhi kriteria, filter out
                return false;
            }).ToList();
        }

        if (endDateParsed.HasValue)
        {
            allDataForKPI = allDataForKPI.Where(x => 
            {
                // Cek ActualEnd terlebih dahulu
                var actualEndDate = ParseDateFlexible(x.ActualEnd);
                if (actualEndDate.HasValue && actualEndDate.Value <= endDateParsed.Value)
                {
                    return true;
                }

                // Jika ActualEnd tidak valid, cek BasicFin
                var basicFinDate = ParseDateFlexible(x.BasicFin);
                if (basicFinDate.HasValue && basicFinDate.Value <= endDateParsed.Value)
                {
                    return true;
                }

                // Jika kedua kolom kosong atau tidak valid, tetap tampilkan data (jangan filter out)
                if (!actualEndDate.HasValue && !basicFinDate.HasValue)
                {
                    return true;
                }

                // Jika ada tanggal tapi tidak memenuhi kriteria, filter out
                return false;
            }).ToList();
        }

        // Hitung Total PM berdasarkan kombinasi Type dan MAT (case-insensitive)
        // PM: Type = HM02 dan MAT = H03, H04, H05, H06, atau H07
        var totalPM = allDataForKPI.Count(x => 
        {
            if (x.Type == null || x.MAT == null) return false;
            var typeUpper = x.Type.ToUpper().Trim();
            var matUpper = x.MAT.ToUpper().Trim();
            
            // Type harus HM02
            if (typeUpper != "HM02") return false;
            
            // MAT harus H03, H04, H05, H06, atau H07
            return matUpper == "H03" || matUpper == "H04" || matUpper == "H05" || 
                   matUpper == "H06" || matUpper == "H07";
        });
        
        // Hitung Total CM berdasarkan kombinasi Type dan MAT (case-insensitive)
        // CM: Type = HM01 dan MAT = H01, H02, H03, atau H05
        var totalCM = allDataForKPI.Count(x => 
        {
            if (x.Type == null || x.MAT == null) return false;
            var typeUpper = x.Type.ToUpper().Trim();
            var matUpper = x.MAT.ToUpper().Trim();
            
            // Type harus HM01
            if (typeUpper != "HM01") return false;
            
            // MAT harus H01, H02, H03, atau H05
            return matUpper == "H01" || matUpper == "H02" || matUpper == "H03" || matUpper == "H05";
        });
        
        // Closed CM: Data CM (Type=HM01 dan MAT sesuai) DAN SystemStatus mengandung TECO atau CLSD (case-insensitive)
        var closedCM = allDataForKPI.Count(x => 
        {
            // Cek apakah ini CM
            if (x.Type == null || x.MAT == null) return false;
            var typeUpper = x.Type.ToUpper().Trim();
            var matUpper = x.MAT.ToUpper().Trim();
            
            if (typeUpper != "HM01") return false;
            if (matUpper != "H01" && matUpper != "H02" && matUpper != "H03" && matUpper != "H05") return false;
            
            // Cek SystemStatus
            if (x.SystemStatus == null) return false;
            var statusUpper = x.SystemStatus.ToUpper();
            return statusUpper.Contains("TECO") || statusUpper.Contains("CLSD");
        });
        
        // Open CM / Anomaly: Data CM (Type=HM01 dan MAT sesuai) DAN SystemStatus TIDAK mengandung TECO atau CLSD (case-insensitive)
        var openCM = allDataForKPI.Count(x => 
        {
            // Cek apakah ini CM
            if (x.Type == null || x.MAT == null) return false;
            var typeUpper = x.Type.ToUpper().Trim();
            var matUpper = x.MAT.ToUpper().Trim();
            
            if (typeUpper != "HM01") return false;
            if (matUpper != "H01" && matUpper != "H02" && matUpper != "H03" && matUpper != "H05") return false;
            
            // Cek SystemStatus - jika null atau tidak mengandung TECO/CLSD, masuk ke Open CM
            if (x.SystemStatus == null) return true;
            var statusUpper = x.SystemStatus.ToUpper();
            return !statusUpper.Contains("TECO") && !statusUpper.Contains("CLSD");
        });

        // Not Closed PM-CM: PM dan CM yang belum closed (SystemStatus tidak mengandung TECO atau CLSD)
        var notClosedPMCM = allDataForKPI.Count(x => 
        {
            if (x.Type == null || x.MAT == null) return false;
            var typeUpper = x.Type.ToUpper().Trim();
            var matUpper = x.MAT.ToUpper().Trim();
            
            // Cek apakah ini PM atau CM
            bool isPM = typeUpper == "HM02" && (matUpper == "H03" || matUpper == "H04" || matUpper == "H05" || matUpper == "H06" || matUpper == "H07");
            bool isCM = typeUpper == "HM01" && (matUpper == "H01" || matUpper == "H02" || matUpper == "H03" || matUpper == "H05");
            
            if (!isPM && !isCM) return false;
            
            // Cek SystemStatus - jika null atau tidak mengandung TECO/CLSD, masuk ke Not Closed
            if (x.SystemStatus == null) return true;
            var statusUpper = x.SystemStatus.ToUpper();
            return !statusUpper.Contains("TECO") && !statusUpper.Contains("CLSD");
        });

        var kpiData = new ReliabilityStatusKPIData
        {
            TotalPM = totalPM,
            TotalCM = totalCM,
            OpenCM = notClosedPMCM, // Use Not Closed PM-CM instead of just Open CM
            ClosedCM = closedCM
        };

        return Ok(kpiData);
        }
        catch (Exception ex)
        {
            _logger.Error(ex, "Error di GetKPIData");
            return Ok(new ReliabilityStatusKPIData
            {
                TotalPM = 0,
                TotalCM = 0,
                OpenCM = 0,
                ClosedCM = 0
            });
        }
    }

    [HttpGet]
    public IActionResult GetChartData(
        string? assetCategory,
        string? workCenter,
        string? pmCmType,
        string? status,
        string? priority,
        string? startDate,
        string? endDate,
        string? assetType)
    {
        try
        {
            IQueryable<SapNotification> query;
            try
            {
                var allNotifications = _unitofwork.SapNotification.Get();
                query = allNotifications.AsQueryable();
            }
            catch (Exception ex)
            {
                _logger.Warning(ex, "Tabel SapNotifications belum ada, mengembalikan chart data kosong");
                return Ok(new ReliabilityStatusChartData
                {
                    DistributionLabels = new List<string>(),
                    DistributionData = new List<int>(),
                    TrendLabels = new List<string>(),
                    TrendData = new List<int>()
                });
            }

        // Apply filters
        // Filter berdasarkan Asset Category
        if (!string.IsNullOrEmpty(assetCategory))
        {
            var assetCategoryLower = assetCategory.ToLower();
            query = query.Where(x => 
                (x.MnWkCtr != null && (
                    (assetCategoryLower == "mech" && (x.MnWkCtr.ToLower().Contains("mech") || x.MnWkCtr.ToLower().Contains("mechanical"))) ||
                    (assetCategoryLower == "elect" && (x.MnWkCtr.ToLower().Contains("elec") || x.MnWkCtr.ToLower().Contains("electrical"))) ||
                    (assetCategoryLower == "inst" && (x.MnWkCtr.ToLower().Contains("inst") || x.MnWkCtr.ToLower().Contains("instrument")))
                )) ||
                (x.ASSET_CLASS != null && (
                    (assetCategoryLower == "mech" && x.ASSET_CLASS.ToLower().Contains("mech")) ||
                    (assetCategoryLower == "elect" && x.ASSET_CLASS.ToLower().Contains("elec")) ||
                    (assetCategoryLower == "inst" && x.ASSET_CLASS.ToLower().Contains("inst"))
                ))
            );
        }

        // Filter berdasarkan Work Center
        if (!string.IsNullOrEmpty(workCenter))
        {
            var workCenterLower = workCenter.ToLower();
            var allDataForWorkCenter = query.ToList();
            allDataForWorkCenter = allDataForWorkCenter.Where(x => 
                (x.MnWkCtr != null && x.MnWkCtr.ToLower().Contains(workCenterLower)) ||
                (!string.IsNullOrEmpty(x.FUNCTIONAL_LOCATION) && ExtractWorkCenter(x.FUNCTIONAL_LOCATION).ToLower() == workCenterLower)
            ).ToList();
            query = allDataForWorkCenter.AsQueryable();
        }

        // Filter PM/CM berdasarkan kombinasi Type dan MAT
        if (!string.IsNullOrEmpty(pmCmType))
        {
            if (pmCmType == "PM")
            {
                // PM: Type = HM02 dan MAT = H03, H04, H05, H06, atau H07
                query = query.Where(x => 
                    x.Type != null && x.MAT != null &&
                    x.Type.ToUpper().Trim() == "HM02" &&
                    (x.MAT.ToUpper().Trim() == "H03" || x.MAT.ToUpper().Trim() == "H04" || 
                     x.MAT.ToUpper().Trim() == "H05" || x.MAT.ToUpper().Trim() == "H06" || 
                     x.MAT.ToUpper().Trim() == "H07")
                );
            }
            else if (pmCmType == "CM")
            {
                // CM: Type = HM01 dan MAT = H01, H02, H03, atau H05
                query = query.Where(x => 
                    x.Type != null && x.MAT != null &&
                    x.Type.ToUpper().Trim() == "HM01" &&
                    (x.MAT.ToUpper().Trim() == "H01" || x.MAT.ToUpper().Trim() == "H02" || 
                     x.MAT.ToUpper().Trim() == "H03" || x.MAT.ToUpper().Trim() == "H05")
                );
            }
        }

        if (!string.IsNullOrEmpty(status))
        {
            query = query.Where(x => x.SystemStatus != null && x.SystemStatus.Contains(status));
        }

        // Filter berdasarkan Asset Type (BD, MBH, MDA) dari FUNCTIONAL_LOCATION
        if (!string.IsNullOrEmpty(assetType))
        {
            var assetTypeLower = assetType.ToLower();
            query = query.Where(x => 
                x.FUNCTIONAL_LOCATION != null && 
                x.FUNCTIONAL_LOCATION.ToLower().Contains(assetTypeLower)
            );
        }

        if (!string.IsNullOrEmpty(priority))
        {
            query = query.Where(x => x.Priority != null && x.Priority.Contains(priority));
        }

        // Distribution by Work Center
        var allDataForChart = query.ToList();
        var distributionData = allDataForChart
            .Where(x => x.FUNCTIONAL_LOCATION != null)
            .GroupBy(x => ExtractWorkCenter(x.FUNCTIONAL_LOCATION))
            .Select(g => new { WorkCenter = g.Key, Count = g.Count() })
            .ToList();

        var distributionLabels = distributionData.Select(x => x.WorkCenter).ToList();
        var distributionCounts = distributionData.Select(x => x.Count).ToList();

        // Trend data (last 12 months)
        var trendLabels = new List<string>();
        var trendData = new List<int>();
        
        for (int i = 11; i >= 0; i--)
        {
            var month = DateTime.Now.AddMonths(-i);
            var monthStart = new DateTime(month.Year, month.Month, 1);
            var monthEnd = monthStart.AddMonths(1).AddDays(-1);
            
            var cmCount = allDataForChart.Count(x => 
            {
                // CM: Type = HM01 dan MAT = H01, H02, H03, atau H05
                if (x.Type != null && x.MAT != null && x.ActStart != null)
                {
                    var typeUpper = x.Type.ToUpper().Trim();
                    var matUpper = x.MAT.ToUpper().Trim();
                    
                    // Cek apakah ini CM
                    if (typeUpper == "HM01" && 
                        (matUpper == "H01" || matUpper == "H02" || matUpper == "H03" || matUpper == "H05"))
                    {
                        DateTime dt;
                        if (DateTime.TryParseExact(x.ActStart, "dd/MM/yyyy", CultureInfo.InvariantCulture, DateTimeStyles.None, out dt) ||
                            DateTime.TryParseExact(x.ActStart, "yyyyMMdd", CultureInfo.InvariantCulture, DateTimeStyles.None, out dt))
                        {
                            return dt >= monthStart && dt <= monthEnd;
                        }
                    }
                }
                return false;
            });
            
            trendLabels.Add(month.ToString("MMM yyyy"));
            trendData.Add(cmCount);
        }

        var chartData = new ReliabilityStatusChartData
        {
            DistributionLabels = distributionLabels,
            DistributionData = distributionCounts,
            TrendLabels = trendLabels,
            TrendData = trendData
        };

        return Ok(chartData);
        }
        catch (Exception ex)
        {
            _logger.Error(ex, "Error di GetChartData");
            return Ok(new ReliabilityStatusChartData
            {
                DistributionLabels = new List<string>(),
                DistributionData = new List<int>(),
                TrendLabels = new List<string>(),
                TrendData = new List<int>()
            });
        }
    }

    [HttpGet]
    public IActionResult GetLastUpdatedTime()
    {
        // Get latest sync operation time
        var latestSync = _unitofwork.SyncOperation.Get()
            .OrderByDescending(x => x.ID)
            .FirstOrDefault();

        var lastUpdated = latestSync?.CreatedOn ?? DateTime.Now;

        return Ok(new { lastUpdated = lastUpdated.ToString("yyyy-MM-dd HH:mm:ss") });
    }

    [HttpGet]
    public IActionResult GetWorkCenterCountsByAssetType(string? assetType)
    {
        try
        {
            IQueryable<SapNotification> query;
            try
            {
                var allNotifications = _unitofwork.SapNotification.Get();
                query = allNotifications.AsQueryable();
            }
            catch (Exception ex)
            {
                _logger.Warning(ex, "Tabel SapNotifications belum ada, mengembalikan work center counts kosong");
                return Ok(new
                {
                    mech = 0,
                    elect = 0,
                    inst = 0
                });
            }

            // Filter berdasarkan Asset Type (BD, MBH, MDA) dari FunctionalLocation
            if (!string.IsNullOrEmpty(assetType))
            {
                var assetTypeLower = assetType.ToLower();
                query = query.Where(x => 
                    x.FunctionalLocation != null && 
                    x.FunctionalLocation.ToLower().Contains(assetTypeLower)
                );
            }

            // Convert to list untuk processing
            var allData = query.ToList();

            // Group dan count berdasarkan MnWkCtr yang mengandung MECH, ELECT, atau INST
            var mechCount = allData.Count(x => 
                x.MnWkCtr != null && 
                (x.MnWkCtr.ToLower().Contains("mech") ||
                 x.MnWkCtr.ToLower().Contains("mechanical"))
            );

            var electCount = allData.Count(x => 
                x.MnWkCtr != null && 
                (x.MnWkCtr.ToLower().Contains("elect") ||
                 x.MnWkCtr.ToLower().Contains("electrical"))
            );

            var instCount = allData.Count(x => 
                x.MnWkCtr != null && 
                (x.MnWkCtr.ToLower().Contains("inst") ||
                 x.MnWkCtr.ToLower().Contains("instrument") ||
                 x.MnWkCtr.ToLower().Contains("instrumentation"))
            );

            return Ok(new
            {
                mech = mechCount,
                elect = electCount,
                inst = instCount
            });
        }
        catch (Exception ex)
        {
            _logger.Error(ex, "Error di GetWorkCenterCountsByAssetType");
            return Ok(new
            {
                mech = 0,
                elect = 0,
                inst = 0
            });
        }
    }

    /// <summary>
    /// Get Asset Distribution by Category (Electrical, Mechanical, Instrument, HSE) untuk pie chart
    /// </summary>
    [HttpGet]
    public IActionResult GetAssetDistribution(
        string? assetType,
        string? assetCategory,
        string? workCenter,
        string? pmCmType,
        string? status,
        string? priority,
        string? startDate,
        string? endDate)
    {
        try
        {
            IQueryable<SapNotification> query;
            try
            {
                var allNotifications = _unitofwork.SapNotification.Get();
                query = allNotifications.AsQueryable();
            }
            catch (Exception ex)
            {
                _logger.Warning(ex, "Tabel SapNotifications belum ada, mengembalikan asset distribution kosong");
                return Ok(new
                {
                    electrical = 0,
                    mechanical = 0,
                    instrument = 0,
                    hse = 0
                });
            }

            // Apply filters
            // Filter berdasarkan Asset Category
            if (!string.IsNullOrEmpty(assetCategory))
            {
                var assetCategoryLower = assetCategory.ToLower();
                query = query.Where(x => 
                    (x.MnWkCtr != null && (
                        (assetCategoryLower == "mech" && (x.MnWkCtr.ToLower().Contains("mech") || x.MnWkCtr.ToLower().Contains("mechanical"))) ||
                        (assetCategoryLower == "elect" && (x.MnWkCtr.ToLower().Contains("elec") || x.MnWkCtr.ToLower().Contains("electrical"))) ||
                        (assetCategoryLower == "inst" && (x.MnWkCtr.ToLower().Contains("inst") || x.MnWkCtr.ToLower().Contains("instrument")))
                    )) ||
                    (x.ASSET_CLASS != null && (
                        (assetCategoryLower == "mech" && x.ASSET_CLASS.ToLower().Contains("mech")) ||
                        (assetCategoryLower == "elect" && x.ASSET_CLASS.ToLower().Contains("elec")) ||
                        (assetCategoryLower == "inst" && x.ASSET_CLASS.ToLower().Contains("inst"))
                    ))
                );
            }

            // Filter berdasarkan Work Center
            if (!string.IsNullOrEmpty(workCenter))
            {
                var workCenterLower = workCenter.ToLower();
                var allDataForWorkCenter = query.ToList();
                allDataForWorkCenter = allDataForWorkCenter.Where(x => 
                    (x.MnWkCtr != null && x.MnWkCtr.ToLower().Contains(workCenterLower)) ||
                    (!string.IsNullOrEmpty(x.FUNCTIONAL_LOCATION) && ExtractWorkCenter(x.FUNCTIONAL_LOCATION).ToLower() == workCenterLower)
                ).ToList();
                query = allDataForWorkCenter.AsQueryable();
            }

            if (!string.IsNullOrEmpty(assetType))
            {
                var assetTypeLower = assetType.ToLower();
                query = query.Where(x => 
                    x.FUNCTIONAL_LOCATION != null && 
                    x.FUNCTIONAL_LOCATION.ToLower().Contains(assetTypeLower)
                );
            }

            if (!string.IsNullOrEmpty(pmCmType))
            {
                if (pmCmType == "PM")
                {
                    query = query.Where(x => 
                        x.Type != null && x.MAT != null &&
                        x.Type.ToUpper().Trim() == "HM02" &&
                        (x.MAT.ToUpper().Trim() == "H03" || x.MAT.ToUpper().Trim() == "H04" || 
                         x.MAT.ToUpper().Trim() == "H05" || x.MAT.ToUpper().Trim() == "H06" || 
                         x.MAT.ToUpper().Trim() == "H07")
                    );
                }
                else if (pmCmType == "CM")
                {
                    query = query.Where(x => 
                        x.Type != null && x.MAT != null &&
                        x.Type.ToUpper().Trim() == "HM01" &&
                        (x.MAT.ToUpper().Trim() == "H01" || x.MAT.ToUpper().Trim() == "H02" || 
                         x.MAT.ToUpper().Trim() == "H03" || x.MAT.ToUpper().Trim() == "H05")
                    );
                }
            }

            if (!string.IsNullOrEmpty(status))
            {
                query = query.Where(x => x.SystemStatus != null && x.SystemStatus.Contains(status));
            }

            if (!string.IsNullOrEmpty(priority))
            {
                query = query.Where(x => x.Priority != null && x.Priority.Contains(priority));
            }

            // Apply date filters
            var allData = query.ToList();
            
            _logger.Debug($"GetAssetDistribution: Found {allData.Count} records after filters (assetType={assetType}, pmCmType={pmCmType}, status={status}, priority={priority})");
            
            if (!string.IsNullOrEmpty(startDate) && DateTime.TryParse(startDate, out var start))
            {
                allData = allData.Where(x => 
                {
                    var actStartDate = ParseDateFlexible(x.ActStart);
                    var bscStartDate = ParseDateFlexible(x.BscStart);
                    if (actStartDate.HasValue && actStartDate.Value >= start) return true;
                    if (bscStartDate.HasValue && bscStartDate.Value >= start) return true;
                    if (!actStartDate.HasValue && !bscStartDate.HasValue) return true;
                    return false;
                }).ToList();
            }

            if (!string.IsNullOrEmpty(endDate) && DateTime.TryParse(endDate, out var end))
            {
                allData = allData.Where(x => 
                {
                    var actualEndDate = ParseDateFlexible(x.ActualEnd);
                    var basicFinDate = ParseDateFlexible(x.BasicFin);
                    if (actualEndDate.HasValue && actualEndDate.Value <= end) return true;
                    if (basicFinDate.HasValue && basicFinDate.Value <= end) return true;
                    if (!actualEndDate.HasValue && !basicFinDate.HasValue) return true;
                    return false;
                }).ToList();
            }

            // Count by Asset Category berdasarkan MnWkCtr atau AssetClass
            // Gunakan property database langsung (MnWkCtr, ASSET_CLASS) bukan alias [NotMapped]
            var electrical = allData.Count(x => 
                (x.MnWkCtr != null && (x.MnWkCtr.ToLower().Contains("elec") || x.MnWkCtr.ToLower().Contains("electrical"))) ||
                (x.ASSET_CLASS != null && x.ASSET_CLASS.ToLower().Contains("elec"))
            );

            var mechanical = allData.Count(x => 
                (x.MnWkCtr != null && (x.MnWkCtr.ToLower().Contains("mech") || x.MnWkCtr.ToLower().Contains("mechanical"))) ||
                (x.ASSET_CLASS != null && x.ASSET_CLASS.ToLower().Contains("mech"))
            );

            var instrument = allData.Count(x => 
                (x.MnWkCtr != null && (x.MnWkCtr.ToLower().Contains("inst") || x.MnWkCtr.ToLower().Contains("instrument"))) ||
                (x.ASSET_CLASS != null && x.ASSET_CLASS.ToLower().Contains("inst"))
            );

            var hse = allData.Count(x => 
                (x.MnWkCtr != null && x.MnWkCtr.ToLower().Contains("hse")) ||
                (x.ASSET_CLASS != null && x.ASSET_CLASS.ToLower().Contains("hse"))
            );

            _logger.Debug($"GetAssetDistribution: electrical={electrical}, mechanical={mechanical}, instrument={instrument}, hse={hse}");

            return Ok(new
            {
                electrical = electrical,
                mechanical = mechanical,
                instrument = instrument,
                hse = hse
            });
        }
        catch (Exception ex)
        {
            _logger.Error(ex, "Error di GetAssetDistribution");
            return Ok(new
            {
                electrical = 0,
                mechanical = 0,
                instrument = 0,
                hse = 0
            });
        }
    }

    /// <summary>
    /// Helper function untuk parse tanggal dengan berbagai format yang fleksibel
    /// </summary>
    private DateTime? ParseDateFlexible(string? dateStr)
    {
        if (string.IsNullOrWhiteSpace(dateStr))
            return null;

        // Coba berbagai format tanggal dengan dan tanpa waktu
        string[] formats = { 
            "dd/MM/yyyy HH:mm",
            "dd/MM/yyyy H:mm",
            "dd/MM/yyyy HH:mm:ss",
            "dd/MM/yyyy", 
            "yyyyMMdd", 
            "yyyy-MM-dd", 
            "dd-MM-yyyy",
            "MM/dd/yyyy",
            "yyyy/MM/dd",
            "dd/MM/yyyy HH:mm",
            "dd/MM/yyyy H:mm",
            "dd/MM/yyyy HH:mm:ss"
        };

        foreach (var format in formats)
        {
            if (DateTime.TryParseExact(dateStr.Trim(), format, CultureInfo.InvariantCulture, DateTimeStyles.None, out var dt))
            {
                return dt;
            }
        }

        // Coba parse dengan DateTime.TryParse sebagai fallback
        if (DateTime.TryParse(dateStr, CultureInfo.InvariantCulture, DateTimeStyles.None, out var dtParsed))
        {
            return dtParsed;
        }

        return null;
    }

    private string ExtractWorkCenter(string? functionalLocation)
    {
        if (string.IsNullOrEmpty(functionalLocation))
            return "Unknown";

        // Extract work center from functional location
        // Format: Usually contains work center code
        if (functionalLocation.Contains("MECH", StringComparison.OrdinalIgnoreCase))
            return "Mech";
        if (functionalLocation.Contains("ELECT", StringComparison.OrdinalIgnoreCase))
            return "Elec";
        if (functionalLocation.Contains("INST", StringComparison.OrdinalIgnoreCase))
            return "Inst";

        return "Other";
    }

    private string ExtractPriority(string? orderDescription)
    {
        if (string.IsNullOrEmpty(orderDescription))
            return "Low";

        var desc = orderDescription.ToUpper();
        if (desc.Contains("HIGH") || desc.Contains("URGENT") || desc.Contains("CRITICAL"))
            return "HIGH";
        if (desc.Contains("MEDIUM") || desc.Contains("MED"))
            return "Medium";

        return "Low";
    }

    private string ParseDateTime(string? date, string? time)
    {
        if (string.IsNullOrEmpty(date))
            return string.Empty;

        if (DateTime.TryParseExact($"{date} {time ?? "000000"}", "yyyyMMdd HHmmss", 
            CultureInfo.InvariantCulture, DateTimeStyles.None, out var result))
        {
            return result.ToString("yyyy-MM-dd HH:mm:ss");
        }

        if (DateTime.TryParseExact(date, "yyyyMMdd", 
            CultureInfo.InvariantCulture, DateTimeStyles.None, out var result2))
        {
            return result2.ToString("yyyy-MM-dd");
        }

        return string.Empty;
    }

    private string ParseDateTimeV2(string? date, string? time)
    {
        if (string.IsNullOrEmpty(date))
            return string.Empty;

        // Format CSV V2: date bisa dalam format dd/MM/yyyy atau yyyyMMdd
        // time bisa dalam format HH:mm:ss atau HHmmss
        string dateFormat = "dd/MM/yyyy";
        if (DateTime.TryParseExact(date, dateFormat, CultureInfo.InvariantCulture, DateTimeStyles.None, out var result))
        {
            if (!string.IsNullOrEmpty(time))
            {
                // Coba parse time dengan format HH:mm:ss atau HHmmss
                if (TimeSpan.TryParse(time, out var timeSpan))
                {
                    result = result.Date.Add(timeSpan);
                    return result.ToString("yyyy-MM-dd HH:mm:ss");
                }
                else if (time.Length == 6 && int.TryParse(time, out _))
                {
                    // Format HHmmss
                    if (int.TryParse(time.Substring(0, 2), out var hour) &&
                        int.TryParse(time.Substring(2, 2), out var minute) &&
                        int.TryParse(time.Substring(4, 2), out var second))
                    {
                        result = result.Date.Add(new TimeSpan(hour, minute, second));
                        return result.ToString("yyyy-MM-dd HH:mm:ss");
                    }
                }
            }
            return result.ToString("yyyy-MM-dd");
        }

        // Coba format yyyyMMdd
        if (DateTime.TryParseExact(date, "yyyyMMdd", CultureInfo.InvariantCulture, DateTimeStyles.None, out var result2))
        {
            if (!string.IsNullOrEmpty(time))
            {
                if (TimeSpan.TryParse(time, out var timeSpan))
                {
                    result2 = result2.Date.Add(timeSpan);
                    return result2.ToString("yyyy-MM-dd HH:mm:ss");
                }
                else if (time.Length == 6 && int.TryParse(time, out _))
                {
                    if (int.TryParse(time.Substring(0, 2), out var hour) &&
                        int.TryParse(time.Substring(2, 2), out var minute) &&
                        int.TryParse(time.Substring(4, 2), out var second))
                    {
                        result2 = result2.Date.Add(new TimeSpan(hour, minute, second));
                        return result2.ToString("yyyy-MM-dd HH:mm:ss");
                    }
                }
            }
            return result2.ToString("yyyy-MM-dd");
        }

        return string.Empty;
    }

    /// <summary>
    /// Import CSV file dari SAP dan simpan ke SyncOperation (tanpa update data)
    /// </summary>
    [HttpPost]
    public async Task<IActionResult> ImportCsvFromSap(IFormFile csvFile)
    {
        try
        {
            if (csvFile == null || csvFile.Length == 0)
            {
                return BadRequest(new { success = false, message = "CSV file not found or empty." });
            }

            if (!csvFile.FileName.EndsWith(".csv", StringComparison.OrdinalIgnoreCase))
            {
                return BadRequest(new { success = false, message = "File must be in CSV format." });
            }

            _logger.Information($"Memulai import CSV dari SAP: {csvFile.FileName}");

            // Parse CSV file
            var config = new CsvConfiguration(CultureInfo.InvariantCulture)
            {
                Delimiter = ";",
                BadDataFound = null,
                HeaderValidated = null,
                MissingFieldFound = null
            };

            List<SapNotification> records;
            using (var reader = new StreamReader(csvFile.OpenReadStream()))
            using (var csv = new CsvReader(reader, config))
            {
                try
                {
                    records = csv.GetRecords<SapNotification>().ToList();
                }
                catch (Exception ex)
                {
                    _logger.Error(ex, $"Error parsing CSV file: {csvFile.FileName}");
                    return BadRequest(new { success = false, message = $"Error parsing CSV: {ex.Message}" });
                }
            }

            if (records == null || !records.Any())
            {
                return BadRequest(new { success = false, message = "No data found in CSV file." });
            }

            // Post-process: isi kolom dari format FTP/extended jika kosong (agar sama dengan sync FTP)
            foreach (var r in records)
            {
                if (string.IsNullOrEmpty(r.Type)) r.Type = r.ORDER_TYPE ?? string.Empty;
                if (string.IsNullOrEmpty(r.OrderNo)) r.OrderNo = r.ORDER_NUMBER ?? string.Empty;
                if (string.IsNullOrEmpty(r.Description)) r.Description = r.NOTIF_DESCRIPTION ?? r.ORDER_DESCRIPTION ?? string.Empty;
                if (string.IsNullOrEmpty(r.MAT)) r.MAT = r.PM_ACT_TYPE ?? string.Empty;
                if (string.IsNullOrEmpty(r.ActStart)) r.ActStart = r.ORDER_ACT_STRT_DATE ?? string.Empty;
                if (string.IsNullOrEmpty(r.ActStartTime)) r.ActStartTime = r.ORDER_ACT_STRT_TIME ?? string.Empty;
                if (string.IsNullOrEmpty(r.ActualEnd)) r.ActualEnd = r.ORDER_ACT_FIN_DATE ?? string.Empty;
                if (string.IsNullOrEmpty(r.ActFinish)) r.ActFinish = r.ORDER_ACT_FIN_TIME ?? string.Empty;
                if (string.IsNullOrEmpty(r.BscStart)) r.BscStart = r.ORDER_START_DATE ?? string.Empty;
                if (string.IsNullOrEmpty(r.BasicFin)) r.BasicFin = r.ORDER_FINISH_DATE ?? string.Empty;
            }

            // Simpan ke SyncOperation
            var syncOperation = new SyncOperation
            {
                CreatedOn = DateTime.Now,
                HostName = HttpContext.Connection.RemoteIpAddress?.ToString() ?? "localhost",
                SapNotifications = records.ToArray(),
                FileName = csvFile.FileName
            };

            _unitofwork.SyncOperation.Insert(syncOperation);
            await _unitofwork.SaveAsync();

            _logger.Information($"Successfully imported {records.Count} records from file {csvFile.FileName}");

            return Ok(new 
            { 
                success = true, 
                message = $"Successfully imported {records.Count} records from file {csvFile.FileName}",
                recordsCount = records.Count,
                syncOperationId = syncOperation.ID
            });
        }
        catch (Exception ex)
        {
            _logger.Error(ex, $"Error importing CSV from SAP: {csvFile?.FileName}");
            return StatusCode(500, new { success = false, message = $"Error: {ex.Message}" });
        }
    }

    /// <summary>
    /// Update data dari SyncOperation yang sudah di-import (proses update Asset Integrity, Work Pack, dll)
    /// </summary>
    [HttpPost]
    public async Task<IActionResult> UpdateDataFromSap(int? syncOperationId = null)
    {
        try
        {
            _logger.Information("Starting data update process from SAP");

            using (var scope = _serviceProvider.CreateScope())
            {
                var unitOfWork = scope.ServiceProvider.GetRequiredService<IUnitOfWork>();

                Dictionary<string, IEnumerable<SapNotification>> notifications;

                if (syncOperationId.HasValue)
                {
                    // Update dari sync operation tertentu
                    var syncOperation = unitOfWork.SyncOperation.Get(x => x.ID == syncOperationId.Value).FirstOrDefault();
                    if (syncOperation == null)
                    {
                        return NotFound(new { success = false, message = $"SyncOperation with ID {syncOperationId.Value} not found." });
                    }

                    notifications = new Dictionary<string, IEnumerable<SapNotification>>
                    {
                        { syncOperation.FileName, syncOperation.SapNotifications }
                    };
                }
                else
                {
                    // Update dari semua sync operation yang belum diproses
                    // Ambil semua sync operation yang belum diproses (bisa ditambahkan flag IsProcessed jika diperlukan)
                    var allSyncOperations = unitOfWork.SyncOperation.Get()
                        .OrderByDescending(x => x.CreatedOn)
                        .ToList();

                    if (!allSyncOperations.Any())
                    {
                        return BadRequest(new { success = false, message = "No SyncOperation data found." });
                    }

                    notifications = new Dictionary<string, IEnumerable<SapNotification>>();
                    foreach (var syncOp in allSyncOperations)
                    {
                        if (syncOp.SapNotifications != null && syncOp.SapNotifications.Any())
                        {
                            notifications.Add(syncOp.FileName, syncOp.SapNotifications);
                        }
                    }
                }

                if (!notifications.Any())
                {
                    return BadRequest(new { success = false, message = "No data to process." });
                }

                // Proses update melalui repository
                await unitOfWork.SapNotification.AddOrUpdateAssetIntegrity(notifications, scope);

                _logger.Information($"Successfully updated data from {notifications.Count} file(s)");

                var totalRecords = notifications.Values.Sum(x => x.Count());

                return Ok(new 
                { 
                    success = true, 
                    message = $"Successfully updated data from {notifications.Count} file(s), total {totalRecords} records",
                    filesProcessed = notifications.Count,
                    totalRecords = totalRecords
                });
            }
        }
        catch (Exception ex)
        {
            _logger.Error(ex, "Error updating data from SAP");
            return StatusCode(500, new { success = false, message = $"Error: {ex.Message}" });
        }
    }

    /// <summary>
    /// Import CSV file dari SAP dengan format baru (V2) - tidak mempengaruhi fungsi import yang sudah ada
    /// Format: id,Message,Order,Type,Functional Location,RefDate,Mn.wk.ctr,Description,FunctLocDescrip.,Entered by,System status,UserStatus,MAT,Bsc start,Act. start,Basic fin.,Actual end,ActStart,Act.finish,Priority,start,finish,estimated loss time [Hr],total failure,start of period,end of period
    /// </summary>
    [HttpPost]
    public async Task<IActionResult> ImportCsvFromSapV2(IFormFile csvFile)
    {
        try
        {
            if (csvFile == null || csvFile.Length == 0)
            {
                return BadRequest(new { success = false, message = "CSV file not found or empty." });
            }

            if (!csvFile.FileName.EndsWith(".csv", StringComparison.OrdinalIgnoreCase))
            {
                return BadRequest(new { success = false, message = "File must be in CSV format." });
            }

            _logger.Information($"Starting CSV V2 import from SAP: {csvFile.FileName}");

            // Parse CSV file dengan format baru
            // Menggunakan delimiter comma karena format baru menggunakan comma
            var config = new CsvConfiguration(CultureInfo.InvariantCulture)
            {
                Delimiter = ",",
                BadDataFound = null,
                HeaderValidated = null,
                MissingFieldFound = null,
                HasHeaderRecord = true
            };

            List<SapNotificationV2CsvMap> records = new List<SapNotificationV2CsvMap>();
            
            using (var reader = new StreamReader(csvFile.OpenReadStream()))
            using (var csv = new CsvReader(reader, config))
            {
                try
                {
                    // Baca header terlebih dahulu untuk mendapatkan index kolom "Desc"
                    csv.Read();
                    csv.ReadHeader();
                    
                    var headerRecord = csv.HeaderRecord;
                    if (headerRecord == null)
                    {
                        return BadRequest(new { success = false, message = "CSV header not found." });
                    }

                    // Cari index kolom "Desc" yang duplikat
                    var descIndices = new List<int>();
                    for (int i = 0; i < headerRecord.Length; i++)
                    {
                        if (headerRecord[i]?.Equals("Desc", StringComparison.OrdinalIgnoreCase) == true)
                        {
                            descIndices.Add(i);
                        }
                    }

                    // Helper: ambil kolom opsional (CSV lama tanpa kolom ini tetap bisa di-import)
                    string SafeGet(string name)
                    {
                        if (headerRecord == null || Array.IndexOf(headerRecord, name) < 0) return string.Empty;
                        try { return csv.GetField(name) ?? string.Empty; } catch { return string.Empty; }
                    }

                    // Read records manually untuk handle kolom "Desc" yang duplikat
                    // Gunakan SapNotificationV2CsvMap untuk parsing, kemudian convert ke entity
                    while (csv.Read())
                    {
                        var record = new SapNotificationV2CsvMap
                        {
                            Id = csv.GetField("id") ?? string.Empty,
                            Message = csv.GetField("Message") ?? string.Empty,
                            Order = csv.GetField("Order") ?? string.Empty,
                            Type = csv.GetField("Type") ?? string.Empty,
                            FunctionalLocation = csv.GetField("Functional Location") ?? string.Empty,
                            RefDate = csv.GetField("RefDate") ?? string.Empty,
                            MnWkCtr = csv.GetField("Mn.wk.ctr") ?? string.Empty,
                            Description = csv.GetField("Description") ?? string.Empty,
                            FunctLocDescrip = csv.GetField("FunctLocDescrip.") ?? string.Empty,
                            EnteredBy = csv.GetField("Entered by") ?? string.Empty,
                            SystemStatus = csv.GetField("System status") ?? string.Empty,
                            UserStatus = csv.GetField("UserStatus") ?? string.Empty,
                            MAT = csv.GetField("MAT") ?? string.Empty,
                            BscStart = csv.GetField("Bsc start") ?? string.Empty,
                            ActStart = csv.GetField("Act. start") ?? string.Empty,
                            BasicFin = csv.GetField("Basic fin.") ?? string.Empty,
                            ActualEnd = csv.GetField("Actual end") ?? string.Empty,
                            ActStartTime = csv.GetField("ActStart") ?? string.Empty,
                            ActFinish = csv.GetField("Act.finish") ?? string.Empty,
                            Priority = csv.GetField("Priority") ?? string.Empty,
                            Equipment = SafeGet("Equipment"),
                            FailureMode = SafeGet("Failure Mode"),
                            FailureDetail = SafeGet("Failure Detail by user (if any)"),
                            FailureCause = SafeGet("Failure Cause"),
                            AssetClass = SafeGet("Asset Class"),
                            AssetReplacedRepair = SafeGet("Asset Replaced/Repair (for corrective maintenance if any)"),
                            Start = csv.GetField("start") ?? string.Empty,
                            Finish = csv.GetField("finish") ?? string.Empty,
                            EstimatedLossTimeHr = csv.GetField("estimated loss time [Hr]") ?? string.Empty,
                            TotalFailure = csv.GetField("total failure") ?? string.Empty,
                            StartOfPeriod = csv.GetField("start of period") ?? string.Empty,
                            EndOfPeriod = csv.GetField("end of period") ?? string.Empty
                        };

                        // Map Desc berdasarkan urutan (Desc pertama, kedua, ketiga)
                        try
                        {
                            if (descIndices.Count > 0) record.FailureModeDesc = csv.GetField(descIndices[0]) ?? string.Empty;
                            if (descIndices.Count > 1) record.FailureDetailDesc = csv.GetField(descIndices[1]) ?? string.Empty;
                            if (descIndices.Count > 2) record.FailureCauseDesc = csv.GetField(descIndices[2]) ?? string.Empty;
                        }
                        catch (Exception ex)
                        {
                            _logger.Warning(ex, "Error parsing Desc columns, using empty values");
                        }

                        records.Add(record);
                    }
                }
                catch (Exception ex)
                {
                    _logger.Error(ex, $"Error parsing CSV V2 file: {csvFile.FileName}");
                    return BadRequest(new { success = false, message = $"Error parsing CSV: {ex.Message}" });
                }
            }

            if (records == null || !records.Any())
            {
                return BadRequest(new { success = false, message = "No data found in CSV file." });
            }

            // Simpan ke SyncOperation dengan format V2
            var syncOperation = new SyncOperation
            {
                CreatedOn = DateTime.Now,
                HostName = HttpContext.Connection.RemoteIpAddress?.ToString() ?? "localhost",
                FileName = $"V2_{csvFile.FileName}"
            };
            
            _unitofwork.SyncOperation.Insert(syncOperation);
            await _unitofwork.SaveAsync();

            // Simpan ke tabel SapNotifications (format V2)
            // Convert dari SapNotificationV2CsvMap ke SapNotification entity
            var sapNotificationRecords = records.Select(r => new SapNotification
            {
                SyncOperationID = syncOperation.ID,
                CsvId = r.Id ?? string.Empty,
                Message = r.Message ?? string.Empty,
                OrderNo = r.Order ?? string.Empty,
                Type = r.Type ?? string.Empty,
                FUNCTIONAL_LOCATION = r.FunctionalLocation ?? string.Empty,
                RefDate = r.RefDate ?? string.Empty,
                MnWkCtr = r.MnWkCtr ?? string.Empty,
                Description = r.Description ?? string.Empty,
                FUNCTLOC_DESCRP = r.FunctLocDescrip ?? string.Empty,
                EnteredBy = r.EnteredBy ?? string.Empty,
                NOTIF_SYSTEM_STATUS = r.SystemStatus ?? string.Empty,
                NOTIF_USER_STATUS = r.UserStatus ?? string.Empty,
                MAT = r.MAT ?? string.Empty,
                BscStart = r.BscStart ?? string.Empty,
                ActStart = r.ActStart ?? string.Empty,
                BasicFin = r.BasicFin ?? string.Empty,
                ActualEnd = r.ActualEnd ?? string.Empty,
                ActStartTime = r.ActStartTime ?? string.Empty,
                ActFinish = r.ActFinish ?? string.Empty,
                Priority = r.Priority ?? string.Empty,
                EQUIPMENT = r.Equipment ?? string.Empty,
                FAILURE_MODE = r.FailureMode ?? string.Empty,
                FAILURE_MODE_DESC = r.FailureModeDesc ?? string.Empty,
                FAILURE_DETAIL = r.FailureDetail ?? string.Empty,
                FAILURE_DETAIL_DESC = r.FailureDetailDesc ?? string.Empty,
                FAILURE_CAUSE = r.FailureCause ?? string.Empty,
                FAILURE_CAUSE_DESC = r.FailureCauseDesc ?? string.Empty,
                ASSET_CLASS = r.AssetClass ?? string.Empty,
                ASSET_REPLACED_REPAIR = r.AssetReplacedRepair ?? string.Empty,
                Start = r.Start ?? string.Empty,
                Finish = r.Finish ?? string.Empty,
                EstimatedLossTimeHr = r.EstimatedLossTimeHr ?? string.Empty,
                TotalFailure = r.TotalFailure ?? string.Empty,
                StartOfPeriod = r.StartOfPeriod ?? string.Empty,
                EndOfPeriod = r.EndOfPeriod ?? string.Empty
            }).ToList();

            foreach (var record in sapNotificationRecords)
            {
                _unitofwork.SapNotification.Insert(record);
            }
            await _unitofwork.SaveAsync();

            _logger.Information($"Successfully imported {records.Count} V2 records from file {csvFile.FileName}");

            return Ok(new 
            { 
                success = true, 
                message = $"Successfully imported {records.Count} records (V2 format) from file {csvFile.FileName}",
                recordsCount = records.Count,
                syncOperationId = syncOperation.ID
            });
        }
        catch (Exception ex)
        {
            _logger.Error(ex, $"Error importing CSV V2 from SAP: {csvFile?.FileName}");
            return StatusCode(500, new { success = false, message = $"Error: {ex.Message}" });
        }
    }

    /// <summary>
    /// Download template CSV untuk import SAP Notification V2
    /// </summary>
    [HttpGet]
    public IActionResult DownloadSapNotificationV2Template()
    {
        try
        {
            var templatePath = Path.Combine(Directory.GetCurrentDirectory(), "files", "template", "template_sap_notification_v2.csv");
            
            if (!System.IO.File.Exists(templatePath))
            {
                return NotFound(new { success = false, message = "Template file not found." });
            }

            var fileBytes = System.IO.File.ReadAllBytes(templatePath);
            return File(fileBytes, "text/csv", "template_sap_notification_v2.csv");
        }
        catch (Exception ex)
        {
            _logger.Error(ex, "Error downloading SAP Notification V2 template");
            return StatusCode(500, new { success = false, message = $"Error: {ex.Message}" });
        }
    }

    /// <summary>
    /// Get reliability summary data untuk ditampilkan di tabel
    /// </summary>
    [HttpPost]
    public IActionResult GetReliabilitySummary()
    {
        try
        {
            var request = MapDataTableRequest();
            
            // Ambil data dari SapNotifications, group by FunctionalLocation
            IQueryable<SapNotification> query;
            try
            {
                var allNotifications = _unitofwork.SapNotification.Get();
                query = allNotifications.AsQueryable();
            }
            catch (Exception ex)
            {
                _logger.Warning(ex, "Tabel SapNotifications belum ada atau error");
                var emptyResult = new DataTableResponse<ReliabilitySummaryViewModel>
                {
                    Draw = request.Draw,
                    RecordsTotal = 0,
                    RecordsFiltered = 0,
                    Data = new List<ReliabilitySummaryViewModel>()
                };
                return Ok(emptyResult);
            }

            // Group by FunctionalLocation dan ambil data pertama untuk setiap FuncLoc
            // Gunakan FUNCTIONAL_LOCATION (bukan FunctionalLocation) karena FunctionalLocation adalah [NotMapped]
            var groupedData = query
                .Where(x => !string.IsNullOrEmpty(x.FUNCTIONAL_LOCATION))
                .GroupBy(x => x.FUNCTIONAL_LOCATION)
                .Select(g => new
                {
                    FunctionalLocation = g.Key,
                    FirstRecord = g.First()
                })
                .ToList();

            _logger.Debug($"GetReliabilitySummary: Found {groupedData.Count} unique FunctionalLocations");

            // Ambil data reliability yang sudah disimpan (jika ada)
            List<ReliabilityData> reliabilityDataList = new List<ReliabilityData>();
            try
            {
                reliabilityDataList = _unitofwork.ReliabilityData.Get().ToList();
            }
            catch (Exception ex)
            {
                _logger.Warning(ex, "Tabel ReliabilityData belum ada atau error, menggunakan list kosong");
                reliabilityDataList = new List<ReliabilityData>();
            }

            // Map ke ViewModel
            var result = groupedData.Select(g => 
            {
                var funcLoc = g.FunctionalLocation;
                var sapData = g.FirstRecord;
                
                // Cari data reliability yang sudah disimpan
                var savedData = reliabilityDataList.FirstOrDefault(r => r.FunctionalLocation == funcLoc);
                
                // Ambil data RCM untuk Criticality dan Risk
                HCML.Mechanical.ViewModels.RCMAssetViewModel rcmData = null;
                try
                {
                    rcmData = _unitofwork.RcmRepository.Get()
                        .FirstOrDefault(r => r.FuncLoc == funcLoc);
                }
                catch (Exception ex)
                {
                    _logger.Warning(ex, $"Error mengambil data RCM untuk FuncLoc: {funcLoc}");
                    rcmData = null;
                }

                // Hitung MTBF dan MTTR menggunakan kolom Start, Finish, dan TotalFailure dari SapNotifications
                decimal? mtbf = 0;
                decimal? mttr = 0;

                try
                {
                    // Ambil data dari SapNotifications dengan kolom Start, Finish, dan TotalFailure
                    var sapDataForCalculation = query.Where(x => x.FUNCTIONAL_LOCATION == funcLoc &&
                        !string.IsNullOrEmpty(x.Start) &&
                        !string.IsNullOrEmpty(x.Finish) &&
                        !string.IsNullOrEmpty(x.TotalFailure))
                    .FirstOrDefault();

                    if (sapDataForCalculation != null)
                    {
                        // Parse tanggal Start dan Finish
                        var startDate = ParseDateFlexible(sapDataForCalculation.Start);
                        var finishDate = ParseDateFlexible(sapDataForCalculation.Finish);

                        if (startDate.HasValue && finishDate.HasValue && finishDate.Value > startDate.Value)
                        {
                            // Parse TotalFailure
                            if (int.TryParse(sapDataForCalculation.TotalFailure, out int totalFailure) && totalFailure > 0)
                            {
                                // Hitung selisih waktu dalam hari: (Finish - Start)
                                var timeDifferenceDays = (finishDate.Value - startDate.Value).TotalDays;

                                // MTBF = (Finish - Start) * 24 / TotalFailure
                                // (Finish - Start) dalam hari, dikalikan 24 untuk konversi ke jam, lalu dibagi TotalFailure
                                mtbf = (decimal)((timeDifferenceDays * 24) / totalFailure);

                                // MTTR = (Finish - Start) * 24 / TotalFailure
                                mttr = (decimal)((timeDifferenceDays * 24) / totalFailure);
                            }
                        }
                    }
                }
                catch (Exception ex)
                {
                    _logger.Warning(ex, $"Error menghitung MTBF dan MTTR untuk FuncLoc: {funcLoc}");
                    mtbf = 0;
                    mttr = 0;
                }

                return new ReliabilitySummaryViewModel
                {
                    FunctionalLocation = funcLoc ?? string.Empty,
                    FunctLocDescrip = savedData?.FunctLocDescrip ?? sapData?.FUNCTLOC_DESCRP ?? string.Empty,
                    MainWorkCenter = savedData?.MainWorkCenter ?? sapData?.MnWkCtr ?? string.Empty,
                    AssetClass = savedData?.AssetClass ?? sapData?.ASSET_CLASS ?? string.Empty,
                    Mtbf = mtbf,
                    Mttr = mttr,
                    FailureDesc = savedData?.FailureDesc ?? sapData?.FAILURE_MODE_DESC ?? "-",
                    FailureDetailDesc = savedData?.FailureDetailDesc ?? sapData?.FAILURE_DETAIL_DESC ?? "-",
                    FailureCauseDesc = savedData?.FailureCauseDesc ?? sapData?.FAILURE_CAUSE_DESC ?? "-",
                    AssetReplace = savedData?.AssetReplace ?? sapData?.ASSET_REPLACED_REPAIR ?? "-"
                };
            }).ToList();

            // Apply search filter
            var searchValue = request.SearchValue;
            if (!string.IsNullOrEmpty(searchValue))
            {
                var searchLower = searchValue.ToLower();
                result = result.Where(x => 
                    x.FunctionalLocation.ToLower().Contains(searchLower) ||
                    x.FunctLocDescrip.ToLower().Contains(searchLower) ||
                    x.MainWorkCenter.ToLower().Contains(searchLower) ||
                    x.AssetClass.ToLower().Contains(searchLower)
                ).ToList();
            }

            var totalRecords = result.Count;

            // Pagination
            var data = result
                .Skip(request.Start)
                .Take(request.PageSize)
                .ToList();

            var response = new DataTableResponse<ReliabilitySummaryViewModel>
            {
                Draw = request.Draw,
                RecordsTotal = totalRecords,
                RecordsFiltered = totalRecords,
                Data = data
            };

            return Ok(response);
        }
        catch (Exception ex)
        {
            _logger.Error(ex, "Error di GetReliabilitySummary");
            var errorResponse = new DataTableResponse<ReliabilitySummaryViewModel>
            {
                Draw = 1,
                RecordsTotal = 0,
                RecordsFiltered = 0,
                Data = new List<ReliabilitySummaryViewModel>()
            };
            return Ok(errorResponse);
        }
    }

    /// <summary>
    /// Get reliability detail berdasarkan FunctionalLocation untuk form input
    /// </summary>
    [HttpGet]
    public IActionResult GetReliabilityDetail(string functionalLocation)
    {
        try
        {
            if (string.IsNullOrEmpty(functionalLocation))
            {
                return BadRequest(new { success = false, message = "FunctionalLocation cannot be empty" });
            }

            // Ambil data dari SapNotifications
            var sapData = _unitofwork.SapNotification.Get()
                .FirstOrDefault(x => x.FUNCTIONAL_LOCATION == functionalLocation);

            if (sapData == null)
            {
                return NotFound(new { success = false, message = "Data not found" });
            }

            // Ambil data reliability yang sudah disimpan
            ReliabilityData reliabilityData = null;
            try
            {
                reliabilityData = _unitofwork.ReliabilityData.Get()
                    .FirstOrDefault(r => r.FunctionalLocation == functionalLocation);
            }
            catch (Exception ex)
            {
                _logger.Warning(ex, "Tabel ReliabilityData belum ada atau error saat mengambil detail");
                reliabilityData = null;
            }

            // Ambil data RCM untuk Criticality dan Risk
            var rcmData = (HCML.Mechanical.ViewModels.RCMAssetViewModel)null;
            try
            {
                rcmData = _unitofwork.RcmRepository.Get()
                    .FirstOrDefault(r => r.FuncLoc == functionalLocation);
            }
            catch (Exception ex)
            {
                _logger.Warning(ex, $"Error mengambil data RCM untuk FuncLoc: {functionalLocation}");
                rcmData = null;
            }

            // Hitung No. of Failure dari SAP
            int failureCount = 0;
            try
            {
                failureCount = _unitofwork.SapNotification.Get()
                    .Count(x => x.FUNCTIONAL_LOCATION == functionalLocation &&
                        x.Type != null && x.MAT != null &&
                        x.Type.ToUpper().Trim() == "HM01" &&
                        (x.MAT.ToUpper().Trim() == "H01" || x.MAT.ToUpper().Trim() == "H02"));
            }
            catch (Exception ex)
            {
                _logger.Warning(ex, $"Error menghitung failure count untuk FuncLoc: {functionalLocation}");
                failureCount = 0;
            }

            // Hitung MTBF dan MTTR menggunakan kolom Start, Finish, dan TotalFailure dari SapNotifications
            decimal? mtbf = 0;
            decimal? mttr = 0;

            try
            {
                // Ambil data dari SapNotifications dengan kolom Start, Finish, dan TotalFailure
                var sapDataForCalculation = _unitofwork.SapNotification.Get()
                    .Where(x => x.FUNCTIONAL_LOCATION == functionalLocation &&
                        !string.IsNullOrEmpty(x.Start) &&
                        !string.IsNullOrEmpty(x.Finish) &&
                        !string.IsNullOrEmpty(x.TotalFailure))
                    .FirstOrDefault();

                if (sapDataForCalculation != null)
                {
                    // Parse tanggal Start dan Finish
                    var startDate = ParseDateFlexible(sapDataForCalculation.Start);
                    var finishDate = ParseDateFlexible(sapDataForCalculation.Finish);

                    if (startDate.HasValue && finishDate.HasValue && finishDate.Value > startDate.Value)
                    {
                        // Parse TotalFailure
                        if (int.TryParse(sapDataForCalculation.TotalFailure, out int totalFailure) && totalFailure > 0)
                        {
                            // Hitung selisih waktu dalam hari: (Finish - Start)
                            var timeDifferenceDays = (finishDate.Value - startDate.Value).TotalDays;

                            // MTBF = (Finish - Start) * 24 / TotalFailure
                            // (Finish - Start) dalam hari, dikalikan 24 untuk konversi ke jam, lalu dibagi TotalFailure
                            mtbf = (decimal)((timeDifferenceDays * 24) / totalFailure);

                            // MTTR = (Finish - Start) * 24 / TotalFailure
                            mttr = (decimal)((timeDifferenceDays * 24) / totalFailure);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                _logger.Warning(ex, $"Error menghitung MTBF dan MTTR untuk FuncLoc: {functionalLocation}");
                mtbf = 0;
                mttr = 0;
            }

            var detail = new ReliabilityDataDetailViewModel
            {
                Id = reliabilityData?.ID,
                FuncLoc = sapData.FunctionalLocation ?? string.Empty,
                FuncLocDesc = reliabilityData?.FunctLocDescrip ?? sapData.FunctLocDescrip ?? string.Empty,
                AssetClass = reliabilityData?.AssetClass ?? sapData.AssetClass ?? string.Empty,
                InstalledYear = reliabilityData?.InstalledYear,
                Criticality = rcmData != null && rcmData.IsCritical ? "Critical" : "Not Critical",
                FailureMode = reliabilityData?.FailureMode ?? string.Empty,
                FailureCause = reliabilityData?.FailureCause ?? string.Empty,
                NoOfFailure = failureCount,
                MttfOreda = reliabilityData?.MttfOreda,
                MttrOreda = reliabilityData?.MttrOreda,
                Mtbf = mtbf,
                Mttr = mttr,
                Risk = rcmData?.RiskCategory ?? string.Empty
            };

            // Ambil MAIN_WORK_CTR (MnWkCtr) dari SapNotifications
            var mainWorkCenter = sapData.MnWkCtr ?? string.Empty;
            
            // Dapatkan list failure modes berdasarkan MAIN_WORK_CTR
            var failureModes = GetFailureModesListByWorkCenter(mainWorkCenter);

            return Ok(new { 
                success = true, 
                data = detail,
                mainWorkCenter = mainWorkCenter,
                failureModes = failureModes
            });
        }
        catch (Exception ex)
        {
            _logger.Error(ex, "Error di GetReliabilityDetail");
            return StatusCode(500, new { success = false, message = $"Error: {ex.Message}" });
        }
    }

    /// <summary>
    /// Get list failure modes berdasarkan MAIN_WORK_CTR
    /// </summary>
    [HttpGet]
    public IActionResult GetFailureModesByWorkCenter(string? mainWorkCenter)
    {
        try
        {
            var failureModes = GetFailureModesListByWorkCenter(mainWorkCenter ?? string.Empty);
            return Ok(new { success = true, failureModes = failureModes });
        }
        catch (Exception ex)
        {
            _logger.Error(ex, "Error di GetFailureModesByWorkCenter");
            return StatusCode(500, new { success = false, message = $"Error: {ex.Message}" });
        }
    }

    /// <summary>
    /// Helper method untuk mendapatkan list failure modes berdasarkan MAIN_WORK_CTR
    /// </summary>
    private List<FailureModeOption> GetFailureModesListByWorkCenter(string mainWorkCenter)
    {
        var workCenter = mainWorkCenter?.Trim().ToUpper() ?? string.Empty;
        var failureModes = new List<FailureModeOption>();

        // Jika MECHBD, MECHMDA, MECHMBH, MECHMAC
        if (workCenter == "MECHBD" || workCenter == "MECHMDA" || workCenter == "MECHMBH" || workCenter == "MECHMAC")
        {
            failureModes = new List<FailureModeOption>
            {
                new FailureModeOption { Code = "AIR", Description = "Abnormal instrument reading" },
                new FailureModeOption { Code = "BRD", Description = "Breakdown" },
                new FailureModeOption { Code = "ERO", Description = "Erratic output" },
                new FailureModeOption { Code = "ELF", Description = "External leakage - fuel" },
                new FailureModeOption { Code = "ELP", Description = "External leakage - process medium" },
                new FailureModeOption { Code = "ELU", Description = "External leakage - utility medium" },
                new FailureModeOption { Code = "FTS", Description = "Failure to start on demand" },
                new FailureModeOption { Code = "HIO", Description = "High output Overspeed/output above acceptance" },
                new FailureModeOption { Code = "INL", Description = "Internal leakage" },
                new FailureModeOption { Code = "LOO", Description = "Low output" },
                new FailureModeOption { Code = "NOI", Description = "Noise" },
                new FailureModeOption { Code = "OHE", Description = "Overheating" },
                new FailureModeOption { Code = "PDE", Description = "Parameter deviation" },
                new FailureModeOption { Code = "PLU", Description = "Plugged/ choked" },
                new FailureModeOption { Code = "SER", Description = "Minor in-service problems" },
                new FailureModeOption { Code = "STD", Description = "Structural deficiency" },
                new FailureModeOption { Code = "STP", Description = "Failure to stop on demand" },
                new FailureModeOption { Code = "OTH", Description = "Other" },
                new FailureModeOption { Code = "UNK", Description = "Unknown" },
                new FailureModeOption { Code = "UST", Description = "Spurious stop" },
                new FailureModeOption { Code = "VIB", Description = "Vibration" },
                new FailureModeOption { Code = "FCO", Description = "Failure to connect" },
                new FailureModeOption { Code = "IHT", Description = "Insufficient heat transfer" },
                new FailureModeOption { Code = "FLP", Description = "Failure in lightning protection system" },
                new FailureModeOption { Code = "FRO", Description = "Failure to rotate" },
                new FailureModeOption { Code = "FTD", Description = "Failure to disconnect" },
                new FailureModeOption { Code = "FTI", Description = "Failure to function as intended" },
                new FailureModeOption { Code = "LBP", Description = "Low oil supply pressure" },
                new FailureModeOption { Code = "LOA", Description = "Load drop" },
                new FailureModeOption { Code = "LOB", Description = "Loss of buoyancy" },
                new FailureModeOption { Code = "MOF", Description = "Mooring failure" },
                new FailureModeOption { Code = "PTF", Description = "Power/signal transmission failure" },
                new FailureModeOption { Code = "SBU", Description = "Sludge build-up" },
                new FailureModeOption { Code = "SLP", Description = "Slippage" },
                new FailureModeOption { Code = "SPO", Description = "Spurious operation" },
                new FailureModeOption { Code = "CLW", Description = "Control-line-to-well communication" },
                new FailureModeOption { Code = "FTC", Description = "Failure to close on demand" },
                new FailureModeOption { Code = "FTF", Description = "Failure to function on demand" },
                new FailureModeOption { Code = "FTO", Description = "Failure to open on demand" },
                new FailureModeOption { Code = "ILP", Description = "Internal leakage - process medium" },
                new FailureModeOption { Code = "ILU", Description = "Internal leakage - utility medium" },
                new FailureModeOption { Code = "LCP", Description = "Leakage in closed position" },
                new FailureModeOption { Code = "PCL", Description = "Premature closure" },
                new FailureModeOption { Code = "WCL", Description = "Well-to-control-line communication" }
            };
        }
        // Jika ELECXXX (dimulai dengan ELEC)
        else if (workCenter.StartsWith("ELEC"))
        {
            failureModes = new List<FailureModeOption>
            {
                new FailureModeOption { Code = "AIR", Description = "Abnormal instrument reading" },
                new FailureModeOption { Code = "BRD", Description = "Breakdown" },
                new FailureModeOption { Code = "DOP", Description = "Delayed operation" },
                new FailureModeOption { Code = "ELU", Description = "External leakage - utility medium" },
                new FailureModeOption { Code = "ERO", Description = "Erratic output" },
                new FailureModeOption { Code = "FOF", Description = "Faulty output frequency" },
                new FailureModeOption { Code = "FOV", Description = "Faulty output voltage" },
                new FailureModeOption { Code = "FTC", Description = "Failure to close on demand" },
                new FailureModeOption { Code = "FTF", Description = "Failure to function on demand" },
                new FailureModeOption { Code = "FTI", Description = "Failure to function as intended" },
                new FailureModeOption { Code = "FTO", Description = "Failure to open on demand" },
                new FailureModeOption { Code = "FTR", Description = "Failure to regulate" },
                new FailureModeOption { Code = "HIO", Description = "High output" },
                new FailureModeOption { Code = "INL", Description = "Internal leakage" },
                new FailureModeOption { Code = "LOO", Description = "Low output" },
                new FailureModeOption { Code = "NOI", Description = "Noise" },
                new FailureModeOption { Code = "OHE", Description = "Overheating" },
                new FailureModeOption { Code = "OTH", Description = "Other" },
                new FailureModeOption { Code = "PDE", Description = "Parameter deviation" },
                new FailureModeOption { Code = "PLU", Description = "Plugged/ choked" },
                new FailureModeOption { Code = "SER", Description = "Minor in-service problems" },
                new FailureModeOption { Code = "SPO", Description = "Spurious operation" },
                new FailureModeOption { Code = "STD", Description = "Structural deficiency" },
                new FailureModeOption { Code = "UNK", Description = "Unknown" },
                new FailureModeOption { Code = "UST", Description = "Spurious stop" },
                new FailureModeOption { Code = "VIB", Description = "Vibration" }
            };
        }
        // Jika INSTXXX, HSEXXX, SAFETYXX (dimulai dengan INST, HSE, atau SAFETY)
        else if (workCenter.StartsWith("INST") || workCenter.StartsWith("HSE") || workCenter.StartsWith("SAFETY"))
        {
            failureModes = new List<FailureModeOption>
            {
                new FailureModeOption { Code = "AIR", Description = "Abnormal instrument reading" },
                new FailureModeOption { Code = "BRD", Description = "Breakdown" },
                new FailureModeOption { Code = "DOP", Description = "Delayed operation" },
                new FailureModeOption { Code = "ELP", Description = "External leakage - process medium" },
                new FailureModeOption { Code = "ELU", Description = "External leakage - utility medium" },
                new FailureModeOption { Code = "ERO", Description = "Erratic output" },
                new FailureModeOption { Code = "FTC", Description = "Failure to close on demand" },
                new FailureModeOption { Code = "FTF", Description = "Failure to function on demand" },
                new FailureModeOption { Code = "FTO", Description = "Failure to open on demand" },
                new FailureModeOption { Code = "FTS", Description = "Failure to start on demand" },
                new FailureModeOption { Code = "HIO", Description = "High output" },
                new FailureModeOption { Code = "INL", Description = "Internal leakage" },
                new FailureModeOption { Code = "LCP", Description = "Leakage in closed position" },
                new FailureModeOption { Code = "LOA", Description = "Load drop" },
                new FailureModeOption { Code = "LOO", Description = "Low output" },
                new FailureModeOption { Code = "NOI", Description = "Noise" },
                new FailureModeOption { Code = "NOO", Description = "No output" },
                new FailureModeOption { Code = "OHE", Description = "Overheating" },
                new FailureModeOption { Code = "OTH", Description = "Other" },
                new FailureModeOption { Code = "PLU", Description = "Plugged/ choked" },
                new FailureModeOption { Code = "POW", Description = "Insufficient power" },
                new FailureModeOption { Code = "PTF", Description = "Power/signal transmission failure" },
                new FailureModeOption { Code = "SER", Description = "Minor in-service problems" },
                new FailureModeOption { Code = "SHH", Description = "Spurious high alarm level" },
                new FailureModeOption { Code = "SLL", Description = "Spurious low alarm level" },
                new FailureModeOption { Code = "SLP", Description = "Slippage" },
                new FailureModeOption { Code = "SPO", Description = "Spurious operation" },
                new FailureModeOption { Code = "STD", Description = "Structural deficiency" },
                new FailureModeOption { Code = "STP", Description = "Failure to stop on demand" },
                new FailureModeOption { Code = "UNK", Description = "Unknown" },
                new FailureModeOption { Code = "UST", Description = "Spurious stop" },
                new FailureModeOption { Code = "VIB", Description = "Vibration" },
                new FailureModeOption { Code = "VLO", Description = "Very low output" },
                new FailureModeOption { Code = "CLW", Description = "Control-line-to-well communication" },
                new FailureModeOption { Code = "ILP", Description = "Internal leakage - process medium" },
                new FailureModeOption { Code = "ILU", Description = "Internal leakage - utility medium" },
                new FailureModeOption { Code = "PCL", Description = "Premature closure" },
                new FailureModeOption { Code = "PDE", Description = "Parameter deviation" },
                new FailureModeOption { Code = "WCL", Description = "Well-to-control-line communication" }
            };
        }
        // Jika PIPEBD, PIPMAC
        else if (workCenter == "PIPEBD" || workCenter == "PIPMAC")
        {
            failureModes = new List<FailureModeOption>
            {
                new FailureModeOption { Code = "AIR", Description = "Abnormal instrument reading" },
                new FailureModeOption { Code = "BRD", Description = "Breakdown" },
                new FailureModeOption { Code = "ELP", Description = "External leakage - process medium" },
                new FailureModeOption { Code = "ELU", Description = "External leakage - utility medium" },
                new FailureModeOption { Code = "FCO", Description = "Failure to connect" },
                new FailureModeOption { Code = "IHT", Description = "Insufficient heat transfer" },
                new FailureModeOption { Code = "INL", Description = "Internal leakage" },
                new FailureModeOption { Code = "FLP", Description = "Failure in lightning protection system" },
                new FailureModeOption { Code = "FRO", Description = "Failure to rotate" },
                new FailureModeOption { Code = "FTD", Description = "Failure to disconnect" },
                new FailureModeOption { Code = "FTI", Description = "Failure to function as intended" },
                new FailureModeOption { Code = "FTS", Description = "Failure to start on demand" },
                new FailureModeOption { Code = "LBP", Description = "Low oil supply pressure" },
                new FailureModeOption { Code = "LOA", Description = "Load drop" },
                new FailureModeOption { Code = "LOB", Description = "Loss of buoyancy" },
                new FailureModeOption { Code = "LOO", Description = "Low output" },
                new FailureModeOption { Code = "MOF", Description = "Mooring failure" },
                new FailureModeOption { Code = "NOI", Description = "Noise" },
                new FailureModeOption { Code = "OHE", Description = "Overheating" },
                new FailureModeOption { Code = "OTH", Description = "Other" },
                new FailureModeOption { Code = "PDE", Description = "Parameter deviation" },
                new FailureModeOption { Code = "PLU", Description = "Plugged/ choked" },
                new FailureModeOption { Code = "PTF", Description = "Power/signal transmission failure" },
                new FailureModeOption { Code = "SBU", Description = "Sludge build-up" },
                new FailureModeOption { Code = "SER", Description = "Minor in-service problems" },
                new FailureModeOption { Code = "SLP", Description = "Slippage" },
                new FailureModeOption { Code = "SPO", Description = "Spurious operation" },
                new FailureModeOption { Code = "STD", Description = "Structural deficiency" },
                new FailureModeOption { Code = "STP", Description = "Failure to stop on demand" },
                new FailureModeOption { Code = "UNK", Description = "Unknown" },
                new FailureModeOption { Code = "VIB", Description = "Vibration" }
            };
        }
        // Default: return empty list jika tidak match
        else
        {
            failureModes = new List<FailureModeOption>();
        }

        return failureModes.OrderBy(f => f.Code).ToList();
    }

    /// <summary>
    /// Helper method untuk mendapatkan semua failure mode codes yang mungkin (ISO 14224)
    /// </summary>
    private List<string> GetAllPossibleFailureModeCodes()
    {
        // Gabungkan semua failure mode codes dari semua work center untuk mendapatkan daftar lengkap
        var allCodes = new HashSet<string>();
        
        // Ambil semua codes dari setiap work center type
        var mechCodes = GetFailureModesListByWorkCenter("MECHBD");
        var elecCodes = GetFailureModesListByWorkCenter("ELECBD");
        var instCodes = GetFailureModesListByWorkCenter("INSTBD");
        var pipeCodes = GetFailureModesListByWorkCenter("PIPEBD");
        
        // Gabungkan semua codes
        foreach (var code in mechCodes.Select(f => f.Code))
            allCodes.Add(code);
        foreach (var code in elecCodes.Select(f => f.Code))
            allCodes.Add(code);
        foreach (var code in instCodes.Select(f => f.Code))
            allCodes.Add(code);
        foreach (var code in pipeCodes.Select(f => f.Code))
            allCodes.Add(code);
        
        // Return sorted list
        return allCodes.OrderBy(c => c).ToList();
    }

    /// <summary>
    /// Save atau Update reliability data
    /// </summary>
    [HttpPost]
    public async Task<IActionResult> SaveReliabilityData([FromBody] ReliabilityDataDetailViewModel model)
    {
        try
        {
            if (string.IsNullOrEmpty(model.FuncLoc))
            {
                return BadRequest(new { success = false, message = "FunctionalLocation cannot be empty" });
            }

            // Ambil data SAP untuk mendapatkan data default
            var sapData = _unitofwork.SapNotification.Get()
                .FirstOrDefault(x => x.FUNCTIONAL_LOCATION == model.FuncLoc);

            if (sapData == null)
            {
                return NotFound(new { success = false, message = "SAP data not found for this FunctionalLocation" });
            }

            // Cek apakah data sudah ada
            ReliabilityData existingData = null;
            try
            {
                existingData = _unitofwork.ReliabilityData.Get()
                    .FirstOrDefault(r => r.FunctionalLocation == model.FuncLoc);
            }
            catch (Exception ex)
            {
                _logger.Warning(ex, "Error saat mencari existing ReliabilityData");
                existingData = null;
            }

            ReliabilityData reliabilityData;
            
            if (existingData != null)
            {
                // Update
                reliabilityData = existingData;
                reliabilityData.UpdatedOn = DateTime.Now;
                reliabilityData.UpdatedBy = _unitofwork.CurrentUser ?? "System";
            }
            else
            {
                // Insert baru
                reliabilityData = new ReliabilityData
                {
                    FunctionalLocation = model.FuncLoc,
                    CreatedOn = DateTime.Now,
                    CreatedBy = _unitofwork.CurrentUser ?? "System"
                };
            }

            // Update field-field
            reliabilityData.FunctLocDescrip = model.FuncLocDesc ?? sapData.FunctLocDescrip ?? string.Empty;
            reliabilityData.AssetClass = model.AssetClass ?? sapData.AssetClass ?? string.Empty;
            reliabilityData.InstalledYear = model.InstalledYear;
            
            // Ambil Criticality dari RCM
            var rcmData = _unitofwork.RcmRepository.Get()
                .FirstOrDefault(r => r.FuncLoc == model.FuncLoc);
            reliabilityData.Criticality = rcmData != null && rcmData.IsCritical ? "Critical" : "Not Critical";
            reliabilityData.RiskCategory = rcmData?.RiskCategory ?? string.Empty;

            reliabilityData.FailureMode = model.FailureMode ?? string.Empty;
            reliabilityData.FailureCause = model.FailureCause ?? string.Empty;
            reliabilityData.MttfOreda = model.MttfOreda;
            reliabilityData.MttrOreda = model.MttrOreda;

            // Ambil MainWorkCenter dari SAP
            if (sapData != null && !string.IsNullOrEmpty(sapData.MnWkCtr))
            {
                reliabilityData.MainWorkCenter = sapData.MnWkCtr;
            }

            if (existingData != null)
            {
                _unitofwork.ReliabilityData.Update(reliabilityData);
            }
            else
            {
                _unitofwork.ReliabilityData.Insert(reliabilityData);
            }

            await _unitofwork.SaveAsync();

            return Ok(new { success = true, message = "Data saved successfully", id = reliabilityData.ID });
        }
        catch (Exception ex)
        {
            _logger.Error(ex, "Error di SaveReliabilityData");
            return StatusCode(500, new { success = false, message = $"Error: {ex.Message}" });
        }
    }

    /// <summary>
    /// Get data MnWkCtr yang unik dari SapNotifications untuk dropdown filter
    /// </summary>
    [HttpGet]
    public IActionResult GetMnWkCtrOptions()
    {
        try
        {
            IQueryable<SapNotification> query;
            try
            {
                var allNotifications = _unitofwork.SapNotification.Get();
                query = allNotifications.AsQueryable();
            }
            catch (Exception ex)
            {
                _logger.Warning(ex, "Tabel SapNotifications belum ada atau error, mengembalikan list kosong");
                return Ok(new List<string>());
            }

            // Ambil MnWkCtr yang unik dan tidak null/empty, kemudian urutkan
            var mnWkCtrList = query
                .Where(x => !string.IsNullOrEmpty(x.MnWkCtr))
                .Select(x => x.MnWkCtr)
                .Distinct()
                .OrderBy(x => x)
                .ToList();

            return Ok(mnWkCtrList);
        }
        catch (Exception ex)
        {
            _logger.Error(ex, "Error di GetMnWkCtrOptions");
            return Ok(new List<string>());
        }
    }

    /// <summary>
    /// Get data untuk diagram Reliability Status Layout (Failure Modes Pareto dan Consequence Effect Distribution)
    /// </summary>
    [HttpGet]
    public IActionResult GetReliabilityStatusCharts(string? mnWkCtr = null, string? assetType = null)
    {
        try
        {
            // Ambil data dari ReliabilityData
            List<ReliabilityData> reliabilityDataList = new List<ReliabilityData>();
            try
            {
                reliabilityDataList = _unitofwork.ReliabilityData.Get().ToList();
            }
            catch (Exception ex)
            {
                _logger.Warning(ex, "Tabel ReliabilityData belum ada atau error, menggunakan list kosong");
                reliabilityDataList = new List<ReliabilityData>();
            }

            // Filter berdasarkan MnWkCtr dan Asset Type jika ada
            List<string> functionalLocations = new List<string>();
            try
            {
                var sapQuery = _unitofwork.SapNotification.Get().AsQueryable();
                
                // Filter berdasarkan MnWkCtr jika ada
                if (!string.IsNullOrEmpty(mnWkCtr))
                {
                    sapQuery = sapQuery.Where(x => !string.IsNullOrEmpty(x.MnWkCtr) && x.MnWkCtr == mnWkCtr);
                }
                
                // Filter berdasarkan Asset Type jika ada
                if (!string.IsNullOrEmpty(assetType))
                {
                    var assetTypeLower = assetType.ToLower();
                    sapQuery = sapQuery.Where(x => 
                        x.FunctionalLocation != null && 
                        x.FunctionalLocation.ToLower().Contains(assetTypeLower)
                    );
                }
                
                functionalLocations = sapQuery
                    .Select(x => x.FunctionalLocation)
                    .Where(x => !string.IsNullOrEmpty(x))
                    .Distinct()
                    .ToList();
            }
            catch (Exception ex)
            {
                _logger.Warning(ex, "Error saat mengambil FunctionalLocation dari SapNotifications untuk filter");
            }

            // Filter ReliabilityData berdasarkan FunctionalLocation yang sesuai
            if (functionalLocations.Any())
            {
                reliabilityDataList = reliabilityDataList
                    .Where(x => functionalLocations.Contains(x.FunctionalLocation))
                    .ToList();
            }
            else if (!string.IsNullOrEmpty(mnWkCtr) || !string.IsNullOrEmpty(assetType))
            {
                // Jika ada filter tapi tidak ada FunctionalLocation yang cocok, return data kosong
                reliabilityDataList = new List<ReliabilityData>();
            }

            // 1. Pareto Chart - Failure Modes (MODOS DE FALLA ISO 14224)
            // Tentukan work center dari MnWkCtr yang dipilih untuk menentukan failure mode codes yang sesuai
            List<string> allowedFailureModeCodes;
            if (!string.IsNullOrEmpty(mnWkCtr))
            {
                // Ambil work center dari MnWkCtr (MnWkCtr adalah work center itu sendiri)
                var workCenter = mnWkCtr.Trim().ToUpper();
                
                // Ambil failure mode codes yang sesuai dengan work center
                var failureModeOptions = GetFailureModesListByWorkCenter(workCenter);
                allowedFailureModeCodes = failureModeOptions.Select(f => f.Code).ToList();
            }
            else
            {
                // Jika tidak ada filter, tampilkan semua failure mode codes
                allowedFailureModeCodes = GetAllPossibleFailureModeCodes();
            }
            
            // Group by FailureMode dan hitung jumlah event dari data yang ada
            // Handle multiple failure modes (dipisahkan dengan semicolon)
            var failureModesDataDict = new Dictionary<string, int>();
            foreach (var data in reliabilityDataList.Where(x => !string.IsNullOrEmpty(x.FailureMode)))
            {
                // Split by semicolon to handle multiple failure modes
                var failureModes = data.FailureMode.Split(new[] { ';' }, StringSplitOptions.RemoveEmptyEntries)
                    .Select(fm => fm.Trim())
                    .Where(fm => !string.IsNullOrEmpty(fm));
                
                foreach (var failureMode in failureModes)
                {
                    if (failureModesDataDict.ContainsKey(failureMode))
                    {
                        failureModesDataDict[failureMode]++;
                    }
                    else
                    {
                        failureModesDataDict[failureMode] = 1;
                    }
                }
            }

            // Buat list dengan failure mode yang sesuai dengan work center, HANYA yang memiliki data (count > 0)
            // Ambil hanya 20 data terbesar berdasarkan count
            var failureModesData = allowedFailureModeCodes
                .Where(code => failureModesDataDict.ContainsKey(code) && failureModesDataDict[code] > 0)
                .Select(code => new
                {
                    FailureMode = code,
                    Count = failureModesDataDict[code]
                })
                .OrderByDescending(x => x.Count) // Urutkan berdasarkan count descending
                .ThenBy(x => x.FailureMode) // Jika count sama, urutkan berdasarkan kode
                .Take(20) // Batasi hanya 20 data terbesar
                .ToList();

            var failureModesLabels = failureModesData.Select(x => x.FailureMode).ToList();
            var failureModesCounts = failureModesData.Select(x => x.Count).ToList();

            // Buat mapping FailureMode ke Description untuk tooltip
            // Ambil Description dari GetFailureModesListByWorkCenter
            var failureModeToDescriptionMap = new Dictionary<string, string>();
            
            // Dapatkan semua failure mode options untuk membuat mapping Code ke Description
            Dictionary<string, string> allFailureModeDescriptions = new Dictionary<string, string>();
            
            if (!string.IsNullOrEmpty(mnWkCtr))
            {
                // Jika ada filter MnWkCtr, gunakan work center tersebut
                var workCenter = mnWkCtr.Trim().ToUpper();
                var failureModeOptions = GetFailureModesListByWorkCenter(workCenter);
                foreach (var option in failureModeOptions)
                {
                    if (!allFailureModeDescriptions.ContainsKey(option.Code))
                    {
                        allFailureModeDescriptions[option.Code] = option.Description;
                    }
                }
            }
            else
            {
                // Jika tidak ada filter, gabungkan semua failure mode options dari semua work center
                var mechCodes = GetFailureModesListByWorkCenter("MECHBD");
                var elecCodes = GetFailureModesListByWorkCenter("ELECBD");
                var instCodes = GetFailureModesListByWorkCenter("INSTBD");
                var pipeCodes = GetFailureModesListByWorkCenter("PIPEBD");
                
                // Gabungkan semua, prioritas pertama yang ditemukan
                foreach (var option in mechCodes)
                {
                    if (!allFailureModeDescriptions.ContainsKey(option.Code))
                    {
                        allFailureModeDescriptions[option.Code] = option.Description;
                    }
                }
                foreach (var option in elecCodes)
                {
                    if (!allFailureModeDescriptions.ContainsKey(option.Code))
                    {
                        allFailureModeDescriptions[option.Code] = option.Description;
                    }
                }
                foreach (var option in instCodes)
                {
                    if (!allFailureModeDescriptions.ContainsKey(option.Code))
                    {
                        allFailureModeDescriptions[option.Code] = option.Description;
                    }
                }
                foreach (var option in pipeCodes)
                {
                    if (!allFailureModeDescriptions.ContainsKey(option.Code))
                    {
                        allFailureModeDescriptions[option.Code] = option.Description;
                    }
                }
            }
            
            // Buat mapping untuk setiap failure mode code yang ada di chart
            foreach (var failureModeCode in failureModesLabels)
            {
                if (allFailureModeDescriptions.ContainsKey(failureModeCode))
                {
                    failureModeToDescriptionMap[failureModeCode] = allFailureModeDescriptions[failureModeCode];
                }
                else
                {
                    // Fallback ke kode jika tidak ada description
                    failureModeToDescriptionMap[failureModeCode] = failureModeCode;
                }
            }

            // Hitung cumulative percentage untuk Pareto
            var totalEvents = failureModesCounts.Sum();
            var cumulativePercentages = new List<decimal>();
            var cumulative = 0;
            foreach (var count in failureModesCounts)
            {
                cumulative += count;
                var percentage = totalEvents > 0 ? (decimal)cumulative / totalEvents * 100 : 0;
                cumulativePercentages.Add(Math.Round(percentage, 2));
            }

            // 2. Pie Chart - Consequence Effect Distribution
            // Group by FailureCause (People, Environment, Reputation, Asset/Production)
            var consequenceData = reliabilityDataList
                .Where(x => !string.IsNullOrEmpty(x.FailureCause))
                .GroupBy(x => x.FailureCause)
                .Select(g => new
                {
                    Consequence = g.Key,
                    Count = g.Count()
                })
                .ToList();

            var peopleCount = consequenceData.FirstOrDefault(x => x.Consequence.Equals("People", StringComparison.OrdinalIgnoreCase))?.Count ?? 0;
            var environmentCount = consequenceData.FirstOrDefault(x => x.Consequence.Equals("Environment", StringComparison.OrdinalIgnoreCase))?.Count ?? 0;
            var reputationCount = consequenceData.FirstOrDefault(x => x.Consequence.Equals("Reputation", StringComparison.OrdinalIgnoreCase))?.Count ?? 0;
            var assetProductionCount = consequenceData.FirstOrDefault(x => x.Consequence.Equals("Asset/Production", StringComparison.OrdinalIgnoreCase))?.Count ?? 0;

            var totalConsequence = peopleCount + environmentCount + reputationCount + assetProductionCount;

            return Ok(new
            {
                failureModes = new
                {
                    labels = failureModesLabels,
                    counts = failureModesCounts,
                    cumulativePercentages = cumulativePercentages,
                    functLocDescripMap = failureModeToDescriptionMap
                },
                consequenceEffect = new
                {
                    people = peopleCount,
                    environment = environmentCount,
                    reputation = reputationCount,
                    assetProduction = assetProductionCount,
                    total = totalConsequence
                }
            });
        }
        catch (Exception ex)
        {
            _logger.Error(ex, "Error di GetReliabilityStatusCharts");
            return Ok(new
            {
                failureModes = new
                {
                    labels = new List<string>(),
                    counts = new List<int>(),
                    cumulativePercentages = new List<decimal>(),
                    functLocDescripMap = new Dictionary<string, string>()
                },
                consequenceEffect = new
                {
                    people = 0,
                    environment = 0,
                    reputation = 0,
                    assetProduction = 0,
                    total = 0
                }
            });
        }
    }
}

