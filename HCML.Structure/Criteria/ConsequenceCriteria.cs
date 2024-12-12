using System;
using System.ComponentModel.DataAnnotations;
using HCML.Structure.Models;
using System.Collections.Generic;
using System.Linq;
using HCML.Structure.Impacts;
using HCML.Structure.Calculators;
using HCML.Structure.ViewModels;

namespace HCML.Structure.Criteria
{
    public struct CofCriteria
    {
        // public const string Health = "Health";
        // public const string LifeSafety = "Life Safety";
        public const string People = "People";

        public const string Environmental = "Environmental";
        public const string Asset = "Asset";
        public const string BusinessReputation = "Business Reputation";

        public static string[] CriteriaConsequence = new[] {  Environmental, Asset, BusinessReputation,People };

        // public static PlatformScoreWeight HealthScoreWeight = new PlatformScoreWeight() {  Category=Health, CategoryType=RBIAssesmentType.COF };
        // public static PlatformScoreWeight LifeSafetyScoreWeight = new PlatformScoreWeight() {  Category=LifeSafety, CategoryType=RBIAssesmentType.COF };
        public static PlatformScoreWeight PeopleScoreWeight = new PlatformScoreWeight() {  Category=People, CategoryType=RBIAssesmentType.COF };
        public static PlatformScoreWeight EnvironmentalScoreWeight = new PlatformScoreWeight() {  Category=Environmental, CategoryType=RBIAssesmentType.COF };
        public static PlatformScoreWeight AssetScoreWeight = new PlatformScoreWeight() {  Category=Asset, CategoryType=RBIAssesmentType.COF };
        public static PlatformScoreWeight BusinessReputationScoreWeight = new PlatformScoreWeight() {  Category=BusinessReputation, CategoryType=RBIAssesmentType.COF };

    }

    interface IPlatformCofCriteria
    {
        string PeopleScore { get;}
        string PeopleCategory { get; }
        string MinCofScore
        {
            get;
        }

        string EnvironmentalScore
        {
            get;
        }

         string EnvironmentalCategory { get;  }
         decimal? TotalOilSpill { get;  }

        //public decimal AssetScore { get; internal set; }
        [Display(Name = "Production Loss (USD)")]
         decimal? ProductionLoss { get;  }
         string ProductionScore { get;  }
        [Display(Name = "Category")]
         string ProductionLossCategory { get;  }
         decimal? FinancialLoss { get;  }
        //public string FinancialLossImpact { get; set; }
        //public decimal FinancialScore { get; set; }
         string FinancialLossCategory { get;  }

         string BusinessRepScore { get;  }
         string BusinessRepCategory { get; }
    }
    public class ConsequenceCriteria : IPlatformCofCriteria, IPlatformCalculation
    {
        //private UnitOfWork _unitofwork;
        private IEnumerable<RBIAssesmentScore> _CofAssesmentScore;

        private IEnumerable<AssesmentDataDetail> assesmentDataDetails;

