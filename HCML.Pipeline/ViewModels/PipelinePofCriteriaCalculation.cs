using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.Design;
using System.Globalization;
using System.Linq;
using System.Net.NetworkInformation;
using HCML.Pipeline.Models;

namespace HCML.Pipeline.ViewModels
{
    public class PipelinePofCriteriaCalculation
    {
        private PipelineSectionViewModel pipelineSection;

        public PipelinePofCriteriaCalculation(PipelineSectionViewModel pipelineSection)
        {
            this.pipelineSection = pipelineSection;
        }

        #region third_damage_factor

        public Tuple<string, int> DepthOfCoverScore()
        {
            Tuple<string, int> val;
            int depthScore = 4, coverScore = 1;
            int totalScore = depthScore * coverScore;

            var defaultRes = Tuple.Create("", 0);
            if (String.IsNullOrEmpty(pipelineSection.Cover))
                return defaultRes;
            else if (pipelineSection.Cover.Equals("not buried", StringComparison.OrdinalIgnoreCase))
            {
                PipelinePofCriteria.DepthOfCover.TryGetValue(5, out val);
                return val;
            }
            else if (pipelineSection.DepthOfCover >= 1 && pipelineSection.Cover.Equals("Burried and additional protection", StringComparison.OrdinalIgnoreCase))
                totalScore = 1;
            else if (pipelineSection.DepthOfCover >= 1)
                totalScore = 2;
            else if (pipelineSection.DepthOfCover >= 0.9M && pipelineSection.DepthOfCover < 1M)
                totalScore = 3;
            else if (pipelineSection.DepthOfCover <= 0.9M)
                totalScore = 4;

            if (PipelinePofCriteria.DepthOfCover.TryGetValue(totalScore, out val))
                return val;

            return defaultRes;
        }

        /// <summary>
        /// Calculate water depth and cover score.
        /// </summary>
        /// <returns>Tuple, item1 is category item2 is score.</returns>
        public Tuple<string, int> WaterDepthAndCoverScore()
        {
            var defaultRes = Tuple.Create("", 0);
            if (String.IsNullOrEmpty(pipelineSection.Cover))
                return defaultRes;
            int depthScore = 4, coverScore = 0;
            if (pipelineSection.WaterDepth > 13)
                depthScore = 3;
            if (pipelineSection.Cover.Equals("not buried", System.StringComparison.OrdinalIgnoreCase))
                coverScore = 1;
            int totalScore = depthScore * coverScore;

            Tuple<string, int> val;
            if (PipelinePofCriteria.WaterDepthAndCoverOffShore.TryGetValue(totalScore, out val))
                return val;

            return defaultRes;
        }

