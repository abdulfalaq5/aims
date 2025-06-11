using System;
using HCML.Mechanical.Calculator;
using HCML.Mechanical.ViewModels;
using Xunit;

namespace HCML.Tests.Mechanical
{
    public class InternalThinningPofCalculationTests
    {
        private readonly MechanicalComponentViewModel ComponentViewModel;

        public InternalThinningPofCalculationTests()
        {
            ComponentViewModel = PofCalculationTests.ComponentViewModel;
        }

        [Fact]
        public void ArtRbiDateTest()
        {
            InternalThinningPofCalculation calculation =
                new InternalThinningPofCalculation(ComponentViewModel);
            calculation.SetComponentViewModel( ComponentViewModel);
            decimal expectedmin = 0.0468M, expectedmax = 0.0469M;

            decimal actual = calculation.ArtRbiDateVal;

            Assert.InRange(actual, expectedmin, expectedmax);
        }

        [Fact]
        public void ArtPlanDateTest()
        {
            InternalThinningPofCalculation calculation = new InternalThinningPofCalculation(ComponentViewModel);
            calculation.SetComponentViewModel( ComponentViewModel);
            decimal expectedmin = 0.341780M, expectedmax = 0.341786M;

            decimal actual = calculation.ArtPlanDateVal;

            Assert.InRange(actual, expectedmin, expectedmax);
        }

        [Fact]
        public void TotalDfRbiDateTest()
        {
            InternalThinningPofCalculation calculation = new InternalThinningPofCalculation(ComponentViewModel);
            calculation.SetComponentViewModel(ComponentViewModel);
            decimal expected = 1M;

            decimal actual = calculation.TotalDfRbiDateVal;

            Assert.Equal(expected, actual);
            Console.WriteLine($"Expected {expected}, Actual {actual}");
        }

        [Fact]
        public void TotalDfPlanDateTest()
        {
            InternalThinningPofCalculation calculation = new InternalThinningPofCalculation(ComponentViewModel);
            calculation.SetComponentViewModel(ComponentViewModel);
            decimal expected = 550M;

            decimal actual = calculation.TotalDfPlanDateVal;

            Assert.Equal(expected, actual);
            Console.WriteLine($"Expected {expected}, Actual {actual}");
        }
    }
}