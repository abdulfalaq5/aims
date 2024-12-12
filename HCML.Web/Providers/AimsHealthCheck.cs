using HCML.Utility;
using HCML.Web.Models;
using Microsoft.Extensions.Diagnostics.HealthChecks;
using Newtonsoft.Json;
using NPOI.SS.Util;
using System.DirectoryServices;

namespace HCML.Web.Providers
{
    public class AimsHealthCheck : IHealthCheck
    {
        private readonly FtpClientWrapper _ftpclient;

        public AimsHealthCheck()
        {
            string uri = AIMSConfig.FtpUri.ToString();
            string username = AIMSConfig.FtpUserName;
            string password = AIMSConfig.FtpPassword;
            _ftpclient =new FtpClientWrapper(uri,username,password);
        }
        public async Task<HealthCheckResult> CheckHealthAsync(HealthCheckContext context, CancellationToken cancellationToken = default)
        {

            Uri uri = AIMSConfig.FtpUri;
            string username = AIMSConfig.FtpUserName;
            string password = AIMSConfig.FtpPassword;
            var ftpOk= await _ftpclient.TestConnexion(uri,username,password);
            Dictionary<string, object>  result= new Dictionary<string, object>(); 
            if(ftpOk)
            {
                result.Add("Ftp","Connection ok");
                return new HealthCheckResult( HealthStatus.Healthy,JsonConvert.SerializeObject(result));
                    
            }
            result.Add("Ftp", $"Cannot connect to :{uri.AbsoluteUri}");

            return new HealthCheckResult(HealthStatus.Unhealthy, JsonConvert.SerializeObject(result));

        }
    }
}
