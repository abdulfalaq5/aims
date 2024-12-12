using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Threading.Tasks;
using CsvHelper;
using HCML.Web.Models;

namespace HCML.Web.Providers
{
    public sealed class ExportData
    {
        internal static Task Run(IEnumerable<ExportInspectionPlanDto> dto, string filePath)
        {
                
            using (var st = new StreamWriter(filePath))
            {
                using (var csv = new CsvWriter(st, CultureInfo.InvariantCulture))
                {    
                   return csv.WriteRecordsAsync(dto);
                }
            }    

        }
    }
}