using HCML.Data.Models;
using HCML.Pipeline.Models;
using HCML.Pipeline.ViewModels;
using System;

namespace HCML.Data.Extensions
{
    public static class PipelineExtensions
    {
        public static Tuple<Pipeline.Models.Pipeline, Area> ToPoco(this PipelineViewModel p)
        {
            var pipe = new Pipeline.Models.Pipeline
            {
                AreaID = p.AreaID,
                PipelineId = p.PipelineId,
                PipelineName = p.PipelineName,
                ServiceName = p.ServiceName,
                DesignCode = p.DesignCode,
                Length = p.Length,
                DesignLife = p.DesignLife,
                YearBuild = p.YearBuild,
                MaterialGrade = p.MaterialGrade,
                OutsideDiameter = p.OutsideDiameter,
                //NominalThickness = p.NominalThickness,
                DesignPressure = p.DesignPressure,
                DesignTemperature = p.DesignTemperature,
                //DesignFactor = p.DesignFactor,
                MAOP = p.MAOP,
                Asset_Production = p.Asset_Production,
                ConsequenceOfFailureRemarks = p.ConsequenceOfFailureRemarks,
                Environment = p.Environment,
                People = p.People,
                Reputation = p.Reputation
            };
            if (PipeLineDropdownList.MaterialGrade.TryGetValue(pipe.MaterialGrade, out var smys))
                pipe.SMYS = smys;

            var result = new Tuple<Pipeline.Models.Pipeline, Area>(

                 pipe,
                new Area { ID = p.AreaID, Name = p.AreaName }
            );
            return result;
        }
        
        public static PipelineViewModel ToViewModel(this Pipeline.Models.Pipeline p, Area a = null)
        //, IEnumerable<Pipeline.Models.Pipeline> source, Area a) where Entity: class
        {
            var data = new PipelineViewModel
            {
                AreaID = p.AreaID,
                PipelineId = p.PipelineId,
                PipelineName = p.PipelineName,
                ServiceName = p.ServiceName,
                DesignCode = p.DesignCode,
                Length = p.Length,
                DesignLife = p.DesignLife,
                YearBuild = p.YearBuild,
                MaterialGrade = p.MaterialGrade,
                OutsideDiameter = p.OutsideDiameter,
                //NominalThickness = p.NominalThickness,
                DesignPressure = p.DesignPressure,
                DesignTemperature = p.DesignTemperature,
                //DesignFactor = p.DesignFactor,
                MAOP = p.MAOP,
                Asset_Production = p.Asset_Production,
                ConsequenceOfFailureRemarks = p.ConsequenceOfFailureRemarks,
                Environment = p.Environment,
                People = p.People,
                Reputation = p.Reputation,
                SMYS = p.SMYS
            };

            if (a != null)
                data.AreaName = a.Name;
            return data;
        }
    }
}
