using Aims.DataPersistence;
using AutoMapper;
using HCML.Pipeline.Models;
using HCML.Pipeline.ViewModels;
using Microsoft.EntityFrameworkCore;

namespace Aims.Application.Repositories.Pipelines

{
    public class PipelineSectionRepository : GenericRepository<PipelineSection>
    {
        private readonly PipelineRepository _pipelineRepository;
        public PipelineSectionRepository(AimsDb dbcontext, IMapper mapper, PipelineRepository pipeline) : base(dbcontext, mapper)
        {
            _pipelineRepository = pipeline;
        }

        public PipelineSectionConsequenceViewModel GetConsequence(int pipesectionId)
        {
            var data = (from s in Context.Pipeline_Sections.Include(d => d.Pipeline)
                where s.PipelineSectionID == pipesectionId
                select s).FirstOrDefault();
            var pipeSectionViewModel = new PipelineSectionConsequenceViewModel();
            Mapper.Map(data, pipeSectionViewModel);
            return pipeSectionViewModel;
        }
        private PipelineSection  GetByIdWithPipe(int pipesectionId)
        {
            var data = (from s in Context.Pipeline_Sections.Include("Pipeline")
                where s.PipelineSectionID == pipesectionId
                select s).FirstOrDefault();
            return data;
        }

        public PipelineSectionViewModel GetByID(int pipesectionId)
        {
            var data = (from s in Context.Pipeline_Sections
                    .Include(d=> d.PipelineCathodicProtections)
                    .Include(d=> d.FreeSpans)
                     .Include(d=>d.MarineGrowths)
                     .Include(d=> d.Pipeline)
                where s.PipelineSectionID == pipesectionId
                        select s).TagWith("Get pipesection with pipeline").FirstOrDefault();
            var pipelineSection = new PipelineSectionViewModel();
            Mapper.Map(data, pipelineSection);

            var area = (from a in Context.Areas
                        where a.ID==data.Pipeline.AreaID
                        select a).FirstOrDefault();
            if (area != null)
            {
                pipelineSection.Pipeline.AreaName = area.Name;
            }

            return pipelineSection;
        }

        public int Create(PipelineSectionDataViewModel model)
        {
            PipelineSection p=new PipelineSection();
            Mapper.Map(model,p);
            p.Pipeline = _pipelineRepository.GetById(model.PipelineId);
            Insert(p);
            int res= Context.SaveChanges();
            return res;
        }
        public IEnumerable<PipelineSectionViewModel> GetSections(int pipelineId){
            var data = (from s in  Context.Pipeline_Sections
                orderby s.Section
                where s.PipelineId==pipelineId
                select new PipelineSectionViewModel{
                    PipelineType = s.PipelineType,
                    Section=s.Section,
                    // CPSurveryStatus =  s.CPSurveryStatus,
                    MaxOperatingPressure = s.MaxOperatingPressure,
                    MaxOperatingTemperature =  s.MaxOperatingTemperature,
                    PipelineSectionID=s.PipelineSectionID,
                    PipelineId=s.PipelineId,
                    // Piggable = s.Piggable,
                    // HydrotestPressure = s.HydrotestPressure,
                    Seismic = s.Seismic,
                    PipelineDataRemarks = s.PipelineDataRemarks,
                    ActivityLevel = s.ActivityLevel,
                    InspectionYear = s.InspectionYear,
                    Length = s.Length,
                    DesignFactor  =s.DesignFactor,
                    NominalThickness = s.NominalThickness
                }).ToList();
                return data;

        }

