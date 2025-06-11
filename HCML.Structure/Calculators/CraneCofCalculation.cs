using HCML.Structure.ViewModels;

namespace HCML.Structure.Calculators
{
    public sealed class CraneCofCalculation : ICraneCalculation
    {
        private ICraneCofCriteria _CraneCofCriteria;

        public CraneCofCalculation( ICraneCofCriteria craneCofCriteria)
        {
            _CraneCofCriteria = craneCofCriteria;

        }


        public CraneRbiResultViewModel Result(CraneRbiResultViewModel model)
        {
            model.PeopleDesc = _CraneCofCriteria.People.Item1;
            model.PeopleCategory = _CraneCofCriteria.People.Item2;

            model.AssetDesc = _CraneCofCriteria.AssetProduction.Item1;
            model.AssetCategory = _CraneCofCriteria.AssetProduction.Item2;

            model.EnvironmentDesc = _CraneCofCriteria.Environment.Item1;
            model.EnvironmentCategory = _CraneCofCriteria.Environment.Item2;

            model.ReputationDesc = _CraneCofCriteria.Reputation.Item1;
            model.ReputationCategory = _CraneCofCriteria.Reputation.Item2;

            model.ScoreCofBinLetter = _CraneCofCriteria.Score.BinLetter;
            model.ScoreCofDescription = _CraneCofCriteria.Score.Description;
            return model;
        }
    }
}