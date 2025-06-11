using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Aims.Application.Repositories;
using Aims.DataPersistence;
using AutoMapper;
using Dapper;
using HCML.Data;
using HCML.Data.Models;
using HCML.Structure.Models;
using HCML.Structure.ViewModels;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Options;
using MiniProfiler.Integrations;
using Serilog;

namespace Aims.Application.Repositories.Platforms
{
    public class AnomalyRegisterRepository : GenericRepository<AnomalyRegister>, IAnomalyRegisterRepository
    {
        public DataTableResponse<AnomalyRegisterDto> SearchByDate(DataTableRequest request, DateTime dtstart, DateTime dtend)
        {
            IQueryable<AnomalyRegisterDto> anomalies =
               (from a in Context.Platform_AnomalyRegisters
                join e in Context.Equipments on a.EquipmentId equals e.ID into ps
                from e in ps.DefaultIfEmpty()
                where a.CreatedOn >= dtstart && a.CreatedOn <= dtend
                select new AnomalyRegisterDto
                {
                    ID = a.ID,
                    RecommendationNo = a.RecommendationNo,
                    LastInspectionDate = a.LastInspectionDate,
                    LastInspectionYear = a.LastInspectionYear,
                    Findings = a.Findings,
                    Recommendation = a.Recommendation,
                    Priority = a.Priority,
                    Status = a.Status,
                    CloseDate = a.CloseDate,
                    EquipmentId = a.EquipmentId,
                    Funcloc = e.FuncLoc,
                    CreatedOn = a.CreatedOn,
                    TagNumber = a.TagNumber

                });
            IQueryable<AnomalyRegisterDto> filtered;
            IQueryable<AnomalyRegisterDto> data;

            if (request.SearchValue != null && !string.IsNullOrEmpty(request.SearchValue))
            {
                filtered = anomalies.Where(x =>
                  x.RecommendationNo.Contains(request.SearchValue) ||
                  x.Findings.Contains(request.SearchValue) ||
                  x.Recommendation.Contains(request.SearchValue) ||
                  x.Priority.Contains(request.SearchValue) ||
                   x.CloseDate.ToString().Contains(request.SearchValue) ||
                  x.Funcloc.Contains(request.SearchValue) ||
                  x.TagNumber.Contains(request.SearchValue) 
                  );
                data = filtered.Skip(request.Start).Take(request.PageSize);

            }
            else
            {
                filtered= anomalies;
                data = anomalies.Skip(request.Start).Take(request.PageSize);

            }

            DataTableResponse<AnomalyRegisterDto> res = new DataTableResponse<AnomalyRegisterDto>();
            res.Data=data.ToList();
            res.RecordsFiltered=filtered.Count();
            res.RecordsTotal=anomalies.Count();
            res.Draw = request.Draw;
            return res;

        }
        public AnomalyRegisterRepository(AimsDb dbcontext, IMapper mapper) : base(dbcontext, mapper)
        {
        }

        public IEnumerable<AnomalyRegister> GetByPlatformId(int platformid)
        {
            var anomalies = Context.Platform_AnomalyRegisters.ToList();
            return anomalies;
        }

        public List<AnomalyRegisterDto> GetOutStanding()
        {
            var anomalies = Context.Platform_AnomalyRegisters.Where(x => x.Status != nameof(AnomalyRegisterStatus.Close)).ToList();
            List<AnomalyRegisterDto> model = new List<AnomalyRegisterDto>(anomalies.Count);
            Mapper.Map(anomalies, model);
            return model;
        }

        public IEnumerable<AnomalyRegisterDto> SearchByDate(DateTime currentMonthStartDate, DateTime currentMonthEndDate)
        {
            var anomalies =
                (from a in Context.Platform_AnomalyRegisters
                 join e in Context.Equipments on a.EquipmentId equals e.ID into ps
                 from e in ps.DefaultIfEmpty()
                 where a.CreatedOn >= currentMonthStartDate && a.CreatedOn <= currentMonthEndDate
                 select new AnomalyRegisterDto
                 {
                     ID = a.ID,
                     RecommendationNo = a.RecommendationNo,
                     LastInspectionDate = a.LastInspectionDate,
                     LastInspectionYear = a.LastInspectionYear,
                     Findings = a.Findings,
                     Recommendation = a.Recommendation,
                     Priority = a.Priority,
                     Status = a.Status,
                     CloseDate = a.CloseDate,
                     EquipmentId = a.EquipmentId,
                     Funcloc = e.FuncLoc,
                     CreatedOn = a.CreatedOn

                 }).ToList();


            return anomalies;

        }
        public int GetTotalByDate(DateTime currentMonthStartDate, DateTime currentMonthEndDate)
        {
            var anomalies = Context.Platform_AnomalyRegisters.Where(d => d.CreatedOn >= currentMonthStartDate && d.CreatedOn <= currentMonthEndDate)
                .Select(d => d.ID).Count();
            return anomalies;

        }
        public
        int GetTotalOpen()
        {
            var anomalies = Context.Platform_AnomalyRegisters.Where(d => d.Status== AnomalyRegisterStatus.Open.ToString())
               .Select(d => d.ID).Count();
            return anomalies;
        }

