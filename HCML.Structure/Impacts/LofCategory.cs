using System;
using System.Collections.Generic;
using System.Linq;
using HCML.Structure.Constants;
using HCML.Structure.Models;
using HCML.Structure.ViewModels;

namespace HCML.Structure.Impacts
{
    public class LofCategory
    {

        public static readonly RBIAssesmentScore HighlyRobust = new RBIAssesmentScore { AssesmentType = RBIAssesmentType.LOF, Bin = 1, Description = "Highly_Robust", Lower = 100M, Upper = 185.2M };
        public static readonly RBIAssesmentScore Robust = new RBIAssesmentScore { AssesmentType = RBIAssesmentType.LOF, Bin = 2, Description = "Robust", Lower = 185.3M, Upper = 201.1M };
        public static readonly RBIAssesmentScore ModeratelyRobust = new RBIAssesmentScore { AssesmentType = RBIAssesmentType.LOF, Bin = 3, Description = "Moderately_Robust", Lower = 201.2M, Upper = 216.2M };
        public static readonly RBIAssesmentScore MinimallyRobust = new RBIAssesmentScore { AssesmentType = RBIAssesmentType.LOF, Bin = 4, Description = "Minimally_Robust", Lower = 216.3M, Upper = 235M };
        public static readonly RBIAssesmentScore NonRobust = new RBIAssesmentScore { AssesmentType = RBIAssesmentType.LOF, Bin = 5, Description = "Non_Robust", Lower = 235.1M, Upper = 500M };
        // public static RBIAssesmentScore Improbable = new RBIAssesmentScore { AssesmentType = LofCriteria.LOFAssesment, Bin = 6, Description = "Improbable", Lower = 100.0M, Upper = 181.7M };



        public LofCategory( )
        {
            // _platform = platform;
            DesignYearScoreInit();
            TypeOfPlatformScoreInit();
            LegsScoresInit();
            BracingCombinationScoresInit();
            PileCapacityScoresInit();
            GroutedPileScoresInit();
            InspectionHistoryScoresInit();
            MechanicalDamageScoresInit();
            CathodicProtectionScoresInit();
            AnodeDepletionScoresInit();
            WallThicknessScoresInit();
            MarineGrowthScoresInit();
            ScourSurveyScoresInit();
            FloodedMembersScoresInit();
            FatiqueAnalysisScoresInit();
            SeismicScoresInit();
            WaveinDecScoresInit();
            WeightChangeScoresInit();
        }

        private void WeightChangeScoresInit()
        {
            WeightChangeScores.Add(1, "No change in Platform weight, or decreased");
            WeightChangeScores.Add(2, "Platform weight increase less than 5%");
            WeightChangeScores.Add(3, "Platform weight increase 5% to 10%");
            WeightChangeScores.Add(4, "Platform weight increase 10% to 15%");
            WeightChangeScores.Add(5, "Platform weight increase more than 15%");

        }

        private void WaveinDecScoresInit()
        {
            WaveinDecScores.Add(1, "Air gap sufficient for 1000 years return period");
            WaveinDecScores.Add(2, "Air gap sufficient for 100 years return period");
            WaveinDecScores.Add(3, "Air gap sufficient for 10 years return period");
            WaveinDecScores.Add(4, "Air gap not sufficient for 10 years return period");
            WaveinDecScores.Add(5, "Air gap less than 5ft");

        }

        private void SeismicScoresInit()
        {
            SeismicScores.Add(1, "< 0.03 g or non-seismic zone");
            SeismicScores.Add(2, "0.03 - 0.10 g");
            SeismicScores.Add(3, "0.11 - 0.25 g");
            SeismicScores.Add(4, "0.26 - 0.40 g");
            SeismicScores.Add(5, "> 0.40 g or not seismically designed");

        }

        private void FatiqueAnalysisScoresInit()
        {
            FatiqueAnalysisScores.Add(1, "Fatigue analysis performed using latest metocean data, with results no low  fatigue life joints less than 5x service life");
            FatiqueAnalysisScores.Add(2, "Fatigue analysis results showed no low fatigue life joints less than 2x service life");
            FatiqueAnalysisScores.Add(3, "Fatigue analysis results showed no low fatigue life joints less than intended service life");
            FatiqueAnalysisScores.Add(4, "Fatigue analysis results indicate low fatigue life joints that required underwater NDT");
            FatiqueAnalysisScores.Add(5, "Underwater NDE inspection found cracks indications in the low fatigue life joints");

        }

