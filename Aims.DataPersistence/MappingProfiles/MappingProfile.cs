using AutoMapper;
using AutoMapper.EquivalencyExpression;
using HCML.Data.Models;
using HCML.Data.ViewModels;
using HCML.Mechanical.ViewModels;
using HCML.Structure.Models;
using HCML.Structure.ViewModels;

namespace Aims.DataPersistence.MappingProfiles
{
    public class MappingProfile : Profile
    {
        public static MapperConfiguration InitializeAutoMapper(Profile[] profile)
        {
            MapperConfiguration config = new MapperConfiguration(cfg =>
            {
                // cfg.CreateMap<MechanicalComponent, MechanicalComponentViewModel>().ReverseMap();
                // cfg.CreateMap<MechanicalComponent, ComponentCofViewModel>().ReverseMap();
                // cfg.CreateMap<MechanicalComponent, ComponentPofViewModel>().ReverseMap();
                // cfg.CreateMap<FluidHMBData, FluidHMBDataViewModel>().ReverseMap();
                // cfg.CreateMap<HCFluidProperties, HCFluidPropertiesViewModel>().ReverseMap();
                //
                // cfg.CreateMap<MechanicalComponentViewModel, ComponentPofViewModel>().ReverseMap();
                // cfg.CreateMap<MechanicalComponentViewModel, ComponentCofViewModel>().ReverseMap();
                //
                //
                // cfg.CreateMap<RCMAsset, RCMAssetViewModel>().ReverseMap();


                // cfg.CreateMap<Pipeline.Models.Pipeline, PipelineViewModel>().ReverseMap();
                // cfg.CreateMap<Pipeline.Models.PipelineSection, PipelineSectionViewModel>().ForMember(d => d.Data,
                //     dest => dest.MapFrom(m => new PipelineSectionDataViewModel
                //     {
                //         CathodicProtectionSystem = m.CathodicProtectionSystem,
                //         ConcreteCoatingThickness = m.ConcreteCoatingThickness,
                //         ExternalCoatingThickness = m.ExternalCoatingThickness,
                //         HydrotestPressure = m.HydrotestPressure,
                //         InternalCorrosionPrevention = m.InternalCorrosionPrevention,
                //         Piggable = m.Piggable,
                //         PipelineId = m.PipelineId,
                //         PipelineSectionID = m.PipelineSectionID,
                //         PipelineType = m.PipelineType,
                //         SafetySystem = m.SafetySystem,
                //         Section = m.Section,
                //         CorrosionAllowance = m.CorrosionAllowance,
                //         Cover = m.Cover,
                //         DepthOfCover = m.DepthOfCover,
                //         ExternalCoatingType = m.ExternalCoatingType,
                //         GasFlowrate = m.GasFlowrate,
                //         InternalCoatingThickness = m.InternalCoatingThickness,
                //         InternalCoatingType = m.InternalCoatingType,
                //         MaxOperatingPressure = m.MaxOperatingPressure,
                //         MaxOperatingTemperature = m.MaxOperatingTemperature,
                //         OilFlowrate = m.OilFlowrate,
                //         OperatingPressure = m.OperatingPressure,
                //         OperatingTemperature = m.OperatingTemperature,
                //         WaterDepth = m.WaterDepth,
                //         WaterFlowrate = m.WaterFlowrate,
                //         Total = m.Total,
                //         RightOfWay = m.RightOfWay,
                //         Rating = m.Rating
                //     })).ReverseMap();
                // cfg.CreateMap<Pipeline.Models.PipelineSection, PipelineSectionDataViewModel>().ReverseMap();
                // cfg.CreateMap<Pipeline.Models.PipelineSection, PipelineSectionConditionViewModel>().ReverseMap();
                // cfg.CreateMap<Pipeline.Models.PipelineSection, PipelineSectionOperationViewModel>().ReverseMap();
                // cfg.CreateMap<Pipeline.Models.PipelineMethodology, PipelineMethodologyViewModel>().ReverseMap();
                //
                //
                // cfg.CreateMap<Pipeline.Models.FreeSpan, FreeSpanViewModel>().ReverseMap();
                // cfg.CreateMap<Pipeline.Models.PipelineCathodicProtection, PipelineCathodicProtectionViewModel>()
                //     .ReverseMap();
                cfg.CreateMap<Equipment, EquipmentViewModel>().ReverseMap();
                cfg.CreateMap<FunctionalLocation, FunctionalLocationViewModel>().ReverseMap();
                cfg.CreateMap<WorkOrder, WorkOrderViewModel>().ReverseMap();
                cfg.CreateMap<SyncOperation, SyncOperationViewModel>().ReverseMap();

                cfg.CreateMap<AimsUser, AimsUserViewModel>().ReverseMap();
                cfg.CreateMap<AimsUser, UserDto>().ForMember(d => d.Roles, opt => opt.Ignore())
                    .ForMember(d => d.UserId, opt => opt.MapFrom(di => di.ID))
                    .ReverseMap();

                cfg.CreateMap<HcmlDocument, HcmlDocumentViewModel>().ReverseMap();

                cfg.CreateMap<EquipmentViewModel, AssetIntegrityStatusViewModel>().ReverseMap();
                
                cfg.CreateMap<AssetIntegrityStatus, AssetIntegrityStatusViewModel>().ReverseMap();

                cfg.CreateMap<WorkPack, WorkPackViewModel>().ReverseMap();
                cfg.CreateMap<WorkPackItem, WorkPackItemViewModel>().ReverseMap();

                cfg.CreateMap<AnomalyRegister,AnomalyRegisterDto>().ReverseMap();


                cfg.CreateMap<MechanicalComponentViewModel, AssetIntegrityStatusViewModel>().ForMember(d => d.InspectionType,
                    p => p.MapFrom(d => d.InspectionAssessment.InspectionScope))
                    .ForMember(d=> d.PlanDate, p=> p.MapFrom(d=> d.InspectionAssessment.TargetDate))
                    .ForMember(d => d.EndDate, p => p.MapFrom(d => d.InspectionAssessment.TargetDate))
                    .ReverseMap();

                cfg.AddCollectionMappers();
                foreach (var item in profile)
                {
                    cfg.AddProfile(item);
                }
            });
            return config;
        }
    }
}