using HCML.Pipeline.Models;
using HCML.Pipeline.ViewModels;
using System;
using System.Collections.Generic;
using System.Linq;
using Xunit;

namespace HCML.Tests.Pipeline
{
    public class SectionRemainingLifeCalcTests
    {
        private PipelineViewModel ViewModel;
        private PipelineRbiAssesment RbiAssesment;
        private PipelineSectionViewModel SectionViewModel;

        public SectionRemainingLifeCalcTests()
        {
                ViewModel = new PipelineViewModel()
                {
                    PipelineId=1, AreaID=1,PipelineName= "16'' Gas Pipeline from BD WHP to GMS", ServiceName="Gas",DesignCode= "ASME B31.8",
                    Length=51819M, DesignLife=20,YearBuild=2016,MaterialGrade="API 5L Gr X65", OutsideDiameter=16M, DesignPressure=1440M, 
                    DesignTemperature=150M, MAOP=1440M
                    //, DesignFactor=0.72M
                };
                var t = new PipelinePofCriteriaCalculationTests();
                RbiAssesment = new PipelineRbiAssesment(t.GetSectionViewModel, t.GetPipelineCofCriteriaCalculation,
                    t.GetPipelinePofCriteriaCalculation);

            SectionViewModel = new PipelineSectionViewModel
            {
                Section= "1 (KP 00+000 - KP 00+055)",
                NominalThickness = 0.563M,
                DesignFactor=0.5M,
                GasFlowrate=0,
                OilFlowrate=0,
                WaterFlowrate=0,
                Length = 55M,
                MaxOperatingPressure = 752M,
                OperatingPressure=0,
                MaxOperatingTemperature = 0,
                OperatingTemperature=0,
                WaterDepth = 55.6M,
CorrosionAllowance=0.118M,
CathodicProtectionSystem=PipeLineDropdownList.CathodicProtectionSystem.ElementAt(1),
ExternalCoatingThickness=0.0320M,
                ConcreteCoatingThickness = 0,
                InternalCoatingThickness=0,
                InternalCorrosionPrevention = PipelinePofCriteria.InternalCorrosionPrevention.ElementAt(1).Key,
                SafetyFactor=1.39M,
                ActivityLevel = PipelinePofCriteria.ActivityLevelOffShore.Keys.ElementAt(0),
                RiserProtection = PipelinePofCriteria.RiserProtection.Keys.ElementAt(0),
                CoatingCondition = PipelinePofCriteria.CoatingCondition.Keys.ElementAt(0),
                ClampCondition=PipelinePofCriteria.ClampCondition.Keys.ElementAt(0),
                Seismic = 0.348M,
                MarineGrowths = new List<MarineGrowthViewModel>()
                {
                    new MarineGrowthViewModel{ WaterDepth=48.768M, ActualThickness=70, AllowableThickness=102 }
                },
                LeakHistory = PipelinePofCriteria.LeakHistory.ElementAt(0).Key,

                PipelineCathodicProtections = new List<PipelineCathodicProtectionViewModel>() {
                    new PipelineCathodicProtectionViewModel{ KP="00+009", Potential=1003 },
                    new PipelineCathodicProtectionViewModel{ KP="00+056", Potential=897 },
                    },
                CPSurveryStatus = PipelinePofCriteria.CPSurvey.ElementAt(0).Key,

                // DAMAGE MECHANISM
                AtmosphericCorrosion_InspectionEffectiveness = PipelinePofCriteria.InspectionEffectiveness.ElementAt(2).Key,
                AtmosphericCorrosion_Susceptibility = PipelinePofCriteria.Susceptibility.ElementAt(1).Key,
                GalvanicCorrosion_InspectionEffectiveness = PipelinePofCriteria.InspectionEffectiveness.ElementAt(2).Key,
                GalvanicCorrosion_Susceptibility = PipelinePofCriteria.Susceptibility.ElementAt(0).Key,
                ErrosionCorrosion_InspectionEffectiveness = PipelinePofCriteria.InspectionEffectiveness.ElementAt(1).Key,
                ErrosionCorrosion_Susceptibility = PipelinePofCriteria.Susceptibility.ElementAt(0).Key,
                COCorrosion_InspectionEffectiveness = PipelinePofCriteria.InspectionEffectiveness.ElementAt(2).Key,
                COCorrosion_Susceptibility = PipelinePofCriteria.Susceptibility.ElementAt(0).Key,
                H2SCorrosion_InspectionEffectiveness = PipelinePofCriteria.InspectionEffectiveness.ElementAt(2).Key,
                H2SCorrosion_Susceptibility = PipelinePofCriteria.Susceptibility.ElementAt(0).Key,
                MIC_Susceptibility = PipelinePofCriteria.Susceptibility.ElementAt(0).Key,
                MIC_InspectionEffectiveness = PipelinePofCriteria.InspectionEffectiveness.ElementAt(2).Key,
                SCCSSC_InspectionEffectiveness = PipelinePofCriteria.InspectionEffectiveness.ElementAt(2).Key,
                SCCSSC_Susceptibility = PipelinePofCriteria.Susceptibility.ElementAt(0).Key,

                PressureCycling = 0,
                CleaningPigging = PipelinePofCriteria.CleaningPigging.ElementAt(0).Key,                
                HSEManagementSystem = 500M,

                //Stability = PipelinePofCriteria.Stability.ElementAt(0).Key,
                //FreeSpans = new List<FreeSpanViewModel>() { new FreeSpanViewModel() {
                //    KP=0, SpanLength=0, AllowableSpan=19.1M
                //    } },
                
                //PipelineCrossing = PipelinePofCriteria.Crossing.ElementAt(0).Key,
                Cover = "not buried",
                //DamageHistories = new[] {ne}
                //Patrol = PipelinePofCriteria.Patrol.Keys.ElementAt(0),
                //ExternalInspection = PipelinePofCriteria.ExternalInspectionOffShore.ElementAt(0).Key,
                //Debris = PipelinePofCriteria.DebrisOffShore.ElementAt(0).Key,
                PredictionYear = 26,
                PercentDepth = 8.11M,
                InspectionYear=2019,
                MetalLossLength = 278.7m,
                AbsoluteDistance="",
                MinActualThickness = 13.14M,
                CorrosionRate= 0.3867M,
                //Width=199,

                Pipeline = new PipelineViewModel
                {
                    DesignPressure = 1440M,
                    YearBuild = 2016,
                    OutsideDiameter = 16M,
                    Length = 51700,
                    SMYS=65300M, MAOP=1440M
                    //NominalThickness = 0.437M,
                },
               
            };
        }
        [Fact]
        public void NomThicknessTest()
        {
            var expected = 14.30M;
            var actual = SectionViewModel.RemainingLifeCalc.NominalThickness;
            Assert.Equal(expected,actual,1);
        }

       


