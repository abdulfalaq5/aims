using System.Collections.Generic;
using Aims.DataPersistence;
using AutoMapper;
using HCML.Data.Models;
using HCML.Structure.Models;

namespace Aims.Application.Repositories.Platforms
{
    public class PlatformMethodologyRepository : GenericRepository<PlatformMethodology>
    {
        public PlatformMethodologyRepository(AimsDb dbcontext, IMapper mapper) : base(dbcontext, mapper)
        {
        }
        public  override PlatformMethodology GetById(object id)
        {
            var data = Context.Platform_Methodologies.Find(id);
            if (data != null)
            {
                Context.Entry(data).Collection(d => d.PlatformScoreWeights).Load();
                Context.Entry(data).Collection(d => d.RBIAssesmentScores).Load();
            }
            return data;

        }
        public void InitScores(PlatformMethodology entity, List<PlatformScoreWeight> platformScoreWeights, List<RBIAssesmentScore> assesmentScores)
        {
            //var list = Scores. RBIAssesmentScore.Scores;
            foreach (var item in assesmentScores)
            {
                item.ID = 0;
                item.PlatformMethodologyID = entity.PlatformMethodologyID;
                Context.Platform_RBIAssesmentScores.Add(item);
            }

            //var platform = PlatformScoreWeight.Scores;
            foreach (var item in platformScoreWeights)
            {
                item.ID = 0;
                item.PlatformMethodologyID = entity.PlatformMethodologyID;
                Context.Platform_ScoreWeights.Add(item);
            }
        }
    }
}