        private void FloodedMembersScoresInit()
        {
            FloodedMembersScores.Add(1, "No flooded damage ");
            FloodedMembersScores.Add(2, "1-3 flooded members");
            FloodedMembersScores.Add(3, "4-6 flooded members");
            FloodedMembersScores.Add(4, "6-9 flooded members");
            FloodedMembersScores.Add(5, "10 or more flooded members or no data");
        }

        private void ScourSurveyScoresInit()
        {
            ScourSurveyScores.Add(1, "Ratio of measured / allowable scour less than 1.0");
            ScourSurveyScores.Add(2, "Ratio of measured / allowable scour 1.0 to 1.25");
            ScourSurveyScores.Add(3, "Ratio of measured / allowable scour 1.25 to 1.5");
            ScourSurveyScores.Add(4, "Ratio of measured / allowable scour 1.5 to 2.0");
            ScourSurveyScores.Add(5, "Ratio of measured / allowable scour more than 2.0");

        }

        private void MarineGrowthScoresInit()
        {
            MarineGrowthScores.Add(1, "Ratio of measured / allowable marine growth thickness less than 1.0");
            MarineGrowthScores.Add(2, "Ratio of measured / allowable marine growth thickness 1.0 to 1.25");
            MarineGrowthScores.Add(3, "Ratio of measured / allowable marine growth thickness more than 1.25 to 1.5");
            MarineGrowthScores.Add(4, "Ratio of measured / allowable marine growth thickness more than 1.5 to 2.0");
            MarineGrowthScores.Add(5, "Ratio of measured / allowable marine growth thickness more than 2.0 ");

        }

        private void WallThicknessScoresInit()
        {
            WallThicknessScores.Add(1, "Ratio of measured / nominal wall thickness >= 0.9 ");
            WallThicknessScores.Add(2, " 0.8 >= Ratio of measured / nominal wall thickness <= 0.9");
            WallThicknessScores.Add(3, "0.7 >= Ratio of measured / nominal wall thickness  <= 0.8");
            WallThicknessScores.Add(4, "0.6 >= Ratio of measured / nominal wall thickness <= 0.7");
            WallThicknessScores.Add(5, "Ratio of measured / nominal wall thickness < 0.6 ");

        }

        private void AnodeDepletionScoresInit()
        {
            AnodeDepletionScores.Add(1, "Anode depletion less than 10%");
            AnodeDepletionScores.Add(2, "Anode depletion more than 10% to 25%");
            AnodeDepletionScores.Add(3, "Anode depletion more than 25% to 50%");
            AnodeDepletionScores.Add(4, "Anode depletion more than 50% to 75%");
            AnodeDepletionScores.Add(5, "Anode depletion more than 75%");

        }

        private void CathodicProtectionScoresInit()
        {
            CathodicProtectionScores.Add(1, "(-) 1000 mV <= CP measured <= (-) 1100 mV");
            CathodicProtectionScores.Add(2, "(-) 900 mV <= CP measured < (-) 1000 mV");
            CathodicProtectionScores.Add(3, "(-) 800 mV <= CP measured < (-) 900 mV");
            CathodicProtectionScores.Add(4, "(-) 750 mV <= CP measured < (-) 800 mV");
            CathodicProtectionScores.Add(5, "CP measured > (-) 750 mV or < (-) 1100 mV");

        }

        private void MechanicalDamageScoresInit()
        {
            MechanicalDamageScores.Add(1, "No mechanical damage ");
            MechanicalDamageScores.Add(2, "1 damaged member");
            MechanicalDamageScores.Add(3, "2 damaged members");
            MechanicalDamageScores.Add(4, "3 damaged members");
            MechanicalDamageScores.Add(5, "4 or more damaged members");

        }

        private void InspectionHistoryScoresInit()
        {
            InspectionHistoryScores.Add(1, "Last L2, L3, L4 underwater surveys in last 2 years");
            InspectionHistoryScores.Add(2, "Last L2, L3, L4 underwater surveys in last 4 years");
            InspectionHistoryScores.Add(3, "Last L2 and L3/L4 underwater surveys in last 4 years");
            InspectionHistoryScores.Add(4, "Last L2 underwater surveys in last 4 years");
            InspectionHistoryScores.Add(5, "Last L2 underwater surveys more than 4 years");
        }

