using System;
using HCML.Structure.Criteria;
using HCML.Structure.Models;
using HCML.Structure.ViewModels;
using HCML.Utility;

namespace HCML.Structure.Impacts
{
    public class CofCategory
    {
        public static readonly RBIAssesmentScore MassiveEffect = new RBIAssesmentScore { AssesmentType = RBIAssesmentType.COF, Bin = 5, Description = "Massive_Effect" , BinLetter="A"};
        public static readonly RBIAssesmentScore MajorEffect = new RBIAssesmentScore { AssesmentType = RBIAssesmentType.COF, Bin = 4, Description = "Major_Effect", BinLetter="B" };
        public static readonly RBIAssesmentScore ModerateEffect = new RBIAssesmentScore { AssesmentType = RBIAssesmentType.COF, Bin = 3, Description = "Moderate_Effect" , BinLetter="C"};
        public static readonly RBIAssesmentScore MinorEffect = new RBIAssesmentScore { AssesmentType = RBIAssesmentType.COF, Bin = 2, Description = "Minor_Effect" , BinLetter="D"};
        public static readonly RBIAssesmentScore SlightEffect = new RBIAssesmentScore { AssesmentType = RBIAssesmentType.COF, Bin = 1, Description = "Slight_Effect", BinLetter="E" };
        // public static readonly RBIAssesmentScore No_Effect = new RBIAssesmentScore { AssesmentType = LofCriteria.COFAssesment, Bin = 0, Description = "No_Effect" , BinLetter='F'};




        private readonly PlatformViewModel _platform;
        private readonly PeopleImpacts _people;
        // private HealthImpacts _health;
        private readonly EnvironmentalImpacts _environmental;
        private readonly ProductionLossImpacts _production;
        // private FacilityLossImpacts _facility;
        private readonly BusinessReputationImpacts _business;
        //private readonly ConsequenceOfFailureRepository _cofRepo;

        private readonly PlatformProductionCalculation _productionCalculation;

        public PlatformViewModel CalculateImpacts(AssesmentDataViewModel assesment = null, AssesmentRunViewModel run = null)
        {

            // var safetyDesc = _safety.GetImpactCategory();
            // _platform.SafetyImpact = safetyDesc ?? _platform.SafetyImpact;
            // var safetyDetail = _safety.GetDetail(_platform.SafetyImpact);
            // _platform.SafetyImpactDescription = safetyDetail.Item1;

            var peopleCategory = _people.GetTupleImpactCategory(_platform.NumOfPeopleOnBoard);
            _platform.NumOfPeopleOnBoardDescription = peopleCategory.Item1;

            var totalSpill = _platform.SpillPeriod * _platform.OilProduction;
            _platform.EnvironmentalImpact = _environmental.GetImpactCategory(totalSpill);
            _platform.EnvironmentalDescription = _environmental.GetDetail(_platform.EnvironmentalImpact).Item1;
            _platform.TotalOilSpill = totalSpill;


            //var OriginalPlatformWeight = _platform.TopsideWeight + _platform.SubStructreWeight + _platform.PileWeight + _platform.EquipmentWeight;
            //var OriginalPlatformWeightMT = ConversionUtility.Kips_TO_MT(OriginalPlatformWeight);
            // var totalFinancialLoss = ConversionUtility.Fabrication_Loss_MT(_platform.GetOriginalWeightMT());
            _platform.TotalFacilityLoss = _platform.GetOriginalWeight();
            _platform.TotalFacility = _platform.GetOriginalWeightMT();
            //_platform.FinancialLossImpact = _facility.GetImpactCategory(totalFinancialLoss);
            //_platform.TotalFinancialLoss = totalFinancialLoss;

            if (assesment != null && run != null)
            {
                _platform.TotalFacilityLoss = _platform.GetOriginalWeight();
                _platform.TotalFacility = _platform.GetOriginalWeightMT();
                //_platform.FinancialLossImpact = _facility.GetImpactCategory(totalFinancialLoss);
                //decimal totalFinancialLoss = ConversionUtility.Fabrication_Loss_MT(_platform.GetOriginalWeightMT(), run.FabricationCost);

                //run = unit
                _platform.TotalProduction = _productionCalculation.TotalProductionIncDependants * _platform.ReplacementPeriod;
                //_platform.TotalProduction = _cofRepo.TotalProductionIncDependants(_platform.PlatformId) * _platform.ReplacementPeriod;// (oilProductionVal + gasProductionVal) *( _platform.ReplacementPeriod* _platform.SpillPeriod);
                //var oilProductionVal = run.OilPrice * _cofRepo.TotalOilProductionIncDependants(_platform.PlatformId);
                //var gasProductionVal = run.GasPrice * _cofRepo.TotalGasProductionIncDependants(_platform.PlatformId);

                //_platform.TotalProductionLoss = totalFinancialLoss + (oilProductionVal + gasProductionVal) * _platform.ReplacementPeriod;
                _platform.TotalProductionLoss = TotalProductionLoss(run);
                var cat = _production.GetImpactCategory(_platform.TotalProductionLoss);
                _platform.ProductionLossImpact = cat;

            }
            return _platform;
        }

