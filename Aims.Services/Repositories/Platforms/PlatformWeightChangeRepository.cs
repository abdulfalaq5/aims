using AutoMapper;
using HCML.Data.Models;
using HCML.Structure.Models;
using HCML.Structure.ViewModels;
using System;
using System.Collections.Generic;
using System.Linq;
using Aims.DataPersistence;

namespace Aims.Application.Repositories.Platforms
{
    public class PlatformWeightChangeRepository : GenericRepository<PlatformWeightChange>
    {
        public PlatformWeightChangeRepository(AimsDb dbcontext, IMapper mapper) : base(dbcontext, mapper)
        {
        }

        public IEnumerable<PlatformWeightChangeDto> GetByPlatformId(int[] platformIds)
        {
            var data = (from p in Context.Platform_WeightChanges
                        where platformIds.Contains(p.PlatformId)
                        select p).ToList();
            var viewmodel = new List<PlatformWeightChangeDto>();
            Mapper.Map(data, viewmodel);

            return viewmodel;
        }

        /// <summary>
        /// Calculate platform weight changes.
        /// Tuple, item1 is total additional weight, item2 is percentage change by total platform weight.
        /// </summary>
        /// <param name="platformId">ID of the platform.</param>
        /// <returns>Tuple, item1 is total additional weight, item2 is percentage change by total platform weight.</returns>
        public Tuple<decimal, decimal> CalculateWeightChange(int platformId)
        {
            var additionalWeight= (from p in Context.Platform_WeightChanges
                        where p.PlatformId == platformId
                        select new { p.Weight }).Sum(d => d.Weight);
            var platform= Context.Platforms.Find(platformId);
            
            // Null check for platform
            if (platform == null)
            {
                return Tuple.Create(0M, 0M);
            }
            
            var totalweight = platform.SubStructreWeight+platform.EquipmentWeight+ platform.PileWeight+platform.TopsideWeight;
            var data = Tuple.Create(additionalWeight, totalweight ==0 ? 0: (additionalWeight/ totalweight));
            return data;
        }
    }
}