        public int Edit(AnomalyRegisterDto anomalyRegister)
        {
            var data = GetById(anomalyRegister.ID);
            data.RecommendationNo = anomalyRegister.RecommendationNo;
            data.LastInspectionDate = anomalyRegister.LastInspectionDate ?? DateTime.Now;
            data.LastInspectionYear = anomalyRegister.LastInspectionYear;
            data.EquipmentId = anomalyRegister.EquipmentId;
            data.Findings = anomalyRegister.Findings;
            data.Recommendation = anomalyRegister.Recommendation;
            data.Priority = anomalyRegister.Priority;
            data.Status = anomalyRegister.Status;
            data.CloseDate = anomalyRegister.CloseDate;
            data.ModifiedBy = anomalyRegister.ModifiedBy;
            data.ModifiedOn = anomalyRegister.ModifiedOn;
            data.TagNumber= anomalyRegister.TagNumber;
            base.Update(data);
            int res = Context.SaveChanges();
            anomalyRegister.ID = data.ID;
            return res;
            //throw new NotImplementedException();
        }
        public int Create(AnomalyRegisterDto anomalyRegister)
        {
            var data = new AnomalyRegister();
            Mapper.Map(anomalyRegister, data);

            base.Insert(data);
            return Context.SaveChanges();
            //throw new NotImplementedException();
        }


    }
    public interface IAnomalyRawSqlRepository
    {
        DataTableResponse<AnomalyRegisterDto> Query(DataTableRequest req, DateTime start, DateTime end);

    }
    public class AnomalyRawSqlRepository : GenericRawSqlRepository<AnomalyRegisterDto>, IAnomalyRawSqlRepository
    {
        public AnomalyRawSqlRepository(IOptions<AimsAppSetting> appsettings, IConfiguration configuration) : base(configuration,appsettings, "Platform_AnomalyRegisters")
        {
        }

        public DataTableResponse<AnomalyRegisterDto> Query(DataTableRequest req, DateTime start, DateTime end)
        {
            StringBuilder sql = new StringBuilder($@"select 
		a.[ID]
      ,a.[RecommendationNo]
      ,a.[LastInspectionDate]
      ,a.[LastInspectionYear]
      ,a.[Findings]
      ,a.[Recommendation]
      ,a.[Priority]
      ,a.[Status]
      ,a.[CloseDate]
      ,a.[PlatformId]
      ,a.[CreatedBy]
      ,a.[CreatedOn]
      ,a.[ModifiedBy]
      ,a.[ModifiedOn]
      ,a.[EquipmentId]
      ,a.[TagNumber]
	  ,e.FuncLoc
from Platform_AnomalyRegisters a
left join Equipments e on a.EquipmentId=e.ID
            where  a.CreatedOn between @start and @end
              ");
            string where = string.Empty;

            if (req.SearchValue != null && !string.IsNullOrEmpty(req.SearchValue))
            {
                where = $" where a.CreatedOn between @start and @end" +
                    $" AND (e.FuncLoc like '%{req.SearchValue}%' OR " +
                    $"a.RecommendationNo like '%{req.SearchValue}%' OR " +
                    $"a.LastInspectionDate like '%{req.SearchValue}%' OR " +
                    $"a.TagNumber like '%{req.SearchValue}%' OR " +
                    //$"w.CreatedBy like '%{SearchValue}%' OR " +
                    //$"w.CreatedOn like '%{SearchValue}%' OR " +
                    //$"w.ModifiedBy like '%{SearchValue}%' OR " +
                    //$"w.ModifiedOn like '%{SearchValue}%' OR " +
                    $"a.Findings like '%{req.SearchValue}%' OR " +
                    $"a.Priority like '%{req.SearchValue}%' OR " +
                    $"a.Priority like '%{req.SearchValue}%' OR " +
                    $"a.CloseDate like '%{req.SearchValue}%' OR " +
                    $"a.CreatedOn like '%{req.SearchValue}%' OR " +
                    $"a.Priority like '%{req.SearchValue}%' )";

                sql.Replace($"where  a.CreatedOn between @start and @end", where);
            }

            sql.Append(" order by a.ID ");

            if (req.SortColumn != null)
                sql.Replace("order by a.ID ", $"order by {req.SortColumn} {req.SortColumnDirection}");


            StringBuilder sqlfilter = new StringBuilder($@"select count(a.ID) from Platform_AnomalyRegisters a
left join Equipments e on a.EquipmentId=e.ID
                where  a.CreatedOn between @start and @end");

            if (req.SearchValue != null && !string.IsNullOrEmpty(req.SearchValue))
            {
                sqlfilter.Replace($"where  a.CreatedOn between @start and @end", where);
            }
            
            sql.Append(@" OFFSET @offset ROWS   FETCH NEXT @pageSize ROWS ONLY");

            StringBuilder sqltotal = new StringBuilder($@"select count(a.ID) from Platform_AnomalyRegisters a
                left join Equipments e on a.EquipmentId=e.ID
                where  a.CreatedOn between @start and @end");
            DataTableResponse<AnomalyRegisterDto> res = new DataTableResponse<AnomalyRegisterDto>();
            var cp = CustomDbProfiler.Current;
            using (var connection = ProfiledDbConnectionFactory.New(new SqlServerDbConnectionFactory(ConnectionString), cp))
            {
                res.Data = connection.Query<AnomalyRegisterDto>(sql.ToString(), new { offset = req.Start, pageSize = req.PageSize, start = start, end = end }, commandTimeout: 30);
                res.RecordsTotal = connection.ExecuteScalar<int>(sqltotal.ToString(), new { start = start, end = end }, commandTimeout: 30);
                res.RecordsFiltered = connection.ExecuteScalar<int>(sqlfilter.ToString(), new { start = start, end = end }, commandTimeout: 30);

            }
            _logger.Debug(cp.ProfilerContext.GetCommands());
            res.Draw = req.Draw;
            return res;
        }
    }
}