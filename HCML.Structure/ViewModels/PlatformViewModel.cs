using HCML.Structure.Models;
using HCML.Utility;
using Serilog;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;

namespace HCML.Structure.ViewModels
{
    public class PlatformViewModel
    {
        private readonly ILogger logger;

        public PlatformViewModel()
        {
            logger=Log.ForContext<PlatformViewModel>();
        }

        [Key]
        public int PlatformId { get; set; }

        [Required]
        [MaxLength(200)]
        public string Name { get; set; }

        public int? EquipmentId { get; set; }

        [MaxLength(150)]
        [Required]
        [Display(Name = "Functional Location")]
        public string FuncLoc { get; set; }

        [Required]
        [MaxLength(350)]
        [Display(Name = "Platform Type")]
        public string PlatformType { get; set; }

        // Option
        [Required]
        [MaxLength(350)]
        [Display(Name = "Platform Function ")]
        public string PlatformFunction { get; set; }

        [Required]
        [Display(Name = "Year Build")]
        public int YearBuild { get; set; }
        [Display(Name = "Year Operation (years)")]
        public int YearOperation { get { return DateTime.Now.Year - YearBuild; } }
        [Display(Name = "Field  ")]
        public int AreaId { get; set; }
        [MaxLength(150)]
        [Required]
        public string Coordinate { get; set; }

        [Display(Name = "Design Life (years)")]
        [Required]
        public int DesignLife { get; set; }

        [Display(Name = "Service Life (years)")]
        public int ServiceLife { get { return YearBuild + DesignLife; } }
        [Required]
        [Display(Name = "Year Requalification ")]
        public int YearRequalification { get; set; }
        [Required]
        [Display(Name = "Service Life Extension (years)")]
        public int ServiceLifeExtension { get; set; }

        internal InspectionDataViewModel GetActiveInspection()
        {
            if(InspectionDatas.Count()>0)
            {
                InspectionDataViewModel data = InspectionDatas.FirstOrDefault(d=> d.IsActive);
                if(data!=null)
                    return data;
            }
            logger.Error("No active inspection for Platform :"+Name);
            return new InspectionDataViewModel();
        }

        [Required]
        [Display(Name = "Extended Service Life / Next Requal ")]
        public int NextRequalification { get { return YearRequalification + ServiceLifeExtension; } }
        // Option
        [MaxLength(250)]
        [Required]
        [Display(Name = "Bracing Combination")]
        public string BracingCombination { get; set; }
        [Required]
        [Display(Name = "Lowest Deck Elevation (ft)")]
        public decimal LowestDeckElevation { get; set; }
        [Required]
        [Display(Name = "No Of Legs")]
        public int NoOfLegs { get; set; }
        [Required]
        [Display(Name = "No Piles")]
        public int NoPiles { get; set; }
        // Option
        [Required]
        [MaxLength(250)]
        [Display(Name = "Grouted Piles")]
        public string GroutedPiles { get; set; }

        [Display(Name = "Seismic Zone or PGA (g)")]
        [Column(TypeName = "decimal(5,3)")]
        public decimal SeismicZone { get; set; }

        [Display(Name = "Oil Production (BOPD)")]
        public decimal OilProduction { get; set; }
        [Display(Name = "Gas Production (MMSCFD)")]
        public decimal GasProduction { get; set; }
        [Display(Name = "Gas Lift (MMSCFD)")]
        public decimal GasLift { get; set; }

    
        // Option
        [MaxLength(250)]
        [Display(Name = "Cathodic Protection")]
        public string CathodicProtection { get; set; }
        [Required]
        [Display(Name = "SubStructre Weight (Kips)")]
        public decimal SubStructreWeight { get; set; }
        [Required]
        [Display(Name = "Topside Weight (Kips)")]
        public decimal TopsideWeight { get; set; }
        [Required]
        [Display(Name = "Equiment Weight (Kips)")]
        public decimal EquipmentWeight { get; set; }
        [Required]
        [Display(Name = "Pile Weight (Kips)")]
        public decimal PileWeight { get; set; }

