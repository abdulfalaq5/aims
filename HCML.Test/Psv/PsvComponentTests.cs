using System;
using HCML.Mechanical.Calculator;
using HCML.Mechanical.Constant;
using HCML.Mechanical.Constants;
using HCML.Mechanical.ViewModels;
using HCML.Proto;
using MathNet.Numerics.Distributions;
using Xunit;

namespace HCML.Tests.Psv
{
    public class PsvComponentCalculationTests
    {
        public static readonly PSVComponentViewModel ComponentViewModel = new
            PSVComponentViewModel()
        {
            SiteName = "BD",
            Area = "OF",
            FacilityName = "WHP",
            PSVNo = "PSV-005A",
            ProtectedEquipment = false,
            ProtectedEquipmentAssetID = "H-ID-M-MBD-WHP-57-2PFA010H",
            ConditionIfNoProtectionEquipmentIsAvailable = "None",
            PSVType = PsvTypes.Conventional,
            FailToOpen = "Moderate",
            Leak = "Moderate",
            SoftSeatDesign = false,
            PSVOverpressureCase = OverPressureDemandCase.Blockeddischarge,
            DischargeLocation = "Flare",
            InletSize=1.5M,
            OutletSize = 2M,
            RatedCapacity=71.1111M,
            TemperatureOp = 130,
            OperatingPressure = 1250,
            SetPressure = 1500,
            OperatingRatio = false,
            InstalledPipingVibration = true,
            PulsatingCyclicalService = false,
            HistoryOfExcessiveActuationService = false,
            HistoryOfChatter = false,
            InstallationDate = DateTime.Parse("May/06/2017"),
            TestingDate = DateTime.Parse("Aug/01/2019"),
            RbiDate = DateTime.Parse("Feb/01/2020"),
            PlanDate = DateTime.Parse("May/06/2037"),
            TestType = "Bench Test",
            InspectionEffectiveness = "Usually effective",
            PressureTestResults = PressureTestResultsType.Pass,
            Overpressure = 1512,
            LeakTestResults = LeakTestResult.NoLeak,
            Overhauled = false,
            //POFTarget = 0.1M
        };

        public static readonly MechanicalComponentViewModel mechanicalComponentViewModel = new MechanicalComponentViewModel { };
    }

    public class PsvComponentTests
    {
        //private CalculateCof HseCof;
        private PSVComponentViewModel ComponentViewModel;
        private MechanicalComponentViewModel MechanicalComponentViewModel;

        public PsvComponentTests()
        {
            ComponentViewModel = PsvComponentCalculationTests.ComponentViewModel;
            MechanicalComponentViewModel = PsvComponentCalculationTests.mechanicalComponentViewModel;
            ComponentViewModel.SetCalculation(new PsvCalculation(ComponentViewModel, null));
        }

        [Fact]
        public void AgeTest()
        {
            decimal expected = 0.50411M;

            decimal actual = ComponentViewModel.Calculation.Age;

            Assert.Equal(expected, Math.Round(actual, 5));
        }

        [Fact]
        public void AgeatPlanDateTest()
        {
            decimal expected = 17.77534M;

            decimal actual = ComponentViewModel.Calculation.AgeAtPlanDate;

            Assert.Equal(expected, Math.Round(actual, 5));
        }

        [Fact]
        public void PofodTest()
        {
            decimal expected = 23.9M;

            decimal actual = ComponentViewModel.Calculation.Pofod;

            Assert.Equal(expected, actual);
        }

        [Fact]
        public void PolTest()
        {
            decimal expected = 15.5M;

            decimal actual = ComponentViewModel.Calculation.Pol;

            Assert.Equal(expected, actual);
        }

        [Fact]
        public void PofodClosedSystemFactorTest()
        {
            decimal expected = 0.75M;

            decimal actual = ComponentViewModel.Calculation.PofodClosedSystemFactor;

            Assert.Equal(expected, actual);

        }

        [Fact]
        public void POLSetPressureFactorTest()
        {
            decimal expected = 0.92593M;

            decimal actual = ComponentViewModel.Calculation.POLSetPressureFactor;

            Assert.Equal(expected, Math.Round(actual, 5));
        }

        [Fact]
        public void POFODnTest()
        {
            decimal expected = 17.925M;

            decimal actual = ComponentViewModel.Calculation.POFODnModified;

            Assert.Equal(expected, Math.Round(actual, 3));
        }

