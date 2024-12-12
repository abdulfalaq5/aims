using HCML.Pipeline.ViewModels;
using HCML.Proto;
using System;
using System.Collections.Generic;
using System.Text;

namespace HCML.Pipeline.Calculator
{
    public class PipelineInspectionCalculation
    {
        private PipelineViewModel _pipeline;
        private readonly Matrix MaxRanking;
        private PipelineMethodologyInspectionViewModel _method;

        public PipelineInspectionCalculation( PipelineViewModel pipeline)
        {
            _pipeline = pipeline;
            MaxRanking = pipeline.MaximumRisk;
        }

        public PipelineRbiRunDataViewModel Calculate(PipelineMethodologyInspectionViewModel methodologyInspection)
        {
            _method = methodologyInspection;
            var models = new PipelineRbiRunDataViewModel();

            foreach (var item in _method.PipelineMethodologyInspectionIntervals)
            {
                if (item.MaximumRisk.Equals(MaxRanking.Ranking.Rank))
                {
                    models.Interval= item.Interval;
                    models.InspectionMethod = _method.InspectionMethod;
                    models.InspectionScope = _method.InspectionScope;
                    models.TimeUnit = item.TimeUnit;
                    break;
                }

            }

            return models;
        }

        public  IEnumerable<PipelineRbiRunInspectionDetailViewModel> Calculate(PipelineRbiRunDataViewModel data)
        {
            List<PipelineRbiRunInspectionDetailViewModel> res = new List<PipelineRbiRunInspectionDetailViewModel>();
            //_pipeline.Ins
            DateTime start = DateTime.Now;
            
            DateTime inspectiontime= DateTime.Now;
            ;
            if (data.TimeUnit == TimeUnit.Monthly)
            {
                inspectiontime.AddMonths(data.Interval ?? 1);
                IterateMonthly(data, start, inspectiontime,res);
            }
            else if (data.TimeUnit == TimeUnit.Year)
            {
                inspectiontime.AddYears(data.Interval ?? 1);
                DateTime counter = start.AddYears(data.Interval ?? 1);
                while (start < counter  )
                {
                    
                    var n = new PipelineRbiRunInspectionDetailViewModel()
                    {
                        Month = counter.ToString("MMM"),
                        Year = counter.Year,
                        Inspected = false,
                        InspectionMethod = data.InspectionMethod,
                        InspectionScope = data.InspectionScope,
                        NextInspectionTime = counter, 
                        PipelineRbiRunItemID = data.PipelineRbiRunItemID
                    };
                    res.Add(n);
                    start=start.AddYears(data.Interval ?? 1);
                }
            }
            else if (data.TimeUnit == TimeUnit.Weekly)
            {
                inspectiontime.AddDays((data.Interval ?? 1)*7);
                DateTime counter = start.AddDays((data.Interval ?? 1)*7);
                while (start < counter  )
                {
                    
                    var n = new PipelineRbiRunInspectionDetailViewModel()
                    {
                        Month = counter.ToString("MMM"),
                        Year = counter.Year,
                        Inspected = false,
                        InspectionMethod = data.InspectionMethod,
                        InspectionScope = data.InspectionScope,
                        NextInspectionTime = counter, 
                        PipelineRbiRunItemID = data.PipelineRbiRunItemID
                    };
                    res.Add(n);
                    
                    start=start.AddDays((data.Interval ?? 1)*7);
                }
            }
            else if (data.TimeUnit == TimeUnit.Quarterly)
            {
                inspectiontime.AddMonths((data.Interval ?? 1)*3);
                DateTime counter = start.AddMonths((data.Interval ?? 1)*3);
                while (start < counter  )
                {
                    var n = new PipelineRbiRunInspectionDetailViewModel()
                    {
                        Month = counter.ToString("MMM"),
                        Year = counter.Year,
                        Inspected = false,
                        InspectionMethod = data.InspectionMethod,
                        InspectionScope = data.InspectionScope,
                        NextInspectionTime = counter, 
                        PipelineRbiRunItemID = data.PipelineRbiRunItemID
                    };
                    res.Add(n);
                    start=start.AddMonths((data.Interval ?? 1)*3);
                }
            }
            

          
            return res;
        }

        private List<PipelineRbiRunInspectionDetailViewModel> IterateMonthly(PipelineRbiRunDataViewModel data, DateTime start, DateTime inspectiontime , List<PipelineRbiRunInspectionDetailViewModel> res)
        {
            
            DateTime counter = start.AddMonths(data.Interval ?? 1);
            while (start < counter  )
            {
                var n = new PipelineRbiRunInspectionDetailViewModel()
                {
                    Month = counter.ToString("MMM"),
                    Year = counter.Year,
                    Inspected = false,
                    InspectionMethod = data.InspectionMethod,
                    InspectionScope = data.InspectionScope,
                    NextInspectionTime = counter,
                    PipelineRbiRunItemID = data.PipelineRbiRunItemID
                };
                res.Add(n);

                start = start.AddMonths(data.Interval ?? 1);
            }

            return res;
        }
    }
}
