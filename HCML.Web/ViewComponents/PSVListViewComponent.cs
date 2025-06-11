using Aims.Application.Repositories;
using Microsoft.AspNetCore.Mvc;

namespace HCML.Web.ViewComponents
{
    public class PSVListViewComponent : ViewComponent{
         private IUnitOfWork _work;

        public PSVListViewComponent(IUnitOfWork hcml)
        {
             _work=hcml;
        }
        public  IViewComponentResult Invoke()
        {
            var data = _work.PsvComponentRepository.List();
            return View(data);
        }
    }
}
