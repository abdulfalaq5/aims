using AutoMapper;
using HCML.Pipeline.Models;
using HCML.Pipeline.ViewModels;
using HCML.Structure.Models;
using HCML.Structure.ViewModels;

namespace Aims.DataPersistence.MappingProfiles
{
    public class PipelineMappingProfile : Profile
    {
        public PipelineMappingProfile()
        {

            CreateMap<Pipeline, PipelineViewModel>()
                .ForMember(x => x.AreaName, op => op.Ignore())
                .ReverseMap();
            CreateMap<PipelineSection, PipelineSectionViewModel>().ForMember(d => d.Data,
                dest => dest.MapFrom(m => new PipelineSectionDataViewModel
                {
                    CathodicProtectionSystem = m.CathodicProtectionSystem,
                    ConcreteCoatingThickness = m.ConcreteCoatingThickness,
                    ExternalCoatingThickness = m.ExternalCoatingThickness,
                    //HydrotestPressure = m.HydrotestPressure,
                    InternalCorrosionPrevention = m.InternalCorrosionPrevention,
                    //Piggable = m.Piggable,
                    PipelineId = m.PipelineId,
                    PipelineSectionID = m.PipelineSectionID,
                    PipelineType = m.PipelineType,
                    SafetySystem = m.SafetySystem,
                    Section = m.Section,
                    CorrosionAllowance = m.CorrosionAllowance,
                    Cover = m.Cover,
                    DepthOfCover = m.DepthOfCover,
                    ExternalCoatingType = m.ExternalCoatingType,
                    GasFlowrate = m.GasFlowrate,
                    InternalCoatingThickness = m.InternalCoatingThickness,
                    InternalCoatingType = m.InternalCoatingType,
                    MaxOperatingPressure = m.MaxOperatingPressure,
                    MaxOperatingTemperature = m.MaxOperatingTemperature,
                    OilFlowrate = m.OilFlowrate,
                    OperatingPressure = m.OperatingPressure,
                    OperatingTemperature = m.OperatingTemperature,
                    WaterDepth = m.WaterDepth,
                    WaterFlowrate = m.WaterFlowrate,
                    Total = m.Total,
                    RightOfWay = m.RightOfWay,
                    Rating = m.Rating,

                })).ReverseMap();


            CreateMap<PipelineSection, PipelineSectionDataViewModel>().ReverseMap();
            CreateMap<PipelineSection, PipelineSectionConditionViewModel>().ReverseMap();
            CreateMap<PipelineSection, PipelineSectionOperationViewModel>()
                .ForMember(x => x.Width, op => op.Ignore())
                .ReverseMap();
            CreateMap<PipelineSection, PipelineSectionConsequenceViewModel>().ReverseMap();
            CreateMap<PipelineSectionViewModel, PipelineSectionDataViewModel>().ReverseMap();
            CreateMap<PipelineSectionViewModel, PipelineSectionConditionViewModel>().ReverseMap();
            CreateMap<PipelineSectionViewModel, PipelineSectionOperationViewModel>()
                .ForMember(x => x.Width, op => op.Ignore())
                .ReverseMap();
            CreateMap<PipelineSectionViewModel, PipelineSectionConsequenceViewModel>().ReverseMap();
            CreateMap<PipelineSectionViewModel, PipelineSectionRLViewModel>().ReverseMap();


            CreateMap<PipelineMethodology, PipelineMethodologyViewModel>().ReverseMap();
            CreateMap<PipelineMethodologyInspection, PipelineMethodologyInspectionViewModel>().MaxDepth(3).ReverseMap();
            CreateMap<PipelineMethodologyInspectionInterval, PipelineMethodologyInspectionIntervalViewModel>().ReverseMap();

            CreateMap<DamageHistory, DamageHistoryViewModel>()
                .ForMember(x => x.Pipeline, op => op.Ignore())
                .ReverseMap();
            CreateMap<MarineGrowth, MarineGrowthViewModel>().ReverseMap();

            CreateMap<Stability, StabilityViewModel>()
                .ForMember(x=> x.Pipeline, op=> op.Ignore())
                .ReverseMap();

            CreateMap<FreeSpan, FreeSpanViewModel>()
                .ForMember(x => x.Pipeline, op => op.Ignore())
                .ForMember(x => x.LengthSpan, op => op.Ignore()).ReverseMap();
            CreateMap<PipelineCathodicProtection, PipelineCathodicProtectionViewModel>()
                .ReverseMap();

            CreateMap<PipelineRbiRun, PipelineRbiRunViewModel>().MaxDepth(3).ReverseMap();
            CreateMap<PipelineRbiRunData, PipelineRbiRunDataViewModel>().MaxDepth(3)
                .ForMember(x => x.Inspected, op => op.Ignore())
                .ReverseMap();
            CreateMap<PipelineRbiRunItem, PipelineRbiRunItemViewModel>().MaxDepth(3).ReverseMap();
            CreateMap<PipelineRbiRunInspectionDetail, PipelineRbiRunInspectionDetailViewModel>().MaxDepth(3).ReverseMap();
            
        }
    }
}