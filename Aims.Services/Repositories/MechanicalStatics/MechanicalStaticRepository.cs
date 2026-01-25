using System.Linq.Expressions;
using Aims.Application.Services.Contracts;
using Aims.Application.Services;
using Aims.DataPersistence;
using AutoMapper;
using HCML.Data.Models;
using Aims.Application.ViewModels;
using HCML.Mechanical.Constant;
using HCML.Mechanical.Models;
using HCML.Mechanical.ViewModels;
using Microsoft.EntityFrameworkCore;
using Serilog.Core;
using System.Linq;
using Microsoft.AspNetCore.Builder;

namespace Aims.Application.Repositories.MechanicalStatics
{
    public class MechanicalStaticRepository : IMechanicalStaticRepository
    {
        private readonly AreaRepository _areaRepository;
        private readonly FluidHmbDataRepository _fluidHmbDataRepository;
        private readonly IEquipmentRepository _equipmentRepository;
        private readonly AimsDb Context;
        private readonly IMapper _mapper;

        public MechanicalStaticRepository(AimsDb dbcontext, IMapper mapper,
            AreaRepository areaRepository,
            FluidHmbDataRepository fluidHmbDataRepository, IEquipmentRepository equipment)


        {
            Context = dbcontext;
            _mapper = mapper;
            this._areaRepository = areaRepository;
            this._fluidHmbDataRepository = fluidHmbDataRepository;
            this._equipmentRepository = equipment;
        }


        public IEnumerable<SimplifiedRiskSummary> MechanicalStaticSummary()
        {
            var data = (from a in Context.MeComponents
                // group a by new
                // {
                //     RiskRankingRbiDate = a.RiskRankingRbiDate.Substring(0, 1),
                //     RiskRankingPlanDate = a.RiskRankingPlanDate.Substring(0, 1),
                //     RiskRankingPlanDateWithInspection = a.RiskRankingPlanDateWithInspection.Substring(0, 1)
                // }
                // into g
                select new
                {
                    // g.Key.RiskRankingRbiDate, g.Key.RiskRankingPlanDate, g.Key.RiskRankingPlanDateWithInspection,
                    a.RiskRankingPlanDate,
                    a.RiskRankingRbiDate,
                    a.RiskRankingPlanDateWithInspection
                    ,a.StaticComponentID
                }).TagWith("mechanical summary").ToList();

            List<SimplifiedRiskSummary> res = new List<SimplifiedRiskSummary>(data.Count);
            if (data.Count > 0)
            {
                res.Add(new SimplifiedRiskSummary("L", data.Count(x => x.RiskRankingRbiDate.Substring(0, 1) == "L"),
                    data.Count(x => x.RiskRankingPlanDate.Substring(0, 1) == "L"),
                    data.Count(x => x.RiskRankingPlanDateWithInspection.Substring(0, 1) == "L")));
                res.Add(new SimplifiedRiskSummary("M", data.Count(x => x.RiskRankingRbiDate.Substring(0, 1) == "M"),
                    data.Count(x => x.RiskRankingPlanDate.Substring(0, 1) == "M"),
                    data.Count(x => x.RiskRankingPlanDateWithInspection.Substring(0, 1) == "M")));
                res.Add(new SimplifiedRiskSummary("H", data.Count(x => x.RiskRankingRbiDate.Substring(0, 1) == "H"),
                    data.Count(x => x.RiskRankingPlanDate.Substring(0, 1) == "H"),
                    data.Count(x => x.RiskRankingPlanDateWithInspection.Substring(0, 1) == "H")));
                res.Add(new SimplifiedRiskSummary("I", data.Count(x => x.RiskRankingRbiDate.Substring(0, 1) == "I"),
                    data.Count(x => x.RiskRankingPlanDate.Substring(0, 1) == "I"),
                    data.Count(x => x.RiskRankingPlanDateWithInspection.Substring(0, 1) == "I")));
            }

            return res;
        }

