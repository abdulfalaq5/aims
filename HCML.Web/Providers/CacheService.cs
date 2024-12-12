using Aims.Application.Repositories;
using Aims.Application.Repositories.Pipelines;
using Aims.Application.Services.Contracts;
using Aims.DataPersistence;
using HCML.Data.ViewModels;
using HCML.Web.Models;
using Microsoft.Extensions.Caching.Memory;
using Serilog;
using ILogger = Serilog.ILogger;

namespace HCML.Web.Providers
{

    public interface ICacheService
    {
        IEnumerable<AssetGrouping> GetMenus();
        IEnumerable<AssetGrouping> SetAssetRegisterMenus();
        HCMLPipeline[] GetPipelineSections();
        HCMLPipeline[] SetPipelineSections();
        IEnumerable<AreaDto> GetAreas();
        IEnumerable<AreaDto> SetAreas();

    }
    public sealed class CacheService : ICacheService
    {
        private readonly AimsDb Context;
        private readonly ILogger _logger;
        private readonly PipelineRepository _pipelineRepository;
        private readonly AreaRepository _areaRepository;
        private readonly MemoryCacheEntryOptions options = new MemoryCacheEntryOptions()
        {
            SlidingExpiration = TimeSpan.FromDays(1)
        };

        private readonly IMemoryCache cache;
        private readonly IEquipmentRepository _equipmentRepository;

        public CacheService(AimsDb context, PipelineRepository pipelineRepository,
             AreaRepository areaRepository,
             IEquipmentRepository equipmentRepository,
            IMemoryCache diCache)
        {
            cache = diCache;
            Context = context;
            _logger = Log.ForContext<CacheService>();
            _pipelineRepository = pipelineRepository;
            _areaRepository = areaRepository;
            _equipmentRepository = equipmentRepository;
        }

        public IEnumerable<AreaDto> GetAreas()
        {
            var m = cache.Get<IEnumerable<AreaDto>>(CacheConstants.Areas);
            return m is null ? SetAreas() : m;

        }
        public IEnumerable<AreaDto> SetAreas()
        {
          var d = _areaRepository.Get().Select(d => new AreaDto{ AreaId=d.ID, Name=d.Name }).ToArray();
            return cache.Set(CacheConstants.Areas, d, options);
        }

        public IEnumerable<AssetGrouping> GetMenus()
        {

            var m = cache.Get<List<AssetGrouping>>(CacheConstants.AssetRegisterMenus);
            return m is null ? SetAssetRegisterMenus() : m;

        }

        public HCMLPipeline[] GetPipelineSections()
        {
            var m = cache.Get<HCMLPipeline[]>(CacheConstants.PipelineSections);
            return m is null ? SetPipelineSections() : m;

        }

       

        public IEnumerable<AssetGrouping> SetAssetRegisterMenus()
        {
            _logger.Information("---- Fill Asset Register Menu Cache ----");
            //var data = (from e in Context.Equipments
            //            group e by new { Floc = e.FuncLoc.Substring(8, 2), Platform = e.FuncLoc.Substring(11, 3), e.MainWorkCenter } into grouped
            //            select new { FuncLoc = grouped.Key.Floc, grouped.Key.Platform, WkCenter = grouped.Key.MainWorkCenter }
            //    ).ToList();

            //var res = new List<AssetGrouping>();
            //foreach (var i in data.Select(d => d.FuncLoc).Distinct())
            //{
            //    var field = new AssetGrouping(i, i);
            //    var platforms = data.Where(d => d.FuncLoc == i).Select(d => d.Platform).Distinct().ToList();
            //    foreach (var pl in platforms)
            //    {

            //        var items = data.Where(da => da.FuncLoc == i && da.Platform == pl).Select(d => new WkCenterGroup(d.WkCenter, d.WkCenter)).ToList();
            //        var newpl = new Platformgroup(pl, pl, items);
            //        field.SubGroup.Add(newpl);
            //    }
            //    res.Add(field);
            //}

            var res = _equipmentRepository.GetMenus();
            return cache.Set(CacheConstants.AssetRegisterMenus, res, options); ;
        }

        public HCMLPipeline[] SetPipelineSections()
        {
           var d = _pipelineRepository.Get()
                .Select(d => new HCMLPipeline(d.PipelineName, d.PipelineId)).ToArray();
            return cache.Set(CacheConstants.PipelineSections, d, options);
        }
    }

    public sealed class CacheConstants
    {
        public const string AssetRegisterMenus = "AssetRegisterMenus";
        public const string PipelineSections = "PipelineSections";
        public const string Areas = "Areas";


    }


}