        private void GroutedPileScoresInit()
        {
            GroutedPileScores.Add(1, "Pile  grouted, design year after 1975");
            GroutedPileScores.Add(2, "Pile not grouted, design year after 1975");
            GroutedPileScores.Add(3, "Pile  grouted, design year before 1975");
            GroutedPileScores.Add(4, "Pile not grouted, design year before 1975");
            GroutedPileScores.Add(5, "Unknown");
        }

        private void PileCapacityScoresInit()
        {
            PileCapacityScores.Add(1, "Pile Safety Factor More Than 5.0");
            PileCapacityScores.Add(2, "Pile Safety Factor More Than 4.0 to 5.0");
            PileCapacityScores.Add(3, "Pile Safety Factor More Than 3.0 to 4.0");
            PileCapacityScores.Add(4, "Pile Safety Factor More Than 2.0 to 3.0");
            PileCapacityScores.Add(5, "Pile Safety Factor Less than 2.0	5");
        }

        private void BracingCombinationScoresInit()
        {
            BracingCombinationScores.Add(1, BracingCombinations.XBracing);
            BracingCombinationScores.Add(2, BracingCombinations.DiagonalBracing);
            BracingCombinationScores.Add(3, BracingCombinations.KBracing);
            BracingCombinationScores.Add(4, BracingCombinations.HBracing);
            BracingCombinationScores.Add(5, BracingCombinations.NoBracing);
        }

        private void LegsScoresInit()
        {
            LegsScores.Add(1, "More than 8 legs");
            LegsScores.Add(2, "8 legs");
            LegsScores.Add(3, "6 legs");
            LegsScores.Add(4, "3 and 4 legs");
            LegsScores.Add(5, "less than 3 legs");
        }

        private void TypeOfPlatformScoreInit()
        {
            TypeOfPlatformScores.Add("Flare Platform", 1);
            TypeOfPlatformScores.Add("Bridge Support Platform", 1);
            TypeOfPlatformScores.Add("Well Platforms", 2);
            TypeOfPlatformScores.Add("Loading Platform", 3);
            TypeOfPlatformScores.Add("Junction/Flow Station Platforms", 3);
            TypeOfPlatformScores.Add("Living Quarters Platforms", 4);
            TypeOfPlatformScores.Add("Process, Compression Platforms", 5);
        }

        private void DesignYearScoreInit()
        {
            DesignYearScores.Add(1, "Year 2005 and after  (Modern API RP 2A)");
            DesignYearScores.Add(2, "Year 1979 to 2004 (Modern API RP 2A)");
            DesignYearScores.Add(3, "Year 1975 to 1979 (Early API RP 2A)");
            DesignYearScores.Add(4, "Year 1971 to 1974 (Early Introduction of API RP 2A)");
            DesignYearScores.Add(5, "Up to year 1970 (Pre API RP 2A)");

        }
        #region scores_init

        #endregion

        #region properties

        #endregion
        public readonly Dictionary<int, string> DesignYearScores = new Dictionary<int, string>();

        public readonly Dictionary<string, int> TypeOfPlatformScores = new Dictionary<string, int>();
        public readonly Dictionary<int, string> LegsScores = new Dictionary<int, string>();
        public readonly Dictionary<int, string> BracingCombinationScores = new Dictionary<int, string>();

        public readonly Dictionary<int, string> PileCapacityScores = new Dictionary<int, string>();

        public readonly Dictionary<int, string> GroutedPileScores = new Dictionary<int, string>();
        public readonly Dictionary<int, string> InspectionHistoryScores = new Dictionary<int, string>();

        public readonly Dictionary<int, string> MechanicalDamageScores = new Dictionary<int, string>();
        public readonly Dictionary<int, string> CathodicProtectionScores = new Dictionary<int, string>();
        public readonly Dictionary<int, string> AnodeDepletionScores = new Dictionary<int, string>();
        public readonly Dictionary<int, string> WallThicknessScores = new Dictionary<int, string>();

        public readonly Dictionary<int, string> MarineGrowthScores = new Dictionary<int, string>();