        public IEnumerable<ActiveMechanicalComponentViewModel> GetActiveComponent()
        {
            IEnumerable<ActiveMechanicalComponentViewModel> data = (from a in Context.MeComponents
                where a.EquipmentId.HasValue
                select new ActiveMechanicalComponentViewModel
                {
                    StaticComponentID = a.StaticComponentID, EquipmentId = a.EquipmentId,
                    SiteName = a.SiteName,
                    Area = a.Area,
                    FacilityName = a.FacilityName,
                    SystemID = a.SystemID,
                    PipingID = a.PipingID
                }).ToList();
            if (data is null)
                return null;

            return data;
        }

        public MechanicalComponentViewModel GetByEquipmentId(int? equipmentId)
        {
            var data = (from e in Context.MeComponents
                where e.EquipmentId == equipmentId
                select new MechanicalComponentViewModel
                {
                    StaticComponentID = e.StaticComponentID,
                    EquipmentId = e.EquipmentId,
                    SiteName = e.SiteName,
                    Area = e.Area,
                    FacilityName = e.FacilityName,
                    SystemID = e.SystemID,
                    SAPNumber = e.SAPNumber,
                    AreaID = e.AreaID,
                    ComponentCategory = e.ComponentCategory,
                }).FirstOrDefault();
            var m = new MechanicalComponentViewModel();
            _mapper.Map(data, m);
            return m;
        }

        public IEnumerable<MechanicalComponentListItem> GetByAreaId(int areaId, string[] categories)
        {
            var data = Context.MeComponents.Where(d => d.AreaID == areaId && categories.Contains(d.ComponentCategory))
                .Select(x => new MechanicalComponentListItem
                {
                    Area = x.Area,
                    AreaID = x.AreaID,
                    SiteName = x.SiteName,
                    FacilityName = x.FacilityName,
                    SystemID = x.SystemID,
                    PipingID = x.PipingID,
                    PipingTagNo = x.PipingTagNo,
                    ComponentCategory = x.ComponentCategory,
                    ComponentType = x.ComponentType,
                    StaticComponentID = x.StaticComponentID,
                    RiskRankingPlanDate = x.RiskRankingPlanDate,
                    RiskRankingPlanDateWithInspection = x.RiskRankingPlanDateWithInspection,
                    RiskRankingRbiDate = x.RiskRankingRbiDate,
                    Internal_Thinning_MeasuredThickness = x.Internal_Thinning_MeasuredThickness
                }).ToList();

            return data;
        }

        public IEnumerable<MechanicalComponentViewModel> GetByAreaId(int areaId)
        {
            var data = Context.MeComponents
                .Where(x => x.AreaID == areaId).ToList();

            var model = new List<MechanicalComponentViewModel>();
            _mapper.Map(data, model);
            return model;
        }

        public IEnumerable<MechanicalComponentViewModel> Get()
        {
            var data = Context.MeComponents
                .ToList();
            var model = new List<MechanicalComponentViewModel>();
            _mapper.Map(data, model);
            return model;
        }

        public IEnumerable<FluidHMBDataViewModel> GetFluidHmbData()
        {
            var fluidHmb = Context.ME_FluidHMBDatas.ToList();
            var model = new List<FluidHMBDataViewModel>();
            _mapper.Map(fluidHmb, model);
            return model;
        }

        // public IEnumerable<HCFluidPropertiesViewModel> GetFluidProperties()
        // {
        //     var fluidProp=Context.ME_HCFluidProperties.ToList();
        //     var model = new List<HCFluidPropertiesViewModel>();
        //     _mapper.Map(fluidProp, model);
        //     return model;
        // }
        public IEnumerable<MechanicalComponentViewModel> Get(int[] componentIds)
        {
            var data = Context.MeComponents.Where(x => componentIds.Contains(x.StaticComponentID)).ToList();
            var model = new List<MechanicalComponentViewModel>();
            _mapper.Map(data, model);
            return model;
        }

