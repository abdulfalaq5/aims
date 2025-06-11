using HCML.Data.ViewModels;
using System;
using System.Collections.Generic;
using System.Linq;

namespace HCML.Web.Models
{
    public class ChartData
    {
        public const string colors_low_green = "#108e2b";
        public const string colors_medium_blue = "#114bc7";
        public const string colors_high_yellow = "#fde902";
        public const string colors_extreme_red = "#e40000";

        public const string blue = "rgb(54, 162, 235)";
        public const string red = "rgb(255, 99, 132)";
        public const string green = "rgb(75, 192, 192)";
        
        public const string black = "#0f253c";
        public const string brown = "#c69639";
        public const string orange = "#fd7e14";
        public const string grey = "#aaaaaa";

        
        private string[] labels;

        public string[] Labels
        {
            get { return labels; }
        }

        public void Setlabels(string[] value)
        {
            labels = value;
        }

        private ChartDataSet[] dataSets;

        public ChartDataSet[] Datasets
        {
            get { return dataSets; }
        }

        public void Setdatasets(ChartDataSet[] value)
        {
            dataSets = value;
        }

        public static ChartData PipelineDefaultData()
        {

            var d = new ChartData();
            d.Setlabels(new[] {"Pipe1", "Pipe2", "Pipe3", "Pipe4"});
            d.Setdatasets(new ChartDataSet[]
            {
                new ChartDataSet("Pipe statistics", new decimal[] {8, 3, 4, 5, 6, 7}),
            });

            return d;
        }

        public static ChartData PlatformDefaultData()
        {
            var d = new ChartData();
            d.Setlabels(new[] {"Platform1", "Platform2", "Platform3"});
            d.Setdatasets(new ChartDataSet[]
            {
                new ChartDataSet("Count per month", new decimal[] {100, 335, 70})
            });

            return d;
        }

        public static ChartData ComponentTypeRiskSummary()
        {
            var d = new ChartData();
            d.Setlabels(new[] {"Low", "Medium", "High", "Intolerable"});
            d.Setdatasets(new ChartDataSet[]
            {
                new ChartDataSet("RBI Run", new decimal[] {51, 23, 3, 10})
            });
            return d;
        }

        public static ChartData ComponentTypeRisk()
        {
            var d = new ChartData();
            d.Setlabels(new[] {"PIPE", "FINFAN", "DRUM", "COLDTOP", "TANK"});
            d.Setdatasets(new ChartDataSet[]
            {
                new ChartDataSet("Avg. Component Risk", new decimal[] {610, 500, 121.3M, 40.2M, 301})
            });
            return d;
        }

        public static ChartData PipelinePofKeyDriver()
        {
            var d = new ChartData();
            d.Setlabels(new[] {"Corrosion", "Design", "3rd Party", "Operation"});
            d.Setdatasets(new ChartDataSet[]
            {
                new ChartDataSet("Pof Key Driver", new decimal[] {11, 5, 1, 4})
            });
            return d;
        }

        public static ChartData PipelineRBIRun()
        {
            var d = new ChartData();
            d.Setlabels(new[] {"Low", "Medium", "High", "Intolerable"});
            d.Setdatasets(new ChartDataSet[]
            {
                new ChartDataSet("RBI Run", new decimal[] {11, 20, 3, 5})
            });
            return d;
        }

        public static ChartData PlatformRBIRun()
        {
            var d = new ChartData();
            d.Setlabels(new[] {"Low", "Medium", "High", "Intolerable"});
            d.Setdatasets(new ChartDataSet[]
            {
                new ChartDataSet("RBI Run", new decimal[] {11, 22, 31, 30})
            });

            return d;
        }

        public static ChartData AssetRiskSummary()
        {
            ChartData d = new ChartData();
            d.Setlabels(new[] {"Platform", "Pipeline", "Mechanical Static"});
            d.Setdatasets(new[]
            {
                new ChartDataSet("Intolerable ", new decimal[] {4, 12, 8}, colors_extreme_red),
                new ChartDataSet("High", new decimal[] {7, 10, 5}, colors_high_yellow),
                new ChartDataSet("Medium", new decimal[] {5, 9, 7}, colors_medium_blue),
                new ChartDataSet("Low", new decimal[] {10, 7, 11}, colors_low_green),
            });
            return d;
        }

        public static ChartData ITPMSummary()
        {
            ChartData d = new ChartData();
            d.Setlabels(new[]
            {
                "Jan", "Feb", "Mar","Apr","May","Jun",
                "Jul","Aug","Sep","Oct","Nov","Dec"
            });
            d.Setdatasets(new[]
            {
                new ChartDataSet("%Compliance", "axis1","line", new decimal[] {85.80M, 91.63M, 90.41M,96.95M,93.64M,96.03M}, orange),
                new ChartDataSet("All PM ", "axis2","bar", new decimal[] {454, 502, 459,394, 440, 378}, black),
                new ChartDataSet("Compliance", "axis2","bar", new decimal[] {385, 460, 415,382,412,363}, grey),
                
            });
            return d;
        }

        public static ChartData FromIntegrity(IEnumerable<ItpmData> data)
        {
            ChartData d = new ChartData();
            //d.Setlabels(data.Select(d=> d.Month).ToArray());
            d.Setlabels(new[]
           {
                "Jan", "Feb", "Mar","Apr","May","Jun",
                "Jul","Aug","Sep","Oct","Nov","Dec"
            }); // set labels to full year so dashboard will show all month names.
            d.Setdatasets(
                new[]
                {
                    new ChartDataSet("%Compliance", "axis1","line", data.Select(d=> Math.Round(d.CompliancePercentage,2)).ToArray(), orange),
                    new ChartDataSet("All PM ", "axis2","bar", data.Select(d=> d.All).ToArray(), black),
                    new ChartDataSet("Compliance", "axis2","bar", data.Select(d=> d.Compliance).ToArray(), grey),
                
                });
            return d;
        }
    }


}
