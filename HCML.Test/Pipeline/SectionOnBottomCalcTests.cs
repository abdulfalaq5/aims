using HCML.Pipeline.ViewModels;
using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Linq;
using System.Security.Principal;
using Xunit;
using Xunit.Sdk;

namespace HCML.Tests.Pipeline
{

    public class PipelineRbiAssesmentTests
    {
        
        public PipelineRbiAssesmentTests()
        {
            
        }
    }
    
    public class SectionOnBottomCalcTests
    {
        private PipelineSectionViewModel SectionViewModel;
        private SectionOnBottomCalc SectionOnBottomCalc;
        public SectionOnBottomCalcTests()
        {
            SectionViewModel = new PipelineSectionViewModel
            {
                PressureCycling = 0,
                CleaningPigging = PipelinePofCriteria.CleaningPigging.ElementAt(4).Key,
                LeakHistory = PipelinePofCriteria.LeakHistory.ElementAt(0).Key,
                HSEManagementSystem = 500M,
                Stability = PipelinePofCriteria.Stability.ElementAt(0).Key,
                FreeSpans = new List<FreeSpanViewModel>() { new FreeSpanViewModel() {
                    KP=0, SpanLength=0, AllowableSpan=19.1M
                    } },
                MarineGrowths = new List<MarineGrowthViewModel>()
                {
                    new MarineGrowthViewModel{ WaterDepth=55, ActualThickness=0, AllowableThickness=102 }
                },
                MaxOperatingPressure = 1000M,
                Seismic = 0.348M,
                PipelineCrossing = PipelinePofCriteria.Crossing.ElementAt(0).Key,
                WaterDepth = 55.6M,
                Cover = "not buried",
                ActivityLevel = PipelinePofCriteria.ActivityLevelOffShore.Keys.ElementAt(0),
                //DamageHistories = new[] {ne}
                Patrol = PipelinePofCriteria.Patrol.Keys.ElementAt(0),
                ExternalInspection = PipelinePofCriteria.ExternalInspectionOffShore.ElementAt(0).Key,
                Debris = PipelinePofCriteria.DebrisOffShore.ElementAt(0).Key,
                Length=450M,
                ConcreteCoatingThickness=1.575M,
                NominalThickness = 0.437M,
                Pipeline = new PipelineViewModel
                {
                    DesignPressure = 1440M,
                    YearBuild = 2016,
                    OutsideDiameter = 16.000M,
                    Length=51700,
                    //NominalThickness = 0.437M,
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
                SCCSSC_Susceptibility = PipelinePofCriteria.Susceptibility.ElementAt(0).Key

            };
            SectionOnBottomCalc = new SectionOnBottomCalc(SectionViewModel);
        }

        [Fact]
        public void SteelPipeATest()
        {
            decimal expected= 0.115873809M;
            var actual = SectionOnBottomCalc.SteelPipeA();
            Assert.Equal(expected,actual);
        }

        [Fact]
        public void SteelPipeVTest()
        {
            decimal expected = 52;
            var actual = SectionOnBottomCalc.SteelPipeV();
            Assert.Equal(expected,Math.Round(actual));
        }
        [Fact]
        public void ConcreteATest()
        {
            decimal expected = 0.186M;
            var actual = SectionOnBottomCalc.ConcreteA();
            Assert.InRange(actual, expected-0.1M,expected );
        }
        [Fact]
        public void ConcreteVTest()
        {
            decimal expected =84M;
            var actual = SectionOnBottomCalc.ConcreteV();
            Assert.Equal(expected,Math.Round(actual));
        }

        [Fact]
        public void TotalVolumeTest()
        {
            decimal expected = 136M;
            var actual = SectionOnBottomCalc.TotalVolume;
            Assert.Equal(expected,Math.Round(actual));
        }

        [Fact]
        public void SteelPipeWTest()
        {
            decimal low=409272.0859M, high= 409272.1M;
            var actual = SectionOnBottomCalc.SteelPipeW();
            Assert.InRange(actual,low,high);
        }
        [Fact]
        public void WsTest()
        {
            decimal expected = 5139941.50M,high = 5139941.55M;
                var actual = SectionOnBottomCalc.Ws;
            Assert.InRange(actual,expected,high);
        }

        [Fact]
        public void SgTest()
        {
            decimal expected = 4.770M;
            var actual = SectionOnBottomCalc.Sg;
            Assert.Equal( expected, Math.Round(actual,3));
        }

        [Fact]
        public void YwSgTest()
        {
            decimal expected =0.302M;
            var actual = SectionOnBottomCalc.YwSg;
            Assert.InRange(actual,expected-0.001M, expected);
        }

        [Fact]
        public void TotalWeightTest()
        {
            decimal expected = 6503251.78M;
            var actual = SectionOnBottomCalc.TotalWeight;
            Assert.InRange(actual,expected,expected+0.1M);

        }

    }
}
