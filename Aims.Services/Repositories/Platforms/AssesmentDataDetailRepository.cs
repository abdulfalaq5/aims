using AutoMapper;
using HCML.Data.Models;
using HCML.Structure.Criteria;
using HCML.Structure.Models;
using System.Linq;
using Aims.DataPersistence;

namespace Aims.Application.Repositories.Platforms
{
    public class AssessmentDataDetailRepository : GenericRepository<AssesmentDataDetail>
    {
        public AssessmentDataDetailRepository(AimsDb dbContext, IMapper mapper) : base(dbContext, mapper)
        {
        }

        public new void Insert(AssesmentDataDetail[] data)
        {
            Context.Platform_RBIAssesmentDetails.AddRange(data);
        }


        public string GetMinimalCofScore(int assesmentdataId)
        {
            var alldata = Get(d => d.AssesmentDataID == assesmentdataId).ToList();

            var dataConsequence = alldata.Where(d => CofCriteria.CriteriaConsequence.Contains(d.Criteria) && d.Score >= 0).Select(d => d.ScoreLetter).ToList();
            string res = dataConsequence.Min();
            return res;
        }

    }
}