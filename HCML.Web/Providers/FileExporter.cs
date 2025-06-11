using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using CsvHelper;
using CsvHelper.Configuration;
using HCML.Data.ViewModels;
using HCML.Web.Models;

namespace HCML.Web.Providers;

public class FileExporter
{
    private DateTime stampFileName;
    /// <summary>
    /// ViewModel object that contains start date, end date, templateWP and activities data.
    /// </summary>
    /// <param name="searchViewModel">WorkPackSearchViewModel model object.</param>
    /// <returns>Dictionary of localpath as key and remotepath as value.</returns>
    public Dictionary<string, string> ExportWorkPack(WorkPackSearchViewModel searchViewModel)
    {
        stampFileName = DateTime.Now;
        var wp = ExportWorkPack(searchViewModel.StartDate, searchViewModel.EndDate, searchViewModel.TemplateWP);
        Dictionary<string, string> paths = new Dictionary<string, string>(2);
        paths.Add(wp.Item1, wp.Item2);
        var act = ExportWorkPackAct(searchViewModel.StartDate, searchViewModel.EndDate, searchViewModel.Activities);
        paths.Add(act.Item1, act.Item2);
        return paths;
    }
    private readonly CsvConfiguration _config = new CsvConfiguration(CultureInfo.InvariantCulture)
    {
        Delimiter = "|",
        BadDataFound = null,
        ShouldQuote = (field) => false
    };

    private Tuple<string, string> ExportWorkPackAct(DateTime startdate, DateTime enddate, IEnumerable<WorkPackActivities> activities)
    {

        string actFilename = $"ACT{stampFileName.ToString("yyyyMMddHHmm")}.csv";
        string path = Path.Combine(Directory.GetCurrentDirectory(), AIMSConfig.FilesDir, AIMSConfig.WorkPackDir,
            actFilename);
        using (var writer = new StreamWriter(path))
        using (var csv = new CsvWriter(writer, _config))
        {
            csv.WriteRecords(activities);
        }

        return Tuple.Create(path, actFilename);
    }
    private Tuple<string, string> ExportWorkPack(DateTime startdate, DateTime enddate, IEnumerable<WorkPackTemplateViewModel> templateWp)
    {
        string wpFilename = $"WP{stampFileName.ToString("yyyyMMddHHmm")}.csv";
        string path = Path.Combine(Directory.GetCurrentDirectory(), AIMSConfig.FilesDir, AIMSConfig.WorkPackDir,
            wpFilename);
        using (var writer = new StreamWriter(path))
        using (var csv = new CsvWriter(writer, _config))
        {
            csv.WriteRecords(templateWp);
        }

        return Tuple.Create(path, wpFilename);
    }
}