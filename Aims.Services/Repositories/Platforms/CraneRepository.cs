using System;
using System.Collections.Generic;
using System.Linq;
using Aims.Application.Repositories;
using Aims.Application.Services.Contracts;
using Aims.DataPersistence;
using AutoMapper;
using HCML.Data.Models;
using HCML.Structure.ViewModels;
using Microsoft.EntityFrameworkCore;
using Serilog;
using Crane = HCML.Structure.Models.Crane;


namespace Aims.Application.Repositories.Platforms
{
    public class CraneRepository : GenericRepository<Crane>
    {
        private ILogger _logger;
        private IEquipmentRepository _equipmentRepository;
        public CraneRepository(AimsDb dbcontext, IMapper mapper, IEquipmentRepository _equipment) : base(dbcontext, mapper)
        {
            _equipmentRepository = _equipment;
            _logger = Log.ForContext<CraneRepository>();
        }
        public IEnumerable<CraneViewModel> GetAll()
        {
            var model = new List<CraneViewModel>();
            var data = (from c in Context.Cranes
                            .Include("CriticalComponentInspections")
                            .Include("ReportFiles")
                        select c
                    ).ToList();
            Mapper.Map(data,model);

            return model;
        }
        public IEnumerable<SimpleCraneViewModel> Get( )
        {
            var model = new List<SimpleCraneViewModel>();

            try
            {
                var data = (from c in Context.Cranes
                            .Include("CriticalComponentInspections")
                            .Include("ReportFiles")
                        select new Crane
                        {
                            ID = c.ID, ItemNo = c.ItemNo, SerialNo = c.SerialNo, ModelNo = c.ModelNo,
                            UnitType = c.UnitType, Manufacturer = c.Manufacturer, CriticalComponentInspections = c.CriticalComponentInspections,
                            ReportFiles = c.ReportFiles
                        }
                    ).ToList();
                //base.Get(null,null,"CriticalComponentInspections,ReportFiles").ToList();
                
                _logger.Information($"=== Get Cranes ===");
                Mapper.Map(data, model);

            }
            catch (Exception e)
            {
                _logger.Error(e,"{0}");
                throw;
            }
            return model;
        }

        public CraneViewModel GetById(int id)
        {
            var model = new CraneViewModel();
            var data = Context.Cranes
                .Include(d => d.CriticalComponentInspections)
                .Include(d => d.ReportFiles)
                .FirstOrDefault(d => d.ID == id);
            _logger.Information($"=== Get Crane {id} ===");
            Mapper.Map(data,model);
            return model;
        }

        public int Update(int id,CraneViewModel model)
        {
            var data = base.GetById(id);
            data.PlatformId = model.PlatformId;

            data.ItemNo = model.ItemNo;
            data.SerialNo = model.SerialNo;
            data.ModelNo = model.ModelNo;
            data.UnitType = model.UnitType;
            data.BoomLength = model.BoomLength;
            data.Manufacturer = model.Manufacturer;
            data.YearBuilt = model.YearBuilt;
            data.LastInspectionYear = model.LastInspectionYear??0;
            data.OperatedSince = model.OperatedSince;
            data.EngineManufacturer = model.EngineManufacturer;
            data.EngineNumber = model.EngineNumber;
            data.Location = model.Location;
            data.TypeOfInstallation = model.TypeOfInstallation;
            data.HazardousInventory = model.HazardousInventory;
            data.EnvironmentalData = model.EnvironmentalData;
            
            data.WindSpeedManufacturerDesign = model.WindSpeedManufacturerDesign;
            data.WindSpeedReratedDesign = model.WindSpeedReratedDesign;
            data.WindSpeedActualSiteData = model.WindSpeedActualSiteData;

            data.WaveHeightManufacturerDesign = model.WaveHeightManufacturerDesign;
            data.WaveHeightReratedDesign = model.WaveHeightReratedDesign;
            data.WaveHeightActualSiteData = model.WaveHeightActualSiteData;

            data.OffBoardDynamicFactor = model.OffBoardDynamicFactor;
            data.MinOffboard = model.MinOffboard;
            data.MaxOffboard = model.MaxOffboard;

            data.CraneWeight = model.CraneWeight;
            data.CalculatedFatiqueDamage = model.CalculatedFatiqueDamage;
            data.PeakGroundAccelaration = model.PeakGroundAccelaration;

            data.CraneCapacity = model.CraneCapacity;
            data.UseAsPersonalTransfer = model.UseAsPersonalTransfer;
            data.Price = model.Price;

            data.PeopleDesc= model.PeopleDesc;
            data.AssetProductionDesc = model.AssetProductionDesc;
            data.EnvironmentDesc = model.EnvironmentDesc;
            data.ReputationDesc = model.ReputationDesc;
            
            var equipment = _equipmentRepository.Get(d=> d.FuncLoc==model.FuncLoc).FirstOrDefault();

            if (equipment != null)
            {
                data.EquipmentId = equipment.ID;
                data.FuncLoc = equipment.FuncLoc;
            } 
            
            base.Update(data);
            return Context.SaveChanges();
        }

        public int Create(CraneViewModel model)
        {
            var data = new Crane();
            data.PlatformId = model.PlatformId;
            
            data.ItemNo = model.ItemNo;
            data.SerialNo = model.SerialNo;
            data.ModelNo = model.ModelNo;
            data.UnitType = model.UnitType;
            data.BoomLength = model.BoomLength;
            data.Manufacturer = model.Manufacturer;
            data.YearBuilt = model.YearBuilt;
            data.LastInspectionYear =model.LastInspectionYear??0;
            data.OperatedSince = model.OperatedSince;
            data.EngineManufacturer = model.EngineManufacturer;
            data.EngineNumber = model.EngineNumber;
            data.Location = model.Location;
            data.TypeOfInstallation = model.TypeOfInstallation;
            data.HazardousInventory = model.HazardousInventory;
            data.EnvironmentalData = model.EnvironmentalData;
            
            data.WindSpeedManufacturerDesign = model.WindSpeedManufacturerDesign;
            data.WindSpeedReratedDesign = model.WindSpeedReratedDesign;
            data.WindSpeedActualSiteData = model.WindSpeedActualSiteData;

            data.WaveHeightManufacturerDesign = model.WaveHeightManufacturerDesign;
            data.WaveHeightReratedDesign = model.WaveHeightReratedDesign;
            data.WaveHeightActualSiteData = model.WaveHeightActualSiteData;

            data.OffBoardDynamicFactor = model.OffBoardDynamicFactor;
            data.MinOffboard = model.MinOffboard;
            data.MaxOffboard = model.MaxOffboard;

            data.CraneWeight = model.CraneWeight;
            data.CalculatedFatiqueDamage = model.CalculatedFatiqueDamage;
            data.PeakGroundAccelaration = model.PeakGroundAccelaration;

            data.CraneCapacity = model.CraneCapacity;
            data.UseAsPersonalTransfer = model.UseAsPersonalTransfer;
            data.Price = model.Price;
            data.CriticalComponentInspections = CraneCriticalComponentInspectionViewModel.Init();
            Insert(data);
            Context.SaveChanges();
            return data.ID;

        }

        public void Remove(in int id)
        {
            base.Delete(id);
            Context.SaveChanges();
        }
    }
}
