using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Serilog;
using System;
using ILogger = Serilog.ILogger;

namespace HCML.Web.Models
{
    public class AIMSConfig
    {
        public static string MailUserName { get;private set;}
        public static string MailPassword { get; private set; }
        public static string MailDoNotReply { get; private set; }
        public static string MailSmtp { get; private set; }
        public static int MailSmtpPort { get; private set; }
        public static string MailSentTo { get; private set; }

        

        public static Uri FtpUri { get;private set;}
        public static string FtpUserName { get;private set;}

        /// <summary>
        /// Export Directory path, a folder on an ftp server where aims to export files.
        /// </summary>
        public static string FtpDirectoryPath { get; private set; }

        /// <summary>
        /// Import Directory path, a folder name where files are located for aims to import.
        /// </summary>
        public static string FtpImportDirectoryPath { get;private set;}
        public static string FtpPassword { get; private set;}
        //public SIMSConfig(IConfiguration configuration){
        //    _configuration=configuration;
        //}
        public const string FilesDir = "files";
        public const string RepositoryDir = "repository";
        public const string ReportsDir = "reports";
        public const string EquipmentsDir = "equipments";

        public const string TemplatesDir = "template";
        public const string WorkPackDir = "workpack";

        public const string SapNotificationDir  = "notifications";

        public static string Domain = "";
        public static int Timeout = 0;
        private static IConfiguration _configuration;
        private ILogger _Logger;

        public AIMSConfig()
        {
            _Logger = Log.ForContext<AIMSConfig>();
        }

        public  void SetConfigs(IConfiguration configuration)
        {
            _configuration = configuration;
            Domain = configuration.GetSection("domain").Value ?? "";
            
            if(!string.IsNullOrEmpty(Domain))
                _Logger.Warning("Default domain name is :"+Domain);

            string timeout = _configuration.GetSection("timeout").Value ?? "60";
            int timeoutval = 60;
            if (int.TryParse(timeout, out timeoutval))
            {
                Timeout=timeoutval;
                _Logger.Warning("Default cookie timeout is set to : " + timeoutval + " minutes.");
            }

            var ftp =  configuration.GetSection("Ftp");
            FtpUri = new Uri( ftp.GetValue<string>("Url"));
            FtpUserName = ftp.GetValue<string>("UserName");
            FtpPassword = ftp.GetValue<string>("Password");
            FtpDirectoryPath = ftp.GetValue<string>("DirectoryPath");
            FtpImportDirectoryPath =ftp.GetValue<string>("ImportDirectoryPath");

            var mail = configuration.GetSection("Mail");
            if (mail != null)
            {
                MailUserName = mail.GetValue<string>("UserName");
                MailPassword = mail.GetValue<string>("Password");
                MailDoNotReply = mail.GetValue<string>("Address");
                MailSmtp= mail.GetValue<string>("Smtp");
                MailSmtpPort = mail.GetValue<int>("Port");

                MailSentTo = mail.GetValue<string>("SendTo");
            }

            _Logger.Information($"Setting up FTP for Uri : {FtpUri.Host}, Username : {FtpUserName}, Password : {FtpPassword}");
        }
    }

    
}