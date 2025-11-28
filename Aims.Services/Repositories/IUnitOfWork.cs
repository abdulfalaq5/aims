using HCML.Data.Models;
using Aims.Application.Repositories.MechanicalStatics;
using Aims.Application.Repositories.Pipelines;
using Aims.Application.Repositories.Platforms;
using Aims.Application.Services.Contracts;
using HCML.Mechanical.Models;
using HCML.Structure.Models;

namespace Aims.Application.Repositories
{
    public interface IUnitOfWork : IDisposable
    {
        SapNotificationRepository SapNotification { get;}
        GenericRepository<SapNotificationV2> SapNotificationV2 { get;}
        GenericRepository<ReliabilityData> ReliabilityData { get;}
        ItpmAllAssetRepository ItpmAllAsset { get;}
        ItpmFpsoRepository ItpmFpso { get;}
        WorkPackRepository WorkPack{get;}
        AssetIntegrityRepository AssetIntegrity { get;}
        HcmlDocumentRepository HcmlDocumentRepository { get; }
        FunctionalLocRepository FunctionalLocation { get; }
        IEquipmentRepository Equipment { get; }
        GenericRepository<SyncOperation> SyncOperation { get; }
        GenericRepository<WorkOrder> WorkOrder { get; }
        PlatformDependencyRepository PlatformDependencyRepository { get; }
        GenericRepository<CurrencyData> CurrencyData { get; }
        GenericRepository<PlatformScoreWeight> PlatformScoreWeight { get; }
        InspectionDataRepository InspectionDataRepository { get; }
        InspectionDataAnodeSurveyRepository InspectionAnodeSurveyRepository { get; }
        InspectionCathodicProtectionRepository InspectionCathodicProtectionRepository { get; }
        InspectionDataMarineGrowthRepository InspectionDataMarineGrowthRepository { get; }
        InspectionDataScourSurveyRepository InspectionDataScourSurveyRepository { get; }
        InspectionDataWallThicknesRepository InspectionDataWallThicknesRepository { get; }
        AssessmentDataDetailRepository AssessmentDataDetailRepository { get; }
        AssesmentRunRepository AssesmentRunRepository { get; }
        AssesmentDataInspectionDetailRepository AssesmentDataInspectionDetailRepository { get; }
        AssesmentDataRepository AssesmentDataRepository { get; }
        AssesmentScoreRepository AssesmentScoreRepository { get; }
        PileCapacityAnalysisRepository PileCapacityAnalysisRepository { get; }
        FatiqueLifeAnalysisRepository FatiqueLifeAnalysisRepository { get; }
        PlatformWeightChangeRepository PlatformWeightChangeRepository { get; }
        WaveInDeckRepository WaveInDeckRepository { get; }
        GenericRepository<PileCapacityData> PileCapacityRepository { get; }
        SeismicDataRepository SeismicDataRepository { get; }
        WaveRecordRepository WaveRecordRepository { get; }
        GenericRepository<CorrosionAllowanceData> CorrosionAllowanceRepository { get; }
        MarineGrowthDataRepository MarineGrowthRepository { get; }
        WaterDepthRepository WaterDepthRepository { get; }
        PlatformRepository PlatformRepository { get; }
        AreaRepository AreaRepository { get; }
        ReportFileRepository ReportFileRepository { get; }
        IAnomalyRegisterRepository AnomalyRegisterRepository { get; }
        PlatformMethodologyRepository PlatformMethodologyRepository { get; }
        UserRepository UserMod { get; }
        GenericRepository<AimsUserRole> UserRoleRepository { get; }
        GenericRepository<AimsUser> UserRepository { get; }
        GenericRepository<AimsRole> RoleRepository { get; }
        string CurrentUser { get; set; }
        UserManualRepository UserManualRepository { get; }
        IRcmRepository RcmRepository { get; }
        RcmMaintenanceTaskListRepository RcmMaintenanceTaskListRepository { get; }
        RcmRecertificationTaskListRepository RcmRecertificationTaskListRepository { get; }
        CraneRbiRunRepository CraneRbiRunRepository { get; }
        CraneRbiResultRepository CraneRbiResultRepository { get; }
        CraneReportFileRepository CraneReportFileRepository { get; }
        CraneRepository CraneRepository { get; }
        CraneComponentInspectionRepository CraneComponentInspectionRepository { get; }
        CraneMethodologyRepository CraneMethodologyRepository { get; }
        FreeSpanRepository FreeSpanRepository { get; }
        DamageHistoryRepository DamageHistoryRepository { get; }
        PipelineRepository PipelineRepository { get; }
        PipelineMethodologyRepository PipelineMethodologyRepository { get; }
        PipelineMethodologyInspectionRepository PipelineMethodologyInspectionRepository { get; }
        PipelineRbiRunDataRepository PipelineRbiRunDataRepository { get; }
        PipelineRbiRunItemRepository PipelineRbiRunItemRepository { get; }
        PipelineRbiRunInspectionDetailRepository PipelineRbiRunInspectionDetailRepository { get; }
        PipelineRbiRunRepository PipelineRbiRunRepository { get; }
        PipelineSectionRepository PipelineSectionRepository { get; }
        PipelineCathodicProtectionRepo PipelineCathodicProtectionRepo { get; }
        PipelineMarineGrowthRepo PipelineMarineGrowthRepo { get; }
        PsvComponentRepository PsvComponentRepository { get; }
        MechanicalComponentInspectionRepository MechanicalComponentInspectionRepository { get; }
        IMechanicalStaticRepository MechanicalStaticRepository { get; }
        HCFluidPropertiesRepository HcFluidPropertiesRepository { get; }
        FluidHmbDataRepository FluidHmbDataRepository { get; }
        GenericRepository<ComponentPof> ComponentPofRepository { get; }
        GenericRepository<ComponentCof> ComponentCofRepository { get; }
        Task<int> SaveAsync();
        int Save();
        
        
    }
}