        public Tuple<string, int> ActivityLevelScore()
        {
            var defaultRes = Tuple.Create("", 0);
            if (pipelineSection.ActivityLevel == null)
                return defaultRes;
            int score;
            if(pipelineSection.PipelineType== PipelineType.OffShore.ToString())
            {
                if (PipelinePofCriteria.ActivityLevelOffShore.TryGetValue(pipelineSection.ActivityLevel, out score))
                    return Tuple.Create(pipelineSection.ActivityLevel, score);
            }
            else if (pipelineSection.PipelineType == PipelineType.OnShore.ToString())
            {
                if (PipelinePofCriteria.ActivityLevelOnShore.TryGetValue(pipelineSection.ActivityLevel, out score))
                    return Tuple.Create(pipelineSection.ActivityLevel, score);
            } else if (pipelineSection.PipelineType == PipelineType.Riser.ToString())
            {
                if (PipelinePofCriteria.ActivityLevelOffShore.TryGetValue(pipelineSection.ActivityLevel, out score))
                    return Tuple.Create(pipelineSection.ActivityLevel, score);
            }
            return defaultRes;
        }
        public Tuple<string, int> AboveGroundFacilityScore()
        {
            var defaultRes = Tuple.Create("", 0);
            if (pipelineSection.AboveGroundFacility == null)
                return defaultRes;
            int score;

            if (PipelinePofCriteria.AboveGroundFacility.TryGetValue(pipelineSection.AboveGroundFacility, out score))
                return Tuple.Create(pipelineSection.AboveGroundFacility, score);

            return defaultRes;
        }
        public Tuple<string, int> RiserProtectionScore()
        {
            var defaultRes = Tuple.Create("", 0);
            if (pipelineSection.RiserProtection == null)
                return defaultRes;
            int score;

            if (PipelinePofCriteria.RiserProtection.TryGetValue(pipelineSection.RiserProtection, out score))
                return Tuple.Create(pipelineSection.RiserProtection, score);

            return defaultRes;
        }
        public Tuple<string, int> ClampConditionScore()
        {
            var defaultRes = Tuple.Create("", 0);
            if (pipelineSection.ClampCondition == null)
                return defaultRes;
            int score;

            if (PipelinePofCriteria.ClampCondition.TryGetValue(pipelineSection.ClampCondition, out score))
                return Tuple.Create(pipelineSection.ClampCondition, score);

            return defaultRes;
        }
        public Tuple<string, int> RightOfWayConditionScore()
        {
            var defaultRes = Tuple.Create("", 0);
            if (pipelineSection.RightOfWayCondition == null)
                return defaultRes;
            int score;

            if (PipelinePofCriteria.RightOfWayCondition.TryGetValue(pipelineSection.RightOfWayCondition, out score))
                return Tuple.Create(pipelineSection.RightOfWayCondition, score);

            return defaultRes;
        }
        public Tuple<string, int> PAwarenessProgramScore()
        {
            var defaultRes = Tuple.Create("", 0);
            if (pipelineSection.PublicAwarenessProgram == null)
                return defaultRes;
            int score;

            if (PipelinePofCriteria.PublicAwarenessProgram.TryGetValue(pipelineSection.PublicAwarenessProgram, out score))
                return Tuple.Create(pipelineSection.PublicAwarenessProgram, score);

            return defaultRes;
        }
        public Tuple<string, int> DamageHistoryScore()
        {
            if (pipelineSection.DamageHistories.Count > 0) //.Count > 0)
            {
                decimal avg = pipelineSection.DamageHistories.Average(d => d.DentDiameter);
                int key = 1;
                if (avg >= 5 && avg < 10)
                    key = 2;
                else if (avg >= 10 && avg < 15)
                    key = 3;
                else if (avg >= 15 && avg < 20)
                    key = 4;
                else if (avg >= 20)
                    key = 5;
                return PipelinePofCriteria.DamageHistoryOffShore.GetValueOrDefault(key);
            }

            return PipelinePofCriteria.DamageHistoryOffShore.GetValueOrDefault(1);
        }

        public Tuple<string, int> PatrolOffShoreScore(){
            var defaultRes = Tuple.Create("", 0);
            if (string.IsNullOrEmpty(pipelineSection.Patrol))
                return defaultRes;
            int score;
            if (PipelinePofCriteria.PatrolOffShore.TryGetValue(pipelineSection.Patrol, out score))
            {
                return Tuple.Create(pipelineSection.Patrol, score);
            }

            return defaultRes;
        }

        public Tuple<string, int> PatrolScore()
        {
            var defaultRes = Tuple.Create("", 0);
            if(pipelineSection.PipelineType== PipelineType.OffShore.ToString()){
                return PatrolOffShoreScore();
            }
            if (string.IsNullOrEmpty(pipelineSection.Patrol))
                return defaultRes;
            int score;
            if (PipelinePofCriteria.Patrol.TryGetValue(pipelineSection.Patrol, out score))
            {
                return Tuple.Create(pipelineSection.Patrol, score);
            }

            return defaultRes;
        }

        public Tuple<string, int> ExternalInspectionScore()
        {
            var defaultRes = Tuple.Create("", 0);
            if (string.IsNullOrEmpty(pipelineSection.ExternalInspection))
                return defaultRes;
            int score;
            if (PipelinePofCriteria.ExternalInspectionOffShore.TryGetValue(pipelineSection.ExternalInspection,
                out score))
            {
                return Tuple.Create(pipelineSection.ExternalInspection, score);
            }

            return defaultRes;
        }

        public Tuple<string, int> DebrisScore()
        {
            var defaultRes = Tuple.Create("", 0);
            if (string.IsNullOrEmpty(pipelineSection.Debris))
                return defaultRes;
            int score;
            if (PipelinePofCriteria.DebrisOffShore.TryGetValue(pipelineSection.Debris, out score))
            {
                return Tuple.Create(pipelineSection.Debris, score);
            }

            return defaultRes;
        }

        [Display(Name = "Third Party Damage Factor")]
        public Tuple<string,decimal> ThirdPartyDamageFactor
        {
            get { return Tuple.Create("Third Party Damage", _ThirdPartyDamageFactor()); }
        }

