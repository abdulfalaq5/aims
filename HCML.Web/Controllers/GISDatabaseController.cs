using Microsoft.AspNetCore.Mvc;

namespace HCML.Web.Controllers
{
    public class GISDatabaseController : Controller
    {
        public IActionResult Index()
        {
            return Redirect("/gis/");
        }
    }
}