        public DesignDataDto DesignData { get; set; }
        public ConsequenceOfFailureViewModel ConsequenceData { get; set; }
        public StructureDataDto StructureData { get; set; }
        public ICollection<InspectionDataViewModel> InspectionDatas { get; set; } = new List<InspectionDataViewModel>();

        // OPTIONS  //
        [Display(Name = "Image")]
        public string ImageUrl { get; set; }

        [Display(Name = "Image")]
        public string CleanedImageUrl
        {
            get
            {
                if (ImageUrl != null)
                {
                    var r = ImageUrl.Split("wwwroot");
                    if (r.Length > 0)
                    {
                        int idx = r.Length - 1;
                        return r[idx];
                    }
                    return r[0];
                }
                return "";
            }
        }
        public int ReplacementPeriod { get; set; }


        [MaxLength(250)]
        public string BusinessReputationImpact { get; set; }
        [MaxLength(550)]
        public string BusinessReputationImpactDescription { get; set; }

        //public SelectList Fields { get { return new SelectList(platform); } }
        [Display(Name = "Total Platform Weight (kips)")]
        public decimal TotalPlatformWeight { get { return SubStructreWeight + TopsideWeight + EquipmentWeight + PileWeight; } }
        [Display(Name = "Total Modification Weight (kips)")]
        public decimal TotalModificationWeight { get; set; }

        [Column(TypeName = "decimal(12,3)")]
        public decimal ScourDepth { get; set; }

        [MaxLength(350)]
        [Display(Name = "Scour Depth Remarks")]
        public string ScourDepthRemarks { get; set; }
        [MaxLength(550)]
        [Display(Name = "Overview Remarks")]
        public string OverviewRemarks { get; set; }
        [MaxLength(550)]
        [Display(Name = "Consequence Remarks")]
        public string ConsequenceRemarks { get; set; }
        [MaxLength(550)]
        [Display(Name = "Report files Remarks")]
        public string ReportFilesRemarks { get; set; }
        [MaxLength(550)]
        [Display(Name = "Design Remarks")]
        public string DesignRemarks { get; set; }


        public ICollection<DesignWaterDepthDto> WaterDepth { get; set; } = new List<DesignWaterDepthDto>();
        public ICollection<DesignWaveRecordDto> WaveRecord { get; set; } = new List<DesignWaveRecordDto>();
        public ICollection<DesignWindRecordDto> WindRecord { get; set; } = new List<DesignWindRecordDto>();
        public ICollection<DesignSeismicDataDto> SeismicData { get; set; } = new List<DesignSeismicDataDto>();
        public ICollection<CurrentDataDto> CurrentData { get; set; } = new List<CurrentDataDto>();
        // public ICollection<PileCapacityData> PileCapacityData { get; set; }
        public ICollection<CorrosionAllowanceDataDto> CorrosionAllowanceData { get; set; }
        public ICollection<MarineGrowthDataDto> MarineGrowthDatas { get; set; } = new List<MarineGrowthDataDto>();

        public ICollection<PileCapacityAnalysisDto> PileCapacityAnalysis { get; set; } = new List<PileCapacityAnalysisDto>();
        public ICollection<WaveInDeckDto> WaveInDeck { get; set; } = new List<WaveInDeckDto>();
        public ICollection<FatiqueLifeAnalysisDto> FatiqueLifeAnalysis { get; set; } = new List<FatiqueLifeAnalysisDto>();
        public ICollection<PlatformWeightChangeDto> PlatformWeightChange { get; set; } = new List<PlatformWeightChangeDto>();
        public ICollection<PlatformDependencyDto> PlatformDependencies { get; set; } = new List<PlatformDependencyDto>();
        public ICollection<AssesmentDataViewModel> AssesmentData { get; set; } = new List<AssesmentDataViewModel>();
        public ICollection<ReportFileViewModel> ReportFiles { get; set; } = new List<ReportFileViewModel>();
        public ICollection<AnomalyRegisterDto> AnomalyRegisters { get; set; } = new List<AnomalyRegisterDto>();
        public ICollection<CraneViewModel> Cranes { get; set; } = new List<CraneViewModel>();