        [Fact]
        public void POLnTest()
        {
            decimal expected = 12.4M;

            decimal actual = ComponentViewModel.Calculation.POLnModified;

            Assert.Equal(expected, Math.Round(actual, 1));

        }

        [Fact]
        public void POFODnUpdateTest()
        {
            decimal expected = 12.06356M;
            decimal actual = ComponentViewModel.Calculation.POFODnUpdate;
            Assert.Equal(expected, Math.Round(actual, 5));
        }

        [Fact]
        public void POFODnUpdateAtPlanDateTest()
        {
            decimal expected = 20.95806M;
            decimal actual = ComponentViewModel.Calculation.POFODnUpdateAtPlanDate;
            Assert.Equal(expected, Math.Round(actual, 5));
        }

        [Fact]
        public void POLnUpdateTest()
        {
            decimal expected = 10.03826M;
            decimal actual = ComponentViewModel.Calculation.POLnUpdate;
            Assert.Equal(expected, Math.Round(actual, 5));
        }

        [Fact]
        public void POLnUpdateAtPlanDateTest()
        {
            decimal expected = 18.53725M;
            decimal actual = ComponentViewModel.Calculation.POLnUpdateAtPlanDate;
            Assert.Equal(expected, Math.Round(actual, 5));
        }

        [Fact]
        public void PRDProbabilityOfFailurePriorTest()
        {
            decimal expected = 0.00161M;
            decimal actual = ComponentViewModel.Calculation.PRDProbabilityOfFailurePrior;
            Assert.Equal(expected, Math.Round(actual, 5));
        }

        [Fact]
        public void PRDProbabilityOfFailurePiorAtPlanDateTest()
        {
            decimal expected = 0.62657M;
            decimal actual = ComponentViewModel.Calculation.PRDProbabilityOfFailurePriorAtPlanDate;
            Assert.Equal(expected, Math.Round(actual, 5));
        }

        [Fact]
        public void WeibullDist()
        {
            var expected = 0.00161;
            var actual = Weibull.CDF(1.8, 17.925, 0.50411);

            Assert.Equal(expected, Math.Round(actual, 5));
        }

        [Fact]
        public void ConfidenceFactorofPOFODTest()
        {
            var expected = 0.7M;
            var actual = ComponentViewModel.Calculation.ConfidenceFactorCFofPOFOD;
            Assert.Equal(expected, actual);
        }

        [Fact]
        public void PRDProbabilityofFailureConditionalTest()
        {
            var expected = 0.29952M;
            var actual = ComponentViewModel.Calculation.PRDProbabilityofFailureConditional;
            Assert.Equal(expected, Math.Round(actual, 5));
        }

        [Fact]
        public void PRDProbabilityofFailureConditionalatPlanDateTest()
        {
            var expected = 0.11203M;
            var actual = ComponentViewModel.Calculation.PRDProbabilityofFailureConditionalatPlanDate;
            Assert.Equal(expected, Math.Round(actual, 5));
        }

        [Fact]
        public void PRDProbabilityofFailureWeightedTest()
        {
            var expected = 0.00329M;
            var actual = ComponentViewModel.Calculation.PRDProbabilityofFailureWeighted;
            Assert.Equal(expected, Math.Round(actual, 5));
        }

        [Fact]
        public void PRDProbabilityofFailureWeightedAtPlanDateTest()
        {
            var expected = 0.52452M;
            var actual = ComponentViewModel.Calculation.PRDProbabilityofFailureWeightedAtPlanDate;
            Assert.Equal(expected, Math.Round(actual, 5));
        }

        [Fact]
        public void PRDPOFODTest()
        {
            var expected = 0.00329M;
            var actual = ComponentViewModel.Calculation.PRDPOFOD;
            Assert.Equal(expected, Math.Round(actual, 5));
        }

        [Fact]
        public void PRDPOFODatPlanDateTest()
        {
            var expected = 0.52452M;
            var actual = ComponentViewModel.Calculation.PRDPOFODatPlanDate;
            Assert.Equal(expected, Math.Round(actual, 5));
        }

        [Fact]
        public void POFODwithOverpressureFactorTest()
        {
            var expected = 0.00329M;
            var actual = ComponentViewModel.Calculation.POFODwithOverpressureFactor;
            Assert.Equal(expected, Math.Round(actual, 5));
        }