        public ConsequenceCriteria(  Platform platform,
            List<AssesmentDataDetail> details
            , CofCategory cofCategory
            ,IEnumerable<RBIAssesmentScore> cofAssesmentScore)
        {
            _CofAssesmentScore = cofAssesmentScore;
            assesmentDataDetails=details;
          //  var assesmentData1 = assesmentData;
            // _unitofwork = unitofwork;

            // var platform = unitofwork.PlatformRepository.GetById(assesmentData.PlatformId);
            // var details = unitofwork.AssesmentDataDetailRepository.Get(d => d.AssesmentDataID == assesmentData.AssesmentDataID &&
            //    d.AssesmentType == RBIAssesmentType.COF).ToList();
            // var run = unitofwork.AssesmentRunRepository.GetById(assesmentData.AssesmentRunID);
            BaseImpacts i = new BaseImpacts();

            // HealthCategory = platform.HealthImpact;
            // HealthScore = details.FirstOrDefault(d => d.Criteria == CofCriteria.Health).Score;

            // SafetyCategory = platform.SafetyImpact;
            // SafetyScore = details.FirstOrDefault(d => d.Criteria == CofCriteria.LifeSafety).Score;

            PeopleCategory = platform.NumOfPeopleOnBoardDescription;
            var categoryLetter  = details.FirstOrDefault(d=> d.Criteria == CofCriteria.People);
            PeopleScore = string.IsNullOrEmpty( categoryLetter.ScoreLetter) ? "": categoryLetter.ScoreLetter ;

            EnvironmentalCategory = platform.EnvironmentalImpact;
            var scoreLetter  = details.FirstOrDefault(d => d.Criteria == CofCriteria.Environmental);
            EnvironmentalScore = string.IsNullOrEmpty(scoreLetter.ScoreLetter) ? "" : categoryLetter.ScoreLetter;
            // scoreLetter.ScoreLetter ?? ' ';

            TotalOilSpill = platform.TotalOilSpill;
            if(platform.TotalOilSpill==0M){
                TotalOilSpill = platform.OilProduction * platform.SpillPeriod;
            }


            // AssetScore = details.FirstOrDefault(d => d.Criteria == CofCriteria.Asset).ScoreLetter;
            ProductionLoss = platform.TotalProductionLoss;
            Tuple<string, string> production;
            i.Production.ImpactDetails.TryGetValue(platform.ProductionLossImpact, out production);
            if (production != null)
                ProductionLossCategory = production.Item1;
            ProductionScore = cofCategory.ScoreProduction();

            // var _facility = new FacilityLossImpacts();

             // FinancialLoss = ConversionUtility.Fabrication_Loss_MT(platform.GetOriginalWeightMT(), run.FabricationCost);
            // FinancialLossImpact = _facility.GetImpactCategory(FinancialLoss ?? 0);
            //FinancialLoss = platform.TotalFinancialLoss;
            // Tuple<string, char> financial;
            //i.Facitility.ImpactDetails.TryGetValue(FinancialLossImpact, out financial);
            // FinancialLossCategory = financial.Item1;
            // FinancialScore = cofCategory.ScoreFacility(run.FabricationCost);

            BusinessRepCategory = platform.BusinessReputationImpact;
            var busRepScore= details.FirstOrDefault(d => d.Criteria == CofCriteria.BusinessReputation);
            BusinessRepScore = string.IsNullOrEmpty(busRepScore?.ScoreLetter) ? "" : busRepScore.ScoreLetter; // busRepScore?.ScoreLetter ?? ' ';
            MinCofScore = details.Min(d => d.ScoreLetter);
        }

        public string MinCofScore { get; internal set; }

        // public decimal HealthScore { get; internal set; }
        // public string HealthCategory { get; internal set; }

        // public decimal SafetyScore { get; internal set; }
        // public string SafetyCategory { get; internal set; }

        public string PeopleScore{get;internal set;}
        public string PeopleCategory{get;internal set;}


        public string EnvironmentalScore { get; internal set; }
        public string EnvironmentalCategory { get; set; }
        public decimal? TotalOilSpill { get; set; }

        //public decimal AssetScore { get; internal set; }
        [Display(Name = "Production Loss (USD)")]
        public decimal? ProductionLoss { get; set; }
        public string ProductionScore { get; set; }
        [Display(Name = "Category")]
        public string ProductionLossCategory { get; set; }
        public decimal? FinancialLoss { get; set; }
        //public string FinancialLossImpact { get; set; }
        //public decimal FinancialScore { get; set; }
        public string FinancialLossCategory { get;  set; }

        public string BusinessRepScore { get; internal set; }
        public string BusinessRepCategory { get; internal set; }


        private RBIAssesmentScore CalcCofScore(AssesmentData data, AssessmentRun run)
        {
            

            //var alldata = _UnitOfWork.AssesmentDataDetailRepository.Get(d => d.AssesmentDataID == data.AssesmentDataID).ToList();

            var dataConsequence = assesmentDataDetails.Where(d => CofCriteria.CriteriaConsequence.Contains(d.Criteria) && d.Score >= 0).Select(d => d.ScoreLetter).ToList();
            string res = dataConsequence.Min();

            var cats = _CofAssesmentScore.Where(d => d.AssesmentType == RBIAssesmentType.COF && d.BinLetter == res).FirstOrDefault();
           // _UnitOfWork.AssesmentScoreRepository.Get(d => d.PlatformMethodologyID == run.PlatformMethodologyID
           //&& d.AssesmentType == RBIAssesmentType.COF && d.BinLetter == res).FirstOrDefault();

            return cats;
        }


        public AssesmentDataViewModel Result(AssesmentDataViewModel data)
        {
          return data;
        }
    }
}