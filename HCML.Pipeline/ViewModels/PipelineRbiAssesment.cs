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
                    case 1: return "A";
                    case 2: return "B";
                    case 3: return "C";
                    case 4: return "D";
                    case 5: return "E";
                    default: return "A";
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
                var cof = MaxCof?.Item2;
                switch (cof)
                {
                    case "A": return 1;
                    case "B": return 2;
                    case "C": return 3;
                    case "D": return 4;
                    case "E": return 5;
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
                
                // Letters are A(lowest)→E(highest), so Max() on string gives highest letter
                var validScores = scores.Where(d => !string.IsNullOrEmpty(d.Item2)).ToList();
                if (validScores.Any())
                {
                    string cof = validScores.Max(d => d.Item2);
                    return validScores.FirstOrDefault(d => d.Item2 == cof);
                }
                
                return Tuple.Create("-", "A", "-");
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