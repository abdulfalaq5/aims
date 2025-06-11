using HCML.Structure.Criteria;
using HCML.Structure.Impacts;
using HCML.Structure.Models;
using System.Collections.Generic;

namespace HCML.Structure.Constants
{
    public class Scores
    {
        public static readonly List<PlatformScoreWeight> PlatformScoreWeigths = new List<PlatformScoreWeight>
        {
            LofCriteria.PlatformVintageScoreWeight,
            LofCriteria.TypeofPlatformScoreWeight,
            LofCriteria.NumberOfLegsScoreWeight,
            LofCriteria.BracingCombinationScoreWeight,
            LofCriteria.PileCapacityScoreWeight,
            LofCriteria.GroutedPilesScoreWeight,
            LofCriteria.InspectionHistoryScoreWeight,
            LofCriteria.MechanicalDamageScoreWeight,
            LofCriteria.CorrosionScoreWeight,
            LofCriteria.RemainingWallThicknessScoreWeight,
            LofCriteria.MarineGrowthScoreWeight,
            LofCriteria.ScourScoreWeight,

            LofCriteria.FloodedMembersScoreWeight,
            LofCriteria.FatigueScoreWeight,
            LofCriteria.SeismicScoreWeight,
            LofCriteria.WaveinDeckScoreWeight,
            LofCriteria.PlatformLoadChangesScoreWeight,

            // CofCriteria.HealthScoreWeight,
            // CofCriteria.LifeSafetyScoreWeight,
            CofCriteria.PeopleScoreWeight,
            CofCriteria.EnvironmentalScoreWeight,
            CofCriteria.AssetScoreWeight,
            CofCriteria.BusinessReputationScoreWeight
        };


        public static readonly List<RBIAssesmentScore> RbiAssesmentScores = new List<RBIAssesmentScore>
        {
            LofCategory.HighlyRobust,
            LofCategory.Robust,
            LofCategory.ModeratelyRobust,
            LofCategory.MinimallyRobust,
            LofCategory.NonRobust,
            //LOFCategory.Improbable,

            CofCategory.MassiveEffect,
            CofCategory.MajorEffect,
            CofCategory.ModerateEffect,
            CofCategory.MinorEffect,
            CofCategory.SlightEffect,
            // COFCategory.No_Effect

        };

    }

}