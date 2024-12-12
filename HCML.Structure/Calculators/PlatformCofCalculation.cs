using HCML.Structure.Criteria;
using HCML.Structure.Impacts;
using HCML.Structure.Models;
using HCML.Structure.ViewModels;
using System.Collections.Generic;
using System.Linq;

namespace HCML.Structure.Calculators
{
    public class PlatformCofCalculation :IPlatformCalculation
    {
        private readonly PlatformMethodology _Methodology;
        private readonly PlatformViewModel _platform;
        private readonly CofCategory _Cof;

        //private readonly string _MinCofScore;

        public PlatformCofCalculation(PlatformMethodology methodology,
            PlatformViewModel platform, CofCategory cof
          )
        {
            _Methodology = methodology;

            _platform = platform;
            _Cof = cof;
        }

        private AssesmentDataViewModel CalcCofData(IEnumerable<PlatformScoreWeight> scoreWeights, AssesmentDataViewModel data)
        {
            if(scoreWeights is null)
            {
                return data;
            }
            // var aDetails = new List<AssesmentDataDetail>();
            foreach (var item in scoreWeights.Where(d => d.CategoryType == RBIAssesmentType.COF))
            {

                var details = new AssesmentDataDetailDto();
                details.AssesmentDataID = data.AssesmentDataID;

                // if (item.Category == CofCriteria.Health)
                // {
                //     details.Criteria = CofCriteria.Health;
                //     details.Score = Cof.ScoreHealth();
                //     data.HealthScore = details.Score;
                // }
                // else

                if (item.Category == CofCriteria.People)
                {
                    details.Criteria = CofCriteria.People;
                    details.ScoreLetter = _Cof.ScorePeople();
                    data.PeopleScore = details.ScoreLetter;
                }
                else if (item.Category == CofCriteria.Environmental)
                {
                    details.Criteria = CofCriteria.Environmental;
                    details.ScoreLetter = _Cof.ScoreEnvironmental();
                    data.EnvironmentalScore = details.ScoreLetter;
                }
                else if (item.Category == CofCriteria.Asset)
                {

                    // var asse = new[] { Cof.ScoreProduction(), Cof.ScoreFacility(run.FabricationCost) };
                    // data.ProductionScore = Cof.ScoreProduction();
                    // data.FacilityScore = Cof.ScoreFacility(run.FabricationCost);
                    var r = _Cof.ScoreProduction();
                    details.ScoreLetter = r;
                    details.Criteria = CofCriteria.Asset;
                    data.AssetProductionScore = details.ScoreLetter;

                }
                else if (item.Category == CofCriteria.BusinessReputation)
                {
                    details.Criteria = CofCriteria.BusinessReputation;
                    details.ScoreLetter = _Cof.ScoreBusinessReputation();
                    data.BusinessReputationScore = details.ScoreLetter;
                }

                details.AssesmentType = RBIAssesmentType.COF;
                data.AssesmentDataDetails.Add(details);
                // aDetails.Add(details);
            }
            return data;
        }

        public AssesmentDataViewModel Result(AssesmentDataViewModel data)
        {

            data = CalcCofData(_Methodology.PlatformScoreWeights, data);
            var dataConsequence = data.AssesmentDataDetails.Where(d => CofCriteria.CriteriaConsequence.Contains(d.Criteria) && d.Score >= 0).Select(d => d.ScoreLetter).ToList();
            string _MinCofScore = dataConsequence.Min();

            var rbiscore = _Methodology.RBIAssesmentScores.Where(d => d.AssesmentType == RBIAssesmentType.COF && d.BinLetter == _MinCofScore).FirstOrDefault();
            data.CofCategory = rbiscore.Description;
            data.CofBin = rbiscore.BinLetter;
            return data;
        }
    }
}
