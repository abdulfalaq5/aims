using Aims.Application.Repositories;
using HCML.Data.Repositories;
using HCML.Web.Providers;
using Microsoft.AspNetCore.Mvc;

namespace HCML.Web.ViewComponents
{
    public class IntegrityStatusNavViewComponent : ViewComponent
    {
        private IUnitOfWork _UnitOfWork;
        private readonly ICacheService _cache;

        public IntegrityStatusNavViewComponent(IUnitOfWork unitOfWork, ICacheService cacheService)
        {
            _UnitOfWork = unitOfWork;
            _cache = cacheService;

        }

        public IViewComponentResult Invoke()
        {
            var d = _cache.GetMenus();




            return View(d);
        }
    }
}
