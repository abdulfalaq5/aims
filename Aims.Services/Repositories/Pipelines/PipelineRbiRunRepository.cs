using Aims.DataPersistence;
using AutoMapper;
using HCML.Pipeline.Calculator;
using HCML.Pipeline.Models;
using HCML.Pipeline.ViewModels;
using Microsoft.EntityFrameworkCore;
using Serilog;

namespace Aims.Application.Repositories.Pipelines
{
    public class PipelineRbiRunRepository : GenericRepository<PipelineRbiRun>
    {
        private readonly PipelineRepository _pipelineRepository;
        private readonly PipelineMethodologyRepository _methodologyRepository;
        private PipelineRbiRunItemRepository _pipelineRbiRunItemRepository;
        private readonly ILogger _logger;

        public PipelineRbiRunRepository(AimsDb dbcontext, IMapper mapper, PipelineRepository pipelineRepository,
            PipelineMethodologyRepository pipelineMethodologyRepository,
            PipelineRbiRunItemRepository pipelineRbiRunItemRepository) : base(dbcontext, mapper)
        {
            _pipelineRepository = pipelineRepository;
            _methodologyRepository = pipelineMethodologyRepository;
            _pipelineRbiRunItemRepository = pipelineRbiRunItemRepository;
            _logger = Log.ForContext<PipelineRbiRunRepository>();
        }

        public int Create(PipelineRbiRunViewModel model)
        {
            int res = 0;
            using var transaction = Context.Database.BeginTransaction();
            try
            {
                PipelineInspectionCalculation calc;
                var data = new PipelineRbiRun();
                model.PipelineRbiRunItems = new List<PipelineRbiRunItemViewModel>();

                var methodology = _methodologyRepository.GetById(model.PipelineMethodologyId);

                var title =
                    $"{methodology.MethodologyName}/{DateTime.Now.Year}/{string.Format("{0:MMMddHH:mm:ss}", DateTime.Now)}";
                model.Title = title;

                IEnumerable<PipelineMethodologyInspectionViewModel> methods =
                    _methodologyRepository.GetInspections(model.PipelineMethodologyId);
                var pipes = _pipelineRepository.GetData();
                foreach (var item in pipes)
                {
                    var runit = new PipelineRbiRunItemViewModel
                    {
                        PipelineID = item.PipelineId,
                        RiskProfile = item.MaximumRisk.Ranking.Rank,
                        IsActive = true
                    };
                    runit.PipelineRbiRunDatas = new List<PipelineRbiRunDataViewModel>();
                    calc = new PipelineInspectionCalculation(item);
                    foreach (var scopes in methods)
                    {
                        var v = calc.Calculate(scopes);
                        runit.PipelineRbiRunDatas.Add(v);
                        var i = calc.Calculate(v);
                        runit.InspectionDataDetails.AddRange(i);
                    }

                    model.PipelineRbiRunItems.Add(runit);
                }

                Mapper.Map(model, data);
                Insert(data);
                res = Context.SaveChanges();

                SetActive(data.PipelineRbiRunItems.Select(d => d.ID).ToArray());
                transaction.Commit();
            }
            catch (Exception ex)
            {
                transaction.Rollback();
                _logger.Error("Error :", ex);
                throw;
            }
            return res;
        }

        private void SetActive(int[] rbiRunItemId)
        {
            var runItems = _pipelineRbiRunItemRepository.Get(d => !rbiRunItemId.Contains(d.ID)).ToList();
            foreach (var rbiRunItem in runItems)
            {
                rbiRunItem.IsActive = false;
                _pipelineRbiRunItemRepository.Update(rbiRunItem);
            }

            Context.SaveChanges();
        }

          public IEnumerable<PipelineRbiRunListViewModel> ListItemPipeline()
        {
            try
            {
                var result = (from d in Context.Pipeline_RbiRuns
                            join p in Context.Pipelines on d.PipelineMethodologyId equals p.PipelineId into pipelineGroup
                            from p in pipelineGroup.DefaultIfEmpty()
                            select new PipelineRbiRunListViewModel
                            {
                                ID = d.ID,
                                Title = d.Title,
                                CreatedBy = d.CreatedBy,
                                FFS_Summary = d.FFS_Summary,
                                PipelineName = p.PipelineName
                            }).ToList();

                return result;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error: {ex.Message}");
                throw; // atau bisa handle sesuai kebutuhan
            }
        }

        public int GetLatestIdByPipelineMethodologyId(int methodologyId)
        {
            var latestId = Context.Pipeline_RbiRuns
                .Where(x => x.PipelineMethodologyId == methodologyId)
                .OrderByDescending(x => x.ID)
                .Select(x => x.ID)
                .FirstOrDefault();

            return latestId;
        }

        public void UpdateFssSummary(int id, string summary)
        {
            var entity = new PipelineRbiRun
            {
                ID = id, // pastikan ini adalah primary key
                FFS_Summary = summary
            };

            Context.Pipeline_RbiRuns.Attach(entity);
            Context.Entry(entity).Property(x => x.FFS_Summary).IsModified = true;
        }



        public List<PipelineRbiRunViewModel> List()
        {
            var data = (from s in Context.Pipeline_RbiRuns
                        orderby s.CreatedOn
                        select s).ToList();
            var val = new List<PipelineRbiRunViewModel>();
            Mapper.Map(data, val);
            return val;
        }

        public PipelineRbiRunViewModel GetByID(int id)
        {
            var data = (from s in Context.Pipeline_RbiRuns.Include(d => d.PipelineRbiRunItems)
                    .ThenInclude(d => d.PipelineRbiRunDatas).Include(d => d.PipelineRbiRunItems)
                    .ThenInclude(d => d.Pipeline)
                        where s.ID == id
                        select s).FirstOrDefault();
            var val = new PipelineRbiRunViewModel();
            Mapper.Map(data, val);
            return val;
        }


        public int DeleteById(int id)
        {
            var runData = (from s in Context.Pipeline_RbiRunDatas
                           join i in Context.Pipeline_RbiRunItems on s.PipelineRbiRunItemID equals i.ID
                           join r in Context.Pipeline_RbiRuns on i.PipelineRbiRunID equals r.ID
                           where r.ID == id && i.IsActive==false
                           select s).ToList();
            if (!runData.Any())
            {
                throw new Exception($"Cannot delete assesment, Pipeline_RbiRunItems "+id+" is active.");
            }
            Context.Pipeline_RbiRunDatas.RemoveRange(runData);

            var runItem = (from i in Context.Pipeline_RbiRunItems
                           join r in Context.Pipeline_RbiRuns on i.PipelineRbiRunID equals r.ID
                           where r.ID == id
                           select i).ToList();

            Context.Pipeline_RbiRunItems.RemoveRange(runItem);


            Delete(id);
            int res = Context.SaveChanges();
            return res;
        }

        public IEnumerable<PipelineRbiRunItemViewModel> GetByPipelineId(int pipelineId)
        {
            var data = (from s in Context.Pipeline_RbiRunItems
                        join d in Context.Pipeline_RbiRuns on s.PipelineRbiRunID equals d.ID
                        where s.PipelineID == pipelineId
                        select new PipelineRbiRunItem { ID = s.ID, IsActive = s.IsActive, PipelineRbiRun = d, PipelineID = s.PipelineID }).ToList();
            var model = new List<PipelineRbiRunItemViewModel>();
            Mapper.Map(data, model);

            return model;
        }
    }
}