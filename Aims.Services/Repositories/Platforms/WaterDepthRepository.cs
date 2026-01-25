using HCML.Data.Models;
using HCML.Structure.Models;
using System.Collections.Generic;
using System.Linq;
using AutoMapper;
using HCML.Structure.ViewModels;
using System;
using System.Threading.Tasks;
using Aims.DataPersistence;

namespace Aims.Application.Repositories.Platforms
{
    public class WaterDepthRepository : GenericRepository<DesignWaterDepth>
    {
        public WaterDepthRepository(AimsDb dbcontext, IMapper mapper) : base(dbcontext, mapper)
        {
        }
        public DesignWaterDepth CalculateMaxWaterDepth(IEnumerable<DesignWaterDepth> datas, int platformid)
        {
            var designWaterDepths = datas as DesignWaterDepth[] ?? datas.ToArray();
            var msl = (from d in designWaterDepths
                       where d.Description == WaterDepthDescription.LAT
                       select d).FirstOrDefault();
            var storm = (from d in designWaterDepths
                         where d.Description == WaterDepthDescription.StormSurge
                         select d).FirstOrDefault();
            var hat = (from d in designWaterDepths
                       where d.Description == WaterDepthDescription.HAT
                       select d).FirstOrDefault();

            if (hat == null || msl ==null || storm ==null)
            {
                return new DesignWaterDepth() { Year5 = 0, Year10 = 0, Year100 = 0, Year1000 = 0, Description = WaterDepthDescription.MaxWaterDepth, PlatformId = platformid};
            }

            decimal? y5 = 0;

            if (hat.Year5.HasValue && msl.Year5.HasValue && storm.Year5.HasValue)
                y5 = msl.Year5.Value + storm.Year5.Value + (1.0M * hat.Year5.Value);
            else
                y5 = null;

            decimal? y10;
            if (hat.Year10.HasValue && msl.Year10.HasValue && storm.Year10.HasValue)
                y10 = msl.Year10.Value + storm.Year10.Value + (1.0M * hat.Year10.Value);
            else
                y10 = null;

            decimal? y100;
            if (hat.Year100.HasValue && msl.Year100.HasValue && storm.Year100.HasValue)
                y100 = msl.Year100.Value + storm.Year100.Value + (1.0M * hat.Year100.Value);
            else
                y100 = null;

            decimal? y1000;
            if (hat.Year1000.HasValue && msl.Year1000.HasValue && storm.Year1000.HasValue)
                y1000 = msl.Year1000.Value + storm.Year1000.Value + (1M * hat.Year1000.Value);
            else
                y1000 = null;

            var data = new DesignWaterDepth() { Year5 = y5, Year10 = y10, Year100 = y100, Year1000 = y1000, Description = WaterDepthDescription.MaxWaterDepth, PlatformId = platformid};

            return data;
        }

        public int Create(DesignWaterDepthDto designWaterDepth)
        {
            var water = new DesignWaterDepth();
            Mapper.Map(designWaterDepth, water);
            base.Insert(water);
            return Context.SaveChanges();
        }

        public int Update(DesignWaterDepthDto dto)
        {
            var model = new DesignWaterDepth();
            Mapper.Map(dto, model);
            base.Update(model);
            return Context.SaveChanges();
        }

        internal IEnumerable<DesignWaterDepthDto> GetByPlatformId(int[] platformids)
        {
            var data = (from p in Context.Platform_WaterDepths
                        where platformids.Contains(p.PlatformId)
                        select p).ToList();
            var viewmodel = new List<DesignWaterDepthDto>();
            Mapper.Map(data, viewmodel);

            return viewmodel;

        }

        public Task Edit(DesignWaterDepth designWaterDepth)
        {
            //var model = new DesignWaterDepth();
            //Mapper.Map(dto, model);
            base.Update(designWaterDepth);
            return Context.SaveChangesAsync();
            //throw new NotImplementedException();
        }
    }
}