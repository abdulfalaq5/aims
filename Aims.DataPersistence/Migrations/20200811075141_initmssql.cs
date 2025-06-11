using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace Aims.DataPersistence
{
    public partial class initmssql : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Areas",
                columns: table => new
                {
                    ID = table.Column<int>(nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Areas", x => x.ID);
                });

            migrationBuilder.CreateTable(
                name: "ME_HCFluidProperties",
                columns: table => new
                {
                    ID = table.Column<int>(nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Component = table.Column<string>(maxLength: 100, nullable: true),
                    ToxicityPotential = table.Column<string>(maxLength: 100, nullable: true),
                    EnvironmentalToxicity = table.Column<string>(maxLength: 100, nullable: true),
                    VcePotential = table.Column<string>(maxLength: 100, nullable: true),
                    BoilingPoint = table.Column<decimal>(type: "decimal(12,3)", nullable: false),
                    FlashPoint = table.Column<decimal>(type: "decimal(12,3)", nullable: false),
                    AutoIgnitionPoint = table.Column<decimal>(type: "decimal(12,3)", nullable: false),
                    LiquidSpecificGravity = table.Column<decimal>(type: "decimal(12,3)", nullable: false),
                    GasSpecificGravity = table.Column<decimal>(type: "decimal(12,3)", nullable: false),
                    LiquidDensity = table.Column<decimal>(type: "decimal(12,3)", nullable: true),
                    MolecullarWeight = table.Column<decimal>(type: "decimal(12,3)", nullable: false),
                    Flammable = table.Column<bool>(nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ME_HCFluidProperties", x => x.ID);
                });

            migrationBuilder.CreateTable(
                name: "Pipeline_Methodologies",
                columns: table => new
                {
                    ID = table.Column<int>(nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    MethodologyName = table.Column<string>(maxLength: 250, nullable: false),
                    CreatedOn = table.Column<DateTime>(nullable: true),
                    CreatedBy = table.Column<string>(nullable: true),
                    ModifiedOn = table.Column<DateTime>(nullable: true),
                    ModifiedBy = table.Column<string>(nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Pipeline_Methodologies", x => x.ID);
                });

            migrationBuilder.CreateTable(
                name: "Platform_CorrosionAllowanceDatas",
                columns: table => new
                {
                    ID = table.Column<int>(nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Elevation = table.Column<string>(maxLength: 250, nullable: false),
                    CorrosionAllowance = table.Column<double>(nullable: false),
                    PlatformId = table.Column<int>(nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Platform_CorrosionAllowanceDatas", x => x.ID);
                });

            migrationBuilder.CreateTable(
                name: "Platform_CurrencyDatas",
                columns: table => new
                {
                    ID = table.Column<int>(nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    CreatedBy = table.Column<string>(maxLength: 350, nullable: true),
                    CreatedOn = table.Column<DateTime>(nullable: true),
                    ModifiedOn = table.Column<DateTime>(nullable: true),
                    ModifiedBy = table.Column<string>(maxLength: 350, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Platform_CurrencyDatas", x => x.ID);
                });

            migrationBuilder.CreateTable(
                name: "Platform_Methodologies",
                columns: table => new
                {
                    PlatformMethodologyID = table.Column<int>(nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    MethodologyName = table.Column<string>(maxLength: 300, nullable: false),
                    CreatedOn = table.Column<DateTime>(nullable: true),
                    CreatedBy = table.Column<string>(maxLength: 350, nullable: true),
                    ModifiedOn = table.Column<DateTime>(nullable: true),
                    ModifiedBy = table.Column<string>(maxLength: 350, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Platform_Methodologies", x => x.PlatformMethodologyID);
                });

            migrationBuilder.CreateTable(
                name: "Platform_PileCapacityDatas",
                columns: table => new
                {
                    ID = table.Column<int>(nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Description = table.Column<string>(maxLength: 300, nullable: false),
                    Depth = table.Column<double>(nullable: false),
                    UltimatePileCapacity = table.Column<double>(nullable: false),
                    PlatformId = table.Column<int>(nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Platform_PileCapacityDatas", x => x.ID);
                });

            migrationBuilder.CreateTable(
                name: "Platform_RBIAssesmentRuns",
                columns: table => new
                {
                    ID = table.Column<int>(nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Title = table.Column<string>(maxLength: 350, nullable: true),
                    PlatformMethodologyID = table.Column<int>(nullable: false),
                    OilPrice = table.Column<decimal>(type: "decimal(12,3)", nullable: false),
                    GasPrice = table.Column<decimal>(type: "decimal(12,3)", nullable: false),
                    FabricationCost = table.Column<decimal>(type: "decimal(12,3)", nullable: false),
                    Status = table.Column<string>(nullable: true),
                    CreatedOn = table.Column<DateTime>(nullable: true),
                    CreatedBy = table.Column<string>(maxLength: 350, nullable: true),
                    ModifiedOn = table.Column<DateTime>(nullable: true),
                    ModifiedBy = table.Column<string>(maxLength: 350, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Platform_RBIAssesmentRuns", x => x.ID);
                });

            migrationBuilder.CreateTable(
                name: "PSVComponents",
                columns: table => new
                {
                    PSVComponentID = table.Column<int>(nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    AreaID = table.Column<int>(nullable: false),
                    Area = table.Column<string>(maxLength: 50, nullable: true),
                    SiteName = table.Column<string>(maxLength: 100, nullable: true),
                    FacilityName = table.Column<string>(maxLength: 100, nullable: true),
                    PSVNo = table.Column<string>(maxLength: 100, nullable: true),
                    FuncLoc = table.Column<string>(maxLength: 150, nullable: true),
                    ProtectedEquipment = table.Column<bool>(nullable: false),
                    ProtectedEquipmentAssetID = table.Column<string>(maxLength: 150, nullable: true),
                    ConditionIfNoProtectionEquipmentIsAvailable = table.Column<string>(maxLength: 50, nullable: true),
                    PSVType = table.Column<string>(maxLength: 50, nullable: true),
                    FailToOpen = table.Column<string>(maxLength: 50, nullable: true),
                    Leak = table.Column<string>(maxLength: 50, nullable: true),
                    SoftSeatDesign = table.Column<bool>(nullable: false),
                    PSVOverpressureCase = table.Column<string>(maxLength: 100, nullable: true),
                    DischargeLocation = table.Column<string>(maxLength: 100, nullable: true),
                    TemperatureOp = table.Column<decimal>(type: "decimal(12,3)", nullable: false),
                    OperatingPressure = table.Column<decimal>(type: "decimal(12,3)", nullable: false),
                    SetPressure = table.Column<decimal>(type: "decimal(12,3)", nullable: false),
                    OperatingRatio = table.Column<bool>(nullable: false),
                    InstalledPipingVibration = table.Column<bool>(nullable: false),
                    PulsatingCyclicalService = table.Column<bool>(nullable: false),
                    HistoryOfExcessiveActuationService = table.Column<bool>(nullable: false),
                    HistoryOfChatter = table.Column<bool>(nullable: false),
                    InstallationDate = table.Column<DateTime>(nullable: false),
                    TestingDate = table.Column<DateTime>(nullable: false),
                    RbiDate = table.Column<DateTime>(nullable: false),
                    PlanDate = table.Column<DateTime>(nullable: false),
                    TestType = table.Column<string>(maxLength: 50, nullable: true),
                    InspectionEffectiveness = table.Column<string>(maxLength: 100, nullable: true),
                    PressureTestResults = table.Column<string>(maxLength: 20, nullable: true),
                    Overpressure = table.Column<decimal>(type: "decimal(12,3)", nullable: false),
                    LeakTestResults = table.Column<string>(maxLength: 20, nullable: true),
                    Overhauled = table.Column<bool>(nullable: false),
                    POFTarget = table.Column<decimal>(type: "decimal(12,3)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PSVComponents", x => x.PSVComponentID);
                });

            migrationBuilder.CreateTable(
                name: "Roles",
                columns: table => new
                {
                    ID = table.Column<int>(nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Role = table.Column<string>(nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Roles", x => x.ID);
                });

            migrationBuilder.CreateTable(
                name: "SyncOperations",
                columns: table => new
                {
                    ID = table.Column<int>(nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    CreatedOn = table.Column<DateTime>(nullable: false),
                    HostName = table.Column<string>(maxLength: 200, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_SyncOperations", x => x.ID);
                });

            migrationBuilder.CreateTable(
                name: "UserManuals",
                columns: table => new
                {
                    ID = table.Column<int>(nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Title = table.Column<string>(maxLength: 500, nullable: true),
                    FileUrl = table.Column<string>(maxLength: 500, nullable: true),
                    Status = table.Column<bool>(nullable: false),
                    CreatedOn = table.Column<DateTime>(nullable: true),
                    CreatedBy = table.Column<string>(maxLength: 350, nullable: true),
                    ModifiedOn = table.Column<DateTime>(nullable: true),
                    ModifiedBy = table.Column<string>(maxLength: 350, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_UserManuals", x => x.ID);
                });

            migrationBuilder.CreateTable(
                name: "Users",
                columns: table => new
                {
                    ID = table.Column<int>(nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    UserName = table.Column<string>(maxLength: 350, nullable: true),
                    FirstName = table.Column<string>(maxLength: 350, nullable: true),
                    LastName = table.Column<string>(maxLength: 350, nullable: true),
                    Email = table.Column<string>(maxLength: 350, nullable: true),
                    CreatedOn = table.Column<DateTime>(nullable: true),
                    CreatedBy = table.Column<string>(maxLength: 350, nullable: true),
                    ModifiedOn = table.Column<DateTime>(nullable: true),
                    ModifiedBy = table.Column<string>(maxLength: 350, nullable: true),
                    IsActive = table.Column<bool>(nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Users", x => x.ID);
                });

            migrationBuilder.CreateTable(
                name: "FunctionalLocations",
                columns: table => new
                {
                    ID = table.Column<int>(nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    AreaID = table.Column<int>(nullable: false),
                    FuncLoc = table.Column<string>(maxLength: 150, nullable: false),
                    Description = table.Column<string>(maxLength: 500, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_FunctionalLocations", x => x.ID);
                    table.ForeignKey(
                        name: "FK_FunctionalLocations_Areas_AreaID",
                        column: x => x.AreaID,
                        principalTable: "Areas",
                        principalColumn: "ID",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "ME_Components",
                columns: table => new
                {
                    StaticComponentID = table.Column<int>(nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    AreaID = table.Column<int>(nullable: false),
                    Area = table.Column<string>(maxLength: 50, nullable: true),
                    SiteName = table.Column<string>(maxLength: 100, nullable: true),
                    SystemID = table.Column<string>(maxLength: 100, nullable: true),
                    FacilityName = table.Column<string>(maxLength: 100, nullable: true),
                    CC = table.Column<string>(maxLength: 100, nullable: true),
                    PipingTagNo = table.Column<string>(maxLength: 100, nullable: true),
                    EquipmentName = table.Column<string>(maxLength: 100, nullable: true),
                    FuncLoc = table.Column<string>(maxLength: 150, nullable: true),
                    Identifier = table.Column<string>(maxLength: 300, nullable: true),
                    ComponentType = table.Column<string>(maxLength: 100, nullable: true),
                    ComponentCategory = table.Column<string>(maxLength: 100, nullable: true),
                    PID = table.Column<string>(maxLength: 100, nullable: true),
                    StartDate = table.Column<DateTime>(type: "datetime", nullable: false),
                    PlanDate = table.Column<DateTime>(type: "datetime", nullable: true),
                    RBIDate = table.Column<DateTime>(type: "datetime", nullable: true),
                    OperatingTemperature = table.Column<decimal>(type: "decimal(12,3)", nullable: false),
                    OperatingPressure = table.Column<decimal>(type: "decimal(12,3)", nullable: false),
                    DesignTemperature = table.Column<decimal>(type: "decimal(12,3)", nullable: false),
                    DesignPressure = table.Column<decimal>(type: "decimal(12,3)", nullable: false),
                    Insulation = table.Column<bool>(nullable: false),
                    Cladding = table.Column<bool>(nullable: false),
                    PWHT = table.Column<bool>(nullable: false),
                    Diameter = table.Column<decimal>(type: "decimal(12,3)", nullable: false),
                    Length = table.Column<decimal>(type: "decimal(12,3)", nullable: false),
                    MaterialSpec = table.Column<string>(maxLength: 100, nullable: true),
                    FurnishedThickness = table.Column<decimal>(type: "decimal(12,3)", nullable: false),
                    MinimumThickness = table.Column<decimal>(type: "decimal(12,3)", nullable: false),
                    CorrosionAllowance = table.Column<decimal>(type: "decimal(12,3)", nullable: false),
                    Hardness = table.Column<decimal>(type: "decimal(12,3)", nullable: false),
                    Weld = table.Column<string>(maxLength: 100, nullable: true),
                    FluidName = table.Column<string>(maxLength: 100, nullable: true),
                    HMB = table.Column<string>(maxLength: 100, nullable: true),
                    ClContent = table.Column<decimal>(type: "decimal(12,3)", nullable: false),
                    pH = table.Column<decimal>(type: "decimal(12,3)", nullable: false),
                    PipingServiceClass = table.Column<decimal>(type: "decimal(12,3)", nullable: false),
                    DaysToRepair = table.Column<decimal>(type: "decimal(12,3)", nullable: false),
                    DailyProductionLost = table.Column<decimal>(type: "decimal(12,3)", nullable: true),
                    RepairCost = table.Column<decimal>(type: "decimal(12,3)", nullable: false),
                    InternalThinning = table.Column<bool>(nullable: false),
                    ExternalThinning = table.Column<bool>(nullable: false),
                    MechanicalFatique = table.Column<bool>(nullable: false),
                    Cracking = table.Column<bool>(nullable: false),
                    GFF = table.Column<decimal>(type: "decimal(12,3)", maxLength: 100, nullable: false),
                    Internal_Thinning_Mechanism = table.Column<string>(maxLength: 100, nullable: true),
                    Internal_Thinning_CRMethod = table.Column<string>(maxLength: 100, nullable: true),
                    Internal_Thinning_CalculatedCR = table.Column<decimal>(nullable: false),
                    Internal_Thinning_LastInspectionDate = table.Column<DateTime>(type: "datetime", nullable: false),
                    Internal_Thinning_NoOfInspection = table.Column<int>(nullable: false),
                    Internal_Thinning_InspectionEffectiveness = table.Column<string>(maxLength: 10, nullable: true),
                    Internal_Thinning_MeasuredThickness = table.Column<decimal>(type: "decimal(12,3)", nullable: false),
                    External_Thinning_GoverningExternalThinningMechanism = table.Column<string>(maxLength: 100, nullable: true),
                    External_Thinning_PaintingCondition = table.Column<string>(maxLength: 100, nullable: true),
                    External_Thinning_ClimateFactor = table.Column<decimal>(type: "decimal(12,3)", nullable: false),
                    External_Thinning_CRMethod = table.Column<string>(maxLength: 100, nullable: true),
                    External_Thinning_InsulationCondition = table.Column<string>(maxLength: 100, nullable: true),
                    External_Thinning_MeasuredExternalCR = table.Column<decimal>(type: "decimal(12,3)", nullable: false),
                    External_Thinning_EstimatedExternalCR = table.Column<decimal>(type: "decimal(12,3)", nullable: false),
                    External_Thinning_NoofInspection = table.Column<int>(nullable: false),
                    External_Thinning_InspectionEffectiveness = table.Column<string>(maxLength: 100, nullable: true),
                    Cracking_NoofInspection = table.Column<int>(nullable: false),
                    Cracking_InspectionEffectiveness = table.Column<string>(maxLength: 100, nullable: true),
                    Cracking_LastInspectionDate = table.Column<DateTime>(type: "datetime", nullable: true),
                    PipeSupportQuality = table.Column<string>(maxLength: 100, nullable: true),
                    HSE_COF_FluidCategory_Flammability = table.Column<string>(maxLength: 100, nullable: true),
                    HSE_COF_FluidCategory_Toxicity = table.Column<string>(maxLength: 100, nullable: true),
                    VolumeofEquipment = table.Column<decimal>(type: "decimal(12,3)", nullable: false),
                    InventoryMass = table.Column<decimal>(type: "decimal(12,3)", nullable: false),
                    MaxInspectionIntervalActivation = table.Column<bool>(nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ME_Components", x => x.StaticComponentID);
                    table.ForeignKey(
                        name: "FK_ME_Components_Areas_AreaID",
                        column: x => x.AreaID,
                        principalTable: "Areas",
                        principalColumn: "ID",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "ME_FluidHMBDatas",
                columns: table => new
                {
                    ID = table.Column<int>(nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    AreaId = table.Column<int>(nullable: false),
                    StreamNo = table.Column<string>(maxLength: 50, nullable: true),
                    StreamDesc = table.Column<string>(maxLength: 350, nullable: true),
                    Temperature = table.Column<decimal>(type: "decimal(12,3)", nullable: false),
                    Pressure = table.Column<decimal>(type: "decimal(12,3)", nullable: false),
                    MassFlow = table.Column<decimal>(type: "decimal(12,3)", nullable: false),
                    MW = table.Column<decimal>(type: "decimal(12,3)", nullable: false),
                    MassDensity = table.Column<decimal>(type: "decimal(12,3)", nullable: false),
                    PCO2 = table.Column<decimal>(type: "decimal(12,3)", nullable: false),
                    PH2S = table.Column<decimal>(type: "decimal(12,3)", nullable: false),
                    H2S = table.Column<decimal>(type: "decimal(12,4)", nullable: false),
                    CO2 = table.Column<decimal>(type: "decimal(12,4)", nullable: false),
                    H2O = table.Column<decimal>(type: "decimal(12,4)", nullable: false),
                    RepFluid = table.Column<string>(maxLength: 100, nullable: true),
                    Phase = table.Column<string>(maxLength: 150, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ME_FluidHMBDatas", x => x.ID);
                    table.ForeignKey(
                        name: "FK_ME_FluidHMBDatas_Areas_AreaId",
                        column: x => x.AreaId,
                        principalTable: "Areas",
                        principalColumn: "ID",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Pipelines",
                columns: table => new
                {
                    PipelineId = table.Column<int>(nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    AreaID = table.Column<int>(nullable: false),
                    PipelineName = table.Column<string>(maxLength: 500, nullable: true),
                    FuncLoc = table.Column<string>(maxLength: 150, nullable: true),
                    ServiceName = table.Column<string>(maxLength: 500, nullable: true),
                    DesignCode = table.Column<string>(maxLength: 500, nullable: true),
                    Length = table.Column<decimal>(type: "decimal(12,3)", nullable: false),
                    DesignLife = table.Column<int>(nullable: false),
                    YearBuild = table.Column<int>(nullable: false),
                    MaterialGrade = table.Column<string>(maxLength: 500, nullable: true),
                    SMYS = table.Column<decimal>(type: "decimal(12,3)", nullable: false),
                    OutsideDiameter = table.Column<decimal>(type: "decimal(12,3)", nullable: false),
                    DesignPressure = table.Column<decimal>(type: "decimal(12,3)", nullable: false),
                    DesignTemperature = table.Column<decimal>(type: "decimal(12,3)", nullable: false),
                    MAOP = table.Column<decimal>(type: "decimal(12,3)", nullable: false),
                    People = table.Column<string>(maxLength: 500, nullable: true),
                    Asset_Production = table.Column<string>(maxLength: 500, nullable: true),
                    Environment = table.Column<string>(maxLength: 500, nullable: true),
                    Reputation = table.Column<string>(maxLength: 500, nullable: true),
                    ConsequenceOfFailureRemarks = table.Column<string>(maxLength: 500, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Pipelines", x => x.PipelineId);
                    table.ForeignKey(
                        name: "FK_Pipelines_Areas_AreaID",
                        column: x => x.AreaID,
                        principalTable: "Areas",
                        principalColumn: "ID",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Platforms",
                columns: table => new
                {
                    PlatformId = table.Column<int>(nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(maxLength: 200, nullable: true),
                    PlatformType = table.Column<string>(maxLength: 350, nullable: true),
                    PlatformFunction = table.Column<string>(maxLength: 350, nullable: true),
                    YearBuild = table.Column<int>(nullable: false),
                    YearOperation = table.Column<int>(nullable: false),
                    AreaId = table.Column<int>(nullable: false),
                    Coordinate = table.Column<string>(maxLength: 150, nullable: true),
                    DesignLife = table.Column<int>(nullable: false),
                    ServiceLife = table.Column<int>(nullable: false),
                    YearRequalification = table.Column<int>(nullable: false),
                    ServiceLifeExtension = table.Column<int>(nullable: false),
                    NextRequalification = table.Column<int>(nullable: false),
                    BracingCombination = table.Column<string>(maxLength: 250, nullable: true),
                    LowestDeckElevation = table.Column<decimal>(type: "decimal(12,3)", nullable: false),
                    NoOfLegs = table.Column<int>(nullable: false),
                    NoPiles = table.Column<int>(nullable: false),
                    GroutedPiles = table.Column<string>(maxLength: 250, nullable: true),
                    OilProduction = table.Column<decimal>(type: "decimal(12,3)", nullable: false),
                    GasProduction = table.Column<decimal>(type: "decimal(12,3)", nullable: false),
                    GasLift = table.Column<decimal>(type: "decimal(12,3)", nullable: false),
                    CathodicProtection = table.Column<string>(maxLength: 250, nullable: true),
                    SubStructreWeight = table.Column<decimal>(type: "decimal(12,3)", nullable: false),
                    TopsideWeight = table.Column<decimal>(type: "decimal(12,3)", nullable: false),
                    EquipmentWeight = table.Column<decimal>(type: "decimal(12,3)", nullable: false),
                    PileWeight = table.Column<decimal>(type: "decimal(12,3)", nullable: false),
                    ScourDepth = table.Column<decimal>(type: "decimal(12,3)", nullable: false),
                    ImageUrl = table.Column<string>(maxLength: 1000, nullable: true),
                    ScourDepthRemarks = table.Column<string>(type: "TEXT", maxLength: 350, nullable: true),
                    OverviewRemarks = table.Column<string>(type: "TEXT", maxLength: 550, nullable: true),
                    ConsequenceRemarks = table.Column<string>(type: "TEXT", maxLength: 550, nullable: true),
                    ReportFilesRemarks = table.Column<string>(type: "TEXT", maxLength: 550, nullable: true),
                    DesignRemarks = table.Column<string>(type: "TEXT", maxLength: 550, nullable: true),
                    StructureAnalysisRemarks = table.Column<string>(type: "TEXT", maxLength: 450, nullable: true),
                    NumOfPeopleOnBoard = table.Column<int>(nullable: false),
                    NumOfPeopleOnBoardDescription = table.Column<string>(maxLength: 350, nullable: true),
                    SpillPeriod = table.Column<decimal>(type: "decimal(12,3)", nullable: false),
                    TotalOilSpill = table.Column<decimal>(type: "decimal(12,3)", nullable: false),
                    EnvironmentalImpact = table.Column<string>(maxLength: 250, nullable: true),
                    EnvironmentalDescription = table.Column<string>(maxLength: 550, nullable: true),
                    TotalProduction = table.Column<decimal>(type: "decimal(25,3)", nullable: false),
                    TotalProductionLoss = table.Column<decimal>(type: "decimal(25,3)", nullable: false),
                    TotalFacility = table.Column<decimal>(type: "decimal(25,3)", nullable: false),
                    TotalFacilityLoss = table.Column<decimal>(type: "decimal(25,3)", nullable: false),
                    FuncLoc = table.Column<string>(maxLength: 150, nullable: true),
                    ProductionLossImpact = table.Column<string>(maxLength: 250, nullable: true),
                    ReplacementPeriod = table.Column<int>(nullable: false),
                    BusinessReputationImpact = table.Column<string>(maxLength: 250, nullable: true),
                    BusinessReputationImpactDescription = table.Column<string>(maxLength: 550, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Platforms", x => x.PlatformId);
                    table.ForeignKey(
                        name: "FK_Platforms_Areas_AreaId",
                        column: x => x.AreaId,
                        principalTable: "Areas",
                        principalColumn: "ID",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "RcmAssets",
                columns: table => new
                {
                    ID = table.Column<int>(nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    AreaID = table.Column<int>(nullable: false),
                    SAPNumber = table.Column<int>(nullable: true),
                    FuncLoc = table.Column<string>(maxLength: 150, nullable: true),
                    ReferenceNumber = table.Column<string>(maxLength: 150, nullable: true),
                    Name = table.Column<string>(maxLength: 150, nullable: true),
                    PartNumber = table.Column<string>(maxLength: 150, nullable: true),
                    AlternatePartNumber = table.Column<string>(maxLength: 150, nullable: true),
                    Description = table.Column<string>(maxLength: 250, nullable: true),
                    Comments = table.Column<string>(type: "TEXT", maxLength: 250, nullable: true),
                    Supplier = table.Column<string>(maxLength: 150, nullable: true),
                    SimilarTo = table.Column<string>(maxLength: 150, nullable: true),
                    URD = table.Column<string>(maxLength: 150, nullable: true),
                    ReliabilityModel = table.Column<string>(maxLength: 150, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_RcmAssets", x => x.ID);
                    table.ForeignKey(
                        name: "FK_RcmAssets_Areas_AreaID",
                        column: x => x.AreaID,
                        principalTable: "Areas",
                        principalColumn: "ID",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Pipeline_MethodologyInspections",
                columns: table => new
                {
                    ID = table.Column<int>(nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    PipelineMethodologyId = table.Column<int>(nullable: false),
                    InspectionMethod = table.Column<string>(maxLength: 250, nullable: true),
                    InspectionScope = table.Column<string>(maxLength: 50, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Pipeline_MethodologyInspections", x => x.ID);
                    table.ForeignKey(
                        name: "FK_Pipeline_MethodologyInspections_Pipeline_Methodologies_PipelineMethodologyId",
                        column: x => x.PipelineMethodologyId,
                        principalTable: "Pipeline_Methodologies",
                        principalColumn: "ID",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Pipeline_RbiRuns",
                columns: table => new
                {
                    ID = table.Column<int>(nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Title = table.Column<string>(maxLength: 250, nullable: true),
                    CreatedOn = table.Column<DateTime>(nullable: true),
                    CreatedBy = table.Column<string>(nullable: true),
                    ModifiedOn = table.Column<DateTime>(nullable: true),
                    ModifiedBy = table.Column<string>(nullable: true),
                    Remarks = table.Column<string>(type: "TEXT", nullable: false),
                    PipelineMethodologyId = table.Column<int>(nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Pipeline_RbiRuns", x => x.ID);
                    table.ForeignKey(
                        name: "FK_Pipeline_RbiRuns_Pipeline_Methodologies_PipelineMethodologyId",
                        column: x => x.PipelineMethodologyId,
                        principalTable: "Pipeline_Methodologies",
                        principalColumn: "ID",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Platform_RBIAssesmentScores",
                columns: table => new
                {
                    ID = table.Column<int>(nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Description = table.Column<string>(maxLength: 350, nullable: true),
                    Bin = table.Column<int>(nullable: false),
                    BinLetter = table.Column<string>(maxLength: 5, nullable: true),
                    Upper = table.Column<decimal>(type: "decimal(12,3)", nullable: true),
                    Lower = table.Column<decimal>(type: "decimal(12,3)", nullable: true),
                    AssesmentType = table.Column<string>(maxLength: 350, nullable: true),
                    PlatformMethodologyID = table.Column<int>(nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Platform_RBIAssesmentScores", x => x.ID);
                    table.ForeignKey(
                        name: "FK_Platform_RBIAssesmentScores_Platform_Methodologies_PlatformMethodologyID",
                        column: x => x.PlatformMethodologyID,
                        principalTable: "Platform_Methodologies",
                        principalColumn: "PlatformMethodologyID",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Platform_ScoreWeights",
                columns: table => new
                {
                    ID = table.Column<int>(nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Category = table.Column<string>(maxLength: 350, nullable: true),
                    CategoryWeight = table.Column<decimal>(type: "decimal(12,3)", nullable: true),
                    CategoryType = table.Column<string>(maxLength: 250, nullable: true),
                    PlatformMethodologyID = table.Column<int>(nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Platform_ScoreWeights", x => x.ID);
                    table.ForeignKey(
                        name: "FK_Platform_ScoreWeights_Platform_Methodologies_PlatformMethodologyID",
                        column: x => x.PlatformMethodologyID,
                        principalTable: "Platform_Methodologies",
                        principalColumn: "PlatformMethodologyID",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "WorkOrders",
                columns: table => new
                {
                    ID = table.Column<int>(nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    WorkOrderNumber = table.Column<string>(maxLength: 200, nullable: true),
                    SyncOperationID = table.Column<int>(nullable: false),
                    SAPNumber = table.Column<string>(maxLength: 100, nullable: true),
                    Status = table.Column<string>(maxLength: 100, nullable: true),
                    CreatedOn = table.Column<DateTime>(nullable: false),
                    ActionLog = table.Column<string>(type: "TEXT", nullable: true),
                    TaskList = table.Column<string>(type: "TEXT", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_WorkOrders", x => x.ID);
                    table.ForeignKey(
                        name: "FK_WorkOrders_SyncOperations_SyncOperationID",
                        column: x => x.SyncOperationID,
                        principalTable: "SyncOperations",
                        principalColumn: "ID",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "UserRoles",
                columns: table => new
                {
                    ID = table.Column<int>(nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    UserID = table.Column<int>(nullable: true),
                    RoleID = table.Column<int>(nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_UserRoles", x => x.ID);
                    table.ForeignKey(
                        name: "FK_UserRoles_Roles_RoleID",
                        column: x => x.RoleID,
                        principalTable: "Roles",
                        principalColumn: "ID",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_UserRoles_Users_UserID",
                        column: x => x.UserID,
                        principalTable: "Users",
                        principalColumn: "ID",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "Equipments",
                columns: table => new
                {
                    ID = table.Column<int>(nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    FunctionalLocationID = table.Column<int>(nullable: true),
                    FuncLoc = table.Column<string>(maxLength: 150, nullable: false),
                    SAPNumber = table.Column<string>(maxLength: 100, nullable: true),
                    Description = table.Column<string>(maxLength: 500, nullable: true),
                    Installed = table.Column<bool>(nullable: false),
                    Class = table.Column<string>(maxLength: 18, nullable: true),
                    ObjectType = table.Column<string>(maxLength: 10, nullable: true),
                    Manufacturer = table.Column<string>(maxLength: 30, nullable: true),
                    ModelNumber = table.Column<string>(maxLength: 20, nullable: true),
                    SinasNo = table.Column<string>(maxLength: 25, nullable: true),
                    PlannerGroup = table.Column<string>(maxLength: 5, nullable: true),
                    MainWorkCenter = table.Column<string>(maxLength: 10, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Equipments", x => x.ID);
                    table.ForeignKey(
                        name: "FK_Equipments_FunctionalLocations_FunctionalLocationID",
                        column: x => x.FunctionalLocationID,
                        principalTable: "FunctionalLocations",
                        principalColumn: "ID",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "ME_ComponentCofs",
                columns: table => new
                {
                    ComponentCofID = table.Column<int>(nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    StaticComponentID = table.Column<int>(nullable: true),
                    FluidCategoryFlamability = table.Column<string>(maxLength: 200, nullable: true),
                    FluidCategoryToxicity = table.Column<string>(maxLength: 200, nullable: true),
                    DaysToRepair = table.Column<decimal>(type: "decimal(12,3)", nullable: false),
                    DailyProductionLost = table.Column<decimal>(type: "decimal(12,3)", nullable: false),
                    RepairCost = table.Column<decimal>(type: "decimal(12,3)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ME_ComponentCofs", x => x.ComponentCofID);
                    table.ForeignKey(
                        name: "FK_ME_ComponentCofs_ME_Components_StaticComponentID",
                        column: x => x.StaticComponentID,
                        principalTable: "ME_Components",
                        principalColumn: "StaticComponentID",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "ME_ComponentInspections",
                columns: table => new
                {
                    ID = table.Column<int>(nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    StaticComponentID = table.Column<int>(nullable: false),
                    IsActive = table.Column<bool>(nullable: false),
                    InternalThinningMeasuredThickness = table.Column<decimal>(type: "decimal(12,3)", nullable: false),
                    InternalThinningInspectionDate = table.Column<DateTime>(nullable: false),
                    InternalThinningNumberOfInspection = table.Column<int>(nullable: false),
                    InternalThinningInspectionEffectiveness = table.Column<string>(maxLength: 10, nullable: true),
                    ExternalThinningPaintingCondition = table.Column<string>(maxLength: 100, nullable: true),
                    ExternalThinningCrMethod = table.Column<string>(maxLength: 100, nullable: true),
                    ExternalThinningInsulationCondition = table.Column<string>(maxLength: 100, nullable: true),
                    ExternalThinningMeasuredExternalCr = table.Column<decimal>(type: "decimal(12,3)", nullable: false),
                    ExternalThinningEstimatedExternalCr = table.Column<decimal>(type: "decimal(12,3)", nullable: false),
                    ExternalThinningNoOfInspection = table.Column<decimal>(type: "decimal(12,3)", nullable: false),
                    ExternalThinningInspectionEffectiveness = table.Column<string>(maxLength: 100, nullable: true),
                    CrackingNoOfInspection = table.Column<int>(nullable: false),
                    CrackingInspectionEffectiveness = table.Column<string>(maxLength: 100, nullable: true),
                    CrackingLastInspectionDate = table.Column<DateTime>(nullable: false),
                    MechanicalComponentStaticComponentID = table.Column<int>(nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ME_ComponentInspections", x => x.ID);
                    table.ForeignKey(
                        name: "FK_ME_ComponentInspections_ME_Components_MechanicalComponentStaticComponentID",
                        column: x => x.MechanicalComponentStaticComponentID,
                        principalTable: "ME_Components",
                        principalColumn: "StaticComponentID",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "ME_ComponentPofs",
                columns: table => new
                {
                    ID = table.Column<int>(nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    StaticComponentID = table.Column<int>(nullable: true),
                    InternalThinning = table.Column<bool>(nullable: false),
                    ExternalThinning = table.Column<bool>(nullable: false),
                    MechanicalFatique = table.Column<bool>(nullable: false),
                    Cracking = table.Column<bool>(nullable: false),
                    GFF = table.Column<decimal>(type: "decimal(12,3)", nullable: false),
                    InternalThinningMechanism = table.Column<string>(maxLength: 100, nullable: true),
                    CRMethod = table.Column<string>(maxLength: 100, nullable: true),
                    CalculatedCR = table.Column<decimal>(type: "decimal(12,3)", nullable: false),
                    LastInspectionDate = table.Column<DateTime>(nullable: false),
                    NoOfInspection = table.Column<int>(nullable: false),
                    InspectionEffectiveness = table.Column<string>(maxLength: 10, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ME_ComponentPofs", x => x.ID);
                    table.ForeignKey(
                        name: "FK_ME_ComponentPofs_ME_Components_StaticComponentID",
                        column: x => x.StaticComponentID,
                        principalTable: "ME_Components",
                        principalColumn: "StaticComponentID",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "Pipeline_Sections",
                columns: table => new
                {
                    PipelineSectionID = table.Column<int>(nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    PipelineId = table.Column<int>(nullable: false),
                    PipelineType = table.Column<string>(maxLength: 100, nullable: true),
                    Section = table.Column<string>(maxLength: 500, nullable: true),
                    PipelineDataRemarks = table.Column<string>(type: "TEXT", nullable: true),
                    NominalThickness = table.Column<decimal>(type: "decimal(12,3)", nullable: false),
                    InspectionYear = table.Column<int>(nullable: false),
                    DesignFactor = table.Column<decimal>(type: "decimal(12,3)", nullable: false),
                    Patrol = table.Column<string>(maxLength: 500, nullable: true),
                    PublicAwarenessProgram = table.Column<string>(type: "TEXT", nullable: true),
                    ExternalInspection = table.Column<string>(maxLength: 500, nullable: true),
                    CPSurveryStatus = table.Column<string>(maxLength: 500, nullable: true),
                    tPrevious = table.Column<decimal>(type: "decimal(12,3)", nullable: false),
                    YeartPrevious = table.Column<decimal>(type: "decimal(12,3)", nullable: false),
                    tActual = table.Column<decimal>(type: "decimal(12,3)", nullable: false),
                    YeartActual = table.Column<decimal>(type: "decimal(12,3)", nullable: false),
                    RLShortTerm = table.Column<decimal>(type: "decimal(12,3)", nullable: false),
                    RLLongTerm = table.Column<decimal>(type: "decimal(12,3)", nullable: false),
                    AtmosphericCorrosion_Susceptibility = table.Column<string>(maxLength: 100, nullable: true),
                    GalvanicCorrosion_Susceptibility = table.Column<string>(maxLength: 100, nullable: true),
                    ErrosionCorrosion_Susceptibility = table.Column<string>(maxLength: 100, nullable: true),
                    COCorrosion_Susceptibility = table.Column<string>(maxLength: 100, nullable: true),
                    H2SCorrosion_Susceptibility = table.Column<string>(maxLength: 100, nullable: true),
                    MIC_Susceptibility = table.Column<string>(maxLength: 100, nullable: true),
                    SCCSSC_Susceptibility = table.Column<string>(maxLength: 100, nullable: true),
                    StrayCurrentCorrosion_Susceptibility = table.Column<string>(maxLength: 100, nullable: true),
                    AtmosphericCorrosion_InspectionEffectiveness = table.Column<string>(maxLength: 100, nullable: true),
                    GalvanicCorrosion_InspectionEffectiveness = table.Column<string>(maxLength: 100, nullable: true),
                    ErrosionCorrosion_InspectionEffectiveness = table.Column<string>(maxLength: 100, nullable: true),
                    COCorrosion_InspectionEffectiveness = table.Column<string>(maxLength: 100, nullable: true),
                    H2SCorrosion_InspectionEffectiveness = table.Column<string>(maxLength: 100, nullable: true),
                    MIC_InspectionEffectiveness = table.Column<string>(maxLength: 100, nullable: true),
                    SCCSSC_InspectionEffectiveness = table.Column<string>(maxLength: 100, nullable: true),
                    StrayCurrentCorrosion_InspectionEffectiveness = table.Column<string>(maxLength: 100, nullable: true),
                    PressureCycling = table.Column<decimal>(type: "decimal(12,3)", nullable: false),
                    CleaningPigging = table.Column<string>(maxLength: 500, nullable: true),
                    HSEManagementSystem = table.Column<decimal>(type: "decimal(12,3)", nullable: false),
                    PipelineOperationRemarks = table.Column<string>(type: "TEXT", nullable: true),
                    PipelineCrossing = table.Column<string>(maxLength: 500, nullable: true),
                    LeakHistory = table.Column<string>(maxLength: 500, nullable: true),
                    Debris = table.Column<string>(maxLength: 500, nullable: true),
                    ActivityLevel = table.Column<string>(maxLength: 500, nullable: true),
                    PipelineConditionRemarks = table.Column<string>(type: "TEXT", nullable: true),
                    Seismic = table.Column<decimal>(type: "decimal(12,3)", nullable: false),
                    Length = table.Column<decimal>(type: "decimal(12,3)", nullable: false),
                    Stability = table.Column<string>(maxLength: 200, nullable: true),
                    AboveGroundFacility = table.Column<string>(maxLength: 500, nullable: true),
                    AtmosphericExposure = table.Column<string>(maxLength: 500, nullable: true),
                    CoatingCondition = table.Column<string>(maxLength: 500, nullable: true),
                    ClampCondition = table.Column<string>(type: "TEXT", nullable: true),
                    SubSurfaceCotaingCondition = table.Column<string>(maxLength: 500, nullable: true),
                    RightOfWayCondition = table.Column<string>(maxLength: 500, nullable: true),
                    GroundMovement = table.Column<string>(maxLength: 500, nullable: true),
                    Support = table.Column<string>(maxLength: 500, nullable: true),
                    RiserProtection = table.Column<string>(type: "TEXT", nullable: true),
                    MaxOperatingPressure = table.Column<decimal>(type: "decimal(12,3)", nullable: false),
                    OperatingPressure = table.Column<decimal>(type: "decimal(12,3)", nullable: false),
                    MaxOperatingTemperature = table.Column<decimal>(type: "decimal(12,3)", nullable: false),
                    OperatingTemperature = table.Column<decimal>(type: "decimal(12,3)", nullable: false),
                    GasFlowrate = table.Column<decimal>(type: "decimal(12,3)", nullable: false),
                    OilFlowrate = table.Column<decimal>(type: "decimal(12,3)", nullable: false),
                    WaterFlowrate = table.Column<decimal>(type: "decimal(12,3)", nullable: false),
                    Total = table.Column<decimal>(type: "decimal(12,3)", nullable: false),
                    CorrosionAllowance = table.Column<decimal>(type: "decimal(12,3)", nullable: false),
                    CathodicProtectionSystem = table.Column<string>(maxLength: 500, nullable: true),
                    ExternalCoatingType = table.Column<string>(maxLength: 500, nullable: true),
                    ExternalCoatingThickness = table.Column<decimal>(type: "decimal(12,3)", nullable: false),
                    ConcreteCoatingThickness = table.Column<decimal>(type: "decimal(12,3)", nullable: false),
                    InternalCoatingType = table.Column<string>(maxLength: 500, nullable: true),
                    InternalCoatingThickness = table.Column<decimal>(type: "decimal(12,3)", nullable: false),
                    InternalCorrosionPrevention = table.Column<string>(maxLength: 500, nullable: true),
                    SafetySystem = table.Column<string>(maxLength: 500, nullable: true),
                    Rating = table.Column<decimal>(type: "decimal(12,3)", nullable: false),
                    WaterDepth = table.Column<decimal>(type: "decimal(12,3)", nullable: false),
                    Cover = table.Column<string>(maxLength: 500, nullable: true),
                    RightOfWay = table.Column<decimal>(type: "decimal(12,3)", nullable: false),
                    DepthOfCover = table.Column<decimal>(type: "decimal(12,3)", nullable: false),
                    PredictionYear = table.Column<int>(nullable: false),
                    PercentDepth = table.Column<decimal>(type: "decimal(12,3)", nullable: false),
                    MetalLossLength = table.Column<decimal>(type: "decimal(12,3)", nullable: false),
                    Width = table.Column<decimal>(type: "decimal(12,3)", nullable: false),
                    AbsoluteDistance = table.Column<string>(maxLength: 100, nullable: true),
                    People = table.Column<string>(type: "TEXT", maxLength: 500, nullable: true),
                    Asset_Production = table.Column<string>(type: "TEXT", maxLength: 500, nullable: true),
                    Environment = table.Column<string>(type: "TEXT", maxLength: 500, nullable: true),
                    Reputation = table.Column<string>(type: "TEXT", maxLength: 500, nullable: true),
                    ConsequenceOfFailureRemarks = table.Column<string>(type: "TEXT", maxLength: 500, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Pipeline_Sections", x => x.PipelineSectionID);
                    table.ForeignKey(
                        name: "FK_Pipeline_Sections_Pipelines_PipelineId",
                        column: x => x.PipelineId,
                        principalTable: "Pipelines",
                        principalColumn: "PipelineId",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Platform_AnomalyRegisters",
                columns: table => new
                {
                    ID = table.Column<int>(nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    RecommendationNo = table.Column<string>(maxLength: 200, nullable: true),
                    LastInspectionDate = table.Column<DateTime>(nullable: false),
                    LastInspectionYear = table.Column<int>(nullable: false),
                    EquipmentType = table.Column<string>(maxLength: 500, nullable: true),
                    ProcessComponent = table.Column<string>(maxLength: 500, nullable: true),
                    TagNumber = table.Column<string>(maxLength: 500, nullable: true),
                    EquipmentDescription = table.Column<string>(maxLength: 500, nullable: true),
                    Findings = table.Column<string>(maxLength: 500, nullable: true),
                    Recommendation = table.Column<string>(maxLength: 500, nullable: true),
                    Priority = table.Column<string>(maxLength: 150, nullable: true),
                    Status = table.Column<string>(maxLength: 150, nullable: true),
                    CloseDate = table.Column<DateTime>(nullable: true),
                    ReportFileId = table.Column<int>(nullable: false),
                    PlatformId = table.Column<int>(nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Platform_AnomalyRegisters", x => x.ID);
                    table.ForeignKey(
                        name: "FK_Platform_AnomalyRegisters_Platforms_PlatformId",
                        column: x => x.PlatformId,
                        principalTable: "Platforms",
                        principalColumn: "PlatformId",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Platform_CurrentDatas",
                columns: table => new
                {
                    ID = table.Column<int>(nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Depth = table.Column<double>(nullable: false),
                    Year1 = table.Column<double>(nullable: false),
                    Year100 = table.Column<double>(nullable: false),
                    PlatformId = table.Column<int>(nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Platform_CurrentDatas", x => x.ID);
                    table.ForeignKey(
                        name: "FK_Platform_CurrentDatas_Platforms_PlatformId",
                        column: x => x.PlatformId,
                        principalTable: "Platforms",
                        principalColumn: "PlatformId",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "Platform_Dependencies",
                columns: table => new
                {
                    ID = table.Column<int>(nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    PlatformId = table.Column<int>(nullable: false),
                    DependantPlatformId = table.Column<int>(nullable: false),
                    OilProduction = table.Column<decimal>(type: "decimal(12,3)", nullable: true),
                    GasProduction = table.Column<decimal>(type: "decimal(12,3)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Platform_Dependencies", x => x.ID);
                    table.ForeignKey(
                        name: "FK_Platform_Dependencies_Platforms_PlatformId",
                        column: x => x.PlatformId,
                        principalTable: "Platforms",
                        principalColumn: "PlatformId",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Platform_FatiqueLifeAnalysis",
                columns: table => new
                {
                    ID = table.Column<int>(nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    PlatformId = table.Column<int>(nullable: false),
                    JointID = table.Column<string>(maxLength: 250, nullable: true),
                    Member = table.Column<string>(maxLength: 250, nullable: true),
                    MemberType = table.Column<string>(maxLength: 250, nullable: true),
                    Location = table.Column<string>(maxLength: 250, nullable: true),
                    ActualYears = table.Column<decimal>(type: "decimal(12,3)", nullable: false),
                    TargetYears = table.Column<decimal>(type: "decimal(12,3)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Platform_FatiqueLifeAnalysis", x => x.ID);
                    table.ForeignKey(
                        name: "FK_Platform_FatiqueLifeAnalysis_Platforms_PlatformId",
                        column: x => x.PlatformId,
                        principalTable: "Platforms",
                        principalColumn: "PlatformId",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Platform_InspectionDatas",
                columns: table => new
                {
                    InspectionDataID = table.Column<int>(nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    InspectionLevel = table.Column<string>(maxLength: 300, nullable: true),
                    InspectionYear = table.Column<int>(nullable: false),
                    IsActive = table.Column<bool>(nullable: false),
                    PlatformId = table.Column<int>(nullable: false),
                    MechanicalDamage = table.Column<string>(maxLength: 1000, nullable: true),
                    FloodedMembers = table.Column<string>(maxLength: 1000, nullable: true),
                    Crack = table.Column<string>(maxLength: 1000, nullable: true),
                    NumOfMechanicalDamage = table.Column<int>(nullable: false),
                    NumOfCrack = table.Column<int>(nullable: false),
                    NumOfFloodedMembers = table.Column<int>(nullable: false),
                    InspectionRemarks = table.Column<string>(maxLength: 550, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Platform_InspectionDatas", x => x.InspectionDataID);
                    table.ForeignKey(
                        name: "FK_Platform_InspectionDatas_Platforms_PlatformId",
                        column: x => x.PlatformId,
                        principalTable: "Platforms",
                        principalColumn: "PlatformId",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Platform_MarineGrowthDatas",
                columns: table => new
                {
                    ID = table.Column<int>(nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Level = table.Column<string>(maxLength: 250, nullable: false),
                    Elevation = table.Column<string>(maxLength: 250, nullable: false),
                    Thickness = table.Column<decimal>(type: "decimal(12,3)", nullable: false),
                    PlatformId = table.Column<int>(nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Platform_MarineGrowthDatas", x => x.ID);
                    table.ForeignKey(
                        name: "FK_Platform_MarineGrowthDatas_Platforms_PlatformId",
                        column: x => x.PlatformId,
                        principalTable: "Platforms",
                        principalColumn: "PlatformId",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Platform_PileCapacityAnalyses",
                columns: table => new
                {
                    ID = table.Column<int>(nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Leg = table.Column<string>(maxLength: 350, nullable: true),
                    PilePenetration = table.Column<decimal>(type: "decimal(12,3)", nullable: false),
                    DesignCapacity = table.Column<decimal>(type: "decimal(12,3)", nullable: false),
                    TotalImposedLoad = table.Column<decimal>(type: "decimal(12,3)", nullable: false),
                    PlatformId = table.Column<int>(nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Platform_PileCapacityAnalyses", x => x.ID);
                    table.ForeignKey(
                        name: "FK_Platform_PileCapacityAnalyses_Platforms_PlatformId",
                        column: x => x.PlatformId,
                        principalTable: "Platforms",
                        principalColumn: "PlatformId",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Platform_RBIAssesments",
                columns: table => new
                {
                    AssesmentDataID = table.Column<int>(nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    AssesmentRunID = table.Column<int>(nullable: false),
                    PlatformId = table.Column<int>(nullable: false),
                    RiskLevel = table.Column<string>(maxLength: 350, nullable: true),
                    InspectionInterval = table.Column<string>(maxLength: 350, nullable: true),
                    LofCategory = table.Column<string>(maxLength: 100, nullable: true),
                    CofCategory = table.Column<string>(maxLength: 100, nullable: true),
                    LofBin = table.Column<int>(nullable: false),
                    CofBin = table.Column<int>(nullable: false),
                    LastInspectionYear = table.Column<int>(nullable: false),
                    LastInspectionLevel = table.Column<string>(maxLength: 300, nullable: true),
                    L1 = table.Column<bool>(nullable: false),
                    L2 = table.Column<bool>(nullable: false),
                    L3 = table.Column<bool>(nullable: false),
                    L4 = table.Column<bool>(nullable: false),
                    DesignScore = table.Column<decimal>(type: "decimal(12,3)", nullable: false),
                    ConditionScore = table.Column<decimal>(type: "decimal(12,3)", nullable: false),
                    LoadingScore = table.Column<decimal>(type: "decimal(12,3)", nullable: false),
                    EnvironmentalScore = table.Column<string>(maxLength: 50, nullable: true),
                    AssetProductionScore = table.Column<string>(maxLength: 50, nullable: true),
                    PeopleScore = table.Column<string>(maxLength: 50, nullable: true),
                    BusinessReputationScore = table.Column<string>(maxLength: 50, nullable: true),
                    AssesmentRemarks = table.Column<string>(maxLength: 550, nullable: true),
                    Year = table.Column<int>(nullable: false),
                    CreatedOn = table.Column<DateTime>(nullable: true),
                    CreatedBy = table.Column<string>(maxLength: 350, nullable: true),
                    ModifiedOn = table.Column<DateTime>(nullable: true),
                    ModifiedBy = table.Column<string>(maxLength: 350, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Platform_RBIAssesments", x => x.AssesmentDataID);
                    table.ForeignKey(
                        name: "FK_Platform_RBIAssesments_Platform_RBIAssesmentRuns_AssesmentRunID",
                        column: x => x.AssesmentRunID,
                        principalTable: "Platform_RBIAssesmentRuns",
                        principalColumn: "ID",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_Platform_RBIAssesments_Platforms_PlatformId",
                        column: x => x.PlatformId,
                        principalTable: "Platforms",
                        principalColumn: "PlatformId",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Platform_ReportFiles",
                columns: table => new
                {
                    ID = table.Column<int>(nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Title = table.Column<string>(maxLength: 350, nullable: false),
                    Year = table.Column<int>(nullable: false),
                    ReportCategory = table.Column<string>(maxLength: 250, nullable: false),
                    DownloadUrl = table.Column<string>(maxLength: 500, nullable: false),
                    PlatformId = table.Column<int>(nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Platform_ReportFiles", x => x.ID);
                    table.ForeignKey(
                        name: "FK_Platform_ReportFiles_Platforms_PlatformId",
                        column: x => x.PlatformId,
                        principalTable: "Platforms",
                        principalColumn: "PlatformId",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Platform_SeismicDatas",
                columns: table => new
                {
                    ID = table.Column<int>(nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Condition = table.Column<string>(nullable: false),
                    PGA = table.Column<decimal>(type: "decimal(5, 3)", nullable: false),
                    PlatformId = table.Column<int>(nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Platform_SeismicDatas", x => x.ID);
                    table.ForeignKey(
                        name: "FK_Platform_SeismicDatas_Platforms_PlatformId",
                        column: x => x.PlatformId,
                        principalTable: "Platforms",
                        principalColumn: "PlatformId",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Platform_WaterDepths",
                columns: table => new
                {
                    ID = table.Column<int>(nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Description = table.Column<string>(maxLength: 300, nullable: false),
                    Year5 = table.Column<decimal>(type: "decimal(12,3)", nullable: true),
                    Year10 = table.Column<decimal>(type: "decimal(12,3)", nullable: true),
                    Year100 = table.Column<decimal>(type: "decimal(12,3)", nullable: true),
                    Year1000 = table.Column<decimal>(type: "decimal(12,3)", nullable: true),
                    PlatformId = table.Column<int>(nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Platform_WaterDepths", x => x.ID);
                    table.ForeignKey(
                        name: "FK_Platform_WaterDepths_Platforms_PlatformId",
                        column: x => x.PlatformId,
                        principalTable: "Platforms",
                        principalColumn: "PlatformId",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Platform_WaveRecords",
                columns: table => new
                {
                    ID = table.Column<int>(nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Description = table.Column<string>(maxLength: 300, nullable: false),
                    Year5 = table.Column<decimal>(type: "decimal(12,3)", nullable: true),
                    Year10 = table.Column<decimal>(type: "decimal(12,3)", nullable: true),
                    Year100 = table.Column<decimal>(type: "decimal(12,3)", nullable: true),
                    Year1000 = table.Column<decimal>(type: "decimal(12,3)", nullable: true),
                    PlatformId = table.Column<int>(nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Platform_WaveRecords", x => x.ID);
                    table.ForeignKey(
                        name: "FK_Platform_WaveRecords_Platforms_PlatformId",
                        column: x => x.PlatformId,
                        principalTable: "Platforms",
                        principalColumn: "PlatformId",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Platform_WeightChanges",
                columns: table => new
                {
                    ID = table.Column<int>(nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Year = table.Column<int>(nullable: false),
                    Description = table.Column<string>(maxLength: 350, nullable: true),
                    Weight = table.Column<decimal>(type: "decimal(12,3)", nullable: false),
                    PlatformId = table.Column<int>(nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Platform_WeightChanges", x => x.ID);
                    table.ForeignKey(
                        name: "FK_Platform_WeightChanges_Platforms_PlatformId",
                        column: x => x.PlatformId,
                        principalTable: "Platforms",
                        principalColumn: "PlatformId",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Platform_WindRecords",
                columns: table => new
                {
                    ID = table.Column<int>(nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Condition = table.Column<string>(maxLength: 250, nullable: true),
                    Velocity = table.Column<double>(nullable: false),
                    PlatformId = table.Column<int>(nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Platform_WindRecords", x => x.ID);
                    table.ForeignKey(
                        name: "FK_Platform_WindRecords_Platforms_PlatformId",
                        column: x => x.PlatformId,
                        principalTable: "Platforms",
                        principalColumn: "PlatformId",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Pipeline_MethodologyInspectionIntervals",
                columns: table => new
                {
                    ID = table.Column<int>(nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    PipelineMethodologyInspectionId = table.Column<int>(nullable: false),
                    MaximumRisk = table.Column<string>(maxLength: 100, nullable: true),
                    Interval = table.Column<int>(nullable: true),
                    TimeUnit = table.Column<string>(maxLength: 100, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Pipeline_MethodologyInspectionIntervals", x => x.ID);
                    table.ForeignKey(
                        name: "FK_Pipeline_MethodologyInspectionIntervals_Pipeline_MethodologyInspections_PipelineMethodologyInspectionId",
                        column: x => x.PipelineMethodologyInspectionId,
                        principalTable: "Pipeline_MethodologyInspections",
                        principalColumn: "ID",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Pipeline_RbiRunItems",
                columns: table => new
                {
                    ID = table.Column<int>(nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    PipelineID = table.Column<int>(nullable: false),
                    PipelineRbiRunID = table.Column<int>(nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Pipeline_RbiRunItems", x => x.ID);
                    table.ForeignKey(
                        name: "FK_Pipeline_RbiRunItems_Pipelines_PipelineID",
                        column: x => x.PipelineID,
                        principalTable: "Pipelines",
                        principalColumn: "PipelineId",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_Pipeline_RbiRunItems_Pipeline_RbiRuns_PipelineRbiRunID",
                        column: x => x.PipelineRbiRunID,
                        principalTable: "Pipeline_RbiRuns",
                        principalColumn: "ID",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Pipeline_3RdDamageFactors",
                columns: table => new
                {
                    DamageFactorID = table.Column<int>(nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    PipelineSectionID = table.Column<int>(nullable: true),
                    ActivityLevelScore = table.Column<int>(nullable: false),
                    DamageHistory = table.Column<string>(nullable: true),
                    DamageHistoryScore = table.Column<int>(nullable: false),
                    RiserProtection = table.Column<string>(nullable: true),
                    RiserProtectionScore = table.Column<int>(nullable: false),
                    DepthOfCover = table.Column<string>(nullable: true),
                    DepthOfCoverScore = table.Column<int>(nullable: false),
                    AboveGroundFacilities = table.Column<string>(nullable: true),
                    AboveGroundFacilitiesScore = table.Column<int>(nullable: false),
                    RightOfWayCondition = table.Column<string>(nullable: true),
                    RightOfWayConditionScore = table.Column<int>(nullable: false),
                    Patrol = table.Column<string>(nullable: true),
                    PatrolScore = table.Column<int>(nullable: false),
                    PublicAwarenessProgram = table.Column<string>(nullable: true),
                    PublicAwarenessProgramScore = table.Column<int>(nullable: false),
                    WaterDepthAndCover = table.Column<string>(nullable: true),
                    WaterDepthAndCoverScore = table.Column<int>(nullable: false),
                    ExternalInspection = table.Column<string>(nullable: true),
                    ExternalInspectionScore = table.Column<int>(nullable: false),
                    DebrisScore = table.Column<int>(nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Pipeline_3RdDamageFactors", x => x.DamageFactorID);
                    table.ForeignKey(
                        name: "FK_Pipeline_3RdDamageFactors_Pipeline_Sections_PipelineSectionID",
                        column: x => x.PipelineSectionID,
                        principalTable: "Pipeline_Sections",
                        principalColumn: "PipelineSectionID",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "Pipeline_CathodicProtections",
                columns: table => new
                {
                    CathodicProtectionID = table.Column<int>(nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    PipelineSectionID = table.Column<int>(nullable: false),
                    KP = table.Column<string>(maxLength: 100, nullable: true),
                    Potential = table.Column<decimal>(type: "decimal(12,3)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Pipeline_CathodicProtections", x => x.CathodicProtectionID);
                    table.ForeignKey(
                        name: "FK_Pipeline_CathodicProtections_Pipeline_Sections_PipelineSectionID",
                        column: x => x.PipelineSectionID,
                        principalTable: "Pipeline_Sections",
                        principalColumn: "PipelineSectionID",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Pipeline_DamageHistories",
                columns: table => new
                {
                    DamageHistoryID = table.Column<int>(nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    PipelineSectionID = table.Column<int>(nullable: false),
                    KP = table.Column<string>(maxLength: 100, nullable: true),
                    Dent = table.Column<decimal>(type: "decimal(12,3)", nullable: false),
                    DentDiameter = table.Column<decimal>(type: "decimal(12,3)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Pipeline_DamageHistories", x => x.DamageHistoryID);
                    table.ForeignKey(
                        name: "FK_Pipeline_DamageHistories_Pipeline_Sections_PipelineSectionID",
                        column: x => x.PipelineSectionID,
                        principalTable: "Pipeline_Sections",
                        principalColumn: "PipelineSectionID",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Pipeline_FreeSpans",
                columns: table => new
                {
                    FreeSpanID = table.Column<int>(nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    PipelineSectionID = table.Column<int>(nullable: false),
                    KP = table.Column<decimal>(type: "decimal(12,3)", nullable: false),
                    SpanLength = table.Column<decimal>(type: "decimal(12,3)", nullable: false),
                    AllowableSpan = table.Column<decimal>(type: "decimal(12,3)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Pipeline_FreeSpans", x => x.FreeSpanID);
                    table.ForeignKey(
                        name: "FK_Pipeline_FreeSpans_Pipeline_Sections_PipelineSectionID",
                        column: x => x.PipelineSectionID,
                        principalTable: "Pipeline_Sections",
                        principalColumn: "PipelineSectionID",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Pipeline_MarineGrowths",
                columns: table => new
                {
                    MarineGrowthID = table.Column<int>(nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    PipelineSectionID = table.Column<int>(nullable: false),
                    WaterDepth = table.Column<decimal>(type: "decimal(12,3)", nullable: false),
                    ActualThickness = table.Column<decimal>(type: "decimal(12,3)", nullable: false),
                    AllowableThickness = table.Column<decimal>(type: "decimal(12,3)", nullable: false),
                    RationMeasuredAllowable = table.Column<decimal>(type: "decimal(12,3)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Pipeline_MarineGrowths", x => x.MarineGrowthID);
                    table.ForeignKey(
                        name: "FK_Pipeline_MarineGrowths_Pipeline_Sections_PipelineSectionID",
                        column: x => x.PipelineSectionID,
                        principalTable: "Pipeline_Sections",
                        principalColumn: "PipelineSectionID",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Pipeline_Stabilities",
                columns: table => new
                {
                    StabilityID = table.Column<int>(nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    PipelineSectionID = table.Column<int>(nullable: false),
                    KP = table.Column<decimal>(type: "decimal(12,3)", nullable: false),
                    YwSg = table.Column<decimal>(type: "decimal(12,3)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Pipeline_Stabilities", x => x.StabilityID);
                    table.ForeignKey(
                        name: "FK_Pipeline_Stabilities_Pipeline_Sections_PipelineSectionID",
                        column: x => x.PipelineSectionID,
                        principalTable: "Pipeline_Sections",
                        principalColumn: "PipelineSectionID",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Platform_InspectionDataAnodeSuveries",
                columns: table => new
                {
                    ID = table.Column<int>(nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ComponentId = table.Column<string>(maxLength: 150, nullable: true),
                    Location = table.Column<string>(maxLength: 250, nullable: true),
                    Condition = table.Column<string>(maxLength: 250, nullable: true),
                    PercentDepletion = table.Column<decimal>(type: "decimal(12,3)", nullable: false),
                    InspectionDataID = table.Column<int>(nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Platform_InspectionDataAnodeSuveries", x => x.ID);
                    table.ForeignKey(
                        name: "FK_Platform_InspectionDataAnodeSuveries_Platform_InspectionDatas_InspectionDataID",
                        column: x => x.InspectionDataID,
                        principalTable: "Platform_InspectionDatas",
                        principalColumn: "InspectionDataID",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Platform_InspectionDataCathodicProtections",
                columns: table => new
                {
                    ID = table.Column<int>(nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ComponentId = table.Column<string>(maxLength: 150, nullable: true),
                    Location = table.Column<string>(maxLength: 250, nullable: true),
                    RPReadingMin = table.Column<decimal>(type: "decimal(12,3)", nullable: true),
                    RPReadingMax = table.Column<decimal>(type: "decimal(12,3)", nullable: true),
                    InspectionDataID = table.Column<int>(nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Platform_InspectionDataCathodicProtections", x => x.ID);
                    table.ForeignKey(
                        name: "FK_Platform_InspectionDataCathodicProtections_Platform_InspectionDatas_InspectionDataID",
                        column: x => x.InspectionDataID,
                        principalTable: "Platform_InspectionDatas",
                        principalColumn: "InspectionDataID",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Platform_InspectionDataMarineGrowths",
                columns: table => new
                {
                    ID = table.Column<int>(nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Elevation = table.Column<string>(maxLength: 250, nullable: true),
                    AllowableLevel = table.Column<string>(maxLength: 250, nullable: true),
                    OC9 = table.Column<decimal>(type: "decimal(12,3)", nullable: false),
                    OC6 = table.Column<decimal>(type: "decimal(12,3)", nullable: false),
                    OC3 = table.Column<decimal>(type: "decimal(12,3)", nullable: false),
                    OC12 = table.Column<decimal>(type: "decimal(12,3)", nullable: false),
                    InspectionDataID = table.Column<int>(nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Platform_InspectionDataMarineGrowths", x => x.ID);
                    table.ForeignKey(
                        name: "FK_Platform_InspectionDataMarineGrowths_Platform_InspectionDatas_InspectionDataID",
                        column: x => x.InspectionDataID,
                        principalTable: "Platform_InspectionDatas",
                        principalColumn: "InspectionDataID",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Platform_InspectionDataScourSurveys",
                columns: table => new
                {
                    ID = table.Column<int>(nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Leg = table.Column<string>(maxLength: 150, nullable: true),
                    Depth = table.Column<decimal>(type: "decimal(12,3)", nullable: false),
                    InspectionDataID = table.Column<int>(nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Platform_InspectionDataScourSurveys", x => x.ID);
                    table.ForeignKey(
                        name: "FK_Platform_InspectionDataScourSurveys_Platform_InspectionDatas_InspectionDataID",
                        column: x => x.InspectionDataID,
                        principalTable: "Platform_InspectionDatas",
                        principalColumn: "InspectionDataID",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Platform_InspectionDataWallThicknes",
                columns: table => new
                {
                    ID = table.Column<int>(nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ComponentId = table.Column<string>(maxLength: 150, nullable: true),
                    Location = table.Column<string>(maxLength: 250, nullable: true),
                    Measurement = table.Column<decimal>(type: "decimal(12,3)", nullable: true),
                    Position = table.Column<string>(maxLength: 250, nullable: true),
                    Nominal = table.Column<decimal>(type: "decimal(12,3)", nullable: true),
                    InspectionDataID = table.Column<int>(nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Platform_InspectionDataWallThicknes", x => x.ID);
                    table.ForeignKey(
                        name: "FK_Platform_InspectionDataWallThicknes_Platform_InspectionDatas_InspectionDataID",
                        column: x => x.InspectionDataID,
                        principalTable: "Platform_InspectionDatas",
                        principalColumn: "InspectionDataID",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Platform_RBIAssesmentDetails",
                columns: table => new
                {
                    ID = table.Column<int>(nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    AssesmentDataID = table.Column<int>(nullable: false),
                    Criteria = table.Column<string>(maxLength: 350, nullable: true),
                    Score = table.Column<decimal>(type: "decimal(12,3)", nullable: false),
                    ScoreLetter = table.Column<string>(maxLength: 5, nullable: true),
                    Weight = table.Column<decimal>(type: "decimal(12,3)", nullable: true),
                    AssesmentType = table.Column<string>(maxLength: 350, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Platform_RBIAssesmentDetails", x => x.ID);
                    table.ForeignKey(
                        name: "FK_Platform_RBIAssesmentDetails_Platform_RBIAssesments_AssesmentDataID",
                        column: x => x.AssesmentDataID,
                        principalTable: "Platform_RBIAssesments",
                        principalColumn: "AssesmentDataID",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Platform_RBIAssesmentInspectionDetails",
                columns: table => new
                {
                    ID = table.Column<int>(nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    InspectionLevel = table.Column<string>(maxLength: 100, nullable: true),
                    Year = table.Column<int>(nullable: false),
                    Inspected = table.Column<bool>(nullable: false),
                    AssesmentDataID = table.Column<int>(nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Platform_RBIAssesmentInspectionDetails", x => x.ID);
                    table.ForeignKey(
                        name: "FK_Platform_RBIAssesmentInspectionDetails_Platform_RBIAssesments_AssesmentDataID",
                        column: x => x.AssesmentDataID,
                        principalTable: "Platform_RBIAssesments",
                        principalColumn: "AssesmentDataID",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Platform_WaveInDecks",
                columns: table => new
                {
                    ID = table.Column<int>(nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    PlatformId = table.Column<int>(nullable: false),
                    Description = table.Column<string>(maxLength: 350, nullable: true),
                    DesignWaterDepthID = table.Column<int>(nullable: true),
                    Year1 = table.Column<decimal>(type: "decimal(12,3)", nullable: true),
                    Year10 = table.Column<decimal>(type: "decimal(12,3)", nullable: true),
                    Year100 = table.Column<decimal>(type: "decimal(12,3)", nullable: true),
                    Year1000 = table.Column<decimal>(type: "decimal(12,3)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Platform_WaveInDecks", x => x.ID);
                    table.ForeignKey(
                        name: "FK_Platform_WaveInDecks_Platform_WaterDepths_DesignWaterDepthID",
                        column: x => x.DesignWaterDepthID,
                        principalTable: "Platform_WaterDepths",
                        principalColumn: "ID",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Platform_WaveInDecks_Platforms_PlatformId",
                        column: x => x.PlatformId,
                        principalTable: "Platforms",
                        principalColumn: "PlatformId",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Pipeline_RbiRunDatas",
                columns: table => new
                {
                    ID = table.Column<int>(nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    PipelineRbiRunItemID = table.Column<int>(nullable: false),
                    InspectionMethod = table.Column<string>(maxLength: 250, nullable: true),
                    InspectionScope = table.Column<string>(maxLength: 50, nullable: true),
                    Interval = table.Column<int>(nullable: true),
                    TimeUnit = table.Column<string>(maxLength: 100, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Pipeline_RbiRunDatas", x => x.ID);
                    table.ForeignKey(
                        name: "FK_Pipeline_RbiRunDatas_Pipeline_RbiRunItems_PipelineRbiRunItemID",
                        column: x => x.PipelineRbiRunItemID,
                        principalTable: "Pipeline_RbiRunItems",
                        principalColumn: "ID",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.InsertData(
                table: "Areas",
                columns: new[] { "ID", "Name" },
                values: new object[] { 1, "BD" });

            migrationBuilder.InsertData(
                table: "PSVComponents",
                columns: new[] { "PSVComponentID", "Area", "AreaID", "ConditionIfNoProtectionEquipmentIsAvailable", "DischargeLocation", "FacilityName", "FailToOpen", "FuncLoc", "HistoryOfChatter", "HistoryOfExcessiveActuationService", "InspectionEffectiveness", "InstallationDate", "InstalledPipingVibration", "Leak", "LeakTestResults", "OperatingPressure", "OperatingRatio", "Overhauled", "Overpressure", "POFTarget", "PSVNo", "PSVOverpressureCase", "PSVType", "PlanDate", "PressureTestResults", "ProtectedEquipment", "ProtectedEquipmentAssetID", "PulsatingCyclicalService", "RbiDate", "SetPressure", "SiteName", "SoftSeatDesign", "TemperatureOp", "TestType", "TestingDate" },
                values: new object[] { 1, "OF", 1, "None", "Flare", "WHP", "Moderate", null, false, false, "Usually effective", new DateTime(2017, 5, 6, 0, 0, 0, 0, DateTimeKind.Unspecified), true, "Moderate", "No Leak", 1250m, false, false, 1512m, 0.1m, "PSV-005A", "Blocked discharge", "Conventional", new DateTime(2037, 5, 6, 0, 0, 0, 0, DateTimeKind.Unspecified), "Pass", false, "askd92", false, new DateTime(2020, 2, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 1500m, "BD", false, 72m, "Branch Test", new DateTime(2019, 8, 1, 0, 0, 0, 0, DateTimeKind.Unspecified) });

            migrationBuilder.InsertData(
                table: "Roles",
                columns: new[] { "ID", "Role" },
                values: new object[,]
                {
                    { 1, "user" },
                    { 2, "administrator" },
                    { 3, "viewer" },
                    { 4, "pipeline" },
                    { 5, "platform" },
                    { 6, "mechanical" }
                });

            migrationBuilder.InsertData(
                table: "Users",
                columns: new[] { "ID", "CreatedBy", "CreatedOn", "Email", "FirstName", "IsActive", "LastName", "ModifiedBy", "ModifiedOn", "UserName" },
                values: new object[] { 1, "system", new DateTime(2020, 10, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "gsedubun@gmail.com", "Gadael", true, "Sedubun", null, null, "gadael" });

            migrationBuilder.InsertData(
                table: "ME_Components",
                columns: new[] { "StaticComponentID", "Area", "AreaID", "CC", "ClContent", "Cladding", "ComponentCategory", "ComponentType", "CorrosionAllowance", "Cracking", "Cracking_InspectionEffectiveness", "Cracking_LastInspectionDate", "Cracking_NoofInspection", "DailyProductionLost", "DaysToRepair", "DesignPressure", "DesignTemperature", "Diameter", "EquipmentName", "ExternalThinning", "External_Thinning_CRMethod", "External_Thinning_ClimateFactor", "External_Thinning_EstimatedExternalCR", "External_Thinning_GoverningExternalThinningMechanism", "External_Thinning_InspectionEffectiveness", "External_Thinning_InsulationCondition", "External_Thinning_MeasuredExternalCR", "External_Thinning_NoofInspection", "External_Thinning_PaintingCondition", "FacilityName", "FluidName", "FuncLoc", "FurnishedThickness", "GFF", "HMB", "HSE_COF_FluidCategory_Flammability", "HSE_COF_FluidCategory_Toxicity", "Hardness", "Identifier", "Insulation", "InternalThinning", "Internal_Thinning_CRMethod", "Internal_Thinning_CalculatedCR", "Internal_Thinning_InspectionEffectiveness", "Internal_Thinning_LastInspectionDate", "Internal_Thinning_MeasuredThickness", "Internal_Thinning_Mechanism", "Internal_Thinning_NoOfInspection", "InventoryMass", "Length", "MaterialSpec", "MaxInspectionIntervalActivation", "MechanicalFatique", "MinimumThickness", "OperatingPressure", "OperatingTemperature", "PID", "PWHT", "PipeSupportQuality", "PipingServiceClass", "PipingTagNo", "PlanDate", "RBIDate", "RepairCost", "SiteName", "StartDate", "SystemID", "VolumeofEquipment", "Weld", "pH" },
                values: new object[] { 1, "OF", 1, "CL01", 1m, false, "Piping 4”", "PIPE", 0m, false, "E", null, 0, null, 0m, 0m, 0m, 4.5m, null, false, "Estimated", 1.5m, 2m, null, "C", "Good", 0m, 1, "No corrosion visible, no paint breakdown", "WHP", null, null, 0.674m, 0m, "0501", null, null, 200m, null, true, true, "Estimated", 2m, "C", new DateTime(2019, 4, 11, 0, 0, 0, 0, DateTimeKind.Unspecified), 0.687m, "Erosion", 1, 0m, 0m, "Alloy825", false, true, 0.50m, 0m, 213m, "WHP-11005", false, "Good", 0m, "4-PG-A-019-HPS30-P", new DateTime(2037, 6, 5, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2019, 1, 12, 0, 0, 0, 0, DateTimeKind.Unspecified), 0m, "BD", new DateTime(2017, 6, 5, 0, 0, 0, 0, DateTimeKind.Unspecified), "01", 0m, "Seamless", 4.8m });

            migrationBuilder.InsertData(
                table: "ME_FluidHMBDatas",
                columns: new[] { "ID", "AreaId", "CO2", "H2O", "H2S", "MW", "MassDensity", "MassFlow", "PCO2", "PH2S", "Phase", "Pressure", "RepFluid", "StreamDesc", "StreamNo", "Temperature" },
                values: new object[] { 1, 1, 6.2501m, 3.8445m, 0.4327m, 25.24m, 20.05m, 120926.23m, 367.5m, 23.95m, "Gas", 5703m, "C1-C2", "Wellhead Fluid to Choke Valve", "0501", 210.09m });

            migrationBuilder.InsertData(
                table: "Pipelines",
                columns: new[] { "PipelineId", "AreaID", "Asset_Production", "ConsequenceOfFailureRemarks", "DesignCode", "DesignLife", "DesignPressure", "DesignTemperature", "Environment", "FuncLoc", "Length", "MAOP", "MaterialGrade", "OutsideDiameter", "People", "PipelineName", "Reputation", "SMYS", "ServiceName", "YearBuild" },
                values: new object[] { 1, 1, null, null, "ASME B31.8", 20, 1440m, 150m, null, null, 51819m, 1440m, "API 5L Gr X65", 16m, null, "16'' Gas Pipeline from BD WHP to GMS", null, 0m, "Gas", 2016 });

            migrationBuilder.InsertData(
                table: "Platforms",
                columns: new[] { "PlatformId", "AreaId", "BracingCombination", "BusinessReputationImpact", "BusinessReputationImpactDescription", "CathodicProtection", "ConsequenceRemarks", "Coordinate", "DesignLife", "DesignRemarks", "EnvironmentalDescription", "EnvironmentalImpact", "EquipmentWeight", "FuncLoc", "GasLift", "GasProduction", "GroutedPiles", "ImageUrl", "LowestDeckElevation", "Name", "NextRequalification", "NoOfLegs", "NoPiles", "NumOfPeopleOnBoard", "NumOfPeopleOnBoardDescription", "OilProduction", "OverviewRemarks", "PileWeight", "PlatformFunction", "PlatformType", "ProductionLossImpact", "ReplacementPeriod", "ReportFilesRemarks", "ScourDepth", "ScourDepthRemarks", "ServiceLife", "ServiceLifeExtension", "SpillPeriod", "StructureAnalysisRemarks", "SubStructreWeight", "TopsideWeight", "TotalFacility", "TotalFacilityLoss", "TotalOilSpill", "TotalProduction", "TotalProductionLoss", "YearBuild", "YearOperation", "YearRequalification" },
                values: new object[] { 1, 1, "X Bracing", null, null, null, null, "113	°	16	'	36.397	''	East 7	°	22	'	20.087	''	North", 20, null, null, null, 0m, "H-ID-M-BD-WHP", 0m, 60m, "Not Grouted", null, 31.33m, "WHP", 0, 4, 4, 0, null, 0m, null, 0m, "Well Platforms", "Jacket Platform", null, 0, null, 0m, null, 0, 0, 0m, null, 4153.42m, 1559.56m, 0m, 0m, 0m, 0m, 0m, 2014, 0, 0 });

            migrationBuilder.InsertData(
                table: "UserRoles",
                columns: new[] { "ID", "RoleID", "UserID" },
                values: new object[,]
                {
                    { 1, 1, 1 },
                    { 2, 2, 1 },
                    { 3, 3, 1 }
                });

            migrationBuilder.InsertData(
                table: "Platform_InspectionDatas",
                columns: new[] { "InspectionDataID", "Crack", "FloodedMembers", "InspectionLevel", "InspectionRemarks", "InspectionYear", "IsActive", "MechanicalDamage", "NumOfCrack", "NumOfFloodedMembers", "NumOfMechanicalDamage", "PlatformId" },
                values: new object[] { 1, null, null, "API RP 2 SIM L2", null, 2019, true, null, 0, 0, 0, 1 });

            migrationBuilder.CreateIndex(
                name: "IX_Equipments_FunctionalLocationID",
                table: "Equipments",
                column: "FunctionalLocationID");

            migrationBuilder.CreateIndex(
                name: "IX_Equipments_SAPNumber",
                table: "Equipments",
                column: "SAPNumber",
                unique: true,
                filter: "[SAPNumber] IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "IX_FunctionalLocations_AreaID",
                table: "FunctionalLocations",
                column: "AreaID");

            migrationBuilder.CreateIndex(
                name: "IX_ME_ComponentCofs_StaticComponentID",
                table: "ME_ComponentCofs",
                column: "StaticComponentID");

            migrationBuilder.CreateIndex(
                name: "IX_ME_ComponentInspections_MechanicalComponentStaticComponentID",
                table: "ME_ComponentInspections",
                column: "MechanicalComponentStaticComponentID");

            migrationBuilder.CreateIndex(
                name: "IX_ME_ComponentPofs_StaticComponentID",
                table: "ME_ComponentPofs",
                column: "StaticComponentID");

            migrationBuilder.CreateIndex(
                name: "IX_ME_Components_AreaID",
                table: "ME_Components",
                column: "AreaID");

            migrationBuilder.CreateIndex(
                name: "IX_ME_Components_Identifier",
                table: "ME_Components",
                column: "Identifier",
                unique: true,
                filter: "[Identifier] IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "IX_ME_Components_FuncLoc_Identifier",
                table: "ME_Components",
                columns: new[] { "FuncLoc", "Identifier" },
                unique: true,
                filter: "[FuncLoc] IS NOT NULL AND [Identifier] IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "IX_ME_FluidHMBDatas_AreaId",
                table: "ME_FluidHMBDatas",
                column: "AreaId");

            migrationBuilder.CreateIndex(
                name: "IX_Pipeline_3RdDamageFactors_PipelineSectionID",
                table: "Pipeline_3RdDamageFactors",
                column: "PipelineSectionID");

            migrationBuilder.CreateIndex(
                name: "IX_Pipeline_CathodicProtections_PipelineSectionID",
                table: "Pipeline_CathodicProtections",
                column: "PipelineSectionID");

            migrationBuilder.CreateIndex(
                name: "IX_Pipeline_DamageHistories_PipelineSectionID",
                table: "Pipeline_DamageHistories",
                column: "PipelineSectionID");

            migrationBuilder.CreateIndex(
                name: "IX_Pipeline_FreeSpans_PipelineSectionID",
                table: "Pipeline_FreeSpans",
                column: "PipelineSectionID");

            migrationBuilder.CreateIndex(
                name: "IX_Pipeline_MarineGrowths_PipelineSectionID",
                table: "Pipeline_MarineGrowths",
                column: "PipelineSectionID");

            migrationBuilder.CreateIndex(
                name: "IX_Pipeline_MethodologyInspectionIntervals_PipelineMethodologyInspectionId",
                table: "Pipeline_MethodologyInspectionIntervals",
                column: "PipelineMethodologyInspectionId");

            migrationBuilder.CreateIndex(
                name: "IX_Pipeline_MethodologyInspections_PipelineMethodologyId",
                table: "Pipeline_MethodologyInspections",
                column: "PipelineMethodologyId");

            migrationBuilder.CreateIndex(
                name: "IX_Pipeline_RbiRunDatas_PipelineRbiRunItemID",
                table: "Pipeline_RbiRunDatas",
                column: "PipelineRbiRunItemID");

            migrationBuilder.CreateIndex(
                name: "IX_Pipeline_RbiRunItems_PipelineID",
                table: "Pipeline_RbiRunItems",
                column: "PipelineID");

            migrationBuilder.CreateIndex(
                name: "IX_Pipeline_RbiRunItems_PipelineRbiRunID",
                table: "Pipeline_RbiRunItems",
                column: "PipelineRbiRunID");

            migrationBuilder.CreateIndex(
                name: "IX_Pipeline_RbiRuns_PipelineMethodologyId",
                table: "Pipeline_RbiRuns",
                column: "PipelineMethodologyId");

            migrationBuilder.CreateIndex(
                name: "IX_Pipeline_Sections_PipelineId",
                table: "Pipeline_Sections",
                column: "PipelineId");

            migrationBuilder.CreateIndex(
                name: "IX_Pipeline_Stabilities_PipelineSectionID",
                table: "Pipeline_Stabilities",
                column: "PipelineSectionID");

            migrationBuilder.CreateIndex(
                name: "IX_Pipelines_AreaID",
                table: "Pipelines",
                column: "AreaID");

            migrationBuilder.CreateIndex(
                name: "IX_Pipelines_FuncLoc_PipelineName",
                table: "Pipelines",
                columns: new[] { "FuncLoc", "PipelineName" },
                unique: true,
                filter: "[FuncLoc] IS NOT NULL AND [PipelineName] IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "IX_Platform_AnomalyRegisters_PlatformId",
                table: "Platform_AnomalyRegisters",
                column: "PlatformId");

            migrationBuilder.CreateIndex(
                name: "IX_Platform_CurrentDatas_PlatformId",
                table: "Platform_CurrentDatas",
                column: "PlatformId");

            migrationBuilder.CreateIndex(
                name: "IX_Platform_Dependencies_PlatformId",
                table: "Platform_Dependencies",
                column: "PlatformId");

            migrationBuilder.CreateIndex(
                name: "IX_Platform_FatiqueLifeAnalysis_PlatformId",
                table: "Platform_FatiqueLifeAnalysis",
                column: "PlatformId");

            migrationBuilder.CreateIndex(
                name: "IX_Platform_InspectionDataAnodeSuveries_InspectionDataID",
                table: "Platform_InspectionDataAnodeSuveries",
                column: "InspectionDataID");

            migrationBuilder.CreateIndex(
                name: "IX_Platform_InspectionDataCathodicProtections_InspectionDataID",
                table: "Platform_InspectionDataCathodicProtections",
                column: "InspectionDataID");

            migrationBuilder.CreateIndex(
                name: "IX_Platform_InspectionDataMarineGrowths_InspectionDataID",
                table: "Platform_InspectionDataMarineGrowths",
                column: "InspectionDataID");

            migrationBuilder.CreateIndex(
                name: "IX_Platform_InspectionDatas_PlatformId",
                table: "Platform_InspectionDatas",
                column: "PlatformId");

            migrationBuilder.CreateIndex(
                name: "IX_Platform_InspectionDataScourSurveys_InspectionDataID",
                table: "Platform_InspectionDataScourSurveys",
                column: "InspectionDataID");

            migrationBuilder.CreateIndex(
                name: "IX_Platform_InspectionDataWallThicknes_InspectionDataID",
                table: "Platform_InspectionDataWallThicknes",
                column: "InspectionDataID");

            migrationBuilder.CreateIndex(
                name: "IX_Platform_MarineGrowthDatas_PlatformId",
                table: "Platform_MarineGrowthDatas",
                column: "PlatformId");

            migrationBuilder.CreateIndex(
                name: "IX_Platform_PileCapacityAnalyses_PlatformId",
                table: "Platform_PileCapacityAnalyses",
                column: "PlatformId");

            migrationBuilder.CreateIndex(
                name: "IX_Platform_RBIAssesmentDetails_AssesmentDataID",
                table: "Platform_RBIAssesmentDetails",
                column: "AssesmentDataID");

            migrationBuilder.CreateIndex(
                name: "IX_Platform_RBIAssesmentInspectionDetails_AssesmentDataID",
                table: "Platform_RBIAssesmentInspectionDetails",
                column: "AssesmentDataID");

            migrationBuilder.CreateIndex(
                name: "IX_Platform_RBIAssesments_AssesmentRunID",
                table: "Platform_RBIAssesments",
                column: "AssesmentRunID");

            migrationBuilder.CreateIndex(
                name: "IX_Platform_RBIAssesments_PlatformId",
                table: "Platform_RBIAssesments",
                column: "PlatformId");

            migrationBuilder.CreateIndex(
                name: "IX_Platform_RBIAssesmentScores_PlatformMethodologyID",
                table: "Platform_RBIAssesmentScores",
                column: "PlatformMethodologyID");

            migrationBuilder.CreateIndex(
                name: "IX_Platform_ReportFiles_PlatformId",
                table: "Platform_ReportFiles",
                column: "PlatformId");

            migrationBuilder.CreateIndex(
                name: "IX_Platform_ScoreWeights_PlatformMethodologyID",
                table: "Platform_ScoreWeights",
                column: "PlatformMethodologyID");

            migrationBuilder.CreateIndex(
                name: "IX_Platform_SeismicDatas_PlatformId",
                table: "Platform_SeismicDatas",
                column: "PlatformId");

            migrationBuilder.CreateIndex(
                name: "IX_Platform_WaterDepths_PlatformId",
                table: "Platform_WaterDepths",
                column: "PlatformId");

            migrationBuilder.CreateIndex(
                name: "IX_Platform_WaveInDecks_DesignWaterDepthID",
                table: "Platform_WaveInDecks",
                column: "DesignWaterDepthID");

            migrationBuilder.CreateIndex(
                name: "IX_Platform_WaveInDecks_PlatformId",
                table: "Platform_WaveInDecks",
                column: "PlatformId");

            migrationBuilder.CreateIndex(
                name: "IX_Platform_WaveRecords_PlatformId",
                table: "Platform_WaveRecords",
                column: "PlatformId");

            migrationBuilder.CreateIndex(
                name: "IX_Platform_WeightChanges_PlatformId",
                table: "Platform_WeightChanges",
                column: "PlatformId");

            migrationBuilder.CreateIndex(
                name: "IX_Platform_WindRecords_PlatformId",
                table: "Platform_WindRecords",
                column: "PlatformId");

            migrationBuilder.CreateIndex(
                name: "IX_Platforms_AreaId",
                table: "Platforms",
                column: "AreaId");

            migrationBuilder.CreateIndex(
                name: "IX_Platforms_Name",
                table: "Platforms",
                column: "Name",
                unique: true,
                filter: "[Name] IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "IX_Platforms_FuncLoc_Name",
                table: "Platforms",
                columns: new[] { "FuncLoc", "Name" },
                unique: true,
                filter: "[FuncLoc] IS NOT NULL AND [Name] IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "IX_RcmAssets_AreaID",
                table: "RcmAssets",
                column: "AreaID");

            migrationBuilder.CreateIndex(
                name: "IX_RcmAssets_SAPNumber_FuncLoc",
                table: "RcmAssets",
                columns: new[] { "SAPNumber", "FuncLoc" },
                unique: true,
                filter: "[SAPNumber] IS NOT NULL AND [FuncLoc] IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "IX_UserRoles_RoleID",
                table: "UserRoles",
                column: "RoleID");

            migrationBuilder.CreateIndex(
                name: "IX_UserRoles_UserID",
                table: "UserRoles",
                column: "UserID");

            migrationBuilder.CreateIndex(
                name: "IX_Users_Email",
                table: "Users",
                column: "Email",
                unique: true,
                filter: "[Email] IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "IX_Users_UserName",
                table: "Users",
                column: "UserName",
                unique: true,
                filter: "[UserName] IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "IX_WorkOrders_SyncOperationID",
                table: "WorkOrders",
                column: "SyncOperationID");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Equipments");

            migrationBuilder.DropTable(
                name: "ME_ComponentCofs");

            migrationBuilder.DropTable(
                name: "ME_ComponentInspections");

            migrationBuilder.DropTable(
                name: "ME_ComponentPofs");

            migrationBuilder.DropTable(
                name: "ME_FluidHMBDatas");

            migrationBuilder.DropTable(
                name: "ME_HCFluidProperties");

            migrationBuilder.DropTable(
                name: "Pipeline_3RdDamageFactors");

            migrationBuilder.DropTable(
                name: "Pipeline_CathodicProtections");

            migrationBuilder.DropTable(
                name: "Pipeline_DamageHistories");

            migrationBuilder.DropTable(
                name: "Pipeline_FreeSpans");

            migrationBuilder.DropTable(
                name: "Pipeline_MarineGrowths");

            migrationBuilder.DropTable(
                name: "Pipeline_MethodologyInspectionIntervals");

            migrationBuilder.DropTable(
                name: "Pipeline_RbiRunDatas");

            migrationBuilder.DropTable(
                name: "Pipeline_Stabilities");

            migrationBuilder.DropTable(
                name: "Platform_AnomalyRegisters");

            migrationBuilder.DropTable(
                name: "Platform_CorrosionAllowanceDatas");

            migrationBuilder.DropTable(
                name: "Platform_CurrencyDatas");

            migrationBuilder.DropTable(
                name: "Platform_CurrentDatas");

            migrationBuilder.DropTable(
                name: "Platform_Dependencies");

            migrationBuilder.DropTable(
                name: "Platform_FatiqueLifeAnalysis");

            migrationBuilder.DropTable(
                name: "Platform_InspectionDataAnodeSuveries");

            migrationBuilder.DropTable(
                name: "Platform_InspectionDataCathodicProtections");

            migrationBuilder.DropTable(
                name: "Platform_InspectionDataMarineGrowths");

            migrationBuilder.DropTable(
                name: "Platform_InspectionDataScourSurveys");

            migrationBuilder.DropTable(
                name: "Platform_InspectionDataWallThicknes");

            migrationBuilder.DropTable(
                name: "Platform_MarineGrowthDatas");

            migrationBuilder.DropTable(
                name: "Platform_PileCapacityAnalyses");

            migrationBuilder.DropTable(
                name: "Platform_PileCapacityDatas");

            migrationBuilder.DropTable(
                name: "Platform_RBIAssesmentDetails");

            migrationBuilder.DropTable(
                name: "Platform_RBIAssesmentInspectionDetails");

            migrationBuilder.DropTable(
                name: "Platform_RBIAssesmentScores");

            migrationBuilder.DropTable(
                name: "Platform_ReportFiles");

            migrationBuilder.DropTable(
                name: "Platform_ScoreWeights");

            migrationBuilder.DropTable(
                name: "Platform_SeismicDatas");

            migrationBuilder.DropTable(
                name: "Platform_WaveInDecks");

            migrationBuilder.DropTable(
                name: "Platform_WaveRecords");

            migrationBuilder.DropTable(
                name: "Platform_WeightChanges");

            migrationBuilder.DropTable(
                name: "Platform_WindRecords");

            migrationBuilder.DropTable(
                name: "PSVComponents");

            migrationBuilder.DropTable(
                name: "RcmAssets");

            migrationBuilder.DropTable(
                name: "UserManuals");

            migrationBuilder.DropTable(
                name: "UserRoles");

            migrationBuilder.DropTable(
                name: "WorkOrders");

            migrationBuilder.DropTable(
                name: "FunctionalLocations");

            migrationBuilder.DropTable(
                name: "ME_Components");

            migrationBuilder.DropTable(
                name: "Pipeline_MethodologyInspections");

            migrationBuilder.DropTable(
                name: "Pipeline_RbiRunItems");

            migrationBuilder.DropTable(
                name: "Pipeline_Sections");

            migrationBuilder.DropTable(
                name: "Platform_InspectionDatas");

            migrationBuilder.DropTable(
                name: "Platform_RBIAssesments");

            migrationBuilder.DropTable(
                name: "Platform_Methodologies");

            migrationBuilder.DropTable(
                name: "Platform_WaterDepths");

            migrationBuilder.DropTable(
                name: "Roles");

            migrationBuilder.DropTable(
                name: "Users");

            migrationBuilder.DropTable(
                name: "SyncOperations");

            migrationBuilder.DropTable(
                name: "Pipeline_RbiRuns");

            migrationBuilder.DropTable(
                name: "Pipelines");

            migrationBuilder.DropTable(
                name: "Platform_RBIAssesmentRuns");

            migrationBuilder.DropTable(
                name: "Platforms");

            migrationBuilder.DropTable(
                name: "Pipeline_Methodologies");

            migrationBuilder.DropTable(
                name: "Areas");
        }
    }
}