        public decimal _ThirdPartyDamageFactor()
        {
            List<int> scores = new List<int>(){1};
            if (pipelineSection.PipelineType == PipelineType.OffShore.ToString())
            {
                scores = new List<int>
                {
                    WaterDepthAndCoverScore().Item2,
                    ActivityLevelScore().Item2, DamageHistoryScore().Item2, PatrolScore().Item2,
                    ExternalInspectionScore().Item2, DebrisScore().Item2
                };
            }
            else if (pipelineSection.PipelineType == PipelineType.OnShore.ToString())
            {
                scores = new List<int>
                {
                    DepthOfCoverScore().Item2,
                    ActivityLevelScore().Item2, AboveGroundFacilityScore().Item2, PatrolScore().Item2,
                    RightOfWayConditionScore().Item2, PAwarenessProgramScore().Item2
                };
            }
            else if (pipelineSection.PipelineType == PipelineType.Riser.ToString())
            {
                scores = new List<int>
                    {ActivityLevelScore().Item2};
            }
            decimal score = decimal.Parse(scores.Average().ToString(CultureInfo.CurrentCulture));
            return Math.Round(score,0);
        }

        #endregion


        #region corrosion_factor

        public Tuple<string, int> PipelineAgeScore()
        {
            if (pipelineSection.Pipeline == null)
                return Tuple.Create("", 0);

            int age = (pipelineSection.InspectionYear ?? DateTime.Now.Year) - pipelineSection.Pipeline.YearBuild;
            int key = 1;

            if (age <= 4)
                key = 1;
            else if (age > 4 && age <= 8)
                key = 2;
            else if (age > 8 && age <= 12)
                key = 3;
            else if (age > 12 && age <= 16)
                key = 4;
            else if (age > 16)
                key = 5;

            return PipelinePofCriteria.PipelineAgeOffShore.GetValueOrDefault(key);
        }

        public Tuple<string, int> ProductCorrosivityScore()
        {
            decimal corrosionIncYear = pipelineSection.RemainingLifeCalc.CorrosionRateInch;
            int key = 1;
            if (corrosionIncYear <= 0.025M)
                key = 1;
            else if (corrosionIncYear > 0.025M && corrosionIncYear <= 0.13M)
                key = 3;
            else if (corrosionIncYear > 0.13M)
                key = 5;
            var productCorrosionScore = PipelinePofCriteria.PipelineProductCorrosivity.GetValueOrDefault(key);
            return productCorrosionScore;
        }
        public Tuple<string, int> AtmosphericExposureScore()
        {
            int atmosphericExposure = 0;
            var found =
                PipelinePofCriteria.AtmosphericExposure.TryGetValue(
                    pipelineSection.AtmosphericExposure ?? "", out atmosphericExposure);
            if (found == false)
                return Tuple.Create("", 0);

            return Tuple.Create(pipelineSection.AtmosphericExposure, atmosphericExposure);
        }
        public Tuple<string, int> CoatingConditionScore()
        {
            int coatingCondition = 0;
            var found =
                PipelinePofCriteria.CoatingCondition.TryGetValue(
                    pipelineSection.CoatingCondition ?? "", out coatingCondition);
            if (found == false)
                return Tuple.Create("", 0);

            return Tuple.Create(pipelineSection.CoatingCondition, coatingCondition);
        }
        public int AtmosphericConditionScore()
        {
            int[] af = new[] {AtmosphericExposureScore().Item2, CoatingConditionScore().Item2};

            return Convert.ToInt32( Math.Round( af.Average(),0));
        }
        public int ExternalCorrosionScore()
        {
            int[] af = new[] {decimal.ToInt32(CPSystemScore()), CoatingConditionScore().Item2};

            return Convert.ToInt32( Math.Round( af.Average(),0));
        }
        public Tuple<string, int> InternalCorrosionPreventionScore()
        {
            int corrosion = 0;
            var corrosionPrevention =
                PipelinePofCriteria.InternalCorrosionPrevention.TryGetValue(
                    pipelineSection.InternalCorrosionPrevention ?? "", out corrosion);
            if (corrosionPrevention == false)
                return Tuple.Create("", 0);

            return Tuple.Create(pipelineSection.InternalCorrosionPrevention, corrosion);
        }

        public decimal InternalCorrosionScore()
        {
            int[] val = new[] {ProductCorrosivityScore().Item2, InternalCorrosionPreventionScore().Item2};
            decimal corrosion = decimal.Parse(val.Average().ToString(CultureInfo.CurrentCulture));
            return corrosion;
        }

