//using HCML.Calculations.Constants;
//using Microsoft.AspNetCore.Mvc.Rendering;

using HCML.Structure.Models;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;

namespace HCML.Structure.ViewModels
{
    public class InspectionDataViewModel
    {
        public int InspectionDataID { get; set; }
        public string InspectionLevel { get; set; }
        public int InspectionYear { get; set; }
        public bool IsActive { get; set; }

        public int PlatformId { get; set; }
        public string PlatformName { get; set; }
        public virtual PlatformViewModel Platform { get; set; }
        public void SetPlatform(PlatformViewModel platform)
        {
            Platform= platform;
        }

        public ICollection<InspectionDataMarineGrowthDto> MarineGrowths { get; set; } = new List<InspectionDataMarineGrowthDto>();
        public ICollection<InspectionDataAnodeSurveyDto> AnodeSuveries { get; set; } = new List<InspectionDataAnodeSurveyDto>();
        public ICollection<InspectionDataCathodicProtectionDto> CathodicProtections { get; set; } = new List<InspectionDataCathodicProtectionDto>();
        public ICollection<InspectionDataScourSurveyDto> ScourSurveys { get; set; } = new List<InspectionDataScourSurveyDto>();
        public ICollection<InspectionDataWallThicknesDto> WallThicknes { get; set; } = new List<InspectionDataWallThicknesDto>();

        public int NumOfCrack { get; set; }

        public int NumOfMechanicalDamage { get; set; }
        public int NumOfFloodedMembers { get; set; }
        [MaxLength(1000)]
        public string MechanicalDamage { get; set; }
        [MaxLength(1000)]
        public string FloodedMembers { get; set; }
        [MaxLength(1000)]
        public string Crack { get; set; }
        public bool NoData { get; set; }


        [MaxLength(550)]
        [Display(Name = "Inspection Remarks")]
        public string InspectionRemarks { get; set; }

        public decimal AnodeSurveyAvgDepletion
        {
            get
            {
                var data = (from i in AnodeSuveries
                            select new { i.PercentDepletion }).ToList();
                if (data.Any())
                    return Math.Round(data.Average(d => (decimal)d.PercentDepletion), 2);
                return 0M;
            }
        }
        /// <summary>
        /// Maximum Scour Depth from Scour Survey.
        /// </summary>
        public decimal MaxsScourDepth
        {
            get
            {
                if(ScourSurveys.Count==0)
                    return 0;
                var data = (from i in ScourSurveys
                            select new { i.Depth }).ToList();

                if (data.Any())
                {
                    var max = data.Max(d => d.Depth);

                    return Math.Round(max, 2);
                }
                return 0;
            }
        }

        /// <summary>
        /// Ratios of Marine Growth of Platform Marine Growths and Inpseciont Marine Growths.
        /// </summary>
        public IEnumerable<MarineGrowthDataMeasurement> MarineGrowthRatios
        {
            get
            {
                //var ins = Context.Platform_InspectionDatas.Find(inspectiondataid);
                if (MarineGrowths.Count == 0)
                    return new List<MarineGrowthDataMeasurement>();
                var marineGrowths = (from m in Platform.MarineGrowthDatas
                                     join im in MarineGrowths on m.Level equals im.AllowableLevel
                                     select new { Level = m.Level, Allowable = m.Thickness }).ToList();
                var levels = marineGrowths.Select(d => d.Level).ToArray();
                var inspections = (from im in MarineGrowths
                                   where levels.Contains(im.AllowableLevel)
                                   select new { AvgActual = (im.OC3 + im.OC6 + im.OC9 + im.OC12) / 4, Level = im.AllowableLevel }
                                   ).ToList();

                var data = (from m in marineGrowths
                            join i in inspections on m.Level equals i.Level
                            group i by new { m.Level, m.Allowable } into gp
                            select new MarineGrowthDataMeasurement { Level = gp.Key.Level, Allowable = gp.Key.Allowable, AvgActual = gp.Average(d => d.AvgActual) }).ToList();
                if (data.Any())
                    return data;
                return null;
            }
        }

