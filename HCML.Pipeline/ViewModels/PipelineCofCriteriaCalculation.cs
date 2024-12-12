using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace HCML.Pipeline.ViewModels
{
    public class PipelineCofCriteriaCalculation
    {
        private PipelineSectionViewModel pipeline;
        private readonly Tuple<string,string,string> DefaultResult = Tuple.Create("", "","");
        public PipelineCofCriteriaCalculation(PipelineSectionViewModel pipeline)
        {
            this.pipeline = pipeline;
        }
        [Display(Name ="People ")]
        public Tuple<string, string, string> PeopleScore { get {return _PeopleScore(); } }

        public Tuple<string, string, string> _PeopleScore()
        {
            if (string.IsNullOrEmpty(pipeline.People))
                return DefaultResult;
            var p = pipeline.People;
            var r = PipelineCofCriteria.People.GetValueOrDefault(p);
            return Tuple.Create(p, r.ToString(),"People");
        }
        [Display(Name ="Asset/Production")]
        public Tuple<string,string,string> AssetProductionScore { get { return _AssetProductionScore();} }
        public Tuple<string, string,string> _AssetProductionScore()
        {
            if (string.IsNullOrEmpty(pipeline.Asset_Production))
                return DefaultResult;
            var p = pipeline.Asset_Production;
            var r = PipelineCofCriteria.Asset_Production.GetValueOrDefault(p);
            return Tuple.Create(p, r.ToString(),"Asset/Production");
        }
        [Display(Name = "Environment")]
        public Tuple<string, string, string> EnvironmentScore { get { return _EnvironmentScore();} }

        public Tuple<string, string, string> _EnvironmentScore()
        {
            if (string.IsNullOrEmpty(pipeline.Environment))
                return DefaultResult;
            var p = pipeline.Environment;
            var r = PipelineCofCriteria.Environment.GetValueOrDefault(p);
            return Tuple.Create(p, r.ToString(),"Environment");
        }
        [Display(Name = "Reputation")]
        public Tuple<string, string, string> ReputationScore { get { return _ReputationScore();} }

        public Tuple<string, string, string> _ReputationScore()
        {
            if (string.IsNullOrEmpty(pipeline.Reputation))
                return DefaultResult;
            var p = pipeline.Reputation;
            var r = PipelineCofCriteria.Reputation.GetValueOrDefault(p);
            return Tuple.Create(p, r.ToString(),"Reputation");

        }
    }
}
