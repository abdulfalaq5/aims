using HCML.Structure.Impacts;
using HCML.Structure.Models;
using HCML.Structure.ViewModels;
using System;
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
            // Null check for parameters
            if (assesmentData == null)
                throw new ArgumentNullException(nameof(assesmentData));
            if (details == null)
                throw new ArgumentNullException(nameof(details));
            if (platform == null)
                throw new ArgumentNullException(nameof(platform));
            if (lOfCategory == null)
                throw new ArgumentNullException(nameof(lOfCategory));

            // this.assesmentData = assesmentData;
            //var platform = unitOfWork.PlatformRepository.GetById(assesmentData.PlatformId);

            //var details = unitOfWork.AssesmentDataDetailRepository.Get(d => d.AssesmentDataID == assesmentData.AssesmentDataID &&
             //LofCriteria.CriteriaPlatformCharacteristic.Contains(d.Criteria)).ToList();

            var vintage = details.FirstOrDefault(d => d.Criteria == LofCriteria.PlatformVintage);
            string category = "";
            if (vintage != null)
            {
                lOfCategory.DesignYearScores.TryGetValue(decimal.ToInt32(vintage.Score), out category);
                PlatformVintage = new PlatformVintage(platform.YearBuild, category, vintage.Criteria, vintage.Score, vintage.Weight ?? 0);
            }
            else
            {
                // Default values if vintage is null
                PlatformVintage = new PlatformVintage(platform.YearBuild, "", LofCriteria.PlatformVintage, 0, 0);
            }

            var typeofplatform = details.FirstOrDefault(d => d.Criteria == LofCriteria.TypeofPlatform);
            if (typeofplatform != null)
            {
                TypeOfPlatform = new TypeOfPlatform(platform.PlatformFunction, typeofplatform.Criteria, typeofplatform.Score, typeofplatform.Weight ?? 0);
            }
            else
            {
                // Default values if typeofplatform is null
                TypeOfPlatform = new TypeOfPlatform(platform.PlatformFunction, LofCriteria.TypeofPlatform, 0, 0);
            }

            var numoflegs = details.FirstOrDefault(d => d.Criteria == LofCriteria.NumberOfLegs);
            if (numoflegs != null)
            {
                lOfCategory.LegsScores.TryGetValue(decimal.ToInt32(numoflegs.Score), out category);
                NumberOfLegs = new NumberOfLegs(platform.NoOfLegs, category, numoflegs.Criteria, numoflegs.Score, numoflegs.Weight ?? 0);
            }
            else
            {
                // Default values if numoflegs is null
                NumberOfLegs = new NumberOfLegs(platform.NoOfLegs, "", LofCriteria.NumberOfLegs, 0, 0);
            }

            var pileCapacities = details.FirstOrDefault(d => d.Criteria == LofCriteria.PileCapacity);
            if (pileCapacities != null)
            {
                lOfCategory.PileCapacityScores.TryGetValue(decimal.ToInt32(pileCapacities.Score), out category);
                // var lowestSf = unitOfWork.PileCapacityAnalysisRepository.LowestSf(platform.PlatformId);
                PileCapacity = new PileCapacity(lowestSf, category, pileCapacities.Criteria, pileCapacities.Score, pileCapacities.Weight ?? 0);
            }
            else
            {
                // Default values if pileCapacities is null
                PileCapacity = new PileCapacity(lowestSf, "", LofCriteria.PileCapacity, 0, 0);
            }

            var bracingCombs = details.FirstOrDefault(d => d.Criteria == LofCriteria.BracingCombination);
            if (bracingCombs != null)
            {
                lOfCategory.BracingCombinationScores.TryGetValue(decimal.ToInt32(bracingCombs.Score), out category);
                BracingCombination = new BracingCombination(platform.BracingCombination, bracingCombs.Criteria, bracingCombs.Score, bracingCombs.Weight ?? 0);
            }
            else
            {
                // Default values if bracingCombs is null
                BracingCombination = new BracingCombination(platform.BracingCombination, LofCriteria.BracingCombination, 0, 0);
            }

            var groutedPiles = details.FirstOrDefault(d => d.Criteria == LofCriteria.GroutedPiles);
            if (groutedPiles != null)
            {
                lOfCategory.GroutedPileScores.TryGetValue(decimal.ToInt32(groutedPiles.Score), out category);
                GroutedPile = new GroutedPile(platform.GroutedPiles, platform.YearBuild, category, groutedPiles.Criteria, groutedPiles.Score, groutedPiles.Weight ?? 0);
            }
            else
            {
                // Default values if groutedPiles is null
                GroutedPile = new GroutedPile(platform.GroutedPiles, platform.YearBuild, "", LofCriteria.GroutedPiles, 0, 0);
            }


            //var alldata = unitOfWork.AssesmentDataDetailRepository.Get(d => d.AssesmentDataID == assesmentData.AssesmentDataID).ToList();
            var dataChar = details.Where(d => d != null && LofCriteria.CriteriaPlatformCharacteristic.Contains(d.Criteria) && d.Weight.HasValue)
                .Select(d => new { CScore = (d.Score * d.Weight.Value) }).ToList();
            TotalScore = dataChar.Any() ? dataChar.Sum(d => d.CScore) : 0;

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