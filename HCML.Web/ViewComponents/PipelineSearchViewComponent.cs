using System.Linq;
using Aims.Application.Repositories;
using AutoMapper;
using HCML.Data.Repositories;
using HCML.Pipeline.ViewModels;
using Microsoft.AspNetCore.Mvc;

namespace HCML.Web.ViewComponents
{
    public class PipelineSearchViewComponent : ViewComponent
    {
        private readonly IMapper _mapper;
        private readonly IUnitOfWork _work;

        public PipelineSearchViewComponent(IMapper map, IUnitOfWork unitOfWork)
        {
            _mapper = map;
            _work = unitOfWork;
        }

        public IViewComponentResult Invoke(string descriptionPath, string title)
        {
            var data = _work.PipelineRepository.Get(d => d.PipelineName == title).FirstOrDefault();
            var model = new PipelineViewModel();
            _mapper.Map(data, model);
            return View(model);
        }
    }
}