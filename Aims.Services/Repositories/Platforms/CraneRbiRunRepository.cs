using System;
using System.Collections.Generic;
using System.Linq;
using Aims.Application.Repositories;
using Aims.Application.Repositories.Platforms;
using Aims.DataPersistence;
using AutoMapper;
using HCML.Data.Models;
using HCML.Data.Repositories.Platforms;
using HCML.Structure.Calculators;
using HCML.Structure.Models;
using HCML.Structure.ViewModels;
using Microsoft.EntityFrameworkCore;
using Serilog;

namespace Aims.Application.Repositories.Platforms
{
    public class CraneRbiRunRepository : GenericRepository<CraneRbiRun>
    {
        private CraneMethodologyRepository _craneMethodologyRepository;
        private CraneRbiResultRepository _craneRbiResultRepository;
        private readonly ILogger _logger;

        public CraneRbiRunRepository(AimsDb dbcontext, IMapper mapper,CraneMethodologyRepository craneMethodologyRepository,
            CraneRbiResultRepository craneRbiResultRepository ) : base(dbcontext, mapper)
        {
            _craneMethodologyRepository = craneMethodologyRepository;
            _craneRbiResultRepository = craneRbiResultRepository;
            _logger  = Log.ForContext<CraneRbiRunRepository>();
        }
        public int RunCalculator(IEnumerable<CraneViewModel> cranes,  int craneMethodologyId,string createdBy)
        {
            CraneRbiRunViewModel model = new CraneRbiRunViewModel(){ CraneMethodologyID = craneMethodologyId};
            
            CraneMethodologyViewModel methodology = _craneMethodologyRepository.First(craneMethodologyId);
            model.SetMethodology(methodology);

            string title =string.Empty;
            foreach (var item in cranes)
            {
                CraneCalculator craneCalculator = new CraneCalculator(item, methodology);

                var data = craneCalculator.Result;
                //data.CraneMethodologyID=model.CraneMethodologyID;
                //var db = new CraneRbiResultViewModel();
                //Mapper.Map(data, db);
                title = craneCalculator.Title;
                data.SetCraneRbiRun(model);
                model.CraneRbiResults.Add(data);
                //  _rbiResultRepo.Insert(db);
            }
            
            model.CreatedBy = createdBy;
            model.Title = title;
            model.CreatedOn=DateTime.Now;
            var rbi = new CraneRbiRun();

            _logger.Information("Maping CraneRbiRun");
            Mapper.Map(model,rbi);
            base.Insert(rbi);
            int res = Context.SaveChanges();
            _craneRbiResultRepository.Create(model.CraneRbiResults.ToArray(), rbi.ID);

            SetActive(rbi.CraneRbiResults.Select(d=> d.ID).ToArray());
            return res;

        }

        private void SetActive(int[] rbiResultId)
        {
            var runItems = _craneRbiResultRepository.Get(d => !rbiResultId.Contains(d.ID)).ToList();
            foreach (var rbiRunItem in runItems)
            {
                rbiRunItem.IsActive = false;
                _craneRbiResultRepository.Update(rbiRunItem);
            }
            Context.SaveChanges();
        }

        public CraneRbiRunViewModel GetOne(int id)
        {
            var data = (from d in Context.Crane_RbiRuns
                    .Include(d=>d.Methodology)
                    .Include(i=> i.CraneRbiResults)
                    .ThenInclude(i=> i.Crane)
                where d.ID == id
                select d).FirstOrDefault();
            var model = new CraneRbiRunViewModel();
            Mapper.Map(data,model);
            
            var rbiResult = _craneRbiResultRepository.Get(d=> d.CraneRbiRunID==id).ToList();
            var rbiResultVm = new List<CraneRbiResultViewModel>();
            Mapper.Map(rbiResult, rbiResultVm);
            model.SetRbiResult(rbiResultVm);

            var methodologi = _craneMethodologyRepository.Get(d=> d.ID==data.CraneMethodologyID).FirstOrDefault();
            model.SetMethodology(methodologi);

            return model;
        }

        public List<CraneRbiRunViewModel> GetAll()
        {
            var dta = base.Get().ToList();
            var res = new List<CraneRbiRunViewModel>();
            Mapper.Map(dta, res);
            return res;
        }
        public CraneRbiRunViewModel GetById(int runId)
        {
            var dta = base.GetById(runId);
            var res = new CraneRbiRunViewModel();
            Mapper.Map(dta, res);
            return res;
        }

        public int Remove(int id)
        {
            Delete(id);
            return Context.SaveChanges();

        }
    }
}