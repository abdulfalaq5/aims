using AutoMapper;
using HCML.Data.ViewModels;
using HCML.Structure.ViewModels;
using HCML.Web.Models;
using da = HCML.Data.Models;
using st = HCML.Structure.Models;

namespace HCML.Web.Providers
{
    public class WebMappingProfile : Profile
    {

        public WebMappingProfile()
        {
            #region platform
            CreateMap<PlatformDto, PlatformViewModel>().ReverseMap();
            CreateMap<st.Platform, PlatformViewModel>().ForMember(d => d.DesignData, dest => dest.MapFrom(m => new DesignDataDto
            {
                ScourDepth = m.ScourDepth,
                ScourDepthRemarks = m.ScourDepthRemarks,
                DesignRemarks = m.DesignRemarks
            }))
                .ForMember(d => d.ConsequenceData, dest => dest.MapFrom(m => new ConsequenceOfFailureDto
                {
                    OilProduction = m.OilProduction,
                    GasProduction = m.GasProduction,
                    BusinessReputationImpact = m.BusinessReputationImpact,
                    BusinessReputationImpactDescription = m.BusinessReputationImpactDescription,
                    EnvironmentalDescription = m.EnvironmentalDescription,
                    EnvironmentalImpact = m.EnvironmentalImpact,
                    //    HealthImpact = m.HealthImpact,
                    //    HealthImpactDescription = m.HealthImpactDescription,
                    //    NumOfPublicAffected = m.NumOfPublicAffected,
                    //    NumOfWorkforceAffected = m.NumOfWorkforceAffected,

                    NumOfPeopleOnBoard = m.NumOfPeopleOnBoard,
                    NumOfPeopleOnBoardDescription = m.NumOfPeopleOnBoardDescription,
                    PlatformDependencies = m.PlatformDependencies,
                    PlatformId = m.PlatformId,
                    PlatformName = m.Name,
                    ProductionLossImpact = m.ProductionLossImpact,
                    //    SafetyImpact = m.SafetyImpact,
                    //    SafetyImpactDescription = m.SafetyImpactDescription,
                    SpillPeriod = m.SpillPeriod,
                    TotalFacility = m.TotalFacility,
                    TotalFacilityLoss = m.TotalFacilityLoss,
                    TotalProductionLoss = m.TotalProductionLoss,
                    OriginalPlatformWeight = m.EquipmentWeight + m.PileWeight + m.SubStructreWeight + m.TopsideWeight,
                    ReplacementPeriod = m.ReplacementPeriod

                }))
                .ForMember(d => d.StructureData, dest => dest.MapFrom(m => new StructureDataDto { PlatformId = m.PlatformId, PlatformName = m.Name, StructureAnalysisRemarks = m.StructureAnalysisRemarks }))
                .ReverseMap();

            CreateMap<st.Platform, PlatformDto>().ForMember(d => d.ConsequenceData, dest => dest.MapFrom(m => new ConsequenceOfFailureDto
            {
                OilProduction = m.OilProduction,
                GasProduction = m.GasProduction,
                BusinessReputationImpact = m.BusinessReputationImpact,
                BusinessReputationImpactDescription = m.BusinessReputationImpactDescription,
                EnvironmentalDescription = m.EnvironmentalDescription,
                EnvironmentalImpact = m.EnvironmentalImpact,
                //    HealthImpact = m.HealthImpact,
                //    HealthImpactDescription = m.HealthImpactDescription,
                //    NumOfPublicAffected = m.NumOfPublicAffected,
                //    NumOfWorkforceAffected = m.NumOfWorkforceAffected,

                NumOfPeopleOnBoard = m.NumOfPeopleOnBoard,
                NumOfPeopleOnBoardDescription = m.NumOfPeopleOnBoardDescription,
                PlatformDependencies = m.PlatformDependencies,
                PlatformId = m.PlatformId,
                PlatformName = m.Name,
                ProductionLossImpact = m.ProductionLossImpact,
                //    SafetyImpact = m.SafetyImpact,
                //    SafetyImpactDescription = m.SafetyImpactDescription,
                SpillPeriod = m.SpillPeriod,
                TotalFacility = m.TotalFacility,
                TotalFacilityLoss = m.TotalFacilityLoss,
                TotalProductionLoss = m.TotalProductionLoss,
                OriginalPlatformWeight = m.EquipmentWeight + m.PileWeight + m.SubStructreWeight + m.TopsideWeight,
                ReplacementPeriod = m.ReplacementPeriod

            })).ReverseMap();
            // CreateMap<da.AIMSUser, UserDto>().ForMember(d => d.Roles, opt => opt.Ignore()).ReverseMap();
            // CreateMap<st.Platform, DesignDataDto>().ForMember(d => d.PlatformName, dest => dest.MapFrom(m => m.Name)).ReverseMap();
            CreateMap<st.Platform, ConsequenceOfFailureDto>().ForMember(d => d.PlatformName, dest => dest.MapFrom(m => m.Name)).ReverseMap();
            // CreateMap<st.Platform, StructureDataDto>().ForMember(d => d.PlatformName, dest => dest.MapFrom(m => m.Name)).ReverseMap();
            // CreateMap<st.AssesmentData, AssesmentDataViewModel>().ReverseMap();
            // CreateMap<st.AssesmentDataInspectionDetail, AssesmentDataInspectionDetailDto>().ReverseMap();

            // CreateMap<Pipeline.Models.Pipeline, Pipeline.ViewModels.PipelineViewModel>().ReverseMap();


            CreateMap<da.Area, AreaDto>().ForSourceMember(d => d.Platforms, opt => opt.DoNotValidate()).ForMember(d => d.AreaId, s => s.MapFrom(v => v.ID));
            CreateMap<AreaDto, da.Area>().ForMember(d => d.Platforms, opt => opt.Ignore()).ForMember(d => d.ID, s => s.MapFrom(v => v.AreaId));


            // CreateMap<st.Platform, DesignDataDto>().ForMember(d => d.PlatformName, dest => dest.MapFrom(m => m.Name)).ReverseMap();
            CreateMap<st.Platform, ConsequenceOfFailureViewModel>().ForMember(d => d.PlatformName, dest => dest.MapFrom(m => m.Name)).ReverseMap();
            CreateMap<st.Platform, ConsequenceOfFailureDto>().ForMember(d => d.PlatformName, dest => dest.MapFrom(m => m.Name)).ReverseMap();
            // CreateMap<st.Platform, StructureDataDto>().ForMember(d => d.PlatformName, dest => dest.MapFrom(m => m.Name)).ReverseMap();
            // CreateMap<st.PlatformDependency, PlatformDependencyDto>().ReverseMap();
            // CreateMap<st.FatiqueLifeAnalysis, FatiqueLifeAnalysisDto>().ReverseMap();
            // CreateMap<st.PlatformWeightChange, PlatformWeightChangeDto>().ReverseMap();
            // CreateMap<st.PileCapacityAnalysis, PileCapacityAnalysisDto>().ReverseMap();


            CreateMap<AssesmentDataDto, AssesmentDataViewModel>().ReverseMap();
            // CreateMap<st.AssesmentDataDetail, AssesmentDataDetailDto>().ReverseMap();

            // CreateMap<st.AssesmentDataInspectionDetail, AssesmentDataInspectionDetailDto>().ReverseMap();

            // CreateMap<st.AssesmentRun, AssesmentRunViewModel>().ForMember(d => d.PostProcessingDatas, opt => opt.Ignore()).ReverseMap();
            // CreateMap<st.PostProcessingData, AssesmentDataViewModel>().ReverseMap();
            // CreateMap<st.DesignWaterDepth, DesignWaterDepthDto>().ReverseMap();
            // CreateMap<st.DesignWaveRecord, DesignWaveRecordDto>().ReverseMap();
            // CreateMap<st.DesignSeismicData, DesignSeismicDataDto>().ReverseMap();
            // CreateMap<st.WaveInDeck, WaveInDeckDto>().ReverseMap();

            // CreateMap<st.MarineGrowthData, MarineGrowthDataDto>().ReverseMap();
            // CreateMap<st.PileCapacityData, PileCapacityDataDto>().ReverseMap();
            // CreateMap<st.CorrosionAllowanceData, CorrosionAllowanceDataDto>().ReverseMap();

            CreateMap<st.InspectionData, InspectionDataDto>().ReverseMap();
            // CreateMap<st.InspectionDataAnodeSurvey, InspectionDataAnodeSurveyDto>().ReverseMap();
            // CreateMap<st.InspectionDataCathodicProtection, InspectionDataCathodicProtectionDto>().ReverseMap();
            // CreateMap<st.InspectionDataMarineGrowth, InspectionDataMarineGrowthDto>().ReverseMap();
            // CreateMap<st.InspectionDataScourSurvey, InspectionDataScourSurveyDto>().ReverseMap();
            // CreateMap<st.InspectionDataWallThicknes, InspectionDataWallThicknesDto>().ReverseMap();

            #endregion

            CreateMap<ReportFileDto, ReportFileViewModel>().ReverseMap();
            CreateMap<st.UserManual, UserManualDto>().ForMember(d => d.DocumentFile, p => p.Ignore()).ReverseMap();

            CreateMap<st.AnomalyRegister, AnomalyRegisterDto>()
                .ForMember(d => d.Field, p => p.Ignore()).ReverseMap();

            /// CRANES
            CreateMap<CraneRbiSummaryViewModel, CraneSummaryDashboardViewModel>().MaxDepth(3).ReverseMap();

            CreateMap<CraneReportFileDto, CraneReportFileViewModel>().ReverseMap();
            CreateMap<HcmlDocumentDto, HcmlDocumentViewModel>().ReverseMap();
        }
    }
}
