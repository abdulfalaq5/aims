using HCML.Data.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using System;
using Aims.DataPersistence;

namespace AIMS.DataMigrator
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Migrating...");

             var config = new ConfigurationBuilder()
                .AddJsonFile("appsettings.json")
                .Build();
            var connection = config.GetConnectionString("Default");
            //var connection = config.GetConnectionString("DevLocal");
            var opt = new DbContextOptionsBuilder<AimsDb>().UseSqlServer(connection).Options;
            AimsDb context = new AimsDb(opt);


            context.Database.Migrate();

            var sqlUpdateReportFiles = @"update Platform_ReportFiles set DownloadUrl=REPLACE(DownloadUrl, 'wwwroot\reports\','files\reports\')";
            int res = context.Database.ExecuteSqlRaw(sqlUpdateReportFiles);

            Console.WriteLine($"{res} rows updated.\nFinish migrating.\nPress any key to close the console.");


            Console.ReadKey();
        }
    }
}
