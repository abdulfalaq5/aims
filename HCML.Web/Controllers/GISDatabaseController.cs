using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Configuration;

namespace HCML.Web.Controllers
{
    public class GISDatabaseController : Controller
    {
        private readonly IConfiguration _configuration;

        public GISDatabaseController(IConfiguration configuration)
        {
            _configuration = configuration;
        }

        [Route("gis")]
        public IActionResult Index(bool fullscreen = false)
        {
            if (fullscreen)
            {
                return Redirect("/gis_ui/");
            }

            ViewData["Title"] = "GIS Database";
            return View();
        }
    }
}