        public Tuple<string, int> CPSystemEffectivenessScore()
        {
            if (pipelineSection.PipelineCathodicProtections.Count > 0)
            {
                int key = 1;
                var minCpPotential = pipelineSection.PipelineCathodicProtections.Min(d => d.Potential);
                if (minCpPotential >= 900 && minCpPotential < 1000)
                    key = 2;
                else if (minCpPotential >= 800 && minCpPotential < 900)
                    key = 3;
                else if (minCpPotential >= 750 && minCpPotential < 800)
                    key = 4;
                else if (minCpPotential < 750 || minCpPotential > 1100)
                    key = 5;
                return PipelinePofCriteria.CPSystemEffectiveness.GetValueOrDefault(key);
            }

            return PipelinePofCriteria.CPSystemEffectiveness.GetValueOrDefault(5);
        }

        public Tuple<string, int> CPSurveyStatusScore()
        {
            if (string.IsNullOrEmpty(pipelineSection.CPSurveryStatus))
                return Tuple.Create("", 0);

            int r = PipelinePofCriteria.CPSurvey.GetValueOrDefault(pipelineSection.CPSurveryStatus);

            if (r > 0)
                return Tuple.Create(pipelineSection.CPSurveryStatus, r);

            return Tuple.Create("", 0);
        }

        public decimal CPSystemScore()
        {
            int[] val = new[] {CPSystemEffectivenessScore().Item2, CPSurveyStatusScore().Item2};
            decimal cp = decimal.Parse(val.Average().ToString(CultureInfo.CurrentCulture));
            return cp;
        }

        public Tuple<string, int> CathodicProtectionScore()
        {
            if (pipelineSection.PipelineCathodicProtections.Count > 0)
            {
                int key = 1;
                var minCpPotential = pipelineSection.PipelineCathodicProtections.Min(d => d.Potential);
                if (minCpPotential >= 1100 && minCpPotential < 1000)
                    key = 2;
                else if (minCpPotential >= 1000 && minCpPotential < 850)
                    key = 3;
                else if (minCpPotential >= 750 && minCpPotential < 850)
                    key = 4;
                else if (minCpPotential ==0 || minCpPotential > 1100)
                    key = 5;
                return PipelinePofCriteria.CathodicProtection.GetValueOrDefault(key);
            }

            return PipelinePofCriteria.CathodicProtection.GetValueOrDefault(5);
        }
        public Tuple<string, int> SubSurfaceCoatingConditionScore()
        {
            if (string.IsNullOrEmpty(pipelineSection.SubSurfaceCotaingCondition))
                return Tuple.Create("", 0);

            int r = PipelinePofCriteria.SubSurfaceCoatingCondition.GetValueOrDefault(pipelineSection.SubSurfaceCotaingCondition);

            if (r > 0)
                return Tuple.Create(pipelineSection.SubSurfaceCotaingCondition, r);

            return Tuple.Create("", 0);
        }
        public int SubSurfaceScore()
        {
            int[] af = new[] {CathodicProtectionScore().Item2, SubSurfaceCoatingConditionScore().Item2};

            return Convert.ToInt32( Math.Round( af.Average(),0));
        }
        public Tuple<string, int> RemainingLifeScore()
        {
            int rl = pipelineSection.PredictionYear;
            int key = 1;
            if (rl > 12 && rl <= 16)
                key = 2;
            else if (rl > 8 && rl <= 12)
                key = 3;
            else if (rl > 4 && rl <= 8)
                key = 4;
            else if (rl <= 4)
                key = 5;
            return PipelinePofCriteria.RemainingLife.GetValueOrDefault(key);
        }

        public int AtmosphericCorrosionScore()
        {
            if (pipelineSection.AtmosphericCorrosion_InspectionEffectiveness is null ||
                pipelineSection.AtmosphericCorrosion_Susceptibility is null)
                return 0;

            int athmosphericSus = 0;
            int athmosphericEff = 0;
            if (PipelinePofCriteria.Susceptibility.TryGetValue(pipelineSection.AtmosphericCorrosion_Susceptibility,
                    out athmosphericSus) &&
                PipelinePofCriteria.InspectionEffectiveness.TryGetValue(
                    pipelineSection.AtmosphericCorrosion_InspectionEffectiveness, out athmosphericEff))
            {
                int athmosphericScore = athmosphericEff * athmosphericSus;
                return athmosphericScore;
            }

            return 0;
        }

