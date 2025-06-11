using AutoMapper;
using HCML.Data.Models;
using HCML.Pipeline.Models;
using HCML.Pipeline.ViewModels;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Linq;
using Aims.Application.Repositories;
using Aims.DataPersistence;

namespace Aims.Application.Repositories.Pipelines
{
    public class PipelineMethodologyRepository : GenericRepository<PipelineMethodology>
    {
        public PipelineMethodologyRepository(AimsDb dbcontext, IMapper mapper) : base(dbcontext, mapper)
        {
        }
        public IEnumerable<PipelineMethodologyInspectionViewModel> GetInspections(int methodologyId)
        {
            var data = (from s in Context.Pipeline_MethodologyInspections.Include(d => d.PipelineMethodologyInspectionIntervals)
                        where s.PipelineMethodologyId == methodologyId
                        select s
                        ).ToList();

            var model = new List<PipelineMethodologyInspectionViewModel>();
            Mapper.Map(data, model);
            return model;

        }
        public void Update(int id, PipelineMethodologyViewModel methodologyViewModel)
        {
            var pipe = GetById(id);
            Mapper.Map(methodologyViewModel, pipe);
            Update(pipe);

            //return Context.SaveChanges();

        }

        public void Create(PipelineMethodologyViewModel model)
        {
            var pipe = new PipelineMethodology();
            model.Init();
            Mapper.Map(model,pipe);
            
            Insert(pipe);
            
        }
        public IEnumerable<PipelineMethodologyViewModel> List()
        {
            var data = (from s in Context.Pipeline_Methodologies
                        orderby s.MethodologyName
                        select s
                        ).ToList();  
            var model  = new List<PipelineMethodologyViewModel>();
            Mapper.Map(data, model);
            return model;
        }
        public PipelineMethodologyViewModel GetByID(int id)
        {
            var data = (from d in Context.Pipeline_Methodologies.Include(d=> d.MethodologyInspections)
                        .ThenInclude(d=> d.PipelineMethodologyInspectionIntervals)
                        where d.ID==id
                        select d ).FirstOrDefault();
            var method = new PipelineMethodologyViewModel();
            Mapper.Map(data,method);
            return method;
        }
    }
}