        public readonly Dictionary<int, string> ScourSurveyScores = new Dictionary<int, string>();
        public readonly Dictionary<int, string> FloodedMembersScores = new Dictionary<int, string>();

        public readonly Dictionary<int, string> FatiqueAnalysisScores = new Dictionary<int, string>();
        public readonly Dictionary<int, string> SeismicScores = new Dictionary<int, string>();

        public readonly Dictionary<int, string> WaveinDecScores = new Dictionary<int, string>();
        public readonly Dictionary<int, string> WeightChangeScores = new Dictionary<int, string>();
        // private Platform _platform;

        #region scores_characteristics

        public decimal ScorePlatformVintage(int yearDesign)
        {
            if (yearDesign >= 2005)
                return 1;
            else if (yearDesign >= 1979 && yearDesign <= 2004)
                return 2;
            else if (yearDesign >= 1975 && yearDesign <= 1979)
                return 3;
            else if (yearDesign >= 1971 && yearDesign <= 1974)
                return 4;
            else if (yearDesign <= 1970)
                return 5;
            return 0;
        }

        public decimal ScoreTypeOfPlatform(string typeofplatform)
        {
            switch (typeofplatform)
            {
                case PlatformFunctions.Flare:
                    return 1;
                case PlatformFunctions.BridgeSupportPlatform:
                    return 1;
                case PlatformFunctions.WellPlatforms:
                    return 2;
                case PlatformFunctions.LoadingPlatform:
                    return 3;
                case PlatformFunctions.JunctionFlowStationPlatforms:
                    return 3;
                case PlatformFunctions.LivingQuartersPlatforms:
                    return 4;
                case PlatformFunctions.ProcessCompressionPlatforms:
                    return 5;
                default:
                    return 0;
            }

        }

        public decimal ScoreNumberOfLeg(int numofleg)
        {
            if (numofleg > 8)
                return 1;
            else if (numofleg == 8)
                return 2;
            else if (numofleg == 6)
                return 3;
            else if (numofleg >= 3 && numofleg <= 4)
                return 4;
            else if (numofleg < 3)
                return 5;

            return 0;
        }
        public decimal ScoreBracingCombination(string bracings)
        {
            decimal res = 0;
            var exists = BracingCombinationScores.ContainsValue(bracings);
            if (exists)
            {
                res = BracingCombinationScores.FirstOrDefault(x => x.Value == bracings).Key;
            }

            return res;
        }

        public decimal ScorePileCapacity(decimal minimalPileCapacity)
        {
            if (minimalPileCapacity < 2.0M)
                return 5;
            else if (minimalPileCapacity >= 2.0M && minimalPileCapacity < 3.0M)
                return 4;
            else if (minimalPileCapacity >= 3.0M && minimalPileCapacity < 4.0M)
                return 3;
            else if (minimalPileCapacity >= 4.0M && minimalPileCapacity < 5.0M)
                return 4;
            else if (minimalPileCapacity >= 5.0M)
                return 5;

            return 0;
        }

        public decimal ScoreGroutedPiles(string groutPile, int designYear)
        {
            if (groutPile == GroutePileTypes.Unknown)
                return 5;
            else if (groutPile == GroutePileTypes.NotGrouted)
            {
                if (designYear <= 1975)
                    return 4;
                else if (designYear >= 1975)
                    return 2;
            }
            else if (groutPile == GroutePileTypes.Grouted)
            {
                if (designYear <= 1975)
                    return 3;
                else if (designYear >= 1975)
                    return 1;
            }
            return 0;
        }
        #endregion

        #region scores_present_condition

