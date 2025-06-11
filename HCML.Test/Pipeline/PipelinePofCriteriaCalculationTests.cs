using HCML.Pipeline.Models;
using HCML.Pipeline.ViewModels;
using Microsoft.Extensions.DependencyInjection;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using Xunit;

namespace HCML.Tests.Pipeline
{
    public class PipelinePofCriteriaCalculationTests
    {
        private PipelinePofCriteriaCalculation pipelinePofCriteriaCalculation;

        public PipelinePofCriteriaCalculation GetPipelinePofCriteriaCalculation
        {
            get { return pipelinePofCriteriaCalculation; }
        }
        private PipelineSectionViewModel SectionViewModel;
        public PipelineSectionViewModel GetSectionViewModel
        {
            get { return SectionViewModel; }
        }

        private PipelineCofCriteriaCalculation _pipelineCofCriteriaCalculation;
        public PipelineCofCriteriaCalculation GetPipelineCofCriteriaCalculation
        {
            get { return _pipelineCofCriteriaCalculation; }
        }
        public PipelinePofCriteriaCalculationTests()
        {
            SectionViewModel = new PipelineSectionViewModel
            {
                PipelineType= PipelineType.OffShore.ToString(),
                PressureCycling=0,
                CleaningPigging = PipelinePofCriteria.CleaningPigging.ElementAt(0).Key,
                LeakHistory = PipelinePofCriteria.LeakHistory.ElementAt(0).Key,
                HSEManagementSystem = 500M,
                Stability=PipelinePofCriteria.Stability.ElementAt(0).Key,
                FreeSpans = new List<FreeSpanViewModel>() { new FreeSpanViewModel() {
                    KP=0, SpanLength=0, AllowableSpan=19.1M
                    } },
                MarineGrowths = new List<MarineGrowthViewModel>()
                {
                    new MarineGrowthViewModel{ WaterDepth=55, ActualThickness=0, AllowableThickness=102 }
                },
                MaxOperatingPressure = 1000M,
                Seismic=0.348M,
                PipelineCrossing = PipelinePofCriteria.Crossing.ElementAt(0).Key,
                WaterDepth = 55.6M,
                Cover = "not buried",
                ActivityLevel = PipelinePofCriteria.ActivityLevelOffShore.Keys.ElementAt(0),
                //DamageHistories = new[] {ne}
                Patrol = PipelinePofCriteria.PatrolOffShore.Keys.ElementAt(0),
                ExternalInspection = PipelinePofCriteria.ExternalInspectionOffShore.ElementAt(0).Key,
                Debris = PipelinePofCriteria.DebrisOffShore.ElementAt(0).Key,
                Pipeline = new PipelineViewModel
                {
                    DesignPressure = 1440M,
                    YearBuild = 2016, LastInspectionYear=2020
                },
                InternalCorrosionPrevention = PipelinePofCriteria.InternalCorrosionPrevention.ElementAt(1).Key,
                CPSurveryStatus = PipelinePofCriteria.CPSurvey.ElementAt(4).Key,
                PredictionYear = 28,
                AtmosphericCorrosion_InspectionEffectiveness = PipelinePofCriteria.InspectionEffectiveness.ElementAt(0).Key,
                AtmosphericCorrosion_Susceptibility = PipelinePofCriteria.Susceptibility.ElementAt(0).Key,
                GalvanicCorrosion_InspectionEffectiveness = PipelinePofCriteria.InspectionEffectiveness.ElementAt(0).Key,
                GalvanicCorrosion_Susceptibility = PipelinePofCriteria.Susceptibility.ElementAt(0).Key,
                ErrosionCorrosion_InspectionEffectiveness = PipelinePofCriteria.InspectionEffectiveness.ElementAt(0).Key,
                ErrosionCorrosion_Susceptibility = PipelinePofCriteria.Susceptibility.ElementAt(1).Key,
                COCorrosion_InspectionEffectiveness = PipelinePofCriteria.InspectionEffectiveness.ElementAt(1).Key,
                COCorrosion_Susceptibility = PipelinePofCriteria.Susceptibility.ElementAt(0).Key,
                H2SCorrosion_InspectionEffectiveness = PipelinePofCriteria.InspectionEffectiveness.ElementAt(0).Key,
                H2SCorrosion_Susceptibility = PipelinePofCriteria.Susceptibility.ElementAt(0).Key,
                MIC_Susceptibility = PipelinePofCriteria.Susceptibility.ElementAt(0).Key,
                MIC_InspectionEffectiveness = PipelinePofCriteria.InspectionEffectiveness.ElementAt(0).Key,
                SCCSSC_InspectionEffectiveness = PipelinePofCriteria.InspectionEffectiveness.ElementAt(0).Key,
                SCCSSC_Susceptibility = PipelinePofCriteria.Susceptibility.ElementAt(0).Key,
                InspectionYear=2020

            };

            pipelinePofCriteriaCalculation = new PipelinePofCriteriaCalculation(SectionViewModel);
            _pipelineCofCriteriaCalculation = new PipelineCofCriteriaCalculation(SectionViewModel);
        }

        [Fact]
        public void WaterDepthAndCoverScoreTest()
        {
            int expected = 3;

            var actual = pipelinePofCriteriaCalculation.WaterDepthAndCoverScore();

            Assert.Equal(expected, actual.Item2);
        }

        [Fact]
        public void ActivityLevelScoreTest()
        {
            int expected = 1;

            var actual = pipelinePofCriteriaCalculation.ActivityLevelScore();

            Assert.Equal(expected, actual.Item2);
        }

        [Fact]
        public void DamageHistoryScoreTest()
        {
            int expected = 1;

            var actual = pipelinePofCriteriaCalculation.DamageHistoryScore();

            Assert.Equal(expected, actual.Item2);
        }

