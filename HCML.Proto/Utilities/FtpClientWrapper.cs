using FluentFTP;
using Serilog;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace HCML.Utility
{
    public interface IFtpClientWrapper
    {
        Task<bool> TestConnexion(Uri uri, string username,string password);
        string[] ListFiles(string paths,bool allFiles=false);
        System.Threading.Tasks.Task<Dictionary<bool, int>> DownloadFileAsync(string[] sourcefilepath, string destinationfilepath, bool overwrite = false);
        bool UploadFile(string sourcefilepath, string destinationfilepath, bool overwrite = false);
        Task<bool> UploadFileAsync(string sourcefilepath, string destinationfilepath, bool overwrite = false);
    }

    public sealed class FtpClientWrapper : IFtpClientWrapper
    {
        private FtpClient client;
        private ILogger _logger;
        
        public FtpClientWrapper(string uri, string username, string password)
        {
            // client = new FtpClient("192.168.1.12", new System.Net.NetworkCredential(username, password));
            var host = new Uri(uri).Host;
            client = new FtpClient(host, new System.Net.NetworkCredential(username, password));

            _logger = Log.ForContext<FtpClientWrapper>();
        }

        public async Task<bool> TestConnexion(Uri uri, string username,string password) {

            try
            {
                 var cl= new FtpClient(uri.Host, new System.Net.NetworkCredential(username, password));
               _logger.Information($"test-ftp-connection   {cl.ServerType.ToString()}");
                await cl.ConnectAsync();
                 await cl.DisconnectAsync();
                return true;

            }
            catch (Exception ex)
            {
                _logger.Error("Error ",ex);
                return false;
            }
        }
        public string[] ListFiles(string paths,bool allFiles=false)
        {
            string createdate = DateTimeUtil.CurrentWeekMonday.ToString("yyyyMMdd");
            _logger.Debug($"List files for : {createdate}, path : {paths}");
            var f = client.GetListing(paths);
            string[] files = f.Where(x => x.Name.Contains($"HM02-{createdate}") || x.Name.Contains($"PM02-{createdate}")).Select(x => x.Name).ToArray();
            if(allFiles)
            {
                _logger.Debug($"============ List All files for : {createdate}, path : {paths}");
                files = f.Select(x => x.Name).ToArray();
            }
            return files;
        }

        public async System.Threading.Tasks.Task<Dictionary<bool, int>> DownloadFileAsync(string[] sourcefilepath, string destinationfilepath, bool overwrite = false)
        {
            bool result = false;
            int count = 0;

            if (overwrite)
            {
                count = await client.DownloadFilesAsync(destinationfilepath, sourcefilepath, FtpLocalExists.Overwrite);
                result = true;
            }
            else
            {
                count = await client.DownloadFilesAsync(destinationfilepath, sourcefilepath, FtpLocalExists.Append);
                result = true;

            }
            return new Dictionary<bool, int> { { result, count } };
        }
        public bool UploadFile(string sourcefilepath, string destinationfilepath, bool overwrite = false)
        {
            bool result = false;
            if (overwrite)
                result = client.UploadFile(sourcefilepath, destinationfilepath, FtpRemoteExists.Overwrite);
            else
                result = client.UploadFile(sourcefilepath, destinationfilepath, FtpRemoteExists.Append);
            return result;
        }

        public Task<bool> UploadFileAsync(string sourcefilepath, string destinationfilepath, bool overwrite = false)
        {
            if (overwrite)
                return client.UploadFileAsync(sourcefilepath, destinationfilepath, FtpRemoteExists.Overwrite);
            else
                return client.UploadFileAsync(sourcefilepath, destinationfilepath, FtpRemoteExists.Append);
        }
    }
}