        public IEnumerable<MechanicalComponent> Get(Expression<Func<MechanicalComponent, bool>>? filter = null,
            Func<IQueryable<MechanicalComponent>, IOrderedQueryable<MechanicalComponent>>? orderBy = null,
            string includeProperties = "")
        {
            IQueryable<MechanicalComponent> query = Context.MeComponents;

            if (filter != null)
            {
                query = query.Where(filter);
            }

            foreach (var includeProperty in includeProperties.Split
                         (new[] { ',' }, StringSplitOptions.RemoveEmptyEntries))
            {
                query = query.Include(includeProperty);
            }

            if (orderBy != null)
            {
                return orderBy(query).ToList();
            }
            else
            {
                return query.ToList();
            }
        }

        public MechanicalComponentViewModel GetFluidData(MechanicalComponentViewModel model)
        {
            // GET FLUID DATA
            var fluidData = _fluidHmbDataRepository.GetFluidData(model.HMB);

            // GET HC FLUID PROPERTY
            if (fluidData != null)
            {
                var hcfluidpropertydata =
                    HcFluidPropertiesTable.Properties.FirstOrDefault(d => d.Component == fluidData.RepFluid);
                model.HcFluidProperty = hcfluidpropertydata;
                model.FluidHmbData = fluidData;
            }

            return model;
        }

        public MechanicalComponentViewModel GetInspections(MechanicalComponentViewModel model,
            IEnumerable<MechanicalComponentInspectionViewModel> inspectionviewmodel)
        {
            var activeInsp = inspectionviewmodel.FirstOrDefault(d => d.IsActive);
            if (activeInsp != null)
            {
                model.SetActiveInspection(activeInsp);
            }

            model.Inspections = inspectionviewmodel.ToList();
            return model;
        }

        public MechanicalComponentViewModel GetData(int staticComponentId)
        {
            MechanicalComponent data = Context.MeComponents
            .Where(a => a.StaticComponentID != null && a.StaticComponentID == staticComponentId)
            .FirstOrDefault();
            
            if (data is null)
                return null;
            MechanicalComponentViewModel model = new MechanicalComponentViewModel();
            _mapper.Map(data, model);

            model = GetFluidData(model);
            model.RiskResult = new MechanicalStaticCalculator(model, Logger.None).GetResult();
            // GET INSPECTIONS
            IEnumerable<MechanicalComponentInspection> inspection = (from i in Context.ME_ComponentInspections
                where i.StaticComponentID == staticComponentId
                select i).ToList();
            IEnumerable<MechanicalComponentInspectionViewModel> inspectionviewmodel =
                new List<MechanicalComponentInspectionViewModel>();
            _mapper.Map(inspection, inspectionviewmodel);

            // GET FLUID DATA
            //var fluidData = _fluidHmbDataRepository.GetFluidData(model.HMB);

            // GET HC FLUID PROPERTY
            //if (fluidData != null)
            //{
            //    var hcfluidpropertydata = HcFluidPropertiesTable.Properties.FirstOrDefault(d=> d.Component==fluidData.RepFluid);// hcfluidrepository.GetData(fluidData.RepFluid);
            //    model.HcFluidProperty = hcfluidpropertydata;
            //    model.FluidHmbData = fluidData;
            //}


            var activeInsp = inspectionviewmodel.FirstOrDefault(d => d.IsActive);
            if (activeInsp != null)
            {
                model.SetActiveInspection(activeInsp);
            }

            model.Inspections = inspectionviewmodel.ToList();
            model.SetInspectionAssessment(new InspectionAssessmentCalculation(model));
            return model;
        }

        public int CreateComponent(MechanicalComponent data)
        {
            Context.MeComponents.Add(data);
            ComponentPof pof = new ComponentPof { StaticComponent = data };
            ComponentCof cof = new ComponentCof { StaticComponent = data };
            Context.ME_ComponentCofs.Add(cof);
            Context.ME_ComponentPofs.Add(pof);
            return data.StaticComponentID;
        }

