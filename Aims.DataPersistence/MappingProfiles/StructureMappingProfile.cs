using AutoMapper;
using HCML.Data.Models;
using HCML.Data.ViewModels;
using HCML.Mechanical.ViewModels;
using st = HCML.Structure.Models;
using HCML.Structure.ViewModels;
namespace Aims.DataPersistence.MappingProfiles
{
    public class StructureMappingProfile : Profile
    {
        public StructureMappingProfile()
        {
            // CreateMap<AIMSUser, UserDto>().ForMember(d => d.Roles, opt => opt.Ignore()).ReverseMap();
            CreateMap<st.Platform, DesignDataDto>()
                .ForMember(x=> x.CurrentData, op=> op.Ignore())
                .ForMember(x => x.PileCapacityData, op => op.Ignore())
                .ForMember(x => x.IsEdit, op => op.Ignore())
                .ForMember(d => d.PlatformName, dest => dest.MapFrom(m => m.Name)).ReverseMap();
            CreateMap<st.Platform, ConsequenceOfFailureViewModel>()
                .ForMember(x => x.OriginalPlatformWeight, op => op.Ignore())
                .ForMember(x => x.FinancialLossImpact, op => op.Ignore())
                .ForMember(x => x.TotalProductionNDependencies, op => op.Ignore())
                .ForMember(x => x.IsEdit, op => op.Ignore())
                .ForMember(d => d.PlatformName, dest => dest.MapFrom(m => m.Name)).ReverseMap();
            CreateMap<st.Platform, StructureDataDto>()
                .ForMember(x => x.IsEdit, op => op.Ignore())
                .ForMember(d => d.PlatformName, dest => dest.MapFrom(m => m.Name)).ReverseMap();

            CreateMap<st.Platform, PlatformViewModel>()
                .ForMember(x=> x.CurrentData, op=> op.Ignore())
                .ForMember(x => x.SeismicZone, op => op.Ignore())
                .ForMember(x => x.DesignData, op => op.Ignore())
                .ForMember(x => x.ConsequenceData, op => op.Ignore())
                .ForMember(x => x.StructureData, op => op.Ignore())
                .ForMember(x => x.TotalModificationWeight, op => op.Ignore())
                .ForMember(x => x.GetWaveInDecks, op => op.Ignore())
                .ForMember(d=> d.Cranes, da=> da.Ignore())
                .ForMember(d=> d.InspectionDatas , da=> da.Ignore())
                .MaxDepth(3).ReverseMap();

            CreateMap<st.AssesmentData, AssesmentDataViewModel>().MaxDepth(3)
                .ForMember(x => x.Platform, op => op.Ignore())
                .ForMember(x => x.Title, op => op.Ignore())
                .ForMember(x => x.FabricationCost, op => op.Ignore())
                .ForMember(x => x.Platforms, op => op.Ignore())
                .ForMember(x => x.Field, op => op.Ignore())
                .ForMember(x => x.PlatformMethodology, op => op.Ignore())
                .ForMember(x => x.PlatformName, op => op.Ignore())
                .ForMember(x => x.OilPrice, op => op.Ignore())
                .ForMember(x => x.GasPrice, op => op.Ignore())
                
                .ReverseMap();
            CreateMap<st.AssesmentDataInspectionDetail, AssesmentDataInspectionDetailDto>().MaxDepth(3).ReverseMap();

            CreateMap<PlatformViewModel, ConsequenceOfFailureViewModel>()
                .ForMember(x => x.IsEdit, op => op.Ignore())
                .ForMember(x => x.TotalProductionNDependencies, op => op.Ignore())
                .ForMember(x => x.OriginalPlatformWeight, op => op.Ignore())
                .ForMember(x => x.FinancialLossImpact, op => op.Ignore())
                .ForMember(d => d.PlatformName, dest => dest.MapFrom(m => m.Name)).ReverseMap();

            CreateMap<PlatformViewModel, StructureDataDto>()
                .ForMember(x => x.IsEdit, op => op.Ignore())
                .ForMember(x => x.StructureAnalysisRemarks, op => op.Ignore())
                .ForMember(d => d.PlatformName, dest => dest.MapFrom(m => m.Name)).ReverseMap();
            CreateMap<PlatformViewModel, DesignDataDto>()
                .ForMember(x => x.IsEdit, op => op.Ignore())
                .ForMember(x => x.PileCapacityData, op => op.Ignore())
                .ForMember(d => d.PlatformName, dest => dest.MapFrom(m => m.Name)).ReverseMap();



            CreateMap<st.PlatformDependency, PlatformDependencyDto>().MaxDepth(3)
                .ForMember(x => x.HasOil, op => op.Ignore())
                .ForMember(x => x.HasGas, op => op.Ignore())
                .ReverseMap();
            CreateMap<st.FatiqueLifeAnalysis, FatiqueLifeAnalysisDto>().MaxDepth(3).ReverseMap();
            CreateMap<st.PlatformWeightChange, PlatformWeightChangeDto>().MaxDepth(3).ReverseMap();
            CreateMap<st.PileCapacityAnalysis, PileCapacityAnalysisDto>().MaxDepth(3).ReverseMap();


            CreateMap<st.AssesmentDataDetail, AssesmentDataDetailDto>().MaxDepth(3).ReverseMap();


            CreateMap<st.AssessmentRun, AssesmentRunViewModel>()
                .ForMember(x => x.Year, op => op.Ignore())
                .ForMember(d => d.PostProcessingDatas, opt => opt.Ignore()).ReverseMap();
            CreateMap<st.PostProcessingData, AssesmentDataViewModel>()
                .ForMember(x => x.Platform, op => op.Ignore())
                .ForMember(x => x.Platforms, op => op.Ignore())
                .ForMember(x => x.FabricationCost, op => op.Ignore())
                .ForMember(x => x.Field, op => op.Ignore())
                .ForMember(x => x.PlatformMethodology, op => op.Ignore())
                .ReverseMap();
            CreateMap<st.DesignWaterDepth, DesignWaterDepthDto>().MaxDepth(3).ReverseMap();
            CreateMap<st.DesignWindRecord, DesignWindRecordDto>().MaxDepth(3)
                .ForMember(x=> x.Platform, op=> op.Ignore())
                .ReverseMap();

            CreateMap<st.DesignWaveRecord, DesignWaveRecordDto>().MaxDepth(3).ReverseMap();
            CreateMap<st.DesignSeismicData, DesignSeismicDataDto>().MaxDepth(3).ReverseMap();
            CreateMap<st.WaveInDeck, WaveInDeckDto>().MaxDepth(3).ReverseMap();


            CreateMap<st.MarineGrowthData, MarineGrowthDataDto>().MaxDepth(3).ReverseMap();
            CreateMap<st.PileCapacityData, PileCapacityDataDto>().MaxDepth(3).ReverseMap();
            CreateMap<st.CorrosionAllowanceData, CorrosionAllowanceDataDto>().MaxDepth(3).ReverseMap();

            CreateMap<st.InspectionData, InspectionDataViewModel>().MaxDepth(3)
                .ForMember(x => x.MarineGrowthRatios, op => op.Ignore())
                .ForMember(x => x.NoData, op => op.Ignore())
                .ForMember(d=> d.Platform, da=>da.Ignore()).ReverseMap();
            CreateMap<st.InspectionDataAnodeSurvey, InspectionDataAnodeSurveyDto>().ReverseMap();
            CreateMap<st.InspectionDataCathodicProtection, InspectionDataCathodicProtectionDto>().ReverseMap();
            CreateMap<st.InspectionDataMarineGrowth, InspectionDataMarineGrowthDto>().ReverseMap();
            CreateMap<st.InspectionDataScourSurvey, InspectionDataScourSurveyDto>().ReverseMap();
            CreateMap<st.InspectionDataWallThicknes, InspectionDataWallThicknesDto>().ReverseMap();

            CreateMap<st.ReportFile, ReportFileViewModel>()
                .ForMember(x => x.ReportFile, op => op.Ignore())
                .ForMember(x => x.ReportFilesRemarks, op => op.Ignore())
                .ReverseMap();

            CreateMap<HCML.Structure.Models.Crane, CraneViewModel>()
                .MaxDepth(3)
                .ReverseMap();
            
            CreateMap<HCML.Structure.Models.Crane, SimpleCraneViewModel>().MaxDepth(1)
                .ReverseMap();
            
            CreateMap<st.CraneCriticalComponentInspection, CraneCriticalComponentInspectionViewModel>()
                .MaxDepth(3)
                .ReverseMap();
            
            CreateMap<st.CraneReportFile, CraneReportFileViewModel>().MaxDepth(3)
                .ReverseMap();

            CreateMap<st.CraneMethodology, CraneMethodologyViewModel>()
                .MaxDepth(3)
                .ForMember(d=> d.RbiRuns, ad=> ad.Ignore())
                .ReverseMap();
            
            CreateMap<st.CraneMethodologyScore, CraneMethodologyScoreViewModel>()
                .MaxDepth(3)
                .ReverseMap();
            
            CreateMap<st.CraneRbiResult, CraneRbiResultViewModel>()
                .ForMember(d=> d.CraneItemNo, ad=> ad.MapFrom(d=> (d.Crane==null ? "":d.Crane.ItemNo)))
                .ForMember(d => d.CraneSerialNo, ad => ad.MapFrom(d => (d.Crane==null ? "":d.Crane.SerialNo)))
                .ForMember(d => d.CraneLocation, ad => ad.MapFrom(d => (d.Crane == null ? "":d.Crane.Location)))
                .ForMember(d => d.CraneYearBuilt, ad => ad.MapFrom(d => (d.Crane == null ? 0 : d.Crane.YearBuilt )))
                .ForMember(d => d.Crane, ad => ad.Ignore())
                .ForMember(d => d.CraneRbiRun, ad=> ad.Ignore())
                .ReverseMap()
                 .ForMember(d => d.Crane, ad => ad.Ignore())
                .ForMember(d => d.CraneRbiRun, ad => ad.Ignore())
                .MaxDepth(3);

            CreateMap<st.CraneRbiResultInspectionDetails, CraneRbiResultInspectionDetailsViewModel>().ReverseMap();
            
            CreateMap<CraneRbiRunViewModel, st.CraneRbiRun>()
                .ForMember(d=> d.Methodology, ad=> ad.Ignore())
                .ForMember(d => d.CraneRbiResults, ad => ad.Ignore())
                .ReverseMap().MaxDepth(3)
                .ForMember(d => d.CraneMethodologyName, ad => ad.MapFrom(d => (d.Methodology == null ? "" : d.Methodology.Name)))
                .ForMember(d => d.Methodology, ad => ad.Ignore())
                .ForMember(d => d.CraneRbiResults, ad => ad.Ignore());



            CreateMap<Equipment, EquipmentViewModel>().ReverseMap();
            CreateMap<FunctionalLocation, FunctionalLocationViewModel>().ReverseMap();
            CreateMap<WorkOrder, WorkOrderViewModel>().ReverseMap();
            CreateMap<SyncOperation, SyncOperationViewModel>().ReverseMap();

            CreateMap<AimsUser, AimsUserViewModel>().ReverseMap();
            CreateMap<AimsUser, UserDto>().ForMember(d => d.Roles, opt => opt.Ignore())
            .ForMember(d => d.UserId, opt => opt.MapFrom(di => di.ID))
            .ReverseMap();

            CreateMap<HcmlDocument, HcmlDocumentViewModel>().ReverseMap();
            CreateMap<EquipmentViewModel, AssetIntegrityStatusViewModel>().ReverseMap();
            CreateMap<AssetIntegrityStatus, AssetIntegrityStatusViewModel>().ReverseMap();
            CreateMap<WorkPack, WorkPackViewModel>().ReverseMap();
            CreateMap<WorkPackItem, WorkPackItemViewModel>().ReverseMap();
            CreateMap<st.AnomalyRegister, AnomalyRegisterDto>().ReverseMap();
            CreateMap<MechanicalComponentViewModel, AssetIntegrityStatusViewModel>().ForMember(d => d.InspectionType,
                    p => p.MapFrom(d => d.InspectionAssessment.InspectionScope))
                .ForMember(d => d.PlanDate, p => p.MapFrom(d => d.InspectionAssessment.TargetDate))
                .ForMember(d => d.EndDate, p => p.MapFrom(d => d.InspectionAssessment.TargetDate))
                .ReverseMap();


        }
    }
}