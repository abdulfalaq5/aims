using System.ComponentModel.DataAnnotations;
using HCML.Data.Models;
using HCML.Structure.Models;
using Microsoft.EntityFrameworkCore;
using System.Linq;
using System.Collections;
using HCML.Structure.ViewModels;
using System.Collections.Generic;
using AutoMapper;
using System;
using Aims.DataPersistence;
using HCML.Data.Repositories.Platforms;

namespace Aims.Application.Repositories.Platforms
{
    public class InspectionDataRepository : GenericRepository<InspectionData>
    {
        private readonly InspectionDataAnodeSurveyRepository _anodeSurvey;
        private readonly InspectionDataMarineGrowthRepository _marineGrowth;
        private readonly InspectionCathodicProtectionRepository _cathodicProtection;
        private readonly InspectionDataScourSurveyRepository _scourSurvey;
        private readonly InspectionDataWallThicknesRepository _wallThicknes;


        public InspectionDataRepository(AimsDb dbcontext, InspectionDataAnodeSurveyRepository anodeSurvey,
            InspectionDataMarineGrowthRepository marineGrowth, InspectionCathodicProtectionRepository cathodicProtection,
            InspectionDataScourSurveyRepository scourSurvey, InspectionDataWallThicknesRepository wallThicknes, IMapper mapper ) : base(dbcontext, mapper)
        {
            _anodeSurvey = anodeSurvey;
            _marineGrowth = marineGrowth;
            _cathodicProtection = cathodicProtection;
            _scourSurvey = scourSurvey;
            _wallThicknes = wallThicknes;
        }

        public IEnumerable<InspectionDataViewModel> GetByPlatformId(int platformId)
        {
            var data = Get(d=> d.PlatformId==platformId).ToList();
            var res = new List<InspectionDataViewModel>();
            Mapper.Map(data, res);
            return res;
        }
        public int SetActive(int inspectionDataId)
        {
            int res;
            var inspection = (from i in Context.Platform_InspectionDatas
                              where i.InspectionDataID == inspectionDataId
                              select i
                        ).FirstOrDefault();
            var inspections = (from p in Context.Platforms
                               join i in Context.Platform_InspectionDatas on p.PlatformId equals i.PlatformId
                               where p.PlatformId == inspection.PlatformId
                               select i);
            foreach (var item in inspections)
            {
                item.IsActive = false;
                Update(item);
            }

            if (inspection != null)
            {
                inspection.IsActive = true;
                Update(inspection);
            }

            res = Context.SaveChanges();
            return res;
        }

        internal InspectionDataViewModel[] GetActiveInspections(int[] platformids)
        {
            var data = (from i in Context.Platform_InspectionDatas
                        .Include(d=> d.AnodeSuveries)
                        .Include(d => d.MarineGrowths)
                        .Include(d => d.CathodicProtections)
                        .Include(d => d.ScourSurveys)
                        .Include(d => d.WallThicknes)
                        where platformids.Contains(i.PlatformId) && i.IsActive == true
                        select i).TagWith("== ini query get active inspection ==").ToList();
            var res =new List<InspectionDataViewModel>();
            Mapper.Map(data, res);
            return res.ToArray();
        }

        public InspectionData? LastInspection(int platformId)
        {
            var data = (from i in Context.Platform_InspectionDatas
                where i.PlatformId == platformId && i.IsActive == true
                        select i).TagWith("== ini query get last inspection ==").FirstOrDefault();
            if (data == null)
            {
                return null;
            }
            var anode = _anodeSurvey.Get(d=> d.InspectionDataID==data.InspectionDataID).ToList();
            data.AnodeSuveries = anode;
            var marine = _marineGrowth.Get(d=> d.InspectionDataID==data.InspectionDataID).ToList();
            data.MarineGrowths= marine;
            var cathodic = _cathodicProtection.Get(d => d.InspectionDataID == data.InspectionDataID)
                .ToList();
            data.CathodicProtections = cathodic;

            var scour = _scourSurvey.Get(d => d.InspectionDataID == data.InspectionDataID)
                .ToList();
            data.ScourSurveys = scour;

            var wallThickness = _wallThicknes.Get(d => d.InspectionDataID == data.InspectionDataID)
                .ToList();
            data.WallThicknes = wallThickness;
            
            return data;
        }
    }
}