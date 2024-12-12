using HCML.Structure.Impacts;
using HCML.Structure.Models;
using HCML.Structure.ViewModels;
using System.Collections.Generic;
using System.Linq;

namespace HCML.Structure.Criteria
{
    public class PlatformCharacteristicCriteria
    {

        public PlatformCharacteristicCriteria(AssesmentDataViewModel assesmentData, 
            IEnumerable<AssesmentDataDetail> details,
            decimal lowestSf,
            PlatformViewModel platform,

            //IUnitOfWork unitOfWork, 
            LofCategory lOfCategory
            
            )
        {
            // this.assesmentData = assesmentData;
            //var platform = unitOfWork.PlatformRepository.GetById(assesmentData.PlatformId);

            //var details = unitOfWork.AssesmentDataDetailRepository.Get(d => d.AssesmentDataID == assesmentData.AssesmentDataID &&
             //LofCriteria.CriteriaPlatformCharacteristic.Contains(d.Criteria)).ToList();

            var vintage = details.FirstOrDefault(d => d.Criteria == LofCriteria.PlatformVintage);
            string category = "";
            lOfCategory.DesignYearScores.TryGetValue(decimal.ToInt32(vintage.Score), out category);
            PlatformVintage = new PlatformVintage(platform.YearBuild, category, vintage.Criteria, vintage.Score, vintage.Weight ?? 0);

            var typeofplatform = details.FirstOrDefault(d => d.Criteria == LofCriteria.TypeofPlatform);
            TypeOfPlatform = new TypeOfPlatform(platform.PlatformFunction, typeofplatform.Criteria, typeofplatform.Score, typeofplatform.Weight ?? 0);

            var numoflegs = details.FirstOrDefault(d => d.Criteria == LofCriteria.NumberOfLegs);
            lOfCategory.LegsScores.TryGetValue(decimal.ToInt32(numoflegs.Score), out category);
            NumberOfLegs = new NumberOfLegs(platform.NoOfLegs, category, numoflegs.Criteria, numoflegs.Score, numoflegs.Weight ?? 0);

            var pileCapacities = details.FirstOrDefault(d => d.Criteria == LofCriteria.PileCapacity);
            lOfCategory.PileCapacityScores.TryGetValue(decimal.ToInt32(pileCapacities.Score), out category);
           // var lowestSf = unitOfWork.PileCapacityAnalysisRepository.LowestSf(platform.PlatformId);
            PileCapacity = new PileCapacity(lowestSf, category, pileCapacities.Criteria, pileCapacities.Score, pileCapacities.Weight ?? 0);

            var bracingCombs = details.FirstOrDefault(d => d.Criteria == LofCriteria.BracingCombination);
            lOfCategory.BracingCombinationScores.TryGetValue(decimal.ToInt32(bracingCombs.Score), out category);
            BracingCombination = new BracingCombination(platform.BracingCombination, bracingCombs.Criteria, bracingCombs.Score, bracingCombs.Weight ?? 0);

            var groutedPiles = details.FirstOrDefault(d => d.Criteria == LofCriteria.GroutedPiles);
            lOfCategory.GroutedPileScores.TryGetValue(decimal.ToInt32(groutedPiles.Score), out category);
            GroutedPile = new GroutedPile(platform.GroutedPiles, platform.YearBuild, category, groutedPiles.Criteria, groutedPiles.Score, groutedPiles.Weight ?? 0);


            //var alldata = unitOfWork.AssesmentDataDetailRepository.Get(d => d.AssesmentDataID == assesmentData.AssesmentDataID).ToList();
            var dataChar = details.Where(d => LofCriteria.CriteriaPlatformCharacteristic.Contains(d.Criteria)).Select(d => new { CScore = (d.Score * d.Weight ?? 0) }).ToList();
            TotalScore = dataChar.Sum(d => d.CScore);

        }

        // private AssesmentData assesmentData;
        public TypeOfPlatform TypeOfPlatform { get; set; }
        public PlatformVintage PlatformVintage { get; set; }
        public PileCapacity PileCapacity { get; set; }
        public NumberOfLegs NumberOfLegs { get; set; }


        public decimal TotalScore { get; private set; }
        public BracingCombination BracingCombination { get; set; }
        public GroutedPile GroutedPile { get; set; }
    }
}