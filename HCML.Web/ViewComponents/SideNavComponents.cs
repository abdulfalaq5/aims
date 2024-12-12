
using Aims.Application.Repositories;
using HCML.Web.Models;
using HCML.Web.Providers;
using Microsoft.AspNetCore.Mvc;
using System.Linq;

namespace HCML.Web.ViewComponents
{
    public class SideNavViewComponent : ViewComponent
    {
         private IUnitOfWork _work;
        private readonly ICacheService _cache;

        // private IMapper _mapper;

        public SideNavViewComponent(IUnitOfWork hcml, ICacheService cacheService)
        {
             _work=hcml;
            _cache = cacheService;
            // _mapper = mapp;
        }


        public  IViewComponentResult Invoke(        )
        {
            //HCMLField[] items = _work.AreaRepository.Get().Select(d => new HCMLField(d.Name, d.ID)).ToArray();
            
            HCMLField[] items = _cache.GetAreas().Select(x=> new HCMLField(x.Name, x.AreaId)).ToArray();

            HCMLPipeline[] pipesections =_cache.GetPipelineSections();
                //_work.PipelineRepository.Get()
                //.Select(d => new HCMLPipeline(d.PipelineName, d.PipelineId)).ToArray();
                
            HCMLMenu menu = new HCMLMenu(items, pipesections);
            return View(menu);
        }
       
    }
}