        public int ScoreInspectionHistory(int rbuiAssesmentYear, int lastInspYear, string inspLevel)
        {
            int inspYear = 0, tempInspLevel = 0;
            var selisihInspYear = rbuiAssesmentYear - lastInspYear;
            if (selisihInspYear > 4)
                inspYear = 3;
            else if (selisihInspYear >= 2 && selisihInspYear <= 4)
                inspYear = 2;
            else if (selisihInspYear >= 0 && selisihInspYear < 2)
                inspYear = 1;

            if (inspLevel == InspectionLevels.API_RP_2_SIM_L234)
                tempInspLevel = 11;
            else if (inspLevel == InspectionLevels.API_RP_2_SIM_L23)
                tempInspLevel = 31;
            else if (inspLevel == InspectionLevels.API_RP_2_SIM_L24)
                tempInspLevel = 21;
            else if (inspLevel == InspectionLevels.API_RP_2_SIM_L2)
                tempInspLevel = 41;
            else if (inspLevel == InspectionLevels.MIGAS_COMPLETE)
                tempInspLevel = 11;
            else if (inspLevel == InspectionLevels.MIGAS_MAJOR)
                tempInspLevel = 31;
            else if (inspLevel == InspectionLevels.MIGAS_MINOR)
                tempInspLevel = 41;
            var sco = inspYear * tempInspLevel;
            Dictionary<int, int> keyValues = new Dictionary<int, int>() { { 11, 1 }, { 22, 1 }, { 33, 1 }, { 44, 2 }, { 55, 3 }, { 66, 3 }, { 77, 4 }, { 88, 5 }, { 99, 5 }, { 21, 1 }, { 42, 1 }, { 63, 1 }, { 84, 3 }, { 105, 4 }, { 126, 4 }, { 147, 5 }, { 168, 5 }, { 189, 5 }, { 31, 1 }, { 62, 1 }, { 93, 1 }, { 124, 3 }, { 155, 4 }, { 186, 4 }, { 217, 5 }, { 248, 5 }, { 279, 5 }, { 41, 1 }, { 82, 1 }, { 123, 2 }, { 164, 4 }, { 205, 5 }, { 246, 5 }, { 287, 5 }, { 328, 5 }, { 369, 5 }
            };
            int res = 0;
            keyValues.TryGetValue(sco, out res);
            return (res);
        }
        public decimal ScoreMechanicalDamage(int numOfDamage)
        {
            decimal damageNumber = 0;
            if (numOfDamage == 0)
                damageNumber = 1;
            else if (numOfDamage == 1)
                damageNumber = 2;
            else if (numOfDamage == 2)
                damageNumber = 3;
            else if (numOfDamage == 3)
                damageNumber = 4;
            else if (numOfDamage >= 4)
                damageNumber = 5;
            return damageNumber;
        }
        public decimal ScoreMechanicalDamage(int numOfDamage, string bracingCombination)
        {
            decimal damageNumber = 0;
            if (numOfDamage == 0)
                damageNumber = 1;
            else if (numOfDamage == 1)
                damageNumber = 2;
            else if (numOfDamage == 2)
                damageNumber = 3;
            else if (numOfDamage == 3)
                damageNumber = 4;
            else if (numOfDamage >= 4)
                damageNumber = 5;

            decimal bracingScore = ScoreBracingCombination(bracingCombination);

            decimal res = (damageNumber + bracingScore) / 2;

            return res;

        }
        public decimal ScoreCathodicProtection(decimal avgCorrosion)
        {
            decimal cpScore = 0;
            if (avgCorrosion > 750)
                cpScore = 5;
            else if (avgCorrosion > 750 && avgCorrosion <= 800)
                cpScore = 4;
            else if (avgCorrosion > 800 && avgCorrosion <= 900)
                cpScore = 3;
            else if (avgCorrosion > 900 && avgCorrosion <= 1000)
                cpScore = 2;
            else if (avgCorrosion > 1000 && avgCorrosion <= 1100)
                cpScore = 1;
            return cpScore;

        }
        public decimal ScoreAnodeDepletion(decimal avgAnodeDepl)
        {
            decimal adScore = 0;
            if (avgAnodeDepl > 75)
                adScore = 5;
            else if (avgAnodeDepl > 50 && avgAnodeDepl <= 75)
                adScore = 4;
            else if (avgAnodeDepl > 25 && avgAnodeDepl <= 50)
                adScore = 3;
            else if (avgAnodeDepl > 10 && avgAnodeDepl <= 25)
                adScore = 2;
            else if (avgAnodeDepl <= 10)
                adScore = 1;

            return adScore;
        }
        public decimal ScoreCorrosion(decimal avgCathodicProtection, decimal avgAnode)
        {

            decimal cpScore = ScoreCathodicProtection(avgCathodicProtection);

            decimal adScore = ScoreAnodeDepletion(avgAnode);

            decimal scr = (cpScore + adScore) / 2;
            return scr;
        }

