using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using HCML.Structure.Models;
using System.Linq;
using HCML.Structure.Impacts;
using HCML.Structure.ViewModels;

namespace HCML.Structure.Criteria
{
    public class PlatformPresentConditionCriteria
    {
        public decimal TotalScore { get; private set; }


        public FloodedMembers FloodedMembers { get; set; }
        public Scour Scour { get; set; }
        public MarineGrowth MarineGrowth { get; set; }
        public WallThickness WallThickness { get; set; }
        public Corrosion Corrosion { get; set; }
        public MechanicalDamage MechanicalDamage { get; set; }
        public InspectionHistory InspectionHistory { get; set; }

        // private InspectionData LastInspection;
        // private UnitOfWork unitofwork;
        // private AssesmentData assesmentData;

        public PlatformPresentConditionCriteria(AssesmentDataViewModel assesmentData, InspectionData lastInspection,
            PlatformViewModel platform,
       //  IUnitOfWork unitofwork, 
         LofCategory lOfCategory,
      //  decimal floodedScore,
      decimal maxScourSurveyDepth,
      IEnumerable<MarineGrowthDataMeasurement> ratios,
      decimal lowestInpectionWallThicknessRatio,
      decimal avgAnodeSurveyDepletion,
        IEnumerable<AssesmentDataDetail> assesmentDataDetails,
             PlatformCharacteristicCriteria characteristicCriteria)
        {
            // Null check for parameters
            if (assesmentData == null)
                throw new ArgumentNullException(nameof(assesmentData));
            if (lastInspection == null)
                throw new ArgumentNullException(nameof(lastInspection));
            if (platform == null)
                throw new ArgumentNullException(nameof(platform));
            if (lOfCategory == null)
                throw new ArgumentNullException(nameof(lOfCategory));
            if (characteristicCriteria == null)
                throw new ArgumentNullException(nameof(characteristicCriteria));
            if (assesmentDataDetails == null)
                assesmentDataDetails = new List<AssesmentDataDetail>();

            // LastInspection = lastInspection;
            // this.unitofwork = unitofwork;
            // this.assesmentData = data;

            string category = string.Empty;
           // var platform = unitofwork.PlatformRepository.GetById(assesmentData.PlatformId);

            // var details = unitofwork.AssesmentDataDetailRepository.Get(d => d.AssesmentDataID == assesmentData.AssesmentDataID &&
            //  LofCriteria.CriteriaPlatformPresentCondition.Contains(d.Criteria)).ToList();
            var details  = assesmentDataDetails;

            var flooded = details.FirstOrDefault(d => d.Criteria == LofCriteria.FloodedMembers);

            // Null check for characteristicCriteria.BracingCombination
            int bracingScore = 0;
            if (characteristicCriteria.BracingCombination != null)
            {
                bracingScore = decimal.ToInt32(characteristicCriteria.BracingCombination.Score);
            }

            decimal floodedScore = lOfCategory.ScoreFloodedMembers(lastInspection.NumOfFloodedMembers);
            lOfCategory.FloodedMembersScores.TryGetValue(decimal.ToInt32(floodedScore), out category);
            
            if (flooded != null)
            {
                FloodedMembers = new FloodedMembers(lastInspection.NumOfFloodedMembers,
                    category,
                    bracingScore,
                    floodedScore,
                    flooded.Criteria,
                    flooded.Score,
                    flooded.Weight ?? 0);
            }
            else
            {
                // Default values if flooded is null
                FloodedMembers = new FloodedMembers(lastInspection.NumOfFloodedMembers,
                    category,
                    bracingScore,
                    floodedScore,
                    LofCriteria.FloodedMembers,
                    0,
                    0);
            }

            var maxDepth = maxScourSurveyDepth;// unitofwork.InspectionDataScourSurveyRepository.MaxScourDepth(lastInspection.InspectionDataID);
            var scour = details.FirstOrDefault(d => d.Criteria == LofCriteria.Scour);
            if (scour != null)
            {
                lOfCategory.ScourSurveyScores.TryGetValue(decimal.ToInt32(scour.Score), out category);
                var ratio = maxDepth / (platform.ScourDepth == 0 ? 0.0000001M : platform.ScourDepth);
                Scour = new Scour(maxDepth, platform.ScourDepth, ratio, category, scour.Criteria, scour.Score, scour.Weight ?? 0);
            }
            else
            {
                // Default values if scour is null
                var ratio = maxDepth / (platform.ScourDepth == 0 ? 0.0000001M : platform.ScourDepth);
                Scour = new Scour(maxDepth, platform.ScourDepth, ratio, "", LofCriteria.Scour, 0, 0);
            }


           // var ratios = unitofwork.InspectionDataMarineGrowthRepository.Ratios(lastInspection.InspectionDataID);
            var marine = details.FirstOrDefault(d => d.Criteria == LofCriteria.MarineGrowth);
            if (marine != null)
            {
                lOfCategory.MarineGrowthScores.TryGetValue(decimal.ToInt32(marine.Score), out category);
                MarineGrowth = new MarineGrowth(ratios, category, marine.Criteria, marine.Score, marine.Weight ?? 0);
            }
            else
            {
                // Default values if marine is null
                MarineGrowth = new MarineGrowth(ratios, "", LofCriteria.MarineGrowth, 0, 0);
            }

            var lowestRatio = lowestInpectionWallThicknessRatio;// unitofwork.InspectionDataWallThicknesRepository.MinRatioMeasurement(lastInspection.InspectionDataID);
            var wallthickness = details.FirstOrDefault(d => d.Criteria == LofCriteria.RemainingWallThickness);
            if (wallthickness != null)
            {
                lOfCategory.WallThicknessScores.TryGetValue(decimal.ToInt32(wallthickness.Score), out category);
                WallThickness = new WallThickness(lowestRatio, category, wallthickness.Criteria, wallthickness.Score, wallthickness.Weight ?? 0);
            }
            else
            {
                // Default values if wallthickness is null
                WallThickness = new WallThickness(lowestRatio, "", LofCriteria.RemainingWallThickness, 0, 0);
            }



            var avgCp = lastInspection.AverageCathodicProtection;// unitofwork.InspectionCathodicProtectionRepository.AverageCathodicProtection(lastInspection.InspectionDataID);
            var cpScore = lOfCategory.ScoreCathodicProtection(avgCp);
            string avgCPCategory;
            lOfCategory.CathodicProtectionScores.TryGetValue(decimal.ToInt32(cpScore), out avgCPCategory);

            var avgAnode = avgAnodeSurveyDepletion;//unitofwork.InspectionAnodeSurveyRepository.AverageDepletion(lastInspection.InspectionDataID);
            var anode = lOfCategory.ScoreAnodeDepletion(avgAnode);
            string anodeCategory;
            lOfCategory.AnodeDepletionScores.TryGetValue(decimal.ToInt32(anode), out anodeCategory);

            var corrosion = details.FirstOrDefault(d => d.Criteria == LofCriteria.Corrosion);
            if (corrosion != null)
            {
                Corrosion = new Corrosion(avgCp, avgCPCategory, avgAnode, anodeCategory, cpScore, anode, corrosion.Criteria, corrosion.Score, corrosion.Weight ?? 0);
            }
            else
            {
                // Default values if corrosion is null
                Corrosion = new Corrosion(avgCp, avgCPCategory ?? "", avgAnode, anodeCategory ?? "", cpScore, anode, LofCriteria.Corrosion, 0, 0);
            }

            var mechDamage = details.FirstOrDefault(d => d.Criteria == LofCriteria.MechanicalDamage);
            if (mechDamage != null)
            {
                var mechDamageScore = lOfCategory.ScoreMechanicalDamage(lastInspection.NumOfMechanicalDamage);
                lOfCategory.MechanicalDamageScores.TryGetValue(decimal.ToInt32(mechDamageScore), out category);
                //int bracingScore = int.Parse(characteristicCriteria.BracingCombination.Score.ToString());
                MechanicalDamage = new MechanicalDamage(lastInspection.NumOfMechanicalDamage, category, bracingScore,
                    mechDamage.Criteria, mechDamage.Score, mechDamage.Weight ?? 0);
            }
            else
            {
                // Default values if mechDamage is null
                var mechDamageScore = lOfCategory.ScoreMechanicalDamage(lastInspection.NumOfMechanicalDamage);
                lOfCategory.MechanicalDamageScores.TryGetValue(decimal.ToInt32(mechDamageScore), out category);
                MechanicalDamage = new MechanicalDamage(lastInspection.NumOfMechanicalDamage, category ?? "", bracingScore,
                    LofCriteria.MechanicalDamage, 0, 0);
            }

            var inspectionScore = details.FirstOrDefault(d => d.Criteria == LofCriteria.InspectionHistory);
            if (inspectionScore != null)
            {
                InspectionHistory = new InspectionHistory(lastInspection.InspectionYear, lastInspection.InspectionLevel
                    , inspectionScore.Criteria, inspectionScore.Score, inspectionScore.Weight ?? 0);
            }
            else
            {
                // Default values if inspectionScore is null
                InspectionHistory = new InspectionHistory(lastInspection.InspectionYear, lastInspection.InspectionLevel ?? "",
                    LofCriteria.InspectionHistory, 0, 0);
            }

            var dataChar = details.Where(d => d != null && LofCriteria.CriteriaPlatformPresentCondition.Contains(d.Criteria) && d.Weight.HasValue)
                .Select(d => new { CScore = (d.Score * d.Weight.Value) }).ToList();
            TotalScore = dataChar.Any() ? dataChar.Sum(d => d.CScore) : 0;



        }
    }