        public decimal LowestSf
        {
            get
            {
                var pilecapac = (from p in PileCapacityAnalysis
                                 select new { safetyfactor = p.DesignCapacity / p.TotalImposedLoad }).ToList();
                if (pilecapac.Any())
                {
                    var lowest = pilecapac.Min(d => d.safetyfactor);
                    return lowest;
                }
                return 0;
            }
        }


        public decimal MaxSeismicData
        {
            get
            {
                var max = (from p in SeismicData
                           select new { p.PGA }).ToList();
                if (max.Any())
                    return max.Max(d => (decimal)d.PGA);
                return 0;
            }
        }

        public decimal GetOriginalWeight()
        {
            var OriginalPlatformWeight = TopsideWeight + SubStructreWeight + PileWeight + EquipmentWeight;
            return OriginalPlatformWeight;
        }
        public decimal GetOriginalWeightMT()
        {
            var OriginalPlatformWeight = GetOriginalWeight();
            var OriginalPlatformWeightMT = ConversionUtility.Kips_TO_MT(OriginalPlatformWeight);
            return OriginalPlatformWeightMT;
        }

        public FatiqueLifeAnalysisDto MinFatiqueLife
        {
            get
            {


                var data = (from f in FatiqueLifeAnalysis
                            orderby f.ActualYears ascending
                            select f).FirstOrDefault();
                if (data != null)
                {
                    return data;
                }

                return new FatiqueLifeAnalysisDto() { ActualYears = 0M, TargetYears = 0M };

            }
        }

        /// <summary>
        /// Calculate platform weight changes.
        /// Tuple, item1 is total additional weight, item2 is percentage change by total platform weight.
        /// </summary>
        /// <param name="platformId">ID of the platform.</param>
        /// <returns>Tuple, item1 is total additional weight, item2 is percentage change by total platform weight.</returns>
        public Tuple<decimal, decimal> CalculateWeightChange
        {
            get
            {


                var additionalWeight = (from p in PlatformWeightChange
                                        select new { p.Weight }).Sum(d => d.Weight);
                var totalweight = SubStructreWeight + EquipmentWeight + PileWeight + TopsideWeight;
                var data = Tuple.Create(additionalWeight, totalweight == 0 ? 0 : (additionalWeight / totalweight));
                return data;
            }
        }

        public IEnumerable<WaveInDeckDto> GetWaveInDecks
        {
            get
            {
                var data = new List<WaveInDeckDto>();
                data.Add(new WaveInDeckDto
                {
                    Description = WaterDepthDescription.LowestElevation,
                    Year1 = LowestDeckElevation,
                    Year10 = LowestDeckElevation,
                    Year100 = LowestDeckElevation,
                    Year1000 = LowestDeckElevation,
                    PlatformId = PlatformId
                });
                var wave = WaveRecord.Where(d => d.Description == WaveRecordDescriptions.HMax).FirstOrDefault();
                if (wave != null)
                {
                    data.Add(new WaveInDeckDto
                    {
                        Description = WaveRecordDescriptions.HMax,
                        Year1 = (wave.Year5 == 0 ? 0 : wave.Year5 * 0.57M),
                        Year10 = (wave.Year10 == 0 ? 0 : wave.Year10 * 0.57M),
                        Year100 = (wave.Year100 == 0 ? 0 : wave.Year100 * 0.57M),
                        Year1000 = (wave.Year1000 == 0 ? 0 : wave.Year1000 * 0.57M),
                        PlatformId = PlatformId
                    });
                }
                var waterdepth = WaterDepth.Where(d => d.Description == WaterDepthDescription.StormSurge).FirstOrDefault();
                if (waterdepth != null)
                {
                    data.Add(new WaveInDeckDto
                    {
                        Description = WaterDepthDescription.StormSurge,
                        Year1 = waterdepth.Year5,
                        Year10 = waterdepth.Year10,
                        Year100 = waterdepth.Year100,
                        Year1000 = waterdepth.Year1000,
                        PlatformId = PlatformId
                    });
                }
                waterdepth = WaterDepth.Where(d => d.Description == WaterDepthDescription.HAT).FirstOrDefault();
                if (waterdepth != null)
                {
                    data.Add(new WaveInDeckDto
                    {
                        Description = WaterDepthDescription.HAT,
                        Year1 = waterdepth.Year5,
                        Year10 = waterdepth.Year10,
                        Year100 = waterdepth.Year100,
                        Year1000 = waterdepth.Year1000,
                        PlatformId = PlatformId
                    });
                }
                var airgap = CalculateAirGap(data);
                if (airgap != null)
                    data.Add(airgap);
                return data;
            }
        }

