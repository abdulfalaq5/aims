using HCML.Structure.Calculators;
using HCML.Structure.Constants;
using HCML.Structure.Impacts;
using HCML.Structure.Models;
using HCML.Structure.ViewModels;
using System.Collections.Generic;
using System.Linq;
using Xunit;

namespace HCML.Tests.Structure
{
    public class PlatformCalculationTest : BaseFixture
    {
        private readonly PlatformViewModel _Platform;

        private ICollection<InspectionDataViewModel> PrepInspectionData()
        {
            return new List<InspectionDataViewModel>()
            {
                new InspectionDataViewModel
            {
                InspectionDataID = 1,
                IsActive = true,
                NumOfCrack = 0,
                NumOfMechanicalDamage = 0,
                NumOfFloodedMembers =10,
                PlatformId = 1,
                InspectionLevel = InspectionLevels.API_RP_2_SIM_L2,
                Platform = _Platform,
                InspectionYear = 2019,
                MarineGrowths = new List<InspectionDataMarineGrowthDto>(){
                     new InspectionDataMarineGrowthDto{
                         Elevation = "MSL", OC3=30, OC6=30, OC9=30, OC12=40, AllowableLevel="Level 1"},
                     new InspectionDataMarineGrowthDto{
                         Elevation = "MSL", OC3=40, OC6=30, OC9=30, OC12=20, AllowableLevel="Level 1"},
             new InspectionDataMarineGrowthDto{
                         Elevation = "MSL", OC3=20, OC6=20, OC9=20, OC12=20, AllowableLevel="Level 1"},
                     new InspectionDataMarineGrowthDto{
                         Elevation = "MSL", OC3=20, OC6=30, OC9=30, OC12=30, AllowableLevel="Level 1"},
                     new InspectionDataMarineGrowthDto{
                         Elevation = "MSL", OC3=20, OC6=20, OC9=40, OC12=20, AllowableLevel="Level 1"},
                     new InspectionDataMarineGrowthDto{
                         Elevation = "(-) 25ft", OC3=30, OC6=30, OC9=30, OC12=30, AllowableLevel="Level 1"},
                     new InspectionDataMarineGrowthDto{
                         Elevation = "(-) 40ft", OC3=20, OC6=20, OC9=20, OC12=20, AllowableLevel="Level 1"},
                     new InspectionDataMarineGrowthDto{
                         Elevation = "(-) 55ft", OC3=20, OC6=20, OC9=30, OC12=40, AllowableLevel="Level 1"},
                     new InspectionDataMarineGrowthDto{
                         Elevation = "(-) 70ft", OC3=30, OC6=40, OC9=30, OC12=20, AllowableLevel="Level 1"},
                     new InspectionDataMarineGrowthDto{
                         Elevation = "(-) 85ft", OC3=20, OC6=40, OC9=20, OC12=20, AllowableLevel="Level 1"},
                     new InspectionDataMarineGrowthDto{
                         Elevation = "(-) 100ft", OC3=50, OC6=50, OC9=50, OC12=40, AllowableLevel="Level 1"},
                     new InspectionDataMarineGrowthDto{
                         Elevation = "(-) 115ft", OC3=50, OC6=50, OC9=50, OC12=40, AllowableLevel="Level 1"},
                     new InspectionDataMarineGrowthDto{
                         Elevation = "(-) 130ft", OC3=40, OC6=50, OC9=30, OC12=50, AllowableLevel="Level 1"},
                     new InspectionDataMarineGrowthDto{
                         Elevation = "(-) 145ft", OC3=40, OC6=50, OC9=40, OC12=40, AllowableLevel="Level 1"},

                     new InspectionDataMarineGrowthDto{
                         Elevation = "(-) 160ft", OC3=20, OC6=40, OC9=30, OC12=20, AllowableLevel="Level 1"},
                     new InspectionDataMarineGrowthDto{
                         Elevation = "(-) 165ft", OC3=20, OC6=20, OC9=20, OC12=20, AllowableLevel="Level 1"},
                     new InspectionDataMarineGrowthDto{
                         Elevation = "(-) 170ft", OC3=20, OC6=20, OC9=20, OC12=20, AllowableLevel="Level 1"},
                     new InspectionDataMarineGrowthDto{
                         Elevation = "(-) 180ft", OC3=30, OC6=20, OC9=20, OC12=20, AllowableLevel="Level 1"},
                     new InspectionDataMarineGrowthDto{
                         Elevation = "(-) 187ft", OC3=20, OC6=10, OC9=10, OC12=10, AllowableLevel="Level 1"},
                     },
                CathodicProtections = new List<InspectionDataCathodicProtectionDto>()
             {
                    new InspectionDataCathodicProtectionDto{ ComponentId = "Leg A1", Location = "MSL", RPReadingMin=1000 },
                    new InspectionDataCathodicProtectionDto{ ComponentId = "Leg A1", Location = "El. (-) 10m", RPReadingMin=996 },
                    new InspectionDataCathodicProtectionDto{ ComponentId = "Leg A1", Location = "El. (-) 25m", RPReadingMin=908 },
                    new InspectionDataCathodicProtectionDto{ ComponentId = "Leg A1", Location = "El. (-) 42m", RPReadingMin=891 },
                    new InspectionDataCathodicProtectionDto{ ComponentId = "Leg A1", Location = "El. (-) 55m", RPReadingMin=866 },

                    new InspectionDataCathodicProtectionDto{ ComponentId = "Leg A2", Location = "MSL", RPReadingMin=941 },
                    new InspectionDataCathodicProtectionDto{ ComponentId = "Leg A2", Location = "El. (-) 10m", RPReadingMin=957 },
                    new InspectionDataCathodicProtectionDto{ ComponentId = "Leg A2", Location = "El. (-) 25m", RPReadingMin=935 },
                    new InspectionDataCathodicProtectionDto{ ComponentId = "Leg A2", Location = "El. (-) 42m", RPReadingMin=893 },
                    new InspectionDataCathodicProtectionDto{ ComponentId = "Leg A2", Location = "El. (-) 55m", RPReadingMin=866 },

                    new InspectionDataCathodicProtectionDto{ ComponentId = "Leg B1", Location = "MSL", RPReadingMin=1000 },
                    new InspectionDataCathodicProtectionDto{ ComponentId = "Leg B1", Location = "El. (-) 10m", RPReadingMin=996 },
                    new InspectionDataCathodicProtectionDto{ ComponentId = "Leg B1", Location = "El. (-) 25m", RPReadingMin=909 },
                    new InspectionDataCathodicProtectionDto{ ComponentId = "Leg B1", Location = "El. (-) 42m", RPReadingMin=895 },
                    new InspectionDataCathodicProtectionDto{ ComponentId = "Leg B1", Location = "El. (-) 55m", RPReadingMin=867 },

                    new InspectionDataCathodicProtectionDto{ ComponentId = "Leg B2", Location = "MSL", RPReadingMin=930 },
                    new InspectionDataCathodicProtectionDto{ ComponentId = "Leg B2", Location = "El. (-) 10m", RPReadingMin=950 },
                    new InspectionDataCathodicProtectionDto{ ComponentId = "Leg B2", Location = "El. (-) 25m", RPReadingMin=932 },
                    new InspectionDataCathodicProtectionDto{ ComponentId = "Leg B2", Location = "El. (-) 42m", RPReadingMin=891 },
                    new InspectionDataCathodicProtectionDto{ ComponentId = "Leg B2", Location = "El. (-) 55m", RPReadingMin=865 },
             },
                AnodeSuveries = new List<InspectionDataAnodeSurveyDto>()
             {
                 new InspectionDataAnodeSurveyDto { ComponentId="1", Location="", Condition="Depleted", PercentDepletion=20},
                 new InspectionDataAnodeSurveyDto { ComponentId="2", Location="", Condition="Depleted", PercentDepletion=20},
                 new InspectionDataAnodeSurveyDto { ComponentId="3", Location="", Condition="Depleted", PercentDepletion=20},
                 new InspectionDataAnodeSurveyDto { ComponentId="4", Location="", Condition="Depleted", PercentDepletion=20},
                 new InspectionDataAnodeSurveyDto { ComponentId="5", Location="", Condition="Depleted", PercentDepletion=20},
                 new InspectionDataAnodeSurveyDto { ComponentId="6", Location="", Condition="Depleted", PercentDepletion=20},
                 new InspectionDataAnodeSurveyDto { ComponentId="7", Location="", Condition="Depleted", PercentDepletion=20},
                 new InspectionDataAnodeSurveyDto { ComponentId="8", Location="", Condition="Depleted", PercentDepletion=20},
                 new InspectionDataAnodeSurveyDto { ComponentId="9", Location="", Condition="Depleted", PercentDepletion=20},
                 new InspectionDataAnodeSurveyDto { ComponentId="10", Location="", Condition="Depleted", PercentDepletion=20},

                 new InspectionDataAnodeSurveyDto { ComponentId="1", Location="", Condition="Depleted", PercentDepletion=20},
                 new InspectionDataAnodeSurveyDto { ComponentId="2", Location="", Condition="Depleted", PercentDepletion=20},
                 new InspectionDataAnodeSurveyDto { ComponentId="3", Location="", Condition="Depleted", PercentDepletion=20},
                 new InspectionDataAnodeSurveyDto { ComponentId="4", Location="", Condition="Depleted", PercentDepletion=20},
                 new InspectionDataAnodeSurveyDto { ComponentId="5", Location="", Condition="Depleted", PercentDepletion=20},
                 new InspectionDataAnodeSurveyDto { ComponentId="6", Location="", Condition="Depleted", PercentDepletion=20},
                 new InspectionDataAnodeSurveyDto { ComponentId="7", Location="", Condition="Depleted", PercentDepletion=20},
                 new InspectionDataAnodeSurveyDto { ComponentId="8", Location="", Condition="Depleted", PercentDepletion=20},
                 new InspectionDataAnodeSurveyDto { ComponentId="9", Location="", Condition="Depleted", PercentDepletion=20},
                 new InspectionDataAnodeSurveyDto { ComponentId="10", Location="", Condition="Depleted", PercentDepletion=20},

                 new InspectionDataAnodeSurveyDto { ComponentId="1", Location="", Condition="Depleted", PercentDepletion=20},
                 new InspectionDataAnodeSurveyDto { ComponentId="2", Location="", Condition="Depleted", PercentDepletion=20},
                 new InspectionDataAnodeSurveyDto { ComponentId="3", Location="", Condition="Depleted", PercentDepletion=20},
                 new InspectionDataAnodeSurveyDto { ComponentId="4", Location="", Condition="Depleted", PercentDepletion=20},
                 new InspectionDataAnodeSurveyDto { ComponentId="5", Location="", Condition="Depleted", PercentDepletion=20},
                 new InspectionDataAnodeSurveyDto { ComponentId="6", Location="", Condition="Depleted", PercentDepletion=20},
                 new InspectionDataAnodeSurveyDto { ComponentId="7", Location="", Condition="Depleted", PercentDepletion=20},
                 new InspectionDataAnodeSurveyDto { ComponentId="8", Location="", Condition="Depleted", PercentDepletion=20},
                 new InspectionDataAnodeSurveyDto { ComponentId="9", Location="", Condition="Depleted", PercentDepletion=20},
                 new InspectionDataAnodeSurveyDto { ComponentId="10", Location="", Condition="Depleted", PercentDepletion=20},

                 new InspectionDataAnodeSurveyDto { ComponentId="1", Location="", Condition="Depleted", PercentDepletion=20},
                 new InspectionDataAnodeSurveyDto { ComponentId="2", Location="", Condition="Depleted", PercentDepletion=20},
                 new InspectionDataAnodeSurveyDto { ComponentId="3", Location="", Condition="Depleted", PercentDepletion=20},
                 new InspectionDataAnodeSurveyDto { ComponentId="4", Location="", Condition="Depleted", PercentDepletion=20},
                 new InspectionDataAnodeSurveyDto { ComponentId="5", Location="", Condition="Depleted", PercentDepletion=20},
                 new InspectionDataAnodeSurveyDto { ComponentId="6", Location="", Condition="Depleted", PercentDepletion=20},
                 new InspectionDataAnodeSurveyDto { ComponentId="7", Location="", Condition="Depleted", PercentDepletion=20},
                 new InspectionDataAnodeSurveyDto { ComponentId="8", Location="", Condition="Depleted", PercentDepletion=20},
                 new InspectionDataAnodeSurveyDto { ComponentId="9", Location="", Condition="Depleted", PercentDepletion=20},
                 new InspectionDataAnodeSurveyDto { ComponentId="10", Location="", Condition="Depleted", PercentDepletion=20},

                 new InspectionDataAnodeSurveyDto { ComponentId="1", Location="", Condition="Depleted", PercentDepletion=20},
                 new InspectionDataAnodeSurveyDto { ComponentId="2", Location="", Condition="Depleted", PercentDepletion=20},
                 new InspectionDataAnodeSurveyDto { ComponentId="3", Location="", Condition="Depleted", PercentDepletion=20},
                 new InspectionDataAnodeSurveyDto { ComponentId="4", Location="", Condition="Depleted", PercentDepletion=20},
                 new InspectionDataAnodeSurveyDto { ComponentId="5", Location="", Condition="Depleted", PercentDepletion=20},
                 new InspectionDataAnodeSurveyDto { ComponentId="6", Location="", Condition="Depleted", PercentDepletion=20},
                 new InspectionDataAnodeSurveyDto { ComponentId="7", Location="", Condition="Depleted", PercentDepletion=20},
                 new InspectionDataAnodeSurveyDto { ComponentId="8", Location="", Condition="Depleted", PercentDepletion=20},
                 new InspectionDataAnodeSurveyDto { ComponentId="9", Location="", Condition="Depleted", PercentDepletion=20},
                 new InspectionDataAnodeSurveyDto { ComponentId="10", Location="", Condition="Depleted", PercentDepletion=20},

                 new InspectionDataAnodeSurveyDto { ComponentId="1", Location="", Condition="Depleted", PercentDepletion=20},
                 new InspectionDataAnodeSurveyDto { ComponentId="2", Location="", Condition="Depleted", PercentDepletion=20},
                 new InspectionDataAnodeSurveyDto { ComponentId="3", Location="", Condition="Depleted", PercentDepletion=20},
                 new InspectionDataAnodeSurveyDto { ComponentId="4", Location="", Condition="Depleted", PercentDepletion=20},
                 new InspectionDataAnodeSurveyDto { ComponentId="5", Location="", Condition="Depleted", PercentDepletion=20},
                 new InspectionDataAnodeSurveyDto { ComponentId="6", Location="", Condition="Depleted", PercentDepletion=20},
                 new InspectionDataAnodeSurveyDto { ComponentId="7", Location="", Condition="Depleted", PercentDepletion=20},
                 new InspectionDataAnodeSurveyDto { ComponentId="8", Location="", Condition="Depleted", PercentDepletion=20},
                 new InspectionDataAnodeSurveyDto { ComponentId="9", Location="", Condition="Depleted", PercentDepletion=20},
                 new InspectionDataAnodeSurveyDto { ComponentId="10", Location="", Condition="Depleted", PercentDepletion=20},

                 new InspectionDataAnodeSurveyDto { ComponentId="1", Location="", Condition="Depleted", PercentDepletion=20},
                 new InspectionDataAnodeSurveyDto { ComponentId="2", Location="", Condition="Depleted", PercentDepletion=20},
                 new InspectionDataAnodeSurveyDto { ComponentId="3", Location="", Condition="Depleted", PercentDepletion=20},
                 new InspectionDataAnodeSurveyDto { ComponentId="4", Location="", Condition="Depleted", PercentDepletion=20},
                 new InspectionDataAnodeSurveyDto { ComponentId="5", Location="", Condition="Depleted", PercentDepletion=20},
                 new InspectionDataAnodeSurveyDto { ComponentId="6", Location="", Condition="Depleted", PercentDepletion=20},
                 new InspectionDataAnodeSurveyDto { ComponentId="7", Location="", Condition="Depleted", PercentDepletion=20},
                 new InspectionDataAnodeSurveyDto { ComponentId="8", Location="", Condition="Depleted", PercentDepletion=20},
                 new InspectionDataAnodeSurveyDto { ComponentId="9", Location="", Condition="Depleted", PercentDepletion=20},
                 new InspectionDataAnodeSurveyDto { ComponentId="10", Location="", Condition="Depleted", PercentDepletion=20},

                 new InspectionDataAnodeSurveyDto { ComponentId="1", Location="", Condition="Depleted", PercentDepletion=20},
                 new InspectionDataAnodeSurveyDto { ComponentId="2", Location="", Condition="Depleted", PercentDepletion=20},
                 new InspectionDataAnodeSurveyDto { ComponentId="3", Location="", Condition="Depleted", PercentDepletion=20},
                 new InspectionDataAnodeSurveyDto { ComponentId="4", Location="", Condition="Depleted", PercentDepletion=20},
                 new InspectionDataAnodeSurveyDto { ComponentId="5", Location="", Condition="Depleted", PercentDepletion=20},
                 new InspectionDataAnodeSurveyDto { ComponentId="6", Location="", Condition="Depleted", PercentDepletion=20},
                 new InspectionDataAnodeSurveyDto { ComponentId="7", Location="", Condition="Depleted", PercentDepletion=20},
                 new InspectionDataAnodeSurveyDto { ComponentId="8", Location="", Condition="Depleted", PercentDepletion=20},
                 new InspectionDataAnodeSurveyDto { ComponentId="9", Location="", Condition="Depleted", PercentDepletion=20},
                 new InspectionDataAnodeSurveyDto { ComponentId="10", Location="", Condition="Depleted", PercentDepletion=20},

                 new InspectionDataAnodeSurveyDto { ComponentId="1", Location="", Condition="Depleted", PercentDepletion=20},
                 new InspectionDataAnodeSurveyDto { ComponentId="2", Location="", Condition="Depleted", PercentDepletion=20},
                 new InspectionDataAnodeSurveyDto { ComponentId="3", Location="", Condition="Depleted", PercentDepletion=20},
                 new InspectionDataAnodeSurveyDto { ComponentId="4", Location="", Condition="Depleted", PercentDepletion=20},
                 new InspectionDataAnodeSurveyDto { ComponentId="5", Location="", Condition="Depleted", PercentDepletion=20},
                 new InspectionDataAnodeSurveyDto { ComponentId="6", Location="", Condition="Depleted", PercentDepletion=20},
                 new InspectionDataAnodeSurveyDto { ComponentId="7", Location="", Condition="Depleted", PercentDepletion=20},
                 new InspectionDataAnodeSurveyDto { ComponentId="8", Location="", Condition="Depleted", PercentDepletion=20},
                 new InspectionDataAnodeSurveyDto { ComponentId="9", Location="", Condition="Depleted", PercentDepletion=20},
                 new InspectionDataAnodeSurveyDto { ComponentId="10", Location="", Condition="Depleted", PercentDepletion=20},

                 new InspectionDataAnodeSurveyDto { ComponentId="1", Location="", Condition="Depleted", PercentDepletion=20},
                 new InspectionDataAnodeSurveyDto { ComponentId="2", Location="", Condition="Depleted", PercentDepletion=20},
                 new InspectionDataAnodeSurveyDto { ComponentId="3", Location="", Condition="Depleted", PercentDepletion=20},
                 new InspectionDataAnodeSurveyDto { ComponentId="4", Location="", Condition="Depleted", PercentDepletion=20},
                 new InspectionDataAnodeSurveyDto { ComponentId="5", Location="", Condition="Depleted", PercentDepletion=20},
                 new InspectionDataAnodeSurveyDto { ComponentId="6", Location="", Condition="Depleted", PercentDepletion=20},
                 new InspectionDataAnodeSurveyDto { ComponentId="7", Location="", Condition="Depleted", PercentDepletion=20},
                 new InspectionDataAnodeSurveyDto { ComponentId="8", Location="", Condition="Depleted", PercentDepletion=20},
                 new InspectionDataAnodeSurveyDto { ComponentId="9", Location="", Condition="Depleted", PercentDepletion=20},
                 new InspectionDataAnodeSurveyDto { ComponentId="10", Location="", Condition="Depleted", PercentDepletion=20},

                 new InspectionDataAnodeSurveyDto { ComponentId="1", Location="", Condition="Depleted", PercentDepletion=20},
                 new InspectionDataAnodeSurveyDto { ComponentId="2", Location="", Condition="Depleted", PercentDepletion=20},
                 new InspectionDataAnodeSurveyDto { ComponentId="3", Location="", Condition="Depleted", PercentDepletion=20},
                 new InspectionDataAnodeSurveyDto { ComponentId="4", Location="", Condition="Depleted", PercentDepletion=20},
                 new InspectionDataAnodeSurveyDto { ComponentId="5", Location="", Condition="Depleted", PercentDepletion=20},
                 new InspectionDataAnodeSurveyDto { ComponentId="6", Location="", Condition="Depleted", PercentDepletion=20},
                 new InspectionDataAnodeSurveyDto { ComponentId="7", Location="", Condition="Depleted", PercentDepletion=20},
                 new InspectionDataAnodeSurveyDto { ComponentId="8", Location="", Condition="Depleted", PercentDepletion=20},
                 new InspectionDataAnodeSurveyDto { ComponentId="9", Location="", Condition="Depleted", PercentDepletion=20},
                 new InspectionDataAnodeSurveyDto { ComponentId="10", Location="", Condition="Depleted", PercentDepletion=20},

                 new InspectionDataAnodeSurveyDto { ComponentId="1", Location="", Condition="Depleted", PercentDepletion=20},
                 new InspectionDataAnodeSurveyDto { ComponentId="2", Location="", Condition="Depleted", PercentDepletion=20},
                 new InspectionDataAnodeSurveyDto { ComponentId="3", Location="", Condition="Depleted", PercentDepletion=20},
                 new InspectionDataAnodeSurveyDto { ComponentId="4", Location="", Condition="Depleted", PercentDepletion=0},
                 new InspectionDataAnodeSurveyDto { ComponentId="5", Location="", Condition="Depleted", PercentDepletion=0},
                 new InspectionDataAnodeSurveyDto { ComponentId="6", Location="", Condition="Depleted", PercentDepletion=0},
                 new InspectionDataAnodeSurveyDto { ComponentId="7", Location="", Condition="Depleted", PercentDepletion=0},
                 new InspectionDataAnodeSurveyDto { ComponentId="8", Location="", Condition="Depleted", PercentDepletion=0},
                 new InspectionDataAnodeSurveyDto { ComponentId="9", Location="", Condition="Depleted", PercentDepletion=0},
                 new InspectionDataAnodeSurveyDto { ComponentId="10", Location="", Condition="Depleted", PercentDepletion=20},



             },
                WallThicknes = new List<InspectionDataWallThicknesDto>()
                {
                    new InspectionDataWallThicknesDto { Location="", Measurement = 31.25m, Position ="", Nominal = 31.75M},
                    new InspectionDataWallThicknesDto { Location="", Measurement = 51.45m, Position ="", Nominal = 50.8M},
                    new InspectionDataWallThicknesDto { Location="", Measurement = 25.65m, Position ="", Nominal = 25.4M},
                    new InspectionDataWallThicknesDto { Location="", Measurement = 51.55m, Position ="", Nominal = 50.8M},

                     new InspectionDataWallThicknesDto { Location="", Measurement = 25.4m, Position ="", Nominal = 25.4M},
                    new InspectionDataWallThicknesDto { Location="", Measurement = 51.5m, Position ="", Nominal = 50.8M},
                    new InspectionDataWallThicknesDto { Location="", Measurement = 25.2m, Position ="", Nominal = 25.4M},
                    new InspectionDataWallThicknesDto { Location="", Measurement = 50.75m, Position ="", Nominal = 50.8M},

                    }
            }
            };
        }
        public PlatformCalculationTest()
        {

            _Platform = new PlatformViewModel()
            {
                PlatformId = 1,
                Name = "WHP",
                FuncLoc = "H-ID-M-BD-WHP",
                PlatformType = PlatformTypes.JacketPlatform,
                PlatformFunction = PlatformFunctions.WellPlatforms,
                YearBuild = 2014,
                AreaId = 1,
                Coordinate = "113	°	16	'	36.397	''	East 7	°	22	'	20.087	''	North",
                DesignLife = 20,
                YearRequalification = 0,
                ServiceLifeExtension = 0,
                BracingCombination = BracingCombinations.XBracing,
                LowestDeckElevation = 31.33M,
                NoOfLegs = 4,
                NoPiles = 4,
                GroutedPiles = GroutePileTypes.NotGrouted,
                GasLift = 0M,
                OilProduction = 0M,
                //NextRequalification = 0,
                NumOfPeopleOnBoard = 0,
                ReplacementPeriod = 365,
                ScourDepth = 0M,
                GasProduction = 60M,
                SubStructreWeight = 4153.42M,
                TopsideWeight = 1559.56M,
                EquipmentWeight = 0M,
                PileWeight = 0M,
                //ServiceLife = 0,
                SpillPeriod = 0M,
                TotalProduction = 0M,
                TotalFacility = 0,
                BusinessReputationImpact = BusinessReputationImpacts.International_Impact.Item1,
                MarineGrowthDatas = new List<MarineGrowthDataDto>()
                {
                    new MarineGrowthDataDto{ Level="Level 1", Elevation=@"EL (+) 7.8"" to mudline", Thickness=101.6M},

                },
                

            };
            // init Wave In Deck
            _Platform.WaveRecord =
                new List<DesignWaveRecordDto>(){
                    new DesignWaveRecordDto { Year5=14000M, Year100=24000M, Description=WaveRecordDescriptions.HMax},
                    new DesignWaveRecordDto { Year5 = 7000M, Year100 = 9000M, Description = WaveRecordDescriptions.TMax}
                    };
            _Platform.WaterDepth = new List<DesignWaterDepthDto>() {
                new DesignWaterDepthDto            {
                Description = WaterDepthDescription.LAT, Year5=181.800M, Year100=181.800M           },
                new DesignWaterDepthDto
            {
                Description = WaterDepthDescription.StormSurge, Year5=0.400M, Year100=0.700M
            },new DesignWaterDepthDto
            {
                Description = WaterDepthDescription.HAT, Year5= 10.000M, Year100=10.000M
            },new DesignWaterDepthDto
            {
                Description = WaterDepthDescription.MaxWaterDepth,
                Year5 = 192.200M,
                Year100 = 192.500M
            }
                };

            _Platform.InspectionDatas = PrepInspectionData();
            var method = new PlatformMethodology(){ };
            foreach (var item in Scores.RbiAssesmentScores)
            {
                item.ID = 0;
                method.RBIAssesmentScores.Add(item);
            }
            foreach (var item in Scores.PlatformScoreWeigths)
            {
                method.PlatformScoreWeights.Add(item);
            }
            var cof = new CofCategory(_Platform);
            _Platform = cof.CalculateImpacts(new AssesmentDataViewModel(), new AssesmentRunViewModel());
            CofCalculation = new PlatformCofCalculation(method, _Platform, cof);
            LofCalculation = new PlatformLofCalculation(method, _Platform,
                _Platform.InspectionDatas.FirstOrDefault());
        }

        public PlatformCofCalculation CofCalculation { get; }
        public PlatformLofCalculation LofCalculation { get; }

        [Fact]
        public void CofResultTest()
        {
            var expected = new AssesmentDataViewModel()
            {
                PeopleScore = "E",
                EnvironmentalScore = "E",
                AssetProductionScore = "E",
                BusinessReputationScore = "A", CofBin = "A", 
                LofBin=0, LofCategory= null,
                CofCategory = CofCategory.MassiveEffect.Description
            };
            var actual = CofCalculation.Result(new AssesmentDataViewModel());

            Assert.Equal(expected, actual);
        }

        [Fact]
        public void LofResultTest()
        {
            var expected = new AssesmentDataViewModel
            {
                LofBin = 1,
                LofCategory = LofCategory.HighlyRobust.Description,
                ConditionScore = 82.65M,
                DesignScore = 47.5M,
                LoadingScore = 30M
            };
            var actual = LofCalculation.Result(new AssesmentDataViewModel());

            Assert.Equal(expected.LoadingScore, actual.LoadingScore);
        }
    }
}