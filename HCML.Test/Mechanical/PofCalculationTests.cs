using System;
using System.ComponentModel;
using System.Globalization;
using HCML.Mechanical.Constant;
using HCML.Mechanical.Constants;
using HCML.Mechanical.ViewModels;

namespace HCML.Tests.Mechanical
{
    public class PofCalculationTests
    {
        public static readonly MechanicalComponentViewModel ComponentViewModel
            = new MechanicalComponentViewModel()
            {
                // InternalThinning = true,
                // ExternalThinning = false,
                // Cracking = false,
                // MechanicalFatique = true,
                //
                // Internal_Thinning_CRMethod = CrMethodType.Estimated,
                // Internal_Thinning_MeasuredThickness = 0.687M,
                // Internal_Thinning_CalculatedCR = 2M,
                // FurnishedThickness = 0.67M,
                // StartDate = DateTime.Parse("2017-May-6"),
                // RBIDate = DateTime.Parse("2019-Dec-01"),
                // Internal_Thinning_LastInspectionDate = DateTime.Parse("2019-Apr-11"),
                // Internal_Thinning_NoOfInspection = 1,
                // Internal_Thinning_InspectionEffectiveness = "C",
                // Internal_Thinning_Mechanism="Erosion",
                //
                // MaterialSpec = "Alloy825",
                // Insulation = true,
                // Cladding = false,
                // PWHT = false,
                // MinimumThickness = 0.50M,
                // OperatingTemperature=213,
                // ClContent=1,
                //
                // External_Thinning_CRMethod = CrMethodType.Calculated,
                // External_Thinning_MeasuredExternalCR = 0M,
                // External_Thinning_EstimatedExternalCR = 0M,
                // External_Thinning_ClimateFactor = 1.5M,
                // External_Thinning_InsulationCondition = "Good",
                // External_Thinning_PaintingCondition = "No corrosion visible, no paint breakdown",
                // External_Thinning_NoofInspection = 1,
                // External_Thinning_InspectionEffectiveness = "C"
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
                HMB = "9000",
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
                HSE_COF_FluidCategory_Flammability =
                    HseCofFluidFlamabilityCategories.HydrogenMethaneEthanePropaneHydrogenSulphide,
                HSE_COF_FluidCategory_Toxicity = HseCofFluidToxicities.Gasoline,
                DailyProductionLost = 660000M,
                RepairCost = 700M,
                InventoryMass = 662.4M,
                FluidHmbData = new FluidHMBDataViewModel()
                {
                    StreamDesc = "Sales Gas at Inlet to D-9001", 
                    Temperature = 69M, 
                    Pressure = 737,
                    MassFlow = 233310M, 
                    MW = 19.31M, 
                    MassDensity = 2.97M, 
                    PCO2 = 36M, 
                    PH2S = 0M,
                    H2S = 0.0015M, 
                    CO2 = 4.8462M, H2O = 0.0113M, RepFluid = "C1", Phase = "Gas", 
                    StreamNo = "9000"
                }
                ,Internal_Thinning_Min_InspectionEffectiveness = "B", Internal_Thinning_Min_NoOfInspection = 1
                ,External_Thinning_Min_InspectionEffectiveness = "E", External_Thinning_Min_NoOfInspection = 0
                ,Cracking_Min_InspectionEffectiveness = "E", Cracking_Min_NoOfInspection = 0
                
            };

        public PofCalculationTests()
        {
        }
    }
}