        [Fact]
        public void CalculationMTest()
        {
            var expected = 3.42M;
            var actual = SectionViewModel.RemainingLifeCalc.CalculationM;
            Assert.Equal(expected, actual, 2);
        }

        [Fact]
        public void CalculationZTest()
        {
            var expected = 13.37M;
            var actual = SectionViewModel.RemainingLifeCalc.CalculationZ;
            Assert.Equal(expected,actual,2);
        }

        [Fact]
        public void CorrRateTest()
        {
            var expected = 0.3867M;
            var actual = SectionViewModel.CorrosionRate;
            Assert.Equal(expected, actual, 4);
        }
        
        [Fact]
        public void MaxDepthOfCorrAreaTest()
        {
            var expected = 1.16M;
            var actual = SectionViewModel.RemainingLifeCalc.MaxDepthOfCorrArea;
            Assert.Equal(expected,actual,2);
        }


        //[Fact]
        //public void MaxPofTest()
        //{
        //    var expected = 2M;
        //    var actual = RbiAssesment.MaxPof;
        //    Assert.Equal(expected,actual.Item2);
        //}


        
        [Fact]
        public void PredictionMaxDepthOfCorrAreaTest()
        {
            var expected = 11.21M;
            var actual = SectionViewModel.RemainingLifeCalc.PredictionMaxDepthOfCorrArea;
            Assert.Equal(expected, actual, 2);
        }
        [Fact]
        public void PredictionCorrosionLengthTest()
        {
            var expected = 278.70M;
            var actual = SectionViewModel.RemainingLifeCalc.PredictionCorrosionLength;
            Assert.Equal(expected, actual, 2);
        }

        [Fact]
        public void PredictionDTTest()
        {
            var expected = 0.7842M;
            var actual = SectionViewModel.RemainingLifeCalc.PredictionDT;
            Assert.Equal(expected, actual, 4);
        }

        [Fact]
        public void PredictionZTest()
        {
            var expected = 13.365M;
            var actual = SectionViewModel.RemainingLifeCalc.PredictionZ;
            Assert.Equal(expected, actual, 3);
        }

        [Fact]
        public void PredictionMTest()
        {
            var expected = 3.419M;
            var actual = SectionViewModel.RemainingLifeCalc.PredictionM;
            Assert.Equal(expected, actual, 3);
        }


        [Fact]
        public void PredictionSfBarTest()
        {
            var expected = 2789.847M;
            var actual = SectionViewModel.RemainingLifeCalc.PredictionSfBar;
            Assert.Equal(expected, actual, 3);
        }

        [Fact]
        public void PredictionPfBarTest()
        {
            var expected = 196.335M;
            var actual = SectionViewModel.RemainingLifeCalc.PredictionPfBar;
            Assert.Equal(expected, actual, 3);
        }


        [Fact]
        public void PredictionPsBarTest()
        {
            var expected = 141.24855M;
            var actual = SectionViewModel.RemainingLifeCalc.PredictionPsBar;
            Assert.Equal(expected, actual, 5);
        }

       
        [Fact]
        public void PredictionErfTest()
        {
            var expected = 0.703M;
            var actual = SectionViewModel.RemainingLifeCalc.PredictionErf;
            Assert.Equal(expected, actual, 3);
        }
        [Fact]
        public void SafetyFactorTest()
        {
            var expected = 1.39M;
            var actual = SectionViewModel.SafetyFactor;
            Assert.Equal(expected, actual, 3);
        }

    }
}
