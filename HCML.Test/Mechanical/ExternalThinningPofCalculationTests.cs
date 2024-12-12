using System;
using HCML.Mechanical.Calculator;
using HCML.Mechanical.Constant;
using HCML.Mechanical.Constants;
using HCML.Mechanical.ViewModels;
using Xunit;

namespace HCML.Tests.Mechanical
{
    public class ExternalThinningPofCalculationTests
    {
        private MechanicalComponentViewModel ComponentViewModel;
        private readonly ExternalThinningPofCalculation pofCalculation;

        public ExternalThinningPofCalculationTests()
        {
            ComponentViewModel = PofCalculationTests.ComponentViewModel;
            pofCalculation = new ExternalThinningPofCalculation(ComponentViewModel);
        }

        [Fact]
        public void TotalDfPlanDateTest()
        {
            //Arrange
            decimal expected = 1M;
            ResetComponenetViewModel();

            //Act
            decimal actual = pofCalculation.TotalDfPlanDateVal;

            //Assert
            Assert.Equal(expected, actual);
        }
        [Fact]
        public void TotalDfRbiDateTest()
        {
            decimal expected = 1M;
            ResetComponenetViewModel();

            decimal actual = pofCalculation.TotalDfRbiDateVal;

            Assert.Equal(expected, actual);

        }

        [Fact]
        public void ArtPlanDateTest()
        {
            //Arrange
            decimal expected = 0.08M;
            ResetComponenetViewModel();

            //Act
            decimal actual = Math.Round( pofCalculation.ArtPlanDateVal,2);

            //Assert
            Assert.Equal(expected, actual);

        }

        [Fact]
        public void ArtRbiDateTest()
        {
            //Arrange
            decimal expected = 0.01M;
            ResetComponenetViewModel();

            //Act
            decimal actual = Math.Round( pofCalculation.ArtRbiDateVal,2);

            //Assert
            Assert.Equal(expected, actual);

        }
        private void ResetComponenetViewModel()
        {
            ComponentViewModel = new MechanicalComponentViewModel
            {
                StartDate = DateTime.Parse("2017-May-6"),
                RBIDate = DateTime.Parse("2019-Dec-01"),
                InternalThinning = true,
                ExternalThinning = true,
                Cracking = false,
                MechanicalFatique = true,

                Insulation = true,
                Cladding = true,
                PWHT = false,
                MaterialSpec = "Alloy825",
                FurnishedThickness = 0.53M,
                CorrosionAllowance = 0.125M,

                External_Thinning_CRMethod = CrMethodType.Estimated,
                External_Thinning_ClimateFactor = 1.5M,
                External_Thinning_InsulationCondition = "Good",
                External_Thinning_PaintingCondition = "No corrosion visible, no paint breakdown",
                External_Thinning_MeasuredExternalCR = 0M,
                External_Thinning_EstimatedExternalCR = 2M,
                External_Thinning_NoofInspection = 1,
                External_Thinning_InspectionEffectiveness = "C"
            };
            pofCalculation.SetComponentViewModel(ComponentViewModel);

        }
        [Fact]
        public void ExternalCRUsedTest()
        {
            //Arrange
            decimal expected = 2M;
           ResetComponenetViewModel();

            //Act
            decimal actual = pofCalculation.ExternalCrUsed();

            //Assert
            Assert.Equal(expected, actual);
        }


    }
}