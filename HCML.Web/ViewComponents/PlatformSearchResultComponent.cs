
using Aims.Application.Repositories;
using AutoMapper;
using HCML.Web.Models;
using Microsoft.AspNetCore.Mvc;
using System.Linq;

namespace HCML.Web.ViewComponents
{
    public class PlatformSearchResultViewComponent : ViewComponent
    {
        private readonly IMapper _mapper;
        private readonly IUnitOfWork _work;

        public PlatformSearchResultViewComponent(IMapper map, IUnitOfWork unitOfWork)
        {
            _mapper = map;
            _work= unitOfWork;
        }

        public IViewComponentResult Invoke(  string descriptionPath, string title)
        {
            var data = _work.PlatformRepository.Get(d=> d.Name==title).FirstOrDefault();
            var model  = new PlatformDto();
            _mapper.Map(data, model);
            return View(model);
        }
    }
}