        public int UpdateInspection(MechanicalComponentInspectionViewModel inspectionViewModel)
        {
            var componentdata = GetById(inspectionViewModel.StaticComponentID);
            if (componentdata == null)
            {
                return 0; // Component not found
            }

            componentdata.Internal_Thinning_MeasuredThickness = inspectionViewModel.InternalThinningMeasuredThickness;
            componentdata.Internal_Thinning_LastInspectionDate =
                inspectionViewModel.InternalThinningInspectionDate!.Value;
            componentdata.Internal_Thinning_NoOfInspection = inspectionViewModel.InternalThinningNumberOfInspection;
            componentdata.Internal_Thinning_InspectionEffectiveness =
                inspectionViewModel.InternalThinningInspectionEffectiveness;
            componentdata.Internal_Thinning_CRMethod = inspectionViewModel.InternalThinningCrMethod;

            componentdata.External_Thinning_PaintingCondition = inspectionViewModel.ExternalThinningPaintingCondition;
            componentdata.External_Thinning_CRMethod = inspectionViewModel.ExternalThinningCrMethod;
            componentdata.External_Thinning_InsulationCondition =
                inspectionViewModel.ExternalThinningInsulationCondition;
            componentdata.External_Thinning_MeasuredExternalCR = inspectionViewModel.ExternalThinningMeasuredExternalCr;
            // componentdata.External_Thinning_EstimatedExternalCR = inspectionViewModel.ExternalThinningEstimatedExternalCr;
            componentdata.External_Thinning_NoofInspection = inspectionViewModel.ExternalThinningNoOfInspection;
            componentdata.External_Thinning_InspectionEffectiveness =
                inspectionViewModel.ExternalThinningInspectionEffectiveness;

            componentdata.Cracking_InspectionEffectiveness = inspectionViewModel.CrackingInspectionEffectiveness;
            componentdata.Cracking_LastInspectionDate = inspectionViewModel.CrackingLastInspectionDate;
            componentdata.Cracking_NoofInspection = inspectionViewModel.CrackingNoOfInspection;

            componentdata.PipeSupportQuality = inspectionViewModel.PipeSupportQuality;

            //componentdata.RiskRankingRbiDate = inspectionViewModel.RiskRankingRbiDate.Rank;
            //componentdata.RiskRankingPlanDateWithInspection = mechanicalComponent.RiskRankingPlanDateWithInspection.Rank;
            //componentdata.RiskRankingPlanDate = mechanicalComponent.RiskRankingPlanDate.Rank;

            Update(componentdata);
            int res = Context.SaveChanges();
            return res;
        }

        public int Create(MechanicalComponentViewModel mechanicalComponent)
        {
            var data = new MechanicalComponent();
            var area = _areaRepository.GetById(mechanicalComponent.AreaID);
            if (area == null)
            {
                return 0; // Area not found
            }
            mechanicalComponent.Area = area.Name;

            _mapper.Map(mechanicalComponent, data);

            CreateComponent(data);
            int res = Context.SaveChanges();
            return res;
        }

