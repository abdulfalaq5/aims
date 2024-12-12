using System;
using System.Linq;
using HCML.Mechanical.Calculator;
using HCML.Mechanical.Constant;
using HCML.Mechanical.Constants;
using HCML.Mechanical.ViewModels;
using Xunit;

namespace HCML.Tests.Mechanical
{
    public class CalculateCofTests
    {
        private MechanicalComponentViewModel ComponentViewModel;
        private CalculateCof HseCof;

        public CalculateCofTests()
        {
            ComponentViewModel =  PofCalculationTests.ComponentViewModel;
        }

        private void ResetViewModel()
        {

            ComponentViewModel = new MechanicalComponentViewModel()
            {

                InternalThinning = true,
                ExternalThinning = true,
                Cracking = true,
                MechanicalFatique =false,
                OperatingTemperature=45,

                MaterialSpec = MaterialSpec.CS,
                Insulation = false,
                Cladding = false,
                PWHT = false,
                Weld = WeldType.Seamless,
                StartDate = DateTime.Parse("06/05/2017"),
                PlanDate = DateTime.Parse("06/05/2037"),
                RBIDate = DateTime.Parse("01/2/2020"),
                ComponentCategory = ComponentCategories.Piping6Inch,
                HMB = "VH02",
                FluidName = "VENT",
                FluidHmbData = new FluidHMBDataViewModel()
                {
                    StreamDesc = "Wellhead Fluid to Choke Valve", Temperature = 210.09M, Pressure = 5703,
                    MassFlow = 120926.23M, MW = 25.24M, MassDensity = 20.05M, PCO2 = 367.5M, PH2S = 0M,
                    
                    H2S = 0.4327M, CO2 = 6.2501M, H2O = 0.0113M, RepFluid = "C1", Phase = "Gas", StreamNo = "0501"
                },

                
                Cracking_InspectionEffectiveness = "E", Cracking_NoofInspection = 0, Diameter = 6.6251968M, Length=50M,
                PipeSupportQuality = "Good", ComponentType = MechanicalComponentType.PIPE,

                DailyProductionLost = 0,RepairCost = 120,
                HSE_COF_FluidCategory_Toxicity= HseCofFluidToxicities.HydrogenSulphide,
                HSE_COF_FluidCategory_Flammability = HseCofFluidFlamabilityCategories.HydrogenMethaneEthanePropaneHydrogenSulphide,
                
            };
            ComponentViewModel.HcFluidProperty = HcFluidPropertiesTable.Properties.FirstOrDefault(d => d.Component ==ComponentViewModel.FluidHmbData.RepFluid);
            //ComponentViewModel = PofCalculationTests.ComponentViewModel;

            HseCof = new CalculateCof(ComponentViewModel);
        }
        [Fact]
        public void TotalHseCofTest()
        {
            decimal expected = 33333.33M;
            ResetViewModel();

            decimal actual = HseCof.TotalHseCof;

            Assert.Equal(expected,actual,2);
        }
        [Fact]
        public void ComponentMassTest()
        {
            decimal expected = 2298.244M;
            ResetViewModel();

            decimal actual = HseCof.ComponentMass;
            Assert.Equal(expected,actual,2);
        }

        [Fact]
        public void EnvironmentPotentialTest()
        {
            string expected = "Low";
            ResetViewModel();
            string actual = HseCof.EnvironmentPotential;
            Assert.Equal(expected,actual);
        }

        [Fact]
        public void EnvironmentReleaseQuantityScoreTest()
        {
            decimal expected = 3M;
            ResetViewModel();
            decimal actual = HseCof.EnvironmentReleaseQuantityScore;
            Assert.Equal(expected,actual);
        }

        [Fact]
        public void EnvironmentCofTest()
        {
            decimal expected = 5000M;
            ResetViewModel();
            
            decimal actual = HseCof.EnvironmentCof;
            Assert.Equal(expected,actual);
        }
        [Fact]
        public void TotalCofTest()
        {
            //decimal expected = 1421560M;
            decimal expected = 1355393M;

            ResetViewModel();

            decimal actual = HseCof.TotalCof;

            Assert.Equal(expected,actual,0);
        }

        [Fact]
        public void EconomicCofTest()
        {
            decimal expected = 1321560M;
            ResetViewModel();

            decimal actual = HseCof.EconomicCof;

            Assert.Equal(expected, actual);
        }

        [Fact]
        public void InventoryMassTest()
        {
            decimal expected = 22377.6M;
            ResetViewModel();

            decimal actual = ComponentViewModel.InventoryMass;

            Assert.Equal(expected,actual);

        }
    }
}