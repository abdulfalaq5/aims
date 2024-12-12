using AutoMapper;
using HCML.Mechanical.Models;
using HCML.Mechanical.ViewModels;

namespace Aims.DataPersistence.MappingProfiles
{
    public class MechanicalMappingProfile : Profile
    {
        public MechanicalMappingProfile()
        {
            CreateMap<MechanicalComponent, MechanicalComponentViewModel>()
                .ForMember(x=> x.FluidHmbData, 
                    op=>op.Ignore())
                .ForMember(x=> x.HcFluidProperty, 
                    op=> op.Ignore())
                .ForMember(x => x.ActiveInspection,
                    op => op.Ignore())
                .ReverseMap();
            CreateMap<MechanicalComponent, ComponentCofViewModel>()
                .ForMember(x=> x.ComponentCofID,
        op=> op.Ignore())
                .ForMember(x=> x.StaticComponent, op=> op.Ignore())
                .ReverseMap();
            CreateMap<MechanicalComponent, ComponentPofViewModel>()
                .ForMember(x=> x.ID, op=>op.Ignore())
                .ForMember(x=> x.ComponentViewModel, op=>op.Ignore())
                .ReverseMap();
            CreateMap<FluidHMBData, FluidHMBDataViewModel>().ReverseMap();
            CreateMap<HCFluidProperties, HCFluidPropertiesViewModel>().ReverseMap();

            CreateMap<MechanicalComponentViewModel, ComponentPofViewModel>()
                .ForMember(x => x.ID, op => op.Ignore())
                .ForMember(x => x.ComponentViewModel, op => op.Ignore())
                .ReverseMap();
            CreateMap<MechanicalComponentViewModel, ComponentCofViewModel>()
                .ForMember(x=> x.ComponentCofID, op=>op.Ignore())
                .ForMember(x => x.StaticComponent, op => op.Ignore())
                .ReverseMap();

            CreateMap< MechanicalComponentInspection, MechanicalComponentInspectionViewModel>()
                .ReverseMap();
               
            CreateMap<RCMAsset, RCMAssetViewModel>()
                .ForMember(x=> x.AreaName, op=> op.Ignore())
                .ForMember(x => x.MaintenanceTaskLists, op => op.Ignore())
                .ForMember(x => x.RecertificationTaskLists, op => op.Ignore())
                .ForMember(x => x.Matrix, op => op.Ignore())
                .ReverseMap();
            CreateMap<RCMMaintenanceTaskList, RCMMaintenanceTaskListViewModel>().ReverseMap();
            CreateMap<RCMRecertificationTaskList, RCMRecertificationTaskListViewModel>().ReverseMap();

            CreateMap<PSVComponent, PSVComponentViewModel>()
                .ForMember(x => x.Calculation, op => op.Ignore())
                .ReverseMap();

            //CreateMap<PSVComponent, MechanicalComponentViewModel>()
            //    .ForMember(d=> d.StaticComponentID, op=> op.MapFrom(d=> d.PSVComponentID))
            //    .ForMember(d=> d.ComponentType, op=> op.MapFrom(d=> d.PSVType))
            //    .ForMember(d=> d.PipingTagNo, op=> op.MapFrom(d=> d.ProtectedEquipmentAssetID))
            //    .ForMember(d=> d.PID, op => op.MapFrom(d=> d.))
        }
    }
}