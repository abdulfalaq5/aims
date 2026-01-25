using Aims.Application.Services.Contracts;
using Aims.DataPersistence;
using AutoMapper;
using HCML.Pipeline.Models;
using HCML.Pipeline.ViewModels;
using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;

namespace Aims.Application.Repositories.Pipelines

{
    public class PipelineRepository : GenericRepository<Pipeline>
    {
        private readonly IEquipmentRepository _equipment;
        public PipelineRepository(AimsDb dbcontext, IMapper mapper, IEquipmentRepository equipment) : base(dbcontext, mapper)
        {
            _equipment = equipment;
        }

        public IEnumerable<PipelineViewModel> GetData()
        {
            var data = new List<PipelineViewModel>();
            var model = (from p in Context.Pipelines.Include(d => d.PipeSections)
                        join a in Context.Areas on p.AreaID equals a.ID
                        select p).ToList();
            Mapper.Map(model,data);
            return data;
        }
        public int EditCof(PipelineConsequenceViewModel data)
        {
            var pipe = Context.Pipelines.Find(data.PipelineId);
            pipe.People= data.People;
            pipe.Asset_Production = data.Asset_Production;
            pipe.Environment=data.Environment;
            pipe.Reputation= data.Reputation;
            pipe.ConsequenceOfFailureRemarks = data.ConsequenceOfFailureRemarks;
            Context.Update(pipe);
            return 1;
        }
        public int Insert(PipelineViewModel data)
        {
            var pipeline = new Pipeline();
            Mapper.Map(data, pipeline);
            
            decimal smys = 0;
            PipeLineDropdownList.MaterialGrade.TryGetValue(pipeline.MaterialGrade, out smys);
            pipeline.SMYS = smys;

            Insert(pipeline);
            return Context.SaveChanges();

        }

        public int Update(PipelineViewModel pipelineViewModel)
        {
            decimal smys = 0;
            PipeLineDropdownList.MaterialGrade.TryGetValue(pipelineViewModel.MaterialGrade, out smys);
            pipelineViewModel.SMYS = smys;

            var data = GetById(pipelineViewModel.PipelineId);
            Mapper.Map(pipelineViewModel, data);

            var equipment = _equipment.Get(d=> d.FuncLoc==pipelineViewModel.FuncLoc).FirstOrDefault();

            if (equipment != null)
            {
                data.EquipmentId = equipment.ID;
                data.FuncLoc = equipment.FuncLoc;
            } 
            base.Update(data);
            int res = Context.SaveChanges();
            return res;
        }
        public PipelineViewModel GetViewModelById(int pipelineId)
        {
            var data = (from p in Context.Pipelines.Include(d=> d.PipeSections)
                        join a in Context.Areas on p.AreaID equals a.ID
                        where p.PipelineId == pipelineId
                        select new {p,a }).FirstOrDefault();
            var vm = new   PipelineViewModel();
            Mapper.Map(data.p,vm);
            vm.AreaName=data.a.Name;
            //var res= data.p.ToViewModel(data.a);
            return vm;
        }

        public new IEnumerable<PipelineViewModel> Get(Expression<Func<Pipeline, bool>>? filter = null, Func<IQueryable<Pipeline>, IOrderedQueryable<Pipeline>>? orderBy = null, string includeProperties = "")
        {
            IQueryable<Pipeline> data = Context.Pipelines;

            if (filter != null)
            {
                data = data.Where(filter);
            }
            var result = (from p in data
                          join a in Context.Areas on p.AreaID equals a.ID
                          select new
                          PipelineViewModel
                          {
                              AreaID = p.AreaID,
                              AreaName = a.Name,
                              PipelineId = p.PipelineId,
                              PipelineName = p.PipelineName,
                              ServiceName = p.ServiceName,
                              DesignCode = p.DesignCode,
                              Length = p.Length,
                              DesignLife = p.DesignLife,
                              YearBuild = p.YearBuild,
                              MaterialGrade = p.MaterialGrade,
                              OutsideDiameter = p.OutsideDiameter,
                              //NominalThickness = p.NominalThickness,
                              DesignPressure = p.DesignPressure,
                              DesignTemperature = p.DesignTemperature,
                              //DesignFactor = p.DesignFactor,
                              MAOP = p.MAOP,
                              Asset_Production = p.Asset_Production,
                              ConsequenceOfFailureRemarks = p.ConsequenceOfFailureRemarks,
                              Environment = p.Environment,
                              People = p.People,
                              Reputation = p.Reputation,
                              SMYS = p.SMYS

                          }).ToArray().ToList();
            return result;

        }
    }
}