        public decimal ScoreWallThickness(decimal minimalRatioMsNominal)
        {
            decimal mScore = 0;
            if (minimalRatioMsNominal < 0.6M)
                mScore = 5;
            else if (minimalRatioMsNominal >= 0.6M && minimalRatioMsNominal < 0.7M)
                mScore = 4;
            else if (minimalRatioMsNominal >= 0.7M && minimalRatioMsNominal < 0.8M)
                mScore = 3;
            else if (minimalRatioMsNominal >= 0.8M && minimalRatioMsNominal < 0.9M)
                mScore = 2;
            else if (minimalRatioMsNominal >= 0.9M )
                mScore = 1;

            return mScore;
        }

        public decimal ScoreMarineGrowth(decimal inspMarineMaxRatio)
        {
            decimal mScore = 0;
            if (inspMarineMaxRatio > 2.0M)
                mScore = 5;
            else if (inspMarineMaxRatio > 1.5M && inspMarineMaxRatio <= 2.0M)
                mScore = 4;
            else if (inspMarineMaxRatio > 1.25M && inspMarineMaxRatio <= 1.5M)
                mScore = 3;
            else if (inspMarineMaxRatio > 1.0M && inspMarineMaxRatio <= 1.25M)
                mScore = 2;
            else if (inspMarineMaxRatio <= 1.0M)
                mScore = 1;
            return mScore;
        }
        public decimal ScoreScour(decimal maxInspectionScourDepth, decimal allowableScourDepth)
        {
            if (allowableScourDepth == 0)
                allowableScourDepth = 0.00000001M;
            var ratio = maxInspectionScourDepth / allowableScourDepth;
            decimal mScore = 0;
            if (ratio > 2.0M)
                mScore = 5;
            else if (ratio > 1.5M && ratio <= 2.0M)
                mScore = 4;
            else if (ratio > 1.25M && ratio <= 1.5M)
                mScore = 3;
            else if (ratio > 1.0M && ratio <= 1.25M)
                mScore = 2;
            else if (ratio <= 1.0M)
                mScore = 1;
            return mScore;
        }
        public decimal ScoreFloodedMembers(int numOfFlooded)
        {
            decimal flooded = 0;
            if (numOfFlooded == 0)
                flooded = 1;
            else if (numOfFlooded >= 1 && numOfFlooded <= 3)
                flooded = 2;
            else if (numOfFlooded >= 4 && numOfFlooded < 6)
                flooded = 3;
            else if (numOfFlooded >= 6 && numOfFlooded <= 9)
                flooded = 4;
            else if (numOfFlooded >= 10)
                flooded = 5;

            return flooded;
        }
        public decimal ScoreFloodedMembers(int numOfFlooded, string bracingCombination)
        {
            decimal mScore = 0;
            decimal flooded = 0;
            if (numOfFlooded == 0)
                flooded = 1;
            else if (numOfFlooded >= 1 && numOfFlooded <= 3)
                flooded = 2;
            else if (numOfFlooded >= 4 && numOfFlooded < 6)
                flooded = 3;
            else if (numOfFlooded >= 6 && numOfFlooded <= 9)
                flooded = 4;
            else if (numOfFlooded >= 10)
                flooded = 5;

            decimal bracing = ScoreBracingCombination(bracingCombination);

            mScore = (flooded + bracing) / 2;

            return mScore;
        }

