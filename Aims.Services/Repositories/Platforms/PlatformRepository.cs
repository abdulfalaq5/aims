using HCML.Data.Models;
using HCML.Structure.Models;
using System.Linq;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;
using AutoMapper;
using HCML.Structure.ViewModels;
using System;
using Aims.Application.Services.Contracts;
using Aims.DataPersistence;
using HCML.Data.Repositories.Platforms;

namespace Aims.Application.Repositories.Platforms
{
    public class PlatformRepository : GenericRepository<Platform>
    {
        private readonly WaterDepthRepository _waterDepth;
        private readonly WaveRecordRepository _waveRecord;
        private readonly IEquipmentRepository _Equipment;
        private readonly InspectionDataRepository _inspectionData;
        private readonly SeismicDataRepository _seismicData;
        private readonly MarineGrowthDataRepository _marinegrowthData;
        private readonly PileCapacityAnalysisRepository _pileCapacity;
        private readonly FatiqueLifeAnalysisRepository _fatiqueLifeAnalysis;
        private readonly PlatformWeightChangeRepository _platformWeightChange;

        public PlatformRepository(AimsDb dbcontext, WaterDepthRepository waterDepthRepository, IMapper mapper,
            WaveRecordRepository waveRecordRepository,
            IEquipmentRepository equipment, InspectionDataRepository inspectionData, SeismicDataRepository seismicData,
            MarineGrowthDataRepository marine, PileCapacityAnalysisRepository pileCapacity, FatiqueLifeAnalysisRepository fatiqueLifeAnalysis,
            PlatformWeightChangeRepository platformWeightChange) : base(dbcontext, mapper)
        {
            this._waterDepth = waterDepthRepository;
            this._waveRecord = waveRecordRepository;
            this._Equipment = equipment;
            this._inspectionData = inspectionData;
            _seismicData = seismicData;
            _marinegrowthData = marine;
            _pileCapacity = pileCapacity;
            _fatiqueLifeAnalysis = fatiqueLifeAnalysis;
            _platformWeightChange = platformWeightChange;
        }

        public IEnumerable<PlatformViewModel> EligiblePlatforms()
        {
            var platformnames = base.Get(d => d.NumOfPeopleOnBoardDescription != null &&
                d.BusinessReputationImpact != null
                && d.EnvironmentalImpact != null
                //&& d.FinancialLossImpact != null
                ).OrderBy(d => d.Name).Select(d => new Platform { Name = d.Name, PlatformId = d.PlatformId }).ToList();
            var viewmodel = new List<PlatformViewModel>();
            Mapper.Map(platformnames, viewmodel);
            return viewmodel;
        }

        public PlatformViewModel[] GetPlatforms(int[] platformids)
        {

            var platform = (from p in Context.Platforms.Include(d => d.PlatformDependencies)
                         //.Include(d => d.WaterDepth)
                         //.Include(d => d.WaveRecord)
                         // .Include(d => d.SeismicData)
                         //.Include(d => d.MarineGrowthDatas)
                         // .Include(d => d.PileCapacityAnalysis)
                         // .Include(d => d.FatiqueLifeAnalysis)
                         //.Include(d => d.PlatformWeightChange)
                            where platformids.Contains(p.PlatformId)
                            select p
                 ).TagWith("GetPlatforms(int[] platformId) ").ToList();
            InspectionDataViewModel[] activeInspections = _inspectionData.GetActiveInspections(platformids);

            IEnumerable<DesignWaterDepthDto> waterdepths = _waterDepth.GetByPlatformId(platformids);
            IEnumerable<DesignWaveRecordDto> waverecords = _waveRecord.GetByPlatformId(platformids);
            IEnumerable<DesignSeismicDataDto> seismicdatas = _seismicData.GetByPlatformId(platformids).ToList();
            IEnumerable<MarineGrowthDataDto> marinegrowths = _marinegrowthData.GetByPlatformId(platformids).ToList();

            IEnumerable<PileCapacityAnalysisDto> pilecapacities = _pileCapacity.GetByPlatformId(platformids).ToList();
            IEnumerable<FatiqueLifeAnalysisDto> fatiqueAnalysises = _fatiqueLifeAnalysis.GetByPlatformId(platformids).ToList();
            IEnumerable<PlatformWeightChangeDto> platformweightChanges = _platformWeightChange.GetByPlatformId(platformids).ToList();

            var platformvm = new List<PlatformViewModel>();
            Mapper.Map(platform,platformvm);

            foreach (var item in platformvm)
            {
                item.PlatformWeightChange =
                      platformweightChanges.Where(d=> d.PlatformId==item.PlatformId).ToList();
                item.FatiqueLifeAnalysis = fatiqueAnalysises.Where(d => d.PlatformId == item.PlatformId).ToList();
                item.PileCapacityAnalysis = pilecapacities.Where(d=> d.PlatformId==item.PlatformId).ToList();
                item.MarineGrowthDatas = marinegrowths.Where(d=> d.PlatformId==item.PlatformId).ToList();
                item.SeismicData = seismicdatas.Where(p=> p.PlatformId == item.PlatformId                ).ToList();
                item.WaveRecord = waverecords.Where(d=> d.PlatformId==item.PlatformId).ToList();
                item.WaterDepth = waterdepths.Where(d=> d.PlatformId==item.PlatformId).ToList();

            }

            return platformvm.ToArray();
        }