        [Fact]
        public void PatrolScoreTest()
        {
            int expected = 1;

            var actual = pipelinePofCriteriaCalculation.PatrolScore();

            Assert.Equal(expected, actual.Item2);
        }

        [Fact]
        public void ExternalInspectionScoreTest()
        {
            int expected = 1;

            var actual = pipelinePofCriteriaCalculation.ExternalInspectionScore();

            Assert.Equal(expected, actual.Item2);
        }

        [Fact]
        public void DebrisScoreTest()
        {
            int expected = 1;

            var actual = pipelinePofCriteriaCalculation.DebrisScore();

            Assert.Equal(expected, actual.Item2);
        }

        [Fact]
        public void ThirdPartyDamageFactorTest()
        {
            decimal low = 1.0M;

            var actual = pipelinePofCriteriaCalculation.ThirdPartyDamageFactor;

            Assert.Equal( low,actual.Item2);//,high);
        }

        [Fact]
        public void PipelineAgeScoreTest()
        {
            int expected = 1;

            var actual = pipelinePofCriteriaCalculation.PipelineAgeScore();

            Assert.Equal(expected, actual.Item2);
        }

        [Fact]
        public void ProductCorrosivityScoreTest()
        {
            int expected = 1;

            var actual = pipelinePofCriteriaCalculation.ProductCorrosivityScore();

            Assert.Equal(expected, actual.Item2);
        }

        [Fact]
        public void InternalCorrosionPreventionScoreTest()
        {
            decimal expected = 3;

            var actual = pipelinePofCriteriaCalculation.InternalCorrosionPreventionScore();

            Assert.Equal(expected, actual.Item2);
        }

        [Fact]
        public void InternalCorrosionScoreTest()
        {
            decimal expected = 2;

            var actual = pipelinePofCriteriaCalculation.InternalCorrosionScore();

            Assert.Equal(expected, actual);
        }

        [Fact]
        public void CPSystemEffectivenessScoreTest()
        {
            int expected = 5;

            var actual = pipelinePofCriteriaCalculation.CPSystemEffectivenessScore();

            Assert.Equal(expected, actual.Item2);
        }
        [Fact]
        public void CPSurveyStatusScoreTest()
        {
            int expected = 5;
            var actual = pipelinePofCriteriaCalculation.CPSurveyStatusScore();
            Assert.Equal(expected, actual.Item2);
        }
        [Fact]
        public void RemainingLifeScoreTest()
        {
            int expected = 1;
            var actual = pipelinePofCriteriaCalculation.RemainingLifeScore();
            Assert.Equal(expected, actual.Item2);

        }
        [Fact]
        public void DamageMechanismScoreTest()
        {
            int expected = 1;
            var actual = pipelinePofCriteriaCalculation.DamageMechanismScore();
            Assert.Equal(expected, actual);
        }
        [Fact]
        public void CorrosionFactorTest()
        {
            decimal expected = 2;
            var actual = pipelinePofCriteriaCalculation.CorrosionFactor;
            Assert.Equal(expected,actual.Item2);
        }

        [Fact]
        public void SafetyFactorScoreTest()
        {
            int expected = 3;

            var actual = pipelinePofCriteriaCalculation.SafetyFactorScore();

            Assert.Equal(expected, actual.Item2);
        }

        [Fact]
        public void PipelineCrossingScoreTest()
        {
            int expected = 1;
            var actual = pipelinePofCriteriaCalculation.PipelineCrossingScore();
            Assert.Equal(expected, actual.Item2);

        }
        [Fact]
        public void SeismicScoreTest()
        {
            int expected = 3;
            var actual = pipelinePofCriteriaCalculation.SeismicScore();
            Assert.Equal(expected, actual.Item2);
        }

        [Fact]
        public void FreeSpanScoreTest()
        {
            int expected =1;
            var actual = pipelinePofCriteriaCalculation.FreeSpanScore();
            Assert.Equal(expected, actual.Item2);
        }
        [Fact]
        public void StabilityScore()
        {
            int expected =1;
            var actual =pipelinePofCriteriaCalculation.StabilityScore();
            Assert.Equal(expected,actual.Item2);
        }

        [Fact]
        public void MarineGrowthScoreTest()
        {
            int expected = 1;
            var actual = pipelinePofCriteriaCalculation.MarineGrowthScore();
            Assert.Equal(expected,actual.Item2);
        }

        [Fact]
        public void DesignFactorTest()
        {
            decimal expected = 2.0M;
            var actual = pipelinePofCriteriaCalculation.DesignFactor;
            Assert.Equal(expected,actual.Item2);
        }

        [Fact]
        public void PressureCyclingScoreTest() {
            int expected =1;
            var actual = pipelinePofCriteriaCalculation.PressureCyclingScore();
            Assert.Equal(expected,actual.Item2);
            }
        [Fact]
        public void CleaningPiggingScoreTest() {
            int expected=1;
            var actual = pipelinePofCriteriaCalculation.CleaningPiggingScore();
            Assert.Equal(expected,actual.Item2);
            }
        [Fact]
        public void LeakHistoryScore() { int expected =1;
            var actual = pipelinePofCriteriaCalculation.LeakHistoryScore();
            Assert.Equal(expected,actual.Item2);
            }
        [Fact]
        public void HseManagementSystemScore() {
            int expected =3;
            var actual =pipelinePofCriteriaCalculation.HseManagementSystemScore();
            Assert.Equal(expected,actual.Item2);}

        [Fact]
        public void OperationFactorTest()
        {
            decimal expected=2.0M;
            var actual = pipelinePofCriteriaCalculation.OperationFactor;
            Assert.Equal(expected,actual.Item2);
        }

    }
}