        public int Edit(MechanicalComponentViewModel mechanicalComponent)
        {
            var equipment = _equipmentRepository.Get(d => d.FuncLoc == mechanicalComponent.FuncLoc).FirstOrDefault();
            var data = GetById(mechanicalComponent.StaticComponentID);
            if (data == null)
            {
                return 0; // Component not found
            }
            var area = _areaRepository.GetById(mechanicalComponent.AreaID);
            if (area == null)
            {
                return 0; // Area not found
            }
            mechanicalComponent.Area = area.Name;

            mechanicalComponent.FluidHmbData = _fluidHmbDataRepository.GetFluidData(mechanicalComponent.HMB);
            //_mapper.Map(mechanicalComponent,data);
            data.StaticComponentID = mechanicalComponent.StaticComponentID;
            data.AreaID = mechanicalComponent.AreaID;
            data.SiteName = mechanicalComponent.SiteName;
            data.Area = mechanicalComponent.Area;
            data.SystemID = mechanicalComponent.SystemID;
            data.FacilityName = mechanicalComponent.FacilityName;
            data.CC = mechanicalComponent.CC;
            data.PipingID = mechanicalComponent.PipingID;
            data.PipingTagNo = mechanicalComponent.PipingTagNo;
            data.EquipmentName = mechanicalComponent.EquipmentName;
            data.Identifier = mechanicalComponent.Identifier;
            data.FuncLoc = mechanicalComponent.FuncLoc;
            if (equipment != null)
            {
                data.SAPNumber = equipment.SAPNumber;
                data.EquipmentId = equipment.ID;
            }

            data.ComponentType = mechanicalComponent.ComponentType;
            data.ComponentCategory = mechanicalComponent.ComponentCategory;
            data.PID = mechanicalComponent.PID;
            data.StartDate = mechanicalComponent.StartDate;
            data.PlanDate = mechanicalComponent.PlanDate;
            data.RBIDate = mechanicalComponent.RBIDate;
            data.OperatingTemperature = mechanicalComponent.OperatingTemperature;
            data.OperatingPressure = mechanicalComponent.OperatingPressure;
            data.DesignTemperature = mechanicalComponent.DesignTemperature;
            data.DesignPressure = mechanicalComponent.DesignPressure;
            data.Insulation = mechanicalComponent.Insulation;
            data.Cladding = mechanicalComponent.Cladding;
            data.PWHT = mechanicalComponent.PWHT;
            data.Diameter = mechanicalComponent.Diameter;
            data.Length = mechanicalComponent.Length;
            data.MaterialSpec = mechanicalComponent.MaterialSpec;
            data.FurnishedThickness = mechanicalComponent.FurnishedThickness;
            data.MinimumThickness = mechanicalComponent.MinimumThickness;
            data.Hardness = mechanicalComponent.Hardness;
            data.Weld = mechanicalComponent.Weld;
            data.FluidName = mechanicalComponent.FluidName;
            data.HMB = mechanicalComponent.HMB;
            data.ClContent = mechanicalComponent.ClContent;
            data.pH = mechanicalComponent.pH;
            data.PipingServiceClass = mechanicalComponent.PipingServiceClass;
            data.InternalThinning = mechanicalComponent.InternalThinning;
            data.ExternalThinning = mechanicalComponent.ExternalThinning;
            data.Cracking = mechanicalComponent.Cracking;
            data.MechanicalFatique = mechanicalComponent.MechanicalFatique;

            data.Internal_Thinning_Mechanism = mechanicalComponent.Internal_Thinning_Mechanism;
            data.Internal_Thinning_CRMethod = mechanicalComponent.Internal_Thinning_CRMethod;
            data.Internal_Thinning_CalculatedCR = mechanicalComponent.Internal_Thinning_CalculatedCR;
            data.Internal_Thinning_LastInspectionDate =
                mechanicalComponent.Internal_Thinning_LastInspectionDate;
            data.Internal_Thinning_NoOfInspection = mechanicalComponent.Internal_Thinning_NoOfInspection;
            data.Internal_Thinning_InspectionEffectiveness =
                mechanicalComponent.Internal_Thinning_InspectionEffectiveness;


            data.External_Thinning_PaintingCondition = mechanicalComponent.External_Thinning_PaintingCondition;
            data.External_Thinning_ClimateFactor = mechanicalComponent.External_Thinning_ClimateFactor;
            data.External_Thinning_CRMethod = mechanicalComponent.External_Thinning_CRMethod;
            data.External_Thinning_InsulationCondition = mechanicalComponent.External_Thinning_InsulationCondition;
            data.External_Thinning_MeasuredExternalCR =
                mechanicalComponent.External_Thinning_MeasuredExternalCR;
            data.External_Thinning_EstimatedExternalCR =
                mechanicalComponent.External_Thinning_EstimatedExternalCR;
            data.External_Thinning_NoofInspection = mechanicalComponent.External_Thinning_NoofInspection;
            data.External_Thinning_InspectionEffectiveness =
                mechanicalComponent.External_Thinning_InspectionEffectiveness;

            data.Cracking_NoofInspection = mechanicalComponent.Cracking_NoofInspection;
            data.Cracking_InspectionEffectiveness = mechanicalComponent.Cracking_InspectionEffectiveness;
            data.Cracking_LastInspectionDate = mechanicalComponent.Cracking_LastInspectionDate;
            data.PipeSupportQuality = mechanicalComponent.PipeSupportQuality;

            data.HSE_COF_FluidCategory_Flammability = mechanicalComponent.HSE_COF_FluidCategory_Flammability;
            data.HSE_COF_FluidCategory_Toxicity = mechanicalComponent.HSE_COF_FluidCategory_Toxicity;
            data.DailyProductionLost = mechanicalComponent.DailyProductionLost;

            data.MaxInspectionIntervalActivation = mechanicalComponent.MaxInspectionIntervalActivation;

            //SetRiskRanking(mechanicalComponent, data);

            Update(data);
            int res = Context.SaveChanges();

            return res;
        }