        public int PittingCorrosionScore()
        {
            if (pipelineSection.PittingCorrosion_InspectionEffectiveness is null ||
                pipelineSection.PittingCorrosion_Susceptibility is null)
                return 0;

            int PittingSus = 0;
            int PittingEff = 0;
            if (PipelinePofCriteria.Susceptibility.TryGetValue(pipelineSection.PittingCorrosion_Susceptibility,
                    out PittingSus) &&
                PipelinePofCriteria.InspectionEffectiveness.TryGetValue(
                    pipelineSection.PittingCorrosion_InspectionEffectiveness, out PittingEff))
            {
                int PittingScore = PittingEff * PittingSus;
                return PittingScore;
            }

            return 0;
        }

        public int GalvanicCorrosionScore()
        {
            if (pipelineSection.GalvanicCorrosion_Susceptibility is null ||
                pipelineSection.GalvanicCorrosion_InspectionEffectiveness is null)
                return 0;
            int galvanicSus =
                PipelinePofCriteria.Susceptibility.GetValueOrDefault(pipelineSection.GalvanicCorrosion_Susceptibility);
            int galvanicEff =
                PipelinePofCriteria.InspectionEffectiveness.GetValueOrDefault(pipelineSection
                    .GalvanicCorrosion_InspectionEffectiveness);
            int galvanicScore = galvanicSus * galvanicEff;
            return galvanicScore;
        }

        public int ErrosionCorrosionScore()
        {
            if (pipelineSection.ErrosionCorrosion_Susceptibility is null ||
                pipelineSection.ErrosionCorrosion_InspectionEffectiveness is null)
                return 0;
            int errosionSus =
                PipelinePofCriteria.Susceptibility.GetValueOrDefault(pipelineSection.ErrosionCorrosion_Susceptibility);
            int errosionEff =
                PipelinePofCriteria.InspectionEffectiveness.GetValueOrDefault(pipelineSection
                    .ErrosionCorrosion_InspectionEffectiveness);
            int errosionScore = errosionEff * errosionSus;
            return errosionScore;
        }

        public int CO2CorrosionScore()
        {
            if (pipelineSection.COCorrosion_Susceptibility is null ||
                pipelineSection.COCorrosion_InspectionEffectiveness is null)
                return 0;
            int co2Sus =
                PipelinePofCriteria.Susceptibility.GetValueOrDefault(pipelineSection.COCorrosion_Susceptibility);
            int co2Eff =
                PipelinePofCriteria.InspectionEffectiveness.GetValueOrDefault(pipelineSection
                    .COCorrosion_InspectionEffectiveness);
            int co2Score = co2Sus * co2Eff;
            return co2Score;
        }

        public int H2SCorrosionScore()
        {
            if (pipelineSection.H2SCorrosion_Susceptibility is null ||
                pipelineSection.H2SCorrosion_InspectionEffectiveness is null)
                return 0;
            int h2sSus =
                PipelinePofCriteria.Susceptibility.GetValueOrDefault(pipelineSection.H2SCorrosion_Susceptibility);
            int h2sEff =
                PipelinePofCriteria.InspectionEffectiveness.GetValueOrDefault(pipelineSection
                    .H2SCorrosion_InspectionEffectiveness);
            int h2sScore = h2sSus * h2sEff;
            return h2sScore;
        }

        public int MICScore()
        {
            if (pipelineSection.MIC_Susceptibility is null ||
                pipelineSection.MIC_InspectionEffectiveness is null)
                return 0;
            int micSus = PipelinePofCriteria.Susceptibility.GetValueOrDefault(pipelineSection.MIC_Susceptibility);
            int micEff =
                PipelinePofCriteria.InspectionEffectiveness.GetValueOrDefault(pipelineSection
                    .MIC_InspectionEffectiveness);
            int micScore = micSus * micEff;
            return micScore;
        }

        public int SCCSSCScore()
        {
            if (pipelineSection.SCCSSC_Susceptibility is null ||
                pipelineSection.SCCSSC_InspectionEffectiveness is null)
                return 0;
            int sccSus = PipelinePofCriteria.Susceptibility.GetValueOrDefault(pipelineSection.SCCSSC_Susceptibility);
            int sccEff =
                PipelinePofCriteria.InspectionEffectiveness.GetValueOrDefault(pipelineSection
                    .SCCSSC_InspectionEffectiveness);
            int sccScore = sccSus * sccEff;
            return sccScore;
        }

