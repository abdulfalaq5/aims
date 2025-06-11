using HCML.Mechanical.Calculator;
using HCML.Mechanical.Constants;
using HCML.Mechanical.ViewModels;
using System;
using System.Globalization;
using HCML.Mechanical.Constant;
using Xunit;

namespace HCML.Tests.Mechanical
{
    public class CalculatePofTests
    {
        private  MechanicalComponentViewModel ComponentViewModel;
        private  CalculatePof calculatePof;
        private RecommendationPofCalculation recommendation;
        public CalculatePofTests()
        {
            ComponentViewModel = PofCalculationTests.ComponentViewModel;

            calculatePof = new CalculatePof(ComponentViewModel);
        }

        private void ResetComponenetViewModel()
        {
            ComponentViewModel = new MechanicalComponentViewModel
            {
                FuncLoc = "H-ID-M-MBD-WHP-32-T1003",
                
                ComponentType = MechanicalComponentType.DRUM,
                ComponentCategory = ComponentCategories.PipingMoreThan16Inch,
                PID = "WHP-11018",
                // StartDate = DateTime.Parse("5/6/2017"),
                OperatingTemperature = 97M,
                OperatingPressure = 885,
                DesignTemperature = 130,
                DesignPressure = 1440,
                Insulation = false,
                Cladding = false,
                PWHT = false,
                Diameter = 18M,
                Length = 11.17M,
                MaterialSpec = MaterialSpec.CS,
                FurnishedThickness = 0.56M,
                CorrosionAllowance = 0.125M,
                Hardness = 200M,
                Weld = WeldType.Erw,
                FluidName = "SALES GAS",
                HMB= "9000",
                ClContent = 1M,
                pH = 6.5M,
                PipingServiceClass = 3,
                
                
                InternalThinning = true,
                ExternalThinning = true,
                Cracking = true,
                MechanicalFatique = false,                
                Internal_Thinning_Mechanism = "CO2 Corrosion",

                Internal_Thinning_CRMethod = CrMethodType.Calculated,
                Internal_Thinning_MeasuredThickness = 0.598M,
                Internal_Thinning_CalculatedCR = 9.57M,
                Internal_Thinning_LastInspectionDate = DateTime.Parse("2018-May-24"),
    Internal_Thinning_NoOfInspection = 1,
    Internal_Thinning_InspectionEffectiveness = "C",

    StartDate = DateTime.Parse("05/06/2017"),
    PlanDate = DateTime.Parse("05/06/2037"),
    RBIDate = DateTime.Parse("2/1/2020"),

                External_Thinning_PaintingCondition = "No corrosion visible, no paint breakdown",
                External_Thinning_ClimateFactor = 1.5M,

                External_Thinning_CRMethod = CrMethodType.Estimated,

                External_Thinning_InsulationCondition = "Good",
                External_Thinning_MeasuredExternalCR = 0M,
                External_Thinning_EstimatedExternalCR = 0M,
                External_Thinning_NoofInspection = 1,
                External_Thinning_InspectionEffectiveness = "A",

                Cracking_NoofInspection = 0,
                Cracking_InspectionEffectiveness = "E",
                
                PipeSupportQuality = "Good",
                HSE_COF_FluidCategory_Flammability = HseCofFluidFlamabilityCategories.HydrogenMethaneEthanePropaneHydrogenSulphide,
                HSE_COF_FluidCategory_Toxicity = HseCofFluidToxicities.Gasoline,
                DailyProductionLost = 660000M,
                RepairCost = 700M,
                InventoryMass = 662.4M

               
                
            };
            var ActiveInspection =
                 new MechanicalComponentInspectionViewModel() { CrackingInspectionEffectiveness="E", CrackingNoOfInspection=0,
                 ExternalThinningNoOfInspection=0, ExternalThinningInspectionEffectiveness="E",
                 InternalThinningNumberOfInspection=0, InternalThinningInspectionEffectiveness="E" };
            ComponentViewModel.SetActiveInspection(ActiveInspection);
            //calculatePof.TotalDFPlanDate
            calculatePof = new CalculatePof(ComponentViewModel);
            recommendation = new RecommendationPofCalculation(ComponentViewModel);

        }
        [Fact]
        public void RemainingLifeSinceRbiDateTest()
        {
            double expected = 13.06;
            ResetComponenetViewModel();

            double actual = calculatePof.RemainingLifeSinceRbiDate;

            Assert.Equal(expected,actual,2);
        }
        [Fact]
        public void TotalPofRbiDate(){
            decimal expected =0.00012M ;
            ResetComponenetViewModel();

            decimal actual = calculatePof.TotalPofRbiDate;

            Assert.Equal(expected,actual,5);
        }

        [Fact]
        public void TotalPofPlanDateTest(){
            decimal expected = 0.01766M;
            ResetComponenetViewModel();

            decimal actual = calculatePof.TotalPofPlanDate;

            Assert.Equal(expected,actual,5);
        }

        [Fact]
        public void TotalDFRbiDateTests()
        {
            decimal expected = 4.03358M;
            ResetComponenetViewModel();

            decimal actual = calculatePof.TotalDfRbiDate;

            Assert.Equal(expected, actual,4);

        }


        [Fact]
    public void TotalDFPlanDateTests()
        {
            decimal expected= 576.986M;
            ResetComponenetViewModel();
            Console.WriteLine(calculatePof.InternalThinningPofCalculation.ThinningType);
            decimal actual = calculatePof.TotalDfPlanDate;

            Assert.Equal(expected, actual,3);

        }

        [Fact]
        public void RecommendationCrackingPofDfTest()
        {
            decimal expected = 0M;
            ResetComponenetViewModel();

            decimal actual = recommendation.CrackingPof.TotalDfPlanDateVal;

            Assert.Equal(expected,actual);
        }
        [Fact]
        public void RecommendationInternalPofDfTest()
        {
            decimal expected = 1M;
            ResetComponenetViewModel();

            decimal actual = recommendation.InternalThinningPof.TotalDfPlanDateVal;

            Assert.Equal(expected, actual);
        }

        [Fact]
        public void RecommendationExternalPofDfTest()
        {
            decimal expected = 1M;
            ResetComponenetViewModel();

            decimal actual = recommendation.ExternalThinningPof.TotalDfPlanDateVal;

            Assert.Equal(expected, actual);
        }

        [Fact]
        public void RecommendationTotalDfPlanDateTest()
        {
            decimal expected = 6;
            ResetComponenetViewModel();

            decimal actual = recommendation.TotalDfPlanDateWithInspection;

            Assert.Equal(expected, actual);
        }

        [Fact]
        public void RecommendationTotalPofPlanDateTest()
        {
            decimal expected = 0.0001836M;
            ResetComponenetViewModel();

            decimal actual = recommendation.TotalPofPlanDate;

            Assert.Equal(expected, actual);
        }
    }
}