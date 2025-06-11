using HCML.Structure.Models;
using HCML.Structure.ViewModels;
using System.Collections.Generic;
using System.Linq;

namespace Aims.Application.Repositories.Platforms
{
    public class WaveInDeckRepository
    {
        private WaterDepthRepository _wDepth;
        private PlatformRepository _platform;
        private GenericRepository<DesignWaveRecord> _wave;

        public WaveInDeckRepository(WaterDepthRepository waterDepth, PlatformRepository platform, GenericRepository<DesignWaveRecord> wave)
        {
            _wDepth = waterDepth;
            _platform = platform;
            _wave = wave;

        }
        public IEnumerable<WaveInDeckDto> GetWaveInDecks(int platformId)
        {
            var pl = _platform.GetById(platformId);
            var data = new List<WaveInDeckDto>();
            data.Add(new WaveInDeckDto
            {
                Description = WaterDepthDescription.LowestElevation,
                Year1 = pl.LowestDeckElevation,
                Year10 = pl.LowestDeckElevation,
                Year100 = pl.LowestDeckElevation,
                Year1000 = pl.LowestDeckElevation,
                PlatformId = platformId
            });
            var wave = _wave.Get(d => d.PlatformId == platformId && d.Description == WaveRecordDescriptions.HMax).FirstOrDefault();
            if (wave != null)
            {
                data.Add(new WaveInDeckDto
                {
                    Description = WaveRecordDescriptions.HMax,
                    Year1 = (wave.Year5 == 0 ? 0 : wave.Year5 * 0.57M),
                    Year10 = (wave.Year10 == 0 ? 0 : wave.Year10 * 0.57M),
                    Year100 = (wave.Year100 == 0 ? 0 : wave.Year100 * 0.57M),
                    Year1000 = (wave.Year1000 == 0 ? 0 : wave.Year1000 * 0.57M),
                    PlatformId = platformId
                });
            }
            var waterdepth = _wDepth.Get(d => d.PlatformId == platformId && d.Description == WaterDepthDescription.StormSurge).FirstOrDefault();
            if (waterdepth != null)
            {
                data.Add(new WaveInDeckDto
                {
                    Description = WaterDepthDescription.StormSurge,
                    Year1 = waterdepth.Year5,
                    Year10 = waterdepth.Year10,
                    Year100 = waterdepth.Year100,
                    Year1000 = waterdepth.Year1000,
                    PlatformId = platformId
                });
            }
            waterdepth = _wDepth.Get(d => d.PlatformId == platformId && d.Description == WaterDepthDescription.HAT).FirstOrDefault();
            if (waterdepth != null)
            {
                data.Add(new WaveInDeckDto
                {
                    Description = WaterDepthDescription.HAT,
                    Year1 = waterdepth.Year5,
                    Year10 = waterdepth.Year10,
                    Year100 = waterdepth.Year100,
                    Year1000 = waterdepth.Year1000,
                    PlatformId = platformId
                });
            }
            var airgap = CalculateAirGap(data);
            if(airgap!=null)
                data.Add(airgap);
            return data;
        }

        public WaveInDeckDto CalculateAirGap(IEnumerable<WaveInDeckDto> waveInDecks)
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
            {    if (wd.Year10.Value > 5)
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


    }
}