    public class InspectionHistory : AssesmentDataDetail
    {
        public InspectionHistory(int lastInspectionYear, string lastInspectionLevel, string criteria, decimal score, decimal weight)
        {
            Criteria = criteria;
            Score = score;
            Weight = weight;

            LastInspectionYear = lastInspectionYear;
            LastInspectionLevel = lastInspectionLevel;
        }

        public int LastInspectionYear { get; set; }
        public string LastInspectionLevel { get; set; }
    }
    public class MechanicalDamage : AssesmentDataDetail
    {
        public MechanicalDamage(int numOfDamagedMember, string category, int bracingCombinationScore,
            string criteria, decimal score, decimal weight)
        {
            Criteria = criteria;
            Score = score;
            Weight = weight;

            NumOfDamagedMember = numOfDamagedMember;
            Category = category;
            BracingCombinationScore = bracingCombinationScore;
        }

        public int NumOfDamagedMember { get; set; }
        public string Category { get; set; }
        public int BracingCombinationScore { get; set; }
    }
    public class Corrosion : AssesmentDataDetail
    {
        public Corrosion(decimal avgCpReadings, string avgCpCategory, decimal avgAnodeDepletion, string avgAnodeCategory,
            decimal cpScore, decimal anodeScore,
            string criteria, decimal score, decimal weight)
        {
            Criteria = criteria;
            Score = score;
            Weight = weight;

            AvgCpScore = cpScore;
            AvgCpReadings = avgCpReadings;
            AvgCpCategory = avgCpCategory;
            AvgAnodeScore = anodeScore;
            AvgAnodeDepletion = avgAnodeDepletion;
            AvgAnodeCategory = avgAnodeCategory;
        }