        public int UpdateSection(int id, PipelineSectionConditionViewModel pipelineSection)
        {
            var pipe = GetByIdWithPipe(id);
            pipe.ActivityLevel= pipelineSection.ActivityLevel ;
            pipe.Debris=pipelineSection.Debris;
            pipe.PipelineCrossing = pipelineSection.PipelineCrossing;
            pipe.Seismic=pipelineSection.Seismic;
            pipe.Stability=pipelineSection.Stability;
            pipe.LeakHistory = pipelineSection.LeakHistory;
            pipe.PipelineConditionRemarks = pipelineSection.PipelineConditionRemarks;

            pipe.AboveGroundFacility = pipelineSection.AboveGroundFacility;
            pipe.AtmosphericExposure = pipelineSection.AtmosphericExposure;
            pipe.CoatingCondition = pipelineSection.CoatingCondition;
            pipe.ClampCondition = pipelineSection.ClampCondition;

            pipe.SubSurfaceCotaingCondition = pipelineSection.SubSurfaceCotaingCondition;
            pipe.RightOfWayCondition = pipelineSection.RightOfWayCondition;
            pipe.GroundMovement = pipelineSection.GroundMovement;
            pipe.Support = pipelineSection.Support;

            pipe.RiserProtection = pipelineSection.RiserProtection;
            Update(pipe);
            return Context.SaveChanges();
            //throw new NotImplementedException();
        }

        public int UpdateSection(int id, PipelineSectionOperationViewModel viewmodel)
        {
            var pipe = GetByIdWithPipe(id);
            pipe.Patrol = viewmodel.Patrol;
            pipe.ExternalInspection = viewmodel.ExternalInspection;
            pipe.CPSurveryStatus = viewmodel.CPSurveryStatus;
            pipe.tPrevious = viewmodel.tPrevious;
            pipe.YeartPrevious = viewmodel.YeartPrevious;
            pipe.tActual = viewmodel.tActual;
            pipe.YeartActual     = viewmodel.YeartActual;
            pipe.RLShortTerm = viewmodel.RLShortTerm;
            pipe.RLLongTerm = viewmodel.RLLongTerm;

            pipe.AtmosphericCorrosion_Susceptibility = viewmodel.AtmosphericCorrosion_Susceptibility;
            pipe.AtmosphericCorrosion_InspectionEffectiveness = viewmodel.AtmosphericCorrosion_InspectionEffectiveness;
            pipe.PittingCorrosion_Susceptibility = viewmodel.PittingCorrosion_Susceptibility;
            pipe.PittingCorrosion_InspectionEffectiveness= viewmodel.PittingCorrosion_InspectionEffectiveness;
            pipe.GalvanicCorrosion_InspectionEffectiveness = viewmodel.GalvanicCorrosion_InspectionEffectiveness;
            pipe.GalvanicCorrosion_Susceptibility = viewmodel.GalvanicCorrosion_Susceptibility;
            pipe.ErrosionCorrosion_InspectionEffectiveness = viewmodel.ErrosionCorrosion_InspectionEffectiveness;
            pipe.ErrosionCorrosion_Susceptibility = viewmodel.ErrosionCorrosion_Susceptibility;
            pipe.COCorrosion_InspectionEffectiveness = viewmodel.COCorrosion_InspectionEffectiveness;
            pipe.COCorrosion_Susceptibility = viewmodel.COCorrosion_Susceptibility;
            pipe.H2SCorrosion_InspectionEffectiveness= viewmodel.H2SCorrosion_InspectionEffectiveness;
            pipe.H2SCorrosion_Susceptibility = viewmodel.H2SCorrosion_Susceptibility;
            pipe.MIC_InspectionEffectiveness= viewmodel.MIC_InspectionEffectiveness;
            pipe.MIC_Susceptibility = viewmodel.MIC_Susceptibility;
            pipe.SCCSSC_InspectionEffectiveness = viewmodel.SCCSSC_InspectionEffectiveness;
            pipe.SCCSSC_Susceptibility = viewmodel.SCCSSC_Susceptibility;
            pipe.StrayCurrentCorrosion_Susceptibility = viewmodel.StrayCurrentCorrosion_Susceptibility;
            pipe.StrayCurrentCorrosion_InspectionEffectiveness =
                viewmodel.StrayCurrentCorrosion_InspectionEffectiveness;

            pipe.PressureCycling = viewmodel.PressureCycling ?? 0;
            pipe.CleaningPigging = viewmodel.CleaningPigging;
            pipe.HSEManagementSystem = viewmodel.HSEManagementSystem;
            pipe.PipelineOperationRemarks = viewmodel.PipelineOperationRemarks;

            //pipe.AbsoluteDistance = viewmodel.AbsoluteDistance;
            //pipe.PredictionYear = viewmodel.PredictionYear;
            //pipe.PercentDepth = viewmodel.PercentDepth;
            //pipe.MetalLossLength = viewmodel.MetalLossLength;
            //pipe.Width = viewmodel.Width;

            pipe.PublicAwarenessProgram = viewmodel.PublicAwarenessProgram;
            pipe.InspectionYear = viewmodel.InspectionYear;

            //if(viewmodel.InspectionYear>0)
            //    pipe.Pipeline.InspectionYear = viewmodel.InspectionYear;

            Update(pipe);
            return Context.SaveChanges();
        }

