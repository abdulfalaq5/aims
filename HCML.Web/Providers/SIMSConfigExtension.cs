using HCML.Web.Models;

namespace HCML.Web.Providers
{
    public static class SIMSConfigExtension
    {
        public static void GetConfigs(this IServiceCollection coll, IConfiguration configuration)
        {
            var simsconfig = new AIMSConfig();
            simsconfig.SetConfigs(configuration);
            coll.AddSingleton(simsconfig);
        }
    }
}