        [Display(Name = "Stray Current Corrosion")]
        public int StrayCurrentScore
        {
            get
            {
                if (pipelineSection.StrayCurrentCorrosion_Susceptibility is null ||
                    pipelineSection.StrayCurrentCorrosion_InspectionEffectiveness is null)
                    return 0;
                int straySus = PipelinePofCriteria.Susceptibility.GetValueOrDefault(pipelineSection.StrayCurrentCorrosion_Susceptibility);
                int strayEff =
                    PipelinePofCriteria.InspectionEffectiveness.GetValueOrDefault(pipelineSection
                        .StrayCurrentCorrosion_InspectionEffectiveness);
                int strayScore = straySus * strayEff;
                return strayScore;
            }
        }
        public int DamageMechanismScore()
        {
            
            int athmosphericScore = AtmosphericCorrosionScore();

            int pittingScore = PittingCorrosionScore();
            
            int galvanicScore = GalvanicCorrosionScore();

            
            int errosionScore = ErrosionCorrosionScore();

            
            int co2Score = CO2CorrosionScore();

            
            int h2sScore = H2SCorrosionScore();

            
            int micScore = MICScore();

            
            int sccScore = SCCSSCScore();

            List<int> mechanismScores = new List<int>
                {athmosphericScore,pittingScore, galvanicScore, errosionScore, co2Score, h2sScore, micScore, sccScore};

            if(pipelineSection.PipelineType== PipelineType.OnShore.ToString())
                mechanismScores.Add(StrayCurrentScore);

            int maxScore = mechanismScores.Max();
            int damageScore = 1;
            if (maxScore >= 1 && maxScore <= 2)
                damageScore = 1;
            else if (maxScore == 3)
                damageScore = 2;
            else if (maxScore >= 4 && maxScore <= 6)
                damageScore = 3;
            else if (maxScore >= 8 && maxScore <= 9)
                damageScore = 4;
            else if (maxScore >= 10 && maxScore <= 15)
                damageScore = 5;

            return damageScore;
        }

        [Display(Name = "Corrosion Factor")]
        public Tuple<string,decimal> CorrosionFactor
        {
            get
            {
                return
                    Tuple.Create("Corrosion", _CorrosionFactor());
            }
        }

        public decimal _CorrosionFactor()
        {
            List<decimal> scores = new List<decimal>(){1};
            if(pipelineSection.PipelineType== PipelineType.OffShore.ToString())
            {scores = new List<decimal>()
            {
                PipelineAgeScore().Item2,
                InternalCorrosionScore(),
                CPSystemScore(), RemainingLifeScore().Item2, DamageMechanismScore()
            };}
            else if (pipelineSection.PipelineType == PipelineType.OnShore.ToString())
            {
                scores = new List<decimal>()
                {
                    PipelineAgeScore().Item2,
                    InternalCorrosionScore(),
                    AtmosphericConditionScore(),SubSurfaceScore(), RemainingLifeScore().Item2, DamageMechanismScore()
                };
            }
            else if (pipelineSection.PipelineType == PipelineType.Riser.ToString())
            {
                scores = new List<decimal>()
                {
                    PipelineAgeScore().Item2, InternalCorrosionScore(),ExternalCorrosionScore(),RemainingLifeScore().Item2,
                    DamageMechanismScore()
                };
            }
            decimal score = decimal.Parse(scores.Average().ToString(CultureInfo.CurrentCulture));
            return Math.Round(score, 0);
        }

        #endregion

        #region design_factor

        public Tuple<string, int> GroundMovementScore()
        {
            int movementScore = 0;
            var crossing =
                PipelinePofCriteria.GroundMovement.TryGetValue(pipelineSection.GroundMovement ?? "", out movementScore);
            if (crossing)
                return Tuple.Create(pipelineSection.GroundMovement, movementScore);

            return Tuple.Create("", 0);
        }