        public decimal AvgCpReadings { get; set; }
        public string AvgCpCategory { get; set; }
        public decimal AvgCpScore { get; set; }

        public decimal AvgAnodeDepletion { get; set; }
        public string AvgAnodeCategory { get; set; }
        public decimal AvgAnodeScore { get; set; }
    }
    public class WallThickness : AssesmentDataDetail
    {
        public WallThickness(decimal lowestRatio, string category, string criteria, decimal score, decimal weight)
        {
            Criteria = criteria;
            Score = score;
            Weight = weight;
            LowestRatio = lowestRatio;
            Category = category;
        }

        public decimal LowestRatio { get; set; }
        public string Category { get; set; }
    }
    public class MarineGrowth : AssesmentDataDetail
    {
        public MarineGrowth(IEnumerable<MarineGrowthDataMeasurement> ratios, string category, string criteria, decimal score, decimal weight)
        {
            Criteria = criteria;
            Score = score;
            Weight = weight;
            Ratios = ratios;
            if (ratios != null)
            {
                MaxRatio = ratios.Max(d => d.RatioActualAllow);
            }
            Category = category;
        }
        [Display(Name = "Max Ratio")]
        public decimal MaxRatio { get; set; }

        public string Category { get; set; }

        public IEnumerable<MarineGrowthDataMeasurement> Ratios { get; set; }
    }
    public class Scour : AssesmentDataDetail
    {
        public Scour(decimal maxMeasuredScoureDepth, decimal allowableScourDepth, decimal ratio, string category
            , string criteria, decimal score, decimal weight)
        {
            Criteria = criteria;
            Score = score;
            Weight = weight;
            MaxMeasuredScoureDepth = maxMeasuredScoureDepth;
            AllowableScourDepth = allowableScourDepth;
            Ratio = ratio;
            Category = category;
        }

        public decimal MaxMeasuredScoureDepth { get; set; }
        public decimal AllowableScourDepth { get; set; }
        public decimal Ratio { get; set; }
        public string Category { get; set; }

    }

    public class FloodedMembers : AssesmentDataDetail
    {
        public FloodedMembers(int numofFloodedMember, string category, int bracingScore, decimal floodedMembersScore, string criteria, decimal score, decimal weight)
        {
            Criteria = criteria;
            Score = score;
            Weight = weight;
            NumofFloodedMember = numofFloodedMember;
            Category = category;
            BracingScore = bracingScore;
            FloodedMembersScore = floodedMembersScore;
        }

        public int NumofFloodedMember { get; set; }
        public string Category { get; set; }
        public int BracingScore { get; set; }
        public decimal FloodedMembersScore { get; set; }
    }

}