using HCML.Mechanical.Constant;
using HCML.Mechanical.Models;
using HCML.Pipeline.Models;
using HCML.Structure.Constants;
using HCML.Structure.Models;
using HCML.Structure.ViewModels;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Aims.DataPersistence.EntityTypeConfigs
{
    public class PsvComponentConfiguration : IEntityTypeConfiguration<PSVComponent>
    {
        public void Configure(EntityTypeBuilder<PSVComponent> builder)
        {
            builder.HasData(new PSVComponent
            {
                SiteName = "BD", Area = "OF", FacilityName = "WHP", PSVNo = "PSV-005A", ProtectedEquipment = false,
                ProtectedEquipmentAssetID = "askd92", ConditionIfNoProtectionEquipmentIsAvailable = "None",
                PSVType = PsvTypes.Conventional,
                FailToOpen = "Moderate", Leak = "Moderate", SoftSeatDesign = false,
                PSVOverpressureCase = OverPressureDemandCase.Blockeddischarge,
                DischargeLocation = "Flare",
                TemperatureOp = 72M, OperatingPressure = 1250M, SetPressure = 1500M, OperatingRatio = false,
                InstalledPipingVibration = true,
                PulsatingCyclicalService = false, HistoryOfExcessiveActuationService = false, HistoryOfChatter = false,
                InstallationDate = DateTime.Parse("05/06/2017"), TestingDate = DateTime.Parse("08/01/2019"),
                RbiDate = DateTime.Parse("02/01/2020"),
                PlanDate = DateTime.Parse("05/06/2037"), TestType = "Branch Test",
                InspectionEffectiveness = "Usually effective",
                PressureTestResults = PressureTestResultsType.Pass, Overpressure = 1512M, LeakTestResults = "No Leak",
                Overhauled = false, POFTarget = 0.1M,
                PSVComponentID=1, AreaID=1
            });
        }
    }
    public class FluidHmbDataConfiguration : IEntityTypeConfiguration<FluidHMBData>
    {
        public void Configure(EntityTypeBuilder<FluidHMBData> builder)
        {
            //throw new NotImplementedException();
            builder.HasData(new
            {
                AreaId=1,
                StreamDesc = "Wellhead Fluid to Choke Valve",
                Temperature = 210.09M,
                Pressure = 5703M,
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
                StreamNo = "0501",
                ID=1
            });
        }
    }
    public class PlatformInspectDataConfiguration : IEntityTypeConfiguration<InspectionData>
    {
        public void Configure(EntityTypeBuilder<InspectionData> builder)
        {
     builder.HasData(new { InspectionDataID = 1, IsActive=true, NumOfCrack=0, NumOfMechanicalDamage=0, NumOfFloodedMembers=0, PlatformId = 1, InspectionLevel = InspectionLevels.API_RP_2_SIM_L2, InspectionYear = 2019 });
        }
    }
    public class PipelineDataConfiguration : IEntityTypeConfiguration<Pipeline>
    {
        public void Configure(EntityTypeBuilder< Pipeline> builder)
        {
            builder.HasData(new Pipeline {
                PipelineId=1, AreaID=1,PipelineName= "16'' Gas Pipeline from BD WHP to GMS", ServiceName="Gas",DesignCode= "ASME B31.8",
                Length=51819M, DesignLife=20,YearBuild=2016,MaterialGrade="API 5L Gr X65", OutsideDiameter=16M, DesignPressure=1440M, 
                DesignTemperature=150M, MAOP=1440M
                //, DesignFactor=0.72M
                });
        }
    }
    public class PlatformDataConfiguration : IEntityTypeConfiguration<Platform>
    {
        public void Configure(EntityTypeBuilder<Platform> builder)
        {
            builder.HasData(new Platform { 
                PlatformId=1,
                Name="WHP", FuncLoc="H-ID-M-BD-WHP", PlatformType = PlatformTypes.JacketPlatform, PlatformFunction = PlatformFunctions.WellPlatforms,
                YearBuild = 2014, AreaId=1, Coordinate = "113	°	16	'	36.397	''	East 7	°	22	'	20.087	''	North", DesignLife=20,
                YearRequalification=0, ServiceLifeExtension=0, BracingCombination = BracingCombinations.XBracing, LowestDeckElevation=31.33M,
                NoOfLegs=4, NoPiles=4, GroutedPiles  = GroutePileTypes.NotGrouted, GasLift=0M, OilProduction=0M, NextRequalification=0,
                NumOfPeopleOnBoard=0,ReplacementPeriod=0,ScourDepth=0M,
                GasProduction =60M, SubStructreWeight=4153.42M, TopsideWeight=1559.56M, EquipmentWeight = 0M, PileWeight=0M,
                ServiceLife = 0, SpillPeriod=0M,
                TotalProduction=0M, TotalFacility=0,
                
                
            });
        }
    }
    public class MechanicalConfiguration : IEntityTypeConfiguration<MechanicalComponent>
    {
        public void Configure(EntityTypeBuilder<MechanicalComponent> builder)
        {
            builder.HasData(
               new MechanicalComponent
               {
                   AreaID = 1,
                   StaticComponentID = 1,
                   InternalThinning = true,
                   ExternalThinning = false,
                   Cracking = false,
                   MechanicalFatique = true,
                   PID= "WHP-11005",
                   //Identifier= $"{SiteName}-{Area}-{FacilityName}-{SystemID}-{CC}-{PipingTagNo}",
                   PipingTagNo = "4-PG-A-019-HPS30-P",
                   SiteName = "BD",
                   Area = "OF",
                   CC = "CL01",
                   SystemID = "01",
                   FacilityName = "WHP",

                   Internal_Thinning_CRMethod = CrMethodType.Estimated,
                   Internal_Thinning_MeasuredThickness = 0.687M,
                   Internal_Thinning_CalculatedCR = 2M,
                   FurnishedThickness = 0.674M,
                   //StartDate = DateTime.Parse("2017-May-6"),
                   //RBIDate = DateTime.Parse("2019-Dec-01"),

                   StartDate =  DateTime.Parse("06/05/2017"),
                   PlanDate =   DateTime.Parse("06/05/2037"),
                   RBIDate =    DateTime.Parse("01/12/2019"),

                   Internal_Thinning_LastInspectionDate = DateTime.Parse("2019-Apr-11"),
                   Internal_Thinning_NoOfInspection = 1,
                   Internal_Thinning_InspectionEffectiveness = "C",
                   Internal_Thinning_Mechanism = "Erosion",


                   MaterialSpec = "Alloy825",
                   Insulation = true,
                   Cladding = false,
                   PWHT = false,
                   MinimumThickness = 0.50M,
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
                   HMB="0501",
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

               });
            
            
        }
    }
    
    public class CraneConfiguration : IEntityTypeConfiguration<HCML.Structure.Models.Crane>
    {
        public void Configure(EntityTypeBuilder<HCML.Structure.Models.Crane> builder)
        {
            builder.HasData(new HCML.Structure.Models.Crane()
            {
                ID = 1,
                ItemNo = "T-1001",
                SerialNo = "19131",
                ModelNo = "SB320-70",
                UnitType = "Pedestal crane - stick boom",
                BoomLength = 24,
                Manufacturer = "Appleton Marine Inc.",
                YearBuilt = 2014,
                OperatedSince = 2015,
                EngineManufacturer = "Cummin Motor",
                EngineNumber = "0551-010528236",
                Location = "BD WHP, Offshore South Madura, East Java",
                TypeOfInstallation = "Unmanned platform",
                HazardousInventory = true,
                EnvironmentalData = "as manufactured data > actual site condition data",

                WindSpeedManufacturerDesign = 18.3M,
                WindSpeedReratedDesign = 0,
                WindSpeedActualSiteData = 14.3M,

                WaveHeightManufacturerDesign = 2.3M,
                WaveHeightReratedDesign = 0,
                WaveHeightActualSiteData = 2.3M,

                MinOffboard = 2M,
                MaxOffboard = 2.18M,
                OffBoardDynamicFactor = "Dynamic coefficient offboard lift 2.0 - 2.5",

                CraneWeight = 32.325M,
                CalculatedFatiqueDamage = 0.473M,
                PeakGroundAccelaration = 0.25M,
                CraneCapacity = "Original as manufactured with design verification test",
                UseAsPersonalTransfer = false,
                Price = 128.889M,



            });
        }
    }

    public class CraneComponentInspectionConfiguration : IEntityTypeConfiguration<CraneCriticalComponentInspection>
    {
        public void Configure(EntityTypeBuilder<CraneCriticalComponentInspection> builder)
        {
            builder.HasData(new List<CraneCriticalComponentInspection>()
            {
                new CraneCriticalComponentInspection(){ID=1, CraneId = 1, ComponentName = "Overall",WallThickness = "No thinning",
                    Condition = "Critical items originally in good condition based on inspection"},
                new CraneCriticalComponentInspection(){ID=2, CraneId = 1, ComponentName = "Boom",WallThickness = "No thinning",
                    Condition = "Critical items originally in good condition based on inspection"},
                new CraneCriticalComponentInspection(){ID=3, CraneId = 1, ComponentName = "Pedestal",WallThickness = "No thinning",
                    Condition = "Critical items originally in good condition based on inspection"},
                new CraneCriticalComponentInspection(){ID=4, CraneId = 1, ComponentName = "Luffing Cylinder",WallThickness = "No thinning",
                    Condition = "Critical items originally in good condition based on inspection"},
                new CraneCriticalComponentInspection(){ID=5, CraneId = 1, ComponentName = "Heel pin",WallThickness = "Not applicable",
                    Condition = "Critical items originally in good condition based on inspection"},
                new CraneCriticalComponentInspection(){ID=6, CraneId = 1, ComponentName = "Jib",WallThickness = "Not applicable",
                    Condition = "Critical items originally in good condition based on inspection"},
                new CraneCriticalComponentInspection(){ID=7, CraneId = 1, ComponentName = "Kingpost",WallThickness = "Not applicable",
                    Condition = "Critical items originally in good condition based on inspection"},
                new CraneCriticalComponentInspection(){ID=8, CraneId = 1, ComponentName = "Swing circle transition piece",WallThickness = "Not applicable",
                    Condition = "Critical items originally in good condition based on inspection"},
                new CraneCriticalComponentInspection(){ID=9, CraneId = 1, ComponentName = "Fasteners",WallThickness = "Not applicable",
                    Condition = "Critical items originally in good condition based on inspection"},
                new CraneCriticalComponentInspection(){ID=10, CraneId = 1, ComponentName = "Bolts",WallThickness = "Not applicable",
                    Condition = "Critical items originally in good condition based on inspection"},
                new CraneCriticalComponentInspection(){ID=11, CraneId = 1, ComponentName = "Nuts",WallThickness = "Not applicable",
                    Condition = "Critical items originally in good condition based on inspection"},
                new CraneCriticalComponentInspection(){ID=12, CraneId = 1, ComponentName = "Welds",WallThickness = "Not applicable",
                    Condition = "Critical items originally in good condition based on inspection"},
                
            });
        }
    }
    
    public class CraneMethodologyConfiguration : IEntityTypeConfiguration<CraneMethodology>
    {
        public void Configure(EntityTypeBuilder<CraneMethodology> builder)
        {
            builder.HasData(new List<CraneMethodology>()
            {
                new CraneMethodology()
                {
ID=1, Name = "Crane Method", SafeWorkingLoad = 7, DynamicCoeficient = 4, EnvironmentalData = 5, FatiqueDamage = 10,
WallThickness = 5, CriticalComponent = 7, SeismicZone = 2, TypeOfInstallation = 5, HazardousInventory = 4,
CreatedBy = "system", CreatedOn = DateTime.Parse("2020-10-20")
                }
            });
        }
    }
    
    public class CraneMethodologyScoreConfiguration : IEntityTypeConfiguration<CraneMethodologyScore>
    {
        public void Configure(EntityTypeBuilder<CraneMethodologyScore> builder)
        {
            builder.HasData(new List<CraneMethodologyScore>()
            {
new CraneMethodologyScore()
{
    ID=1,CraneMethodologyId = 1, Bin = 1, Description = CraneLofCategory.HighlyRobust,AssesmentType = RBIAssesmentType.LOF,
    Lower = 0, Upper = 93.8M
},
new CraneMethodologyScore()
{
    ID=2,CraneMethodologyId = 1, Bin = 2, Description = CraneLofCategory.Robust,AssesmentType = RBIAssesmentType.LOF,
    Lower = 93.85M, Upper = 101.45M
},
new CraneMethodologyScore()
{
    ID=3,CraneMethodologyId = 1, Bin = 3, Description = CraneLofCategory.ModeratelyRobust,AssesmentType = RBIAssesmentType.LOF,
    Lower = 101.5M, Upper = 108.75M
},
new CraneMethodologyScore()
{
    ID=4,CraneMethodologyId = 1, Bin = 4, Description = CraneLofCategory.MinimallyRobust,AssesmentType = RBIAssesmentType.LOF,
    Lower = 108.8M, Upper = 117.8M
},
new CraneMethodologyScore()
{
    ID=5,CraneMethodologyId = 1, Bin = 5, Description = CraneLofCategory.NonRobust,AssesmentType = RBIAssesmentType.LOF,
    Lower = 117.8M, Upper = 200M
},
new CraneMethodologyScore()
{
    ID=6,CraneMethodologyId = 1, BinLetter = "E", Description = CraneCofCategory.SlightEffect,AssesmentType = RBIAssesmentType.COF
},
new CraneMethodologyScore()
{
    ID=7,CraneMethodologyId = 1, BinLetter = "D", Description = CraneCofCategory.MinorEffect,AssesmentType = RBIAssesmentType.COF
},
new CraneMethodologyScore()
{
    ID=8,CraneMethodologyId = 1, BinLetter = "C", Description = CraneCofCategory.ModerateEffect,AssesmentType = RBIAssesmentType.COF
},
new CraneMethodologyScore()
{
    ID=9,CraneMethodologyId = 1, BinLetter = "B", Description = CraneCofCategory.MajorEffect,AssesmentType = RBIAssesmentType.COF
},
new CraneMethodologyScore()
{
    ID=10,CraneMethodologyId = 1, BinLetter = "A", Description = CraneCofCategory.MassiveEffect,AssesmentType = RBIAssesmentType.COF
}
            });
        }
    }
}
