using System;
using System.Linq;
using Aims.Application.Services;
using HCML.Mechanical.Calculator;
using HCML.Mechanical.Constant;
using HCML.Mechanical.Constants;
using HCML.Mechanical.ViewModels;
using Serilog;
using Xunit;

namespace HCML.Tests.Mechanical
{
    public class InspectionAssessmentCalcTests
    {
      
        private MechanicalComponentViewModel ComponentViewModel;
        private readonly InspectionAssessmentCalculation pofCalculation;

        public InspectionAssessmentCalcTests()
        {
            ComponentViewModel = PofCalculationTests.ComponentViewModel;
            ComponentViewModel.RiskResult = new MechanicalStaticCalculator(ComponentViewModel, 
                Log.ForContext<InspectionAssessmentCalcTests>()).GetResult();
            //ResetComponenetViewModel();
            pofCalculation = new InspectionAssessmentCalculation(ComponentViewModel);
        }
        
        [Fact]
        public void GradientPofTest()
        {
            decimal expected = 0.000000001M;

            decimal actual = pofCalculation.GradientPof;

            Assert.Equal(expected, actual);
        }

        [Fact]
        public void POFTargetDateTest()
        {
            DateTime expected =  DateTime.Parse("06/05/2037");

            DateTime actual = pofCalculation.PofTargetDate;

            Assert.Equal(expected,actual);
        }

        [Fact]
        public void MaxInspectionIntervalDateTest()
        {
            DateTime expected = DateTime.Parse("4/9/2024");

            DateTime actual = pofCalculation.MaxInspectionIntervalDate;
            
            Assert.Equal(expected,actual);
        }

        [Fact]
        public void TargetDateTest()
        {
            DateTime expected = DateTime.Parse("4/9/2024");

            DateTime actual = pofCalculation.TargetDate;
            
            Assert.Equal(expected,actual);
        }

        private void ResetComponenetViewModel()
        {
            ComponentViewModel = new MechanicalComponentViewModel
            {
                //StartDate = DateTime.Parse("2017-May-6"),
                //RBIDate = DateTime.Parse("2019-Dec-01"),
                //InternalThinning = true,
                //ExternalThinning = true,
                //Cracking = false,
                //MechanicalFatique = true,

                //Insulation = true,
                //Cladding = true,
                //PWHT = false,
                //MaterialSpec = "Alloy825",
                //FurnishedThickness = 0.53M,
                //MinimumThickness = 0.36M,

                //External_Thinning_CRMethod = CrMethodType.Estimated,
                //External_Thinning_ClimateFactor = 1.5M,
                //External_Thinning_InsulationCondition = "Good",
                //External_Thinning_PaintingCondition = "No corrosion visible, no paint breakdown",
                //External_Thinning_MeasuredExternalCR = 0M,
                //External_Thinning_EstimatedExternalCR = 2M,
                //External_Thinning_NoofInspection = 1,
                //External_Thinning_InspectionEffectiveness = "C"
                
                InternalThinning = true,
                ExternalThinning = false,
                Cracking = false,
                MechanicalFatique = true,

                Internal_Thinning_CRMethod = CrMethodType.Estimated,
                Internal_Thinning_MeasuredThickness = 0.687M,
                Internal_Thinning_CalculatedCR = 2M,
                FurnishedThickness = 0.674M,
                //StartDate = DateTime.Parse("2017-May-6"),
                //RBIDate = DateTime.Parse("2019-Dec-01"),

                StartDate = DateTime.Parse("06/05/2017"),
                PlanDate = DateTime.Parse("06/05/2037"),
                RBIDate = DateTime.Parse("01/02/2020"),

                Internal_Thinning_LastInspectionDate = DateTime.Parse("2019-Apr-11"),
                Internal_Thinning_NoOfInspection = 1,
                Internal_Thinning_InspectionEffectiveness = "C",
                Internal_Thinning_Mechanism = "Erosion",


                MaterialSpec = "Alloy825",
                Insulation = true,
                Cladding = false,
                PWHT = false,
                CorrosionAllowance = 0.125M,
                OperatingTemperature = 213,
                ClContent = 1,

                //External_Thinning_CRMethod = CrMethodType.Calculated,
                //External_Thinning_MeasuredExternalCR = 0M,
                //External_Thinning_EstimatedExternalCR = 0M,
                //External_Thinning_ClimateFactor = 1.5M,
                //External_Thinning_InsulationCondition = "Good",
                //External_Thinning_PaintingCondition = "No corrosion visible, no paint breakdown",
                //External_Thinning_NoofInspection = 1,
                //External_Thinning_InspectionEffectiveness = "C"

                //StartDate = DateTime.Parse("2017-May-6"),
                //RBIDate = DateTime.Parse("2019-Dec-01"),
                //InternalThinning = true,
                //ExternalThinning = true,
                //Cracking = false,
                //MechanicalFatique = true,

                //Insulation = true,
                //Cladding = false,
                //PWHT = false,
                //MaterialSpec = "Alloy825",
                //FurnishedThickness = 0.53M,
                //MinimumThickness = 0.36M,

                External_Thinning_CRMethod = CrMethodType.Estimated,
                External_Thinning_ClimateFactor = 1.5M,
                External_Thinning_InsulationCondition = "Good",
                External_Thinning_PaintingCondition = "No corrosion visible, no paint breakdown",
                External_Thinning_MeasuredExternalCR = 0M,
                External_Thinning_EstimatedExternalCR = 2M,
                External_Thinning_NoofInspection = 1,
                External_Thinning_InspectionEffectiveness = "C",

                Cracking_InspectionEffectiveness = "E",
                Cracking_NoofInspection = 0,
                Diameter = 4.5M,
                PipeSupportQuality = "Good",
                pH = 4.8M,
                Weld = WeldType.Seamless,

                ComponentType = MechanicalComponentType.PIPE,
                ComponentCategory = ComponentCategories.Piping4Inch,
                Hardness = 200M,
                HMB = "0501",
                FluidName = "WELL FLUID",
                FluidHmbData = new FluidHMBDataViewModel()
                {
                    StreamDesc = "Wellhead Fluid to Choke Valve",
                    Temperature = 210.09M,
                    Pressure = 5703,
                    MassFlow = 120926.23M,
                    MW = 25.24M,
                    MassDensity = 20.05M,
                    PCO2 = 367.5M,
                    PH2S = 23.95M,
                    H2S = 0.4327M,
                    CO2 = 6.2501M,
                    H2O = 3.8445M,
                    RepFluid = "C1-C2",
                    Phase = "Gas",
                    StreamNo = "0501"
                },



                DailyProductionLost = 660000,
                RepairCost = 1560,
                HSE_COF_FluidCategory_Toxicity = HseCofFluidToxicities.HydrogenSulphide,
                HSE_COF_FluidCategory_Flammability = HseCofFluidFlamabilityCategories.HydrogenMethaneEthanePropaneHydrogenSulphide
            };
            ComponentViewModel.HcFluidProperty = HcFluidPropertiesTable.Properties.FirstOrDefault(d => d.Component == ComponentViewModel.FluidHmbData.RepFluid);

            var ActiveInspection =
                 new MechanicalComponentInspectionViewModel()
                 {
                     CrackingInspectionEffectiveness = "E",
                     CrackingNoOfInspection = 0,
                     ExternalThinningNoOfInspection = 0,
                     ExternalThinningInspectionEffectiveness = "E",
                     InternalThinningNumberOfInspection = 0,
                     InternalThinningInspectionEffectiveness = "E"
                 };
            ComponentViewModel.SetActiveInspection(ActiveInspection);

        }
    }
}