        private void SetRiskRanking(MechanicalComponentViewModel mechanicalComponent, MechanicalComponent data)
        {
            data.RiskRankingRbiDate = mechanicalComponent.RiskResult.RiskRankingRbiDate.Rank;
            data.RiskRankingPlanDateWithInspection =
                mechanicalComponent.RiskResult.RiskRankingPlanDateWithInspection.Rank;
            data.RiskRankingPlanDate = mechanicalComponent.RiskResult.RiskRankingPlanDate.Rank;
        }

        public void Update(MechanicalComponent data)
        {
            Context.MeComponents.Attach(data);
            Context.Entry(data).State = EntityState.Modified;
        }

        public int Update(MechanicalComponentViewModel[] data)
        {
            List<MechanicalComponent> ur = new List<MechanicalComponent>();
            foreach (var d in data)
            {
                var equipment = _equipmentRepository.Get(x => x.FuncLoc == d.FuncLoc).FirstOrDefault();
                var model = GetById(d.StaticComponentID);
                if (model != null)
                {
                    SetRiskRanking(d, model);
                    ur.Add(model);
                }
            }

            Context.MeComponents.UpdateRange(ur.ToArray());
            int r = Context.SaveChanges();
            return r;
        }

        public void UpdateFssSummary(int id, string summary)
        {
            var entity = new MechanicalComponent
            {
                StaticComponentID = id,
                FSS_Summary = summary
            };

            Context.MeComponents.Attach(entity);
            Context.Entry(entity).Property(x => x.FSS_Summary).IsModified = true;
        }


        public int Remove(int id)
        {
            var mechanicalComponent = GetById(id);
            if (mechanicalComponent != null)
            {
                Context.MeComponents.Remove(mechanicalComponent);
                return Context.SaveChanges();
            }

            return 0;
        }

        public Dictionary<InspectionAssessmentCalculation, MechanicalComponentViewModel> InspectionAssessment()
        {
            var model = Context.MeComponents.ToList();
            var datas = new List<MechanicalComponentViewModel>();
            _mapper.Map(model, datas);
            var res = datas.Select(d => new { I = new InspectionAssessmentCalculation(d), Component = d })
                .ToDictionary(pa => pa.I, val => val.Component);

            return res;
        }

        public MechanicalComponent? GetById(int id)
        {
            return Context.MeComponents.FirstOrDefault(x => x.StaticComponentID == id);
        }