        [Fact]
        public void POFODwithOverpressureFactoratPlanDateTest()
        {
            var expected = 0.52452M;
            var actual = ComponentViewModel.Calculation.POFODwithOverpressureFactoratPlanDate;
            Assert.Equal(expected, Math.Round(actual, 5));
        }

        [Fact]
        public void ProtectedEquipmentPOFTest()
        {
            var expected = 0.0000306M;
            var actual = ComponentViewModel.Calculation.ProtectedEquipmentPOF;
            Assert.Equal(expected, Math.Round(actual, 7));
        }

        [Fact]
        public void ProtectedEquipmentPOFatOverpressureTest()
        {
            var expected = 0.0003147M;
            var actual = ComponentViewModel.Calculation.ProtectedEquipmentPOFatOverpressure;
            Assert.Equal(expected, Math.Round(actual, 7));
        }

        [Fact]
        public void EventFrequencyTest()
        {
            var expected = 0.1M;
            var actual = ComponentViewModel.Calculation.EventFrequency;
            Assert.Equal(expected, actual);
        }

        [Fact]
        public void DemandRateReductionFactorTest()
        {
            var expected = 1M;
            var actual = ComponentViewModel.Calculation.DemandRateReductionFactor;
            Assert.Equal(expected, actual);
        }

        [Fact]
        public void DemandRateTest()
        {
            var expected = 0.1M;
            var actual = ComponentViewModel.Calculation.DemandRate;
            Assert.Equal(expected, actual);
        }

        [Fact]
        public void TotalPOFODTest()
        {
            var expected = 0.00000010353M;
            var actual = ComponentViewModel.Calculation.POFODatRBIDate;
            Assert.Equal(expected, actual, 8);
        }

        [Fact]
        public void POFODRatingTest()
        {
            var expected = 1M;
            var actual = ComponentViewModel.Calculation.POFODRating;
            Assert.Equal(expected, actual);
        }

        [Fact]
        public void TotalPOFODatPlanDateTest()
        {
            var expected = 0.0000165M;
            var actual = ComponentViewModel.Calculation.TotalPofoDatPlanDate;
            Assert.Equal(expected, actual, 7);
        }

        [Fact]
        public void POFODRatingatPlanDateTest()
        {
            var expected = 1M;
            var actual = ComponentViewModel.Calculation.PofodRatingatPlanDate;
            Assert.Equal(expected, actual);
        }

        [Fact]
        public void PRDProbabilityofLeakPriorTest()
        {
            var expected = 0.005933M;
            var actual = ComponentViewModel.Calculation.PrdProbabilityofLeakPrior;
            Assert.Equal(expected, actual, 6);
        }

        [Fact]
        public void ConfidenceFactorCFofPOFODPOLTest()
        {
            var expected = 0.7M;
            var actual = ComponentViewModel.Calculation.ConfidenceFactorCFofPOFODPOL;
            Assert.Equal(expected, actual);
        }

        [Fact]
        public void PRDProbabilityofLeakConditionalTest()
        {
            var expected = 0.29822M;
            var actual = ComponentViewModel.Calculation.PRDProbabilityofLeakConditional;
            Assert.Equal(expected, actual, 5);
        }

        [Fact]
        public void PRDProbabilityofLeakWeightedTest()
        {
            var expected = 0.00831M;
            var actual = ComponentViewModel.Calculation.PrdProbabilityOfLeakWeighted;
            Assert.Equal(expected, actual, 5);
        }

        [Fact]
        public void PRDPOLTest()
        {
            var expected = 0.007694M;
            var actual = ComponentViewModel.Calculation.PRDPOLatRBIDate;
            Assert.Equal(expected, actual, 6);
        }

        [Fact]
        public void POLRatingTest()
        {
            var expected = 3M;
            var actual = ComponentViewModel.Calculation.POLRating;
            Assert.Equal(expected, actual);
        }

        [Fact]
        public void PRDProbabilityofLeakPrioratPlanDateTest()
        {
            var expected = 0.831233M;
            var actual = ComponentViewModel.Calculation.PRDProbabilityofLeakPrioratPlanDate;
            Assert.Equal(expected, actual, 6);
        }

