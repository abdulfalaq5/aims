using System;
using HCML.Mechanical.Calculator;
using HCML.Mechanical.Constant;
using HCML.Mechanical.Constants;
using HCML.Mechanical.ViewModels;
using Xunit;

namespace HCML.Tests.Mechanical
{
    public class CrackingPofCalculationTests{

        private MechanicalComponentViewModel ComponentViewModel;
        private readonly CrackingPofCalculation crackingCalculation;
        private readonly MechanicalFatiguePofCalculation mechanicalFatiquePofCalculation;
        private readonly RecommendationPofCalculation recommendationPofCalculation;

        public CrackingPofCalculationTests()
        {
            ComponentViewModel = PofCalculationTests.ComponentViewModel;
            this.crackingCalculation = new CrackingPofCalculation(ComponentViewModel);
            mechanicalFatiquePofCalculation = new MechanicalFatiguePofCalculation(ComponentViewModel);
            recommendationPofCalculation = new RecommendationPofCalculation(ComponentViewModel);
        }

        private void ResetViewModel()
        {

            ComponentViewModel = PofCalculationTests.ComponentViewModel;
            // new MechanicalComponentViewModel()
            // {
            //
            //     InternalThinning = true,
            //     ExternalThinning = false,
            //     Cracking = false,
            //     MechanicalFatique = true,
            //       OperatingTemperature=213,
            //
            //     MaterialSpec = MaterialSpec.Alloy825,
            //     Insulation = true,
            //     Cladding = false,
            //     PWHT = false,
            //     Weld = WeldType.Seamless,
            //     StartDate = DateTime.Parse("06/05/2017"),
            //     PlanDate = DateTime.Parse("06/05/2037"),
            //     RBIDate = DateTime.Parse("01/12/2019"),
            //
            //     Cracking_InspectionEffectiveness = "E", Cracking_NoofInspection = 0, Diameter = 4.5M,
            //     PipeSupportQuality = "Good", ComponentType = MechanicalComponentType.PIPE
            // };
            crackingCalculation.SetComponentViewModel( ComponentViewModel);
            mechanicalFatiquePofCalculation.SetComponentViewModel( ComponentViewModel);
        }

        [Fact]
        public void AgeSinceLastInspectionTest()
        {
            decimal expected = 0;

            decimal actual = crackingCalculation.AgeSinceLastInspection;

            Assert.Equal(expected,actual);
        }

        [Fact]
        public void ExternalCLSCCSusceptibilityTest()
        {
            string expected = "NONE";
            ResetViewModel();

            string actual =crackingCalculation.ExternalClsccSusceptibility;

            Assert.Equal(expected,actual);
        }

        [Fact]
        public void EnvironmentalSeverityTest()
        {
            string expected = "LOW";
            ResetViewModel();

            string actual = crackingCalculation.EnvironmentalSeverity;

            Assert.Equal(expected,actual);
        }
        [Fact]
        public void SscSusceptibilityTest()
        {
            string expected = "LOW";
            ResetViewModel();

            string actual = crackingCalculation.SscSusceptibility;

            Assert.Equal(expected,actual);
        }
        
        [Fact]
        public void DfSscTest()
        {
            decimal expected = 1M;
            ResetViewModel();

            decimal actual = crackingCalculation.DfSsc;

            Assert.Equal(expected,actual);
        }
        [Fact]
        public void DfHicSohicTest()
        {
            decimal expected = 1M;
            ResetViewModel();

            decimal actual = crackingCalculation.DfHicSohic;

            Assert.Equal(expected,actual);
        }
        [Fact]
        public void TotalDfPlanDateTest()
        {
            decimal expected = 26.98565M;
            ResetViewModel();

            decimal actual = crackingCalculation.TotalDfPlanDateVal;

            Assert.Equal(expected,actual,3);
        }
        [Fact]
        public void TotalDfRbiDateTest()
        {
            decimal expected = 3.03358M;
            ResetViewModel();

            decimal actual = crackingCalculation.TotalDfRbiDateVal;

            Assert.Equal(expected,actual,4);
        }

        [Fact]
        public void MechanicalFatiqueTotalDfFatiqueTest()
        {
            decimal expected = 0M;
            ResetViewModel();

            decimal actual = mechanicalFatiquePofCalculation.TotalDfFatiqueVal;

            Assert.Equal(expected,actual);
        }

        [Fact]
        public void TotalDfPlanDateWithInspectionValTest()
        {
            decimal expected = 26.985656M;
            ResetViewModel();
            decimal actual = crackingCalculation.TotalDfPlanDateWithInspectionVal;

            Assert.Equal(expected,actual,4);
        } 
            
        [Fact]
        public void RecommendationPofCalculationTotalDfPlanDateWithInspectionValTest()
        {
            decimal expected = 326.985657M;
            ResetViewModel();
            decimal actual = recommendationPofCalculation.TotalDfPlanDateWithInspection;

            Assert.Equal(expected,actual,4);
        } 
        [Fact]
        public void RecommendationPofCalculationTotalPofPlanDateWithInspectionTest()
        {
            decimal expected = 0.010005761M;
            ResetViewModel();
            decimal actual = recommendationPofCalculation.TotalPofPlanDate;

            Assert.Equal(expected,actual,5);
        } 
    }
}