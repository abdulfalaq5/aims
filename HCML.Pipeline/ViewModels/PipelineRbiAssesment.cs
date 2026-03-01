using System;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using HCML.Proto;

namespace HCML.Pipeline.ViewModels
{
    public class PipelineRbiAssesment
    {
        private PipelineSectionViewModel pipeline;
        private PipelineCofCriteriaCalculation _cof;
        private PipelinePofCriteriaCalculation _pof;
        public PipelineRbiAssesment( PipelineSectionViewModel pipeline, PipelineCofCriteriaCalculation Cof, PipelinePofCriteriaCalculation Pof)
        {
            this.pipeline=pipeline;
            _cof=Cof;
            _pof=Pof;

        }

        [Display(Name ="Max. Score")]
        public string MaxPofScore
        {
            get
            {
                var maxScore = MaxPof;
                var sc = decimal.ToInt32(maxScore.Item2);
                switch(sc)
                {
                    case 1: return "E";
                    case 2: return "D";
                    case 3: return "C";
                    case 4: return "B";
                    case 5: return "A";
                    default: return "E";
                }
            }
        }

        public Tuple<string, decimal> MaxPof
        {
            get
            {
                var scores = new[]{ _pof.ThirdPartyDamageFactor, _pof.CorrosionFactor,
                    _pof.DesignFactor, _pof.OperationFactor };
                var maxScore = scores.Max(d=> d.Item2);
                var score= scores.FirstOrDefault(d => 
                    d.Item2 == maxScore);
                return score;
            }
        }

        [Display(Name ="Max. Score")]
        public int MaxCofScore
        {
            get
            {
                var cof = MaxCof.Item2;
                switch (cof)
                {
                    case "A": return 5;
                    case "B": return 4;
                    case "C": return 3;
                    case "D": return 2;
                    case "E": return 1;
                    default: return 1;
                }
            }
        }

        public Tuple<string, string,string> MaxCof
        {
            get
            {
                var scores = new[] {_cof.PeopleScore, _cof.AssetProductionScore,
                    _cof.EnvironmentScore, _cof.ReputationScore};
                string cof = scores.Min(d => d.Item2);
                var score = scores.FirstOrDefault(d => d.Item2 == cof);
                return score;
            }
        }


        [Display(Name ="Risk Level")]
        public Matrix GetRiskLevel
        {
            get
            {
                Matrix m = PipelineMatrix.GetMatrix(MaxPofScore, MaxCofScore);
                return m;
            }
        }

    }
}