        public Tuple<string, int> SupportScore()
        {
            int supportScore = 0;
            var crossing =
                PipelinePofCriteria.Support.TryGetValue(pipelineSection.Support ?? "", out supportScore);
            if (crossing)
                return Tuple.Create(pipelineSection.Support, supportScore);

            return Tuple.Create("", 0);
        }
        public Tuple<string, int> SafetyFactorScore()
        {
            decimal mop = pipelineSection.SafetyFactorDPOP;
            int key = 1;
            if (mop > 1.5M && mop <= 2M)
                key = 2;
            else if (mop > 1.25M && mop <= 1.50M)
                key = 3;
            else if (mop > 1M && mop <= 1.25M)
                key = 4;
            else if (mop <= 1)
                key = 5;

            return PipelinePofCriteria.SafetyFactor.GetValueOrDefault(key);
        }
        public Tuple<string, int> PipelineCrossingOffShoreScore() {
            int crossingScore = 0;
            var crossing =
                PipelinePofCriteria.CrossingOffShore.TryGetValue(pipelineSection.PipelineCrossing ?? "", out crossingScore);
            if (crossing)
                return Tuple.Create(pipelineSection.PipelineCrossing, crossingScore);

            return Tuple.Create("", 0);
        }

        public Tuple<string, int> PipelineCrossingScore()
        {
            int crossingScore = 0;
            if(pipelineSection.PipelineType== PipelineType.OffShore.ToString())
            {
                return PipelineCrossingOffShoreScore();
            }
            var crossing =
                PipelinePofCriteria.Crossing.TryGetValue(pipelineSection.PipelineCrossing ?? "", out crossingScore);
            if (crossing)
                return Tuple.Create(pipelineSection.PipelineCrossing, crossingScore);

            return Tuple.Create("", 0);
        }

        public Tuple<string, int> SeismicScore()
        {
            decimal seismic = pipelineSection.Seismic;
            int key = 1;
            if (seismic >= 0.10M && seismic < 0.25M)
                key = 2;
            else if (seismic >= 0.25M && seismic < 0.50M)
                key = 3;
            else if (seismic >= 0.50M && seismic < 0.80M)
                key = 4;
            else if (seismic >= 0.80M && seismic <= 1.20M)
                key = 5;

            return PipelinePofCriteria.Seismic.GetValueOrDefault(key);
        }

        public Tuple<string, int> FreeSpanScore()
        {
            if (pipelineSection.FreeSpans.Count > 0)
            {
                var max = pipelineSection.FreeSpans.Max(m => m.LengthSpan);
                int key = 1;
                if (max > 1 && max <= 1.05M)
                    key = 2;
                else if (max > 1.05M && max <= 1.1M)
                    key = 3;
                else if (max > 1.1M && max <= 1.2M)
                    key = 4;
                else if (max > 1.2M)
                    key = 5;
                return PipelinePofCriteria.FreeSpan.GetValueOrDefault(key);
            }

            return PipelinePofCriteria.FreeSpan.GetValueOrDefault(1);
        }

        public Tuple<string, int> StabilityScore()
        {
            var defaultRes = Tuple.Create("", 0);

            string stability = pipelineSection.Stability;
            if (string.IsNullOrEmpty(stability))
                return defaultRes;
            int key = 1;
            if (PipelinePofCriteria.Stability.TryGetValue(stability, out key))
                return Tuple.Create(stability, key);

            return defaultRes;
        }

        public Tuple<string, int> MarineGrowthScore()
        {
            if (pipelineSection.MarineGrowths.Count > 0)
            {
                var marineGrowth = pipelineSection.MarineGrowths.FirstOrDefault();
                int key = 1;
                decimal ratio = marineGrowth.RationMeasuredAllowable;
                if (ratio < 1.0M)
                    key = 1;
                else if (ratio >= 1M && ratio < 1.25M)
                    key = 2;
                else if (ratio >= 1.25M && ratio < 1.5M)
                    key = 3;
                else if (ratio >= 1.5M && ratio < 2M)
                    key = 4;
                else if (ratio >= 2M)
                    key = 5;

                return PipelinePofCriteria.MarineGrowth.GetValueOrDefault(key);
            }

            return PipelinePofCriteria.MarineGrowth.GetValueOrDefault(1);
        }

        [Display(Name = "Design Factor")]
        public Tuple<string, decimal> DesignFactor
        {
            get
            {
                return
                    Tuple.Create("Design", _DesignFactor());
            }
        }