        [Fact]
        public void ProbabilitythatPRDwillbenoleakatbenchtestatPlanDateTest()
        {
            var expected = 0.168767M;
            var actual = ComponentViewModel.Calculation.ProbabilitythatPRDwillbenoleakatbenchtestatPlanDate;
            Assert.Equal(expected, actual, 6);
        }

        [Fact]
        public void ConfidenceFactorCFofPOFODatPlanDateTest()
        {
            var expected = 0.7M;
            var actual = ComponentViewModel.Calculation.ConfidenceFactorCFofPOFODatPlanDate;
            Assert.Equal(expected, actual);
        }

        [Fact]
        public void PRDProbabilityofLeakConditionalatPlanDateTest()
        {
            decimal expected = 0.05063M;
            decimal actual = ComponentViewModel.Calculation.PRDProbabilityofLeakConditionalatPlanDate;
            Assert.Equal(expected, actual, 5);
        }

        [Fact]
        public void PrdProbabilityOfLeakWeightedatPlanDateTest()
        {
            decimal expected = 0.607435M;
            decimal actual = ComponentViewModel.Calculation.PrdProbabilityOfLeakWeightedatPlanDate;
            Assert.Equal(expected, actual, 6);
        }

        [Fact]
        public void PRDPolatPlanDateTest()
        {

            decimal expected = 0.56244M;
            decimal actual = ComponentViewModel.Calculation.POLatPlanDate;
            Assert.Equal(expected, actual, 5);

        }

        [Fact]
        public void TotalPOFatRbiDateTest()
        {
            decimal expected = 0.007694M;
            decimal actual = ComponentViewModel.Calculation.TotalPOFatRbiDate;
            Assert.Equal(expected, actual, 6);
        }


        [Fact]
        public void TotalPOFRatingatRbiDateTest()
        {
            decimal expected = 3;
            decimal actual = ComponentViewModel.Calculation.TotalPOFRatingatRbiDate;
            Assert.Equal(expected, actual);
        }

        [Fact]
        public void TotalPOFatPlanDateTest()
        {
            decimal expected = 0.562456M;
            decimal actual = ComponentViewModel.Calculation.TotalPOFatPlanDate;
            Assert.Equal(expected, actual, 6);
        }

        [Fact]
        public void TotalPOLRatingatPlanDateTest()
        {
            decimal expected = 5;
            decimal actual = ComponentViewModel.Calculation.TotalPOLRatingatPlanDate;
            Assert.Equal(expected, actual);
        }

        [Fact]
        public void TotalRiskCategoryatPlanDateTest()
        {
            var expected = RiskRanking.High.Rank;
            var actual = ComponentViewModel.Calculation.TotalRiskCategoryatPlanDate;
            Assert.Equal(expected, actual);
        }

        [Fact]
        public void TotalRiskCategoryatRBIDateTest()
        {
            var expected = RiskRanking.Medium.Rank;
            var actual = ComponentViewModel.Calculation.TotalRiskCategoryatRBIDate;
            Assert.Equal(expected, actual);
        }

        [Fact]
        public void TotalCofRatingTest()
        {
            string expected = "D";
            string actual = ComponentViewModel.Calculation.COFODRating;
            Assert.Equal(expected, actual);
        }

        [Fact]
        public void TargetDateTest()
        {
            DateTime expected = DateTime.Parse("2022/12/15");
            DateTime actual = ComponentViewModel.Calculation.TargetDate;

            Assert.Equal(expected.ToString("MM/dd/yyyy"), actual.ToString("MM/dd/yyyy"));
        }

        [Fact]
        public void TargetDatePOFODTest()
        {
            DateTime expected = DateTime.Parse("2024/07/30");
            DateTime actual = ComponentViewModel.Calculation.TargetDatePOFOD;

            Assert.Equal(expected.ToString("MM/dd/yyyy"), actual.ToString("MM/dd/yyyy"));
        }

        [Fact]
        public void TargetDatePOLTest()
        {
            DateTime expected = DateTime.Parse("2024/07/30");
            DateTime actual = ComponentViewModel.Calculation.TargetDatePOL;

            Assert.Equal(expected.ToString("MM/dd/yyyy"), actual.ToString("MM/dd/yyyy"));
        }

        [Fact]
        public void TotalCOFTest()
        {
            decimal expected = 10000M;
            decimal actual = ComponentViewModel.Calculation.COFOD;
            Assert.Equal(expected, actual);
        }


    }
}