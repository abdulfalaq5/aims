using System;
using System.Collections.Generic;
using System.Linq;
using Aims.DataPersistence;
using AutoMapper;
using HCML.Data.Models;
using HCML.Data.ViewModels;
using HCML.Pipeline.Models;
using HCML.Pipeline.ViewModels;
using Microsoft.EntityFrameworkCore;
using Serilog;

namespace Aims.Application.Repositories.Pipelines
{
    public class PipelineRbiRunItemRepository : GenericRepository<PipelineRbiRunItem>
    {
        private readonly ILogger logger;

        public PipelineRbiRunItemRepository(AimsDb dbcontext, IMapper mapper) : base(dbcontext, mapper)
        {
            logger = Log.ForContext<PipelineRbiRunItemRepository>();
        }
        public IEnumerable<PipelineActiveAssesment> GetActiveAssesments(int equipmentId)
        {
            var data = (from a in Context.Pipeline_RbiRunItems.Include(d=> d.InspectionDataDetails)
                    join p in Context.Pipelines on a.PipelineID equals p.PipelineId
                    join r in Context.Pipeline_RbiRuns on a.PipelineRbiRunID equals r.ID
                    where a.IsActive == true && p.EquipmentId==equipmentId
                    select new PipelineActiveAssesment( p.EquipmentId, a.ID, p.PipelineName, r.Title, p.PipelineId, a.InspectionDataDetails)                        
                ).TagWith("== Pipeline Active Assesment ==").ToList();

            return data;
        }

        public IEnumerable<PipelineActiveAssesment> GetActiveAssesments()
        {
            var data = (from a in Context.Pipeline_RbiRunItems.Include(d=> d.InspectionDataDetails)
                    join p in Context.Pipelines on a.PipelineID equals p.PipelineId
                    join r in Context.Pipeline_RbiRuns on a.PipelineRbiRunID equals r.ID
                    where a.IsActive == true
                    select new PipelineActiveAssesment( p.EquipmentId, a.ID, p.PipelineName, r.Title, p.PipelineId, a.InspectionDataDetails)                        
                ).TagWith("== Pipeline Active Assesment ==").ToList();

            return data;
        }

        public void DeleteById(int id)
        {
            var runData = (from s in Context.Pipeline_RbiRunDatas
                join i in Context.Pipeline_RbiRunItems on s.PipelineRbiRunItemID equals i.ID
                where i.ID == id
                select s).ToList();
            Context.Pipeline_RbiRunDatas.RemoveRange(runData);

            Delete(id);
        }

        public IEnumerable<Tuple<int, int>> LatestAssesmentOnAllPipeline()
        {
            var data = (from a in Context.Pipeline_RbiRunItems
                group new {a.ID} by a.PipelineID
                into gp
                select Tuple.Create(gp.Max(d => d.ID), gp.Key)).ToList();
            return data;
        }

        public IEnumerable<PipelineRbiSummaryViewModel> LatestAssesment()
        {
            logger.Information("PipelineRbiRunItemRepository - [Enter] LatestAssesment()");
            IEnumerable<Tuple<int, int>> assesments = LatestAssesmentOnAllPipeline();
            int[] assesmentids = assesments.Select(d => d.Item1).ToArray();

            var data = (from a in Context.Pipeline_RbiRunItems
                    join r in Context.Pipeline_RbiRunDatas on a.ID equals r.PipelineRbiRunItemID
                    join p in Context.Pipelines on a.PipelineID equals p.PipelineId
                    join i in (from oi in Context.Pipeline_RbiRunInspectionDetails
                            orderby oi.PipelineRbiRunItemID descending, oi.NextInspectionTime
                            select oi
                        ).Take(1) on a.ID equals i.PipelineRbiRunItemID
                    // join i in Context.Pipeline_RbiRunInspectionDetails on a.ID equals i.PipelineRbiRunItemID
                    orderby a.ID descending, i.NextInspectionTime
                    where assesmentids.Contains(a.ID)
                    group new {i.InspectionScope, i.InspectionMethod, i.NextInspectionTime} by new
                    {
                        p.PipelineName, i.InspectionScope,
                        i.InspectionMethod, i.NextInspectionTime, a.RiskProfile, a.PipelineID, i.PipelineRbiRunItemID, p.LastInspectionYear
                    }
                    into ga
                    select
                        //new {ga.First().InspectionScope , ga.First().NextInspectionTime}
                        new PipelineRbiSummaryViewModel(ga.Key.PipelineName, ga.Key.PipelineID,
                            $"{ga.Key.InspectionScope} {ga.Key.InspectionMethod}",
                            ga.Key.NextInspectionTime.ToString("dd-MMM-yyyy"), ga.Key.RiskProfile,
                            ga.Key.PipelineRbiRunItemID, ga.Key.LastInspectionYear)
                ).TagWith("ini overview pipeline").ToList();

            foreach (var item in data)
            {
                var rundatas = (from r in Context.Pipeline_RbiRunDatas
                    join i in Context.Pipeline_RbiRunItems on r.PipelineRbiRunItemID equals i.ID
                    where i.ID == item.RunItemId
                    select new {r.InspectionScope, r.Interval, r.TimeUnit, r.InspectionMethod}).ToList();
                foreach (var r in rundatas)
                {
                    string interval;
                    if (r.TimeUnit.Contains("Years"))
                    {
                        interval = (item.LastInspectionYear + (r.Interval ?? 0)).ToString();
                    }
                    else
                        interval = (r.Interval.HasValue ? r.Interval.Value.ToString() : "");

                    item.InspectionDataDetails.Add(new PipelineInspectionSummary(
                        $"{interval}", $"{r.InspectionScope}", r.TimeUnit));
                }
            }
            logger.Information("PipelineRbiRunItemRepository - [End] LatestAssesment()");

            // data.ForEach(da=> da.InspectionDataDetails=Context.Platform_RBIAssesmentInspectionDetails.Where(d=> d.AssesmentDataID==da.AssesmentDataID).ToArray());
            // ga.First().NextInspectionTime.ToString("DD-MMM-yyyy")
            return data;
        }
    }
}