        public decimal TotalProductionLoss(AssesmentRunViewModel run)
        {
            var oilProductionVal = run.OilPrice * _productionCalculation.TotalOilProductionIncDependants;// _cofRepo.TotalOilProductionIncDependants(_platform.PlatformId);
            var gasProductionVal = run.GasPrice * _productionCalculation.TotalGasProductionIncDependants;// _cofRepo.TotalGasProductionIncDependants(_platform.PlatformId);

            decimal totalFinancialLoss = ConversionUtility.Fabrication_Loss_MT(_platform.GetOriginalWeightMT(), run.FabricationCost);
            decimal totalProductionLoss = totalFinancialLoss + ((oilProductionVal + gasProductionVal) * _platform.ReplacementPeriod);
            return totalProductionLoss;
        }
        public CofCategory(PlatformViewModel pl)
        {
            _platform = pl;
            var b  = new BaseImpacts(pl);
            _people = b.People;
            _environmental = b.Environmental;// new EnvironmentalImpacts();
            _production = b.Production ;// new ProductionLossImpacts();
            _business = b.BusinessReputation;// new BusinessReputationImpacts();
            _productionCalculation = new PlatformProductionCalculation(pl);

        }
        public CofCategory(PlatformViewModel pl, PeopleImpacts people, EnvironmentalImpacts environmental,
            ProductionLossImpacts production, BusinessReputationImpacts business)//, ConsequenceOfFailureRepository cofRepo)
        {
            _platform = pl;
            _people = people;
            _environmental = environmental;
            _production = production;
            _business = business;
            //_cofRepo = cofRepo;
            _productionCalculation = new PlatformProductionCalculation(pl);
        }



        public string ScoreBusinessReputation()
        {
            var cat = _platform.BusinessReputationImpact;
            string mScore = " ";
            Tuple<string, string> result;
            _business.ImpactDetails.TryGetValue(cat, out result);
            if (result != null)
            {
                mScore = result.Item2;
            }
            return mScore;
        }
        // public char ScoreFacility(decimal fabricationCost)
        // {
        //     decimal totalFinancialLoss = ConversionUtility.Fabrication_Loss_MT(_platform.GetOriginalWeightMT(), fabricationCost);
        //     var financialLossImpact = _facility.GetImpactCategory(totalFinancialLoss);
        //     var cat = financialLossImpact; // _platform.FinancialLossImpact;
        //     int m_score = 0;
        //     Tuple<string, int> result;
        //     _facility.ImpactDetails.TryGetValue(cat, out result);
        //     if (result != null)
        //     {
        //         m_score = result.Item2;
        //     }
        //     return m_score;
        // }
        public string ScoreProduction()
        {
            var cat = _platform.ProductionLossImpact;
            string mScore = "A";
            Tuple<string, string> result;
            _production.ImpactDetails.TryGetValue(cat, out result);
            if (result != null)
            {
                mScore = result.Item2;
            }
            return mScore;
        }

        public string ScoreEnvironmental()
        {
            var cat = _platform.EnvironmentalImpact;
            string mScore = " ";
            Tuple<string, string> result;
            _environmental.ImpactDetails.TryGetValue(cat, out result);
            if (result != null)
            {
                mScore = result.Item2;
            }
            return mScore;
        }

        // public char ScoreSafety()
        // {
        //     var cat = _platform.SafetyImpact;
        //     char m_score = '';
        //     Tuple<string, char> result;
        //     _safety.ImpactDetails.TryGetValue(cat, out result);
        //     if (result != null)
        //     {
        //         m_score = result.Item2;
        //     }
        //     return m_score;
        // }

        // public int ScoreHealth()
        // {
        //     var cat = _platform.HealthImpact;
        //     int m_score = 0;
        //     Tuple<string, int> result;
        //     _health.ImpactDetails.TryGetValue(cat, out result);
        //     if (result != null)
        //     {
        //         m_score = result.Item2;
        //     }
        //     return m_score;
        // }
        public string ScorePeople()
        {
            var tupval = _people.GetTupleImpactCategory(_platform.NumOfPeopleOnBoard);
            string mScore = tupval.Item2;
            // Tuple<string, char> result;
            // _people.ImpactDetails.TryGetValue(cat, out result);
            // if (result != null)
            // {
            //     m_score = result.Item2;
            // }
            return mScore;
        }


    }
}