        private WaveInDeckDto CalculateAirGap(IEnumerable<WaveInDeckDto> waveInDecks)
        {
            var data = new WaveInDeckDto();
            data.Description = WaveRecordDescriptions.AirGap;
            var inDecks = waveInDecks as WaveInDeckDto[] ?? waveInDecks.ToArray();
            var lowest = inDecks.FirstOrDefault(d => d.Description == WaterDepthDescription.LowestElevation);
            var hmax = inDecks.FirstOrDefault(d => d.Description == WaveRecordDescriptions.HMax);
            var storm = inDecks.FirstOrDefault(d => d.Description == WaterDepthDescription.StormSurge);
            var hat = inDecks.FirstOrDefault(d => d.Description == WaterDepthDescription.HAT);

            if (lowest == null || hmax == null || storm == null || hat == null)
                return null;
            data.Year1 = lowest.Year1 - (0.57M * hmax.Year1) - storm.Year1 - hat.Year1;
            data.Year10 = lowest.Year10 - (0.57M * hmax.Year10) - storm.Year10 - hat.Year10;
            data.Year100 = lowest.Year100 - (0.57M * hmax.Year100) - storm.Year100 - hat.Year100;
            data.Year1000 = lowest.Year1000 - (0.57M * hmax.Year1000) - storm.Year1000 - hat.Year1000;

            return data;
        }
        public AirGapData GetAirGapData(WaveInDeckDto wd)
        {
            var mo = new AirGapData();
            if (wd.Year1.HasValue)
                if (wd.Year1.Value > 5)
                    mo.Year1 = "Pass";

            if (wd.Year10.HasValue)
            {
                if (wd.Year10.Value > 5)
                    mo.Year10 = "Pass";
            }

            if (wd.Year100.HasValue)
                if (wd.Year100.Value > 5)
                    mo.Year100 = "Pass";
            if (wd.Year1000.HasValue)
                if (wd.Year1000.Value > 5)
                    mo.Year1000 = "Pass";
            return mo;
        }

        [Column(TypeName = "decimal(12,3)")]
        public decimal SpillPeriod { get; set; }

        [Column(TypeName = "decimal(12,3)")]
        public decimal TotalOilSpill { get; set; }

        [MaxLength(250)]
        public string EnvironmentalImpact { get; set; }
        [MaxLength(250)]
        public string EnvironmentalDescription { get; set; }

        public int NumOfPeopleOnBoard { get; set; }

        [MaxLength(350)]
        public string NumOfPeopleOnBoardDescription { get; set; }

        [Column(TypeName = "decimal(25,3)")]
        public decimal TotalProduction { get; set; }

        [Column(TypeName = "decimal(25,3)")]
        public decimal TotalProductionLoss { get; set; }

        [Column(TypeName = "decimal(25,3)")]
        public decimal TotalFacility { get; set; }

        [Column(TypeName = "decimal(25,3)")]
        public decimal TotalFacilityLoss { get; set; }

        [MaxLength(250)]
        public string ProductionLossImpact { get; set; }

    }
}