        public int Create(PlatformViewModel viewModel)
        {
            var platform = new Platform();

            Mapper.Map(viewModel, platform);
            var equipment = _Equipment.Get(d => d.FuncLoc == viewModel.FuncLoc).FirstOrDefault();

            if (equipment != null)
            {
                platform.FuncLoc = equipment.FuncLoc;
                platform.EquipmentId = equipment.ID;
            }
            platform.YearOperation = DateTime.Now.Year - platform.YearBuild;
            platform.ServiceLife = platform.DesignLife + platform.YearBuild;
            platform.NextRequalification = platform.YearRequalification + platform.ServiceLifeExtension;
            base.Insert(platform);
            int res = Context.SaveChanges();
            if (res > 0)
            {
                InitWaterDepthWaveRecord(platform.PlatformId);
                res = Context.SaveChanges();

            }
            return res;
        }
        public IEnumerable<PlatformViewModel> GetByAreaId(int areaId)
        {
            var data = base.Get(d => d.AreaId == areaId);
            var model = new List<PlatformViewModel>();
            Mapper.Map(data, model);

            return model;
        }

        public PlatformViewModel GetOne(int platformId)
        {
            var model = new PlatformViewModel();
            var platform = (from p in Context.Platforms.Include(d => d.PlatformDependencies)
                            .Include(d => d.MarineGrowthDatas)
                            .Include(d => d.WaterDepth)
                            where p.PlatformId == platformId
                            select p
                    ).TagWith("GetOne(platformId) ").FirstOrDefault();
            
            // Null check for platform
            if (platform != null)
            {
                Mapper.Map(platform, model);
            }
            else
            {
                // Return empty model if platform not found
                model.PlatformId = platformId;
            }
            
            return model;
        }
        public Platform? GetById(int id)
        {
            var platform = (from p in Context.Platforms.Include(d => d.PlatformDependencies)

                            where p.PlatformId == id
                            select p
                     ).TagWith("GetById platform").FirstOrDefault();
            return platform;
        }

        public PlatformLifeExtension LifeExtension(int platformId)
        {
            var plat = GetById(platformId);
            if (plat == null)
            {
                throw new InvalidOperationException($"Platform with ID {platformId} not found.");
            }
            var le = new PlatformLifeExtension(plat);
            return le;
        }

        public void InitWaterDepthWaveRecord(int platformId)
        {
            var lat = new DesignWaterDepth { Description = WaterDepthDescription.LAT, PlatformId = platformId };
            var stormSurge = new DesignWaterDepth
            { Description = WaterDepthDescription.StormSurge, PlatformId = platformId };
            var hat = new DesignWaterDepth { Description = WaterDepthDescription.HAT, PlatformId = platformId };

            _waterDepth.Insert(lat);
            _waterDepth.Insert(stormSurge);
            _waterDepth.Insert(hat);


            _waveRecord.Insert(new DesignWaveRecord { Description = WaveRecordDescriptions.HMax, PlatformId = platformId });
            _waveRecord.Insert(new DesignWaveRecord { Description = WaveRecordDescriptions.TMax, PlatformId = platformId });
        }

        public IEnumerable<PlatformDependencyRow> GetDependants(int platformid)
        {
            var dependants = (from p in Context.Platform_Dependencies
                              join d in Context.Platforms on p.DependantPlatformId equals d.PlatformId
                              where p.PlatformId == platformid
                              select new PlatformDependencyRow
                              {
                                  ID = p.ID,
                                  GasProduction = p.GasProduction ?? 0, //d.GasProduction - d.GasLift,
                                  OilProduction = p.OilProduction ?? 0,
                                  PlatformID = d.PlatformId,
                                  PlatformName = d.Name
                              }
                          ).ToList();
            return dependants;
        }