        public IEnumerable<MechanicalComponentListItem> GetIndexData(int areaid = 0)
        {
            var data = Context.MeComponents
                .Select(x => new MechanicalComponentListItem
                {
                    Area = x.Area,
                    AreaID = x.AreaID,
                    SiteName = x.SiteName,
                    FacilityName = x.FacilityName,
                    SystemID = x.SystemID,
                    PipingID = x.PipingID,
                    PipingTagNo = x.PipingTagNo,
                    ComponentCategory = x.ComponentCategory,
                    ComponentType = x.ComponentType,
                    StaticComponentID = x.StaticComponentID,
                    RiskRankingPlanDate = x.RiskRankingPlanDate,
                    RiskRankingPlanDateWithInspection = x.RiskRankingPlanDateWithInspection,
                    RiskRankingRbiDate = x.RiskRankingRbiDate,
                    Internal_Thinning_MeasuredThickness = x.Internal_Thinning_MeasuredThickness,
                    FSS_Summary = x.FSS_Summary
                });
            if (areaid != 0)
            {
                data = data.Where(x => x.AreaID == 0);
            }

            return data;
        }

        public IEnumerable<MechanicalComponentListItem> GetIndexDataCom(int areaid)
        {
            var data = Context.MeComponents
                .Where(x => x.StaticComponentID == areaid)
                .Select(x => new MechanicalComponentListItem
                {
                    DesignPressure = x.DesignPressure,
                    DesignTemperature = x.DesignTemperature,
                    MaterialSpec = x.MaterialSpec,
                    FurnishedThickness = x.FurnishedThickness
                });

            return data;
        }


        public IEnumerable<MechanicalComponentListItem> GetIndexDataCategory(string[] categories,int areaid = 0)
        {
            var data = Context.MeComponents.Where(d => categories.Contains(d.ComponentCategory))
                .Select(x => new MechanicalComponentListItem
                {
                    Area = x.Area,
                    AreaID = x.AreaID,
                    SiteName = x.SiteName,
                    FacilityName = x.FacilityName,
                    SystemID = x.SystemID,
                    PipingID = x.PipingID,
                    PipingTagNo = x.PipingTagNo,
                    ComponentCategory = x.ComponentCategory,
                    ComponentType = x.ComponentType,
                    StaticComponentID = x.StaticComponentID,
                    RiskRankingPlanDate = x.RiskRankingPlanDate,
                    RiskRankingPlanDateWithInspection = x.RiskRankingPlanDateWithInspection,
                    RiskRankingRbiDate = x.RiskRankingRbiDate,
                    Internal_Thinning_MeasuredThickness = x.Internal_Thinning_MeasuredThickness,
                    FSS_Summary = x.FSS_Summary
                });
            if (areaid != 0)
            {
                data = data.Where(x => x.AreaID == 0);
            }

            return data;
        }

        public List<MechanicalComponentListItem> GetByRank(string rank, string type)
        {
            var data =
                Context.MeComponents
                    .Select(x => new MechanicalComponentListItem
                    {
                        Area = x.Area,
                        AreaID = x.AreaID,
                        SiteName = x.SiteName,
                        FacilityName = x.FacilityName,
                        SystemID = x.SystemID,
                        PipingID = x.PipingID,
                        PipingTagNo = x.PipingTagNo,
                        ComponentCategory = x.ComponentCategory,
                        ComponentType = x.ComponentType,
                        StaticComponentID = x.StaticComponentID,
                        RiskRankingPlanDate = x.RiskRankingPlanDate,
                        RiskRankingPlanDateWithInspection = x.RiskRankingPlanDateWithInspection,
                        RiskRankingRbiDate = x.RiskRankingRbiDate,
                        Internal_Thinning_MeasuredThickness = x.Internal_Thinning_MeasuredThickness
                    });
            if (type == "rbi")
                data = data
                    .Where(x => x.RiskRankingRbiDate == rank);
            else if (type == "plandate")
                data = data
                    .Where(x => x.RiskRankingPlanDate == rank);
            else
                data = data
                    .Where(x => x.RiskRankingPlanDateWithInspection == rank);
                    

            return data.ToList();;
        }
    }
}