        public decimal _DesignFactor()
        {
            List<int> scores = new List<int>(){0};
            if(pipelineSection.PipelineType== PipelineType.OffShore.ToString())
            {scores = new List<int>()
            {
                SafetyFactorScore().Item2,
                PipelineCrossingScore().Item2, SeismicScore().Item2,
                FreeSpanScore().Item2, StabilityScore().Item2,
                MarineGrowthScore().Item2
            };
            }
            else if (pipelineSection.PipelineType == PipelineType.OnShore.ToString())
            {
                scores = new List<int>()
                {
                    SafetyFactorScore().Item2,
                    PipelineCrossingScore().Item2, SeismicScore().Item2,
                    SupportScore().Item2, GroundMovementScore().Item2,

                };
            }
            else if (pipelineSection.PipelineType == PipelineType.Riser.ToString())
            {
                scores = new List<int>()
                {
                    SafetyFactorScore().Item2, SeismicScore().Item2, MarineGrowthScore().Item2
                };
            }
            var score = decimal.Parse(scores.Average().ToString(CultureInfo.CurrentCulture));
            return Math.Round(score, 0);
        }

        #endregion

        #region operation_factor

        public Tuple<string, int> PressureCyclingScore()
        {
            var cycling = pipelineSection.PressureCycling;
            int key = 1;
            if (cycling == 0)
                key = 1;
            else if (cycling < 10)
                key = 2;
            else if (cycling >= 10 && cycling < 50)
                key = 3;
            else if (cycling >= 50 && cycling < 100)
                key = 4;
            else if (cycling >= 100)
                key = 5;

            return PipelinePofCriteria.PressureCycling.GetValueOrDefault(key);
        }

        public Tuple<string, int> SafetySystemScore()
        {
            var defaultRes = Tuple.Create("", 0);

            var clpigging = pipelineSection.SafetySystem;
            if (!string.IsNullOrEmpty(clpigging))
            {
                var score = PipelinePofCriteria.SafetySystem.GetValueOrDefault(clpigging);
                return Tuple.Create(clpigging, score);
            }

            return defaultRes;
        }
        public Tuple<string, int> CleaningPiggingScore()
        {
            var defaultRes = Tuple.Create("", 0);

            var clpigging = pipelineSection.CleaningPigging;
            if (!string.IsNullOrEmpty(clpigging))
            {
                var score = PipelinePofCriteria.CleaningPigging.GetValueOrDefault(clpigging);
                return Tuple.Create(clpigging, score);
            }

            return defaultRes;
        }

        public Tuple<string, int> LeakHistoryScore()
        {
            var defaultRes = Tuple.Create("", 0);
            var leakshitory = pipelineSection.LeakHistory;
            if (!string.IsNullOrEmpty(leakshitory))
            {
                var score = PipelinePofCriteria.LeakHistory.GetValueOrDefault(leakshitory);
                return Tuple.Create(leakshitory, score);
            }

            return defaultRes;
        }

        public Tuple<string, int> HseManagementSystemScore()
        {
            var hse = pipelineSection.HSEManagementSystem;
            int key = 1;
            if (hse < 200)
                key = 5;
            else if (hse >= 200 && hse < 400)
                key = 4;
            else if (hse >= 400 && hse < 600)
                key = 3;
            else if (hse >= 600 && hse < 800)
                key = 2;
            else if (hse >= 800)
                key = 1;
            return PipelinePofCriteria.HSEManagementSystem.GetValueOrDefault(key);
        }

        [Display(Name = "Operation Factor")]
        public Tuple<string, decimal> OperationFactor
        {
            get { return Tuple.Create("Operation", _OperationFactor()); }
        }

        public decimal _OperationFactor()
        {
            List<decimal> scores= new List<decimal>(){0};
            if (pipelineSection.PipelineType == PipelineType.OffShore.ToString())
            {
                scores = new List<decimal>()
                {
                    PressureCyclingScore().Item2,
                    CleaningPiggingScore().Item2, LeakHistoryScore().Item2, HseManagementSystemScore().Item2
                };
            }
            else if (pipelineSection.PipelineType == PipelineType.OnShore.ToString())
            {
                scores = new List<decimal>()
                {
                    PressureCyclingScore().Item2, SafetySystemScore().Item2,
                    CleaningPiggingScore().Item2, LeakHistoryScore().Item2, HseManagementSystemScore().Item2
                };
            }
            else if (pipelineSection.PipelineType == PipelineType.Riser.ToString())
            {
                scores = new List<decimal>()
                {
                    PressureCyclingScore().Item2, CleaningPiggingScore().Item2,
                    LeakHistoryScore().Item2, HseManagementSystemScore().Item2
                };
            }
            var score = decimal.Parse(scores.Average().ToString(CultureInfo.CurrentCulture));
            return Math.Round(score,0);
        }

        #endregion
    }
}