        /// <summary>
        /// Minimum Ratio of Wall Thickness Inspection.
        /// </summary>
        public decimal WallThicknessMinRatioMeasurement
        {
            get
            {
                var data = (from i in WallThicknes
                            select new { Ratio = Math.Round((i.Measurement / i.Nominal) ?? 0, 3) }).ToList();
                if (data.Any())
                {
                    var min = data.Min(d => d.Ratio);
                    return min;
                }
                return 0;
            }
        }

        public decimal AverageCathodicProtection
        {
            get
            {
                if (CathodicProtections.Count == 0)
                    return 0M;

                var avgReadingMax = CathodicProtections.Average(d => d.RPReadingMax ?? 0);
                var avgReadingMin = CathodicProtections.Average(d => d.RPReadingMin ?? 0);
                return avgReadingMax + avgReadingMin;
            }
        }
    }

    public class InspectionDataScourSurveyDto
    {
        public int ID { get; set; }
        [MaxLength(150)]
        [Required]
        public string Leg { get; set; }
        public decimal Depth { get; set; }

        public int InspectionDataID { get; set; }


    }
    public class InspectionDataWallThicknesDto
    {
        public int ID { get; set; }
        [MaxLength(150)]
        [Required]
        public string ComponentId { get; set; }
        [MaxLength(250)]
        [Required]
        public string Location { get; set; }

        [Display(Name = "Measurement (mm)")]
        public decimal? Measurement { get; set; }
        [MaxLength(250)]
        public string Position { get; set; }

        [Display(Name = "Nominal (mm)")]
        public decimal? Nominal { get; set; }
        public decimal? RatioMeasurementNominal
        {
            get
            {
                var r = Math.Round((Measurement / Nominal) ?? 0, 3);
                return r;
            }
        }
        public int InspectionDataID { get; set; }

    }
    public class InspectionDataAnodeSurveyDto
    {
        public int ID { get; set; }
        [MaxLength(150)]
        [Required]
        public string ComponentId { get; set; }
        [MaxLength(250)]
        [Required]
        public string Location { get; set; }
        [Required]
        [MaxLength(250)]
        public string Condition { get; set; }

        [Display(Name = "Depletion %")]
        [Range(0.0, 100, ErrorMessage = "Maximum depletion is 100%.")]
        public double PercentDepletion { get; set; }

        public int InspectionDataID { get; set; }

    }
    public class InspectionDataCathodicProtectionDto
    {
        public int ID { get; set; }
        [MaxLength(150)]
        [Required]
        public string ComponentId { get; set; }

        [Display(Name = "Location ")]
        [MaxLength(250)]
        [Required]
        public string Location { get; set; }

        [Display(Name = "Minimum")]
        public decimal? RPReadingMin { get; set; }
        [Display(Name = "Maximum")]
        public decimal? RPReadingMax { get; set; }
        public decimal AvgReading
        {
            get
            {
                var avg = new[] { RPReadingMin, RPReadingMax };

                return Math.Round(avg.Average() ?? 0, 2);
            }
        }
        public int InspectionDataID { get; set; }


    }
    public class InspectionDataMarineGrowthDto
    {
        public int ID { get; set; }

        [Display(Name = "Elevation (ft)")]
        [MaxLength(250)]
        [Required]
        public string Elevation { get; set; }

        [MaxLength(250)]
        [Required]
        public string AllowableLevel { get; set; }
        [Display(Name = "9 O/C")]
        public decimal OC9 { get; set; }
        [Display(Name = "6 O/C")]
        public decimal OC6 { get; set; }
        [Display(Name = "3 O/C")]
        public decimal OC3 { get; set; }
        [Display(Name = "12 O/C")]
        public decimal OC12 { get; set; }
        public decimal AverageActual { get { var avg = (OC3 + OC6 + OC9 + OC12) / 4; return avg; } }
        public int InspectionDataID { get; set; }


    }

}