        public int UpdateImageUrl(PlatformViewModel platform)
        {
            var pl = base.GetById(platform.PlatformId);
            if (pl == null)
            {
                return 0; // Platform not found
            }
            pl.ImageUrl = platform.ImageUrl;
            base.Update(pl);
            return Context.SaveChanges();

        }
        public int Edit(int id, PlatformViewModel collection)
        {
            var model = base.GetById(id);
            if (model == null)
            {
                return 0; // Platform not found
            }
            model.Name = collection.Name;
            model.PlatformType = collection.PlatformType;
            model.PlatformFunction = collection.PlatformFunction;
            model.YearBuild = collection.YearBuild;
            model.YearOperation = collection.YearOperation;
            model.AreaId = collection.AreaId;
            model.Coordinate = collection.Coordinate;
            model.DesignLife = collection.DesignLife;
            model.ServiceLife = collection.ServiceLife;
            model.YearRequalification = collection.YearRequalification;
            model.ServiceLifeExtension = collection.ServiceLifeExtension;
            model.NextRequalification = collection.NextRequalification;
            model.BracingCombination = collection.BracingCombination;
            model.LowestDeckElevation = collection.LowestDeckElevation;
            model.NoOfLegs = collection.NoOfLegs;
            model.NoPiles = collection.NoPiles;
            model.GroutedPiles = collection.GroutedPiles;

            model.OilProduction = collection.OilProduction;
            model.GasProduction = collection.GasProduction;
            model.GasLift = collection.GasLift;
            model.CathodicProtection = collection.CathodicProtection;
            model.SubStructreWeight = collection.SubStructreWeight;
            model.TopsideWeight = collection.TopsideWeight;
            model.EquipmentWeight = collection.EquipmentWeight;
            model.PileWeight = collection.PileWeight;
            model.PlatformId = collection.PlatformId;
            model.OverviewRemarks = collection.OverviewRemarks;

            var equipment = _Equipment.Get(d => d.FuncLoc == collection.FuncLoc).FirstOrDefault();


            if (equipment != null)
            {
                model.FuncLoc = equipment.FuncLoc;
                model.EquipmentId = equipment.ID;
            }
            return Context.SaveChanges();
        }

        /// <summary>
        /// Only update COF columns that changes on CofCategory.CalculateImpacts()
        /// </summary>
        /// <param name="platform">PlatformViewModel object that changes.</param>
        /// <returns>Number of rows that change.</returns>
        public int EditCof(PlatformViewModel platform)
        {
            var p = base.GetById(platform.PlatformId);
            if (p == null)
            {
                return 0; // Platform not found
            }
            p.NumOfPeopleOnBoardDescription = platform.NumOfPeopleOnBoardDescription;
            p.EnvironmentalDescription = platform.EnvironmentalDescription;
            p.EnvironmentalImpact = platform.EnvironmentalImpact;
            p.TotalOilSpill = platform.TotalOilSpill;

            p.TotalFacilityLoss = platform.TotalFacilityLoss;
            p.TotalFacility = platform.TotalFacility;

            p.TotalProduction = platform.TotalProduction;
            p.TotalProductionLoss = platform.TotalProductionLoss;
            p.ProductionLossImpact = platform.ProductionLossImpact;

            p.BusinessReputationImpact = platform.BusinessReputationImpact;
            p.BusinessReputationImpactDescription = platform.BusinessReputationImpactDescription;

            p.NumOfPeopleOnBoard = platform.NumOfPeopleOnBoard;
            p.NumOfPeopleOnBoardDescription = platform.NumOfPeopleOnBoardDescription;

            p.SpillPeriod = platform.SpillPeriod;
            p.ReplacementPeriod = platform.ReplacementPeriod;
            p.ConsequenceRemarks = platform.ConsequenceRemarks;

            int res = Context.SaveChanges(true);
            return res;
        }

        public int EditReportRemarks(ReportFileViewModel reportFileViewModel)
        {
            var platform = GetById(reportFileViewModel.PlatformId);
            if (platform == null)
            {
                return 0; // Platform not found
            }
            platform.ReportFilesRemarks = reportFileViewModel.ReportFilesRemarks;
            base.Update(platform);
            int res = Context.SaveChanges();
            return res;
        }
    }
}