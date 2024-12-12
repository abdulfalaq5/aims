using System;
using System.Text.Json;
using HCML.Structure.Models;
using Microsoft.Extensions.Configuration;

namespace HCML.Tests
{
    public class HCMLAppSettings
    {
        public   string DefaultConnectionString = string.Empty;

        public  Platform PlatformData = new Platform();
        public HCMLAppSettings()
        {
            var conf = new ConfigurationBuilder()
                .SetBasePath(AppContext.BaseDirectory)
                .AddJsonFile("appsettings.json", false, false)
                .Build();

            DefaultConnectionString = conf.GetConnectionString("Default");




        }

        public  static  HCMLAppSettings Instance = new HCMLAppSettings();
    }
}