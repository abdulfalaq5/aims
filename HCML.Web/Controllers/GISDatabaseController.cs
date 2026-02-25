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

        public IActionResult Index()
        {
            bool useNewGis = true; // Default true jika tidak ditemukan
            if (!string.IsNullOrEmpty(_configuration["AimsAppSetting:UseNewGis"])) 
            {
                bool.TryParse(_configuration["AimsAppSetting:UseNewGis"], out useNewGis);
            }

            if (useNewGis)
            {
                return Redirect("/gis/");
            }
            else
            {
                var existingGisUrl = _configuration["AimsAppSetting:ExistingGisUrl"];
                if (string.IsNullOrEmpty(existingGisUrl)) {
                    // Fallback URL, jika belum diset
                    existingGisUrl = "/";
                }
                
                return Redirect(existingGisUrl);
            }
        }
    }
}