        #endregion
        #region scores_loading_susceptibility_criteria
        public decimal ScoreFatique(decimal minFatiqueLife, decimal targetLife, string crackCategory)
        {
            if (targetLife == 0)
            {
                targetLife = 0.000000001M;
            }
            var ratio = minFatiqueLife / targetLife;
            int crack = 0;
            if (ratio >= 5)
                crack = 1;
            else if (ratio > 2 && ratio < 5)
                crack = 2;
            else if (ratio > 1 && ratio < 2)
                crack = 3;
            else if (ratio <= 1)
                crack = 4;
            decimal fatique = 0;
            if (crackCategory == FatiqueLife.NoCrackFound)
                fatique = 1;
            else
                fatique = 5;

            decimal fatiqueAnalysis = crack * fatique;
            string fatCate = "";
            if (fatiqueAnalysis == 1)
                fatCate = "Fatigue analysis performed using latest metocean data, with results no low  fatigue life joints less than 5x service life";
            else if (fatiqueAnalysis == 2)
                fatCate = "Fatigue analysis results showed no low fatigue life joints less than 2x service life";
            else if (fatiqueAnalysis == 3)
                fatCate = "Fatigue analysis results showed no low fatigue life joints less than intended service life";
            else if (fatiqueAnalysis == 4)
                fatCate = "Fatigue analysis results indicate low fatigue life joints that required underwater NDT";
            else if (fatiqueAnalysis == 5)
                fatCate = "Underwater NDE inspection found cracks indications in the low fatigue life joints";
            else if (fatiqueAnalysis == 10)
                fatCate = "Underwater NDE inspection found cracks indications in the low fatigue life joints";
            else if (fatiqueAnalysis == 15)
                fatCate = "Underwater NDE inspection found cracks indications in the low fatigue life joints";
            else if (fatiqueAnalysis == 20)
                fatCate = "Underwater NDE inspection found cracks indications in the low fatigue life joints";

            decimal finalCat = FatiqueAnalysisScores.FirstOrDefault(d => d.Value == fatCate).Key;
            return finalCat;
        }

        public decimal ScoreSeismic(decimal pgaScore)
        {
            decimal mScore = 0;
            if (pgaScore > 0.40M)
                mScore = 5;
            else if (pgaScore >= 0.26M & pgaScore <= 0.40M)
                mScore = 4;
            else if (pgaScore >= 0.11M & pgaScore <= 0.25M)
                mScore = 3;
            else if (pgaScore >= 0.03M & pgaScore <= 0.10M)
                mScore = 2;
            else if (pgaScore <= 0.03M)
                mScore = 1;

            return mScore;
        }

        public decimal ScoreWaveinDeck(
            IEnumerable<WaveInDeckDto> waveInDecks, AirGapData airGapData)
            //WaveInDeckRepository waveInDeckRepository, 
            //int platformId)
        {
            //if(waveInDeck.Year1)
            decimal mScore = 0;

            //var waveInDecks = waveInDeckRepository.GetWaveInDecks(platformId);
            WaveInDeckDto gaps = waveInDecks.FirstOrDefault(d => d.Description == WaveRecordDescriptions.AirGap);
            if (gaps != null)
            {
                var airgapval = airGapData;//waveInDeckRepository.GetAirGapData(gaps);

                var bw119 = (airgapval.Year1000 == "Pass" ? 1 : 0) * 3;
                var bw120 = (airgapval.Year100 == "Pass" ? 1 : 0) * 2;
                var bt110 = (airgapval.Year10 == "Pass" ? 1 : 0);
                var bt111 = (airgapval.Year1 == "Pass" ? 1 : 0);

                var by119 = (bw119 + bw120 + bt110 + 1) * bt111;

                string cate = "";
                if (by119 == 7)
                    cate = "Air gap sufficient for 1000 years return period";
                else if (by119 == 4)
                    cate = "Air gap sufficient for 100 years return period";
                else if (by119 == 3)
                    cate = "Air gap sufficient for 100 years return period";
                else if (by119 == 2)
                    cate = "Air gap sufficient for 10 years return period";
                else if (by119 == 1)
                    cate = "Air gap not sufficient for 10 years return period";
                else if (by119 == 0)
                    cate = "Air gap less than 5ft";
                mScore = WaveinDecScores.FirstOrDefault(d => d.Value == cate).Key;
            }
            return mScore;

        }
        public decimal ScorePlatformWeightChange(
             Tuple<decimal, decimal> weightChange)
           //  int platformid)
        {
            decimal mScore = 0;
            var wc = weightChange;// platformWeightChangeRepository.CalculateWeightChange(platformid);
            var bj101 = wc.Item2;

            string cat = "";
            if (bj101 > 15)
                cat = "Platform weight increase more than 15%";
            else if (bj101 > 10 && bj101 <= 15)
                cat = "Platform weight increase 10% to 15%";
            else if (bj101 > 5 && bj101 <= 10)
                cat = "Platform weight increase 5% to 10%";
            else if (bj101 > 0 && bj101 <= 5)
                cat = "Platform weight increase less than 5%";
            else if (bj101 == 0)
                cat = "No change in Platform weight, or decreased";

            mScore = WeightChangeScores.FirstOrDefault(d => d.Value == cat).Key;
            return mScore;
        }
        #endregion
    }
}