        public int UpdateSection(int id,PipelineSectionDataViewModel pipelineSection)
        {
            var pipe = GetByIdWithPipe(id);
            pipe.PipelineType=pipelineSection.PipelineType;
            pipe.Section = pipelineSection.Section;
            // pipe.Piggable = pipelineSection.Piggable;
            // pipe.HydrotestPressure = pipelineSection.HydrotestPressure;

            pipe.GasFlowrate = pipelineSection.GasFlowrate;
            pipe.OilFlowrate = pipelineSection.OilFlowrate;
            pipe.WaterFlowrate = pipelineSection.WaterFlowrate;
            pipe.Length = pipelineSection.Length;
            pipe.Total = pipelineSection.Total;

            pipe.MaxOperatingPressure = pipelineSection.MaxOperatingPressure;
            pipe.OperatingPressure = pipelineSection.OperatingPressure;
            pipe.MaxOperatingTemperature= pipelineSection.MaxOperatingTemperature;
            pipe.OperatingTemperature = pipelineSection.OperatingTemperature;

            pipe.Rating = pipelineSection.Rating;
            pipe.WaterDepth = pipelineSection.WaterDepth;
            pipe.Cover = pipelineSection.Cover;

            pipe.CorrosionAllowance = pipelineSection.CorrosionAllowance;
            pipe.CathodicProtectionSystem = pipelineSection.CathodicProtectionSystem;
            pipe.ExternalCoatingType = pipelineSection.ExternalCoatingType;
            pipe.ExternalCoatingThickness = pipelineSection.ExternalCoatingThickness;
            pipe.ConcreteCoatingThickness = pipelineSection.ConcreteCoatingThickness;
            pipe.InternalCoatingType= pipelineSection.InternalCoatingType;
            pipe.InternalCoatingThickness = pipelineSection.InternalCoatingThickness;
            pipe.InternalCorrosionPrevention = pipelineSection.InternalCorrosionPrevention;

            pipe.DepthOfCover = pipelineSection.DepthOfCover;
            pipe.SafetySystem = pipelineSection.SafetySystem;
            pipe.RightOfWay = pipelineSection.RightOfWay;

            //pipe.InspectionYear = pipelineSection.InspectionYear;
            pipe.NominalThickness = pipelineSection.NominalThickness;
            pipe.DesignFactor = pipelineSection.DesignFactor;


            Update(pipe);
            return Context.SaveChanges();
        }

        public int UpdateSection(int id, PipelineSectionConsequenceViewModel consequenceViewModel)
        {
            var pipe = GetByIdWithPipe(id);
            pipe.People = consequenceViewModel.People;
            pipe.Asset_Production = consequenceViewModel.Asset_Production;
            pipe.Reputation = consequenceViewModel.Reputation;
            pipe.Environment = consequenceViewModel.Environment;
            pipe.ConsequenceOfFailureRemarks = consequenceViewModel.ConsequenceOfFailureRemarks;

            Update(pipe);
            return Context.SaveChanges();
        }
        public int UpdateSection(int id, PipelineSectionRLViewModel pipelineSection)
        {
            var pipe = GetByIdWithPipe(id);
            pipe.AbsoluteDistance = pipelineSection.AbsoluteDistance;
            pipe.MetalLossLength = pipelineSection.MetalLossLength;
            pipe.PercentDepth = pipelineSection.PercentDepth;
            pipe.PredictionYear = pipelineSection.PredictionYear;
            pipe.MinActualThickness = pipelineSection.MinActualThickness;
            pipe.SafetyFactor = pipelineSection.SafetyFactor;
            pipe.CorrosionRate = pipelineSection.CorrosionRate;
            
            Update(pipe);
            return Context.SaveChanges();
        }
    }
}
