using System.Collections.Generic;
using System.Linq;
using HCML.Structure.Criteria;
using HCML.Structure.Impacts;
using HCML.Structure.Models;
using HCML.Structure.ViewModels;

namespace HCML.Structure.Calculators
{
    public class PlatformLofCalculation : IPlatformCalculation
    {
        private readonly PlatformViewModel _Platform;
        private readonly InspectionDataViewModel _ActiveInspection;
        private readonly PlatformMethodology _Methodology;
        private readonly LofCategory Lof;
        public PlatformLofCalculation(PlatformMethodology methodology,
           PlatformViewModel platform,
           InspectionDataViewModel activeInspection
         )
        {
            _Platform = platform;
            _ActiveInspection = activeInspection;
            _Methodology = methodology;
            Lof = new LofCategory();
        }

        public AssesmentDataViewModel Result(AssesmentDataViewModel data)
        {
            //if (run == null)
            //    run = _UnitOfWork.AssesmentRunRepository.GetById(data.AssesmentRunID);

            //if(data.PlatformMethodologyID==0)
            data = CalcLofData(_Methodology.PlatformScoreWeights, data);
            var alldata = data.AssesmentDataDetails.ToList();

            var dataChar = alldata.Where(d => LofCriteria.CriteriaPlatformCharacteristic.Contains(d.Criteria)).Select(d => new { CScore = (d.Score * d.Weight ?? 0) }).ToList();
            decimal characteristic = dataChar.Sum(d => d.CScore);
            data.DesignScore = characteristic;


            var dataConditon = alldata.Where(d => LofCriteria.CriteriaPlatformPresentCondition.Contains(d.Criteria)).Select(d => new { CScore = (d.Score * d.Weight ?? 0) }).ToList();
            decimal condition = dataConditon.Sum(d => d.CScore);
            data.ConditionScore = condition;

            var dataLoadingSusceptibility = alldata.Where(d => LofCriteria.CriteriaLoadSusceptibility.Contains(d.Criteria)).Select(d => new { CScore = (d.Score * d.Weight ?? 0) }).ToList();
            decimal loadSusceptibility = dataLoadingSusceptibility.Sum(d => d.CScore);
            data.LoadingScore = loadSusceptibility;

            var total = characteristic + condition + loadSusceptibility;

            //var total  = alldata.Where(d=> d.AssesmentType== RBIAssesmentType.LOF).Select(d=> new { Score = d.Score * d.Weight}).Sum(d=>d.Score );
            var cats =
                _Methodology.RBIAssesmentScores.Where(d => d.AssesmentType == RBIAssesmentType.LOF && total >= d.Lower && total <= d.Upper).FirstOrDefault();

            //_UnitOfWork.AssesmentScoreRepository.Get(d => d.PlatformMethodologyID == run.PlatformMethodologyID
            //&& d.AssesmentType == RBIAssesmentType.LOF && total >= d.Lower && total <= d.Upper).FirstOrDefault();
            data.LofBin = cats.Bin;
            data.LofCategory = cats.Description;
            return data;
        }

        private AssesmentDataViewModel CalcLofData(IEnumerable<PlatformScoreWeight> scoreWeights, AssesmentDataViewModel data)
        {
            // var aDetails = new List<AssesmentDataDetail>();
            decimal lowestSf = _Platform.LowestSf;// _UnitOfWork.PileCapacityAnalysisRepository.LowestSf(platform.PlatformId);
            var avgAnode = _ActiveInspection.AnodeSurveyAvgDepletion;// _UnitOfWork.InspectionAnodeSurveyRepository.AverageDepletion(lastInsp.InspectionDataID);
            var maxDepth = _ActiveInspection.MaxsScourDepth;// _UnitOfWork.InspectionDataScourSurveyRepository.MaxScourDepth(lastInsp.InspectionDataID);
            var ratios = _ActiveInspection.MarineGrowthRatios;// _UnitOfWork.InspectionDataMarineGrowthRepository.Ratios(lastInsp.InspectionDataID);
            var seismic = _Platform.MaxSeismicData;// _UnitOfWork.SeismicDataRepository.MaxSeismicData(platform.PlatformId);
            var minWallThickness = _ActiveInspection.WallThicknessMinRatioMeasurement;// _UnitOfWork.InspectionDataWallThicknesRepository.MinRatioMeasurement(lastInsp.InspectionDataID);
            var minFatiqueLife = _Platform.MinFatiqueLife;// _UnitOfWork.FatiqueLifeAnalysisRepository.MinFatiqueLife(platform.PlatformId);
            var weightChange = _Platform.CalculateWeightChange;// _UnitOfWork.PlatformWeightChangeRepository.CalculateWeightChange(platform.PlatformId);

            var waveInDecks = _Platform.GetWaveInDecks;// _UnitOfWork.WaveInDeckRepository.GetWaveInDecks(platform.PlatformId);
            var waveInDeck = waveInDecks.FirstOrDefault(d => d.Description == WaveRecordDescriptions.AirGap);
            var airGapData = _Platform.GetAirGapData(waveInDeck);// _UnitOfWork.WaveInDeckRepository.GetAirGapData(waveInDeck);

            foreach (var item in scoreWeights.Where(d => d.CategoryType == RBIAssesmentType.LOF))
            {
                var details = new AssesmentDataDetailDto();
                details.AssesmentDataID = data.AssesmentDataID;
                if (item.Category == LofCriteria.PlatformVintage)
                {
                    details.Criteria = LofCriteria.PlatformVintage;
                    details.Score = Lof.ScorePlatformVintage(_Platform.YearBuild);
                }
                else if (item.Category == LofCriteria.TypeofPlatform)
                {
                    details.Criteria = LofCriteria.TypeofPlatform;
                    details.Score = Lof.ScoreTypeOfPlatform(_Platform.PlatformFunction);
                }
                else if (item.Category == LofCriteria.NumberOfLegs)
                {
                    details.Criteria = LofCriteria.NumberOfLegs;
                    details.Score = Lof.ScoreNumberOfLeg(_Platform.NoOfLegs);
                }
                else if (item.Category == LofCriteria.BracingCombination)
                {
                    details.Criteria = LofCriteria.BracingCombination;
                    details.Score = Lof.ScoreBracingCombination(_Platform.BracingCombination);
                }
                else if (item.Category == LofCriteria.PileCapacity)
                {
                    details.Criteria = LofCriteria.PileCapacity;
                    details.Score = Lof.ScorePileCapacity(lowestSf);
                }
                else if (item.Category == LofCriteria.GroutedPiles)
                {
                    details.Criteria = LofCriteria.GroutedPiles;
                    details.Score = Lof.ScoreGroutedPiles(_Platform.GroutedPiles, _Platform.YearBuild);
                }
                else if (item.Category == LofCriteria.InspectionHistory)
                {
                    details.Criteria = LofCriteria.InspectionHistory;
                    details.Score = Lof.ScoreInspectionHistory(data.Year, _ActiveInspection.InspectionYear, _ActiveInspection.InspectionLevel);
                }
                else if (item.Category == LofCriteria.MechanicalDamage)
                {
                    details.Criteria = LofCriteria.MechanicalDamage;
                    details.Score = Lof.ScoreMechanicalDamage(_ActiveInspection.NumOfMechanicalDamage, _Platform.BracingCombination);
                }
                else if (item.Category == LofCriteria.Corrosion)
                {
                    details.Criteria = LofCriteria.Corrosion;
                    var avgCp = _ActiveInspection.AverageCathodicProtection;// _UnitOfWork.InspectionCathodicProtectionRepository.AverageCathodicProtection(lastInsp.InspectionDataID);
                    details.Score = Lof.ScoreCorrosion(avgCp, avgAnode);
                }
                else if (item.Category == LofCriteria.RemainingWallThickness)
                {
                    details.Criteria = LofCriteria.RemainingWallThickness;
                    details.Score = Lof.ScoreWallThickness(minWallThickness);
                }
                else if (item.Category == LofCriteria.MarineGrowth)
                {
                    details.Criteria = LofCriteria.MarineGrowth;
                    if (ratios != null)
                    {
                        var max = ratios.Max(d => d.RatioActualAllow);
                        details.Score = Lof.ScoreMarineGrowth(max);
                    }
                    else
                    {
                        details.Score = Lof.ScoreMarineGrowth(0);
                    }
                }
                else if (item.Category == LofCriteria.Scour)
                {
                    details.Criteria = LofCriteria.Scour;
                    details.Score = Lof.ScoreScour(maxDepth, _Platform.ScourDepth);
                }
                else if (item.Category == LofCriteria.FloodedMembers)
                {
                    details.Criteria = LofCriteria.FloodedMembers;
                    details.Score = Lof.ScoreFloodedMembers(_ActiveInspection.NumOfFloodedMembers, _Platform.BracingCombination);
                }
                else if (item.Category == LofCriteria.Fatigue)
                {
                    details.Criteria = LofCriteria.Fatigue;
                    details.Score = Lof.ScoreFatique(minFatiqueLife.ActualYears, minFatiqueLife.TargetYears, _ActiveInspection.Crack);
                }
                else if (item.Category == LofCriteria.Seismic)
                {
                    details.Criteria = LofCriteria.Seismic;
                    details.Score = Lof.ScoreSeismic(seismic);
                }
                else if (item.Category == LofCriteria.WaveinDeck)
                {
                    details.Criteria = LofCriteria.WaveinDeck;

                    details.Score = Lof.ScoreWaveinDeck(waveInDecks, airGapData);
                }
                else if (item.Category == LofCriteria.PlatformLoadChanges)
                {
                    details.Criteria = LofCriteria.PlatformLoadChanges;
                    details.Score = Lof.ScorePlatformWeightChange(weightChange);//_UnitOfWork.PlatformWeightChangeRepository, platform.PlatformId);
                }

                var scoreWeight = scoreWeights.FirstOrDefault(d => d.Category == details.Criteria);
                details.Weight = scoreWeight?.CategoryWeight ?? 0;
                details.AssesmentType = RBIAssesmentType.LOF;
                data.AssesmentDataDetails.Add(details);
            }
            return data;
        }


        //public AssesmentDataViewModel Result(AssesmentDataViewModel data)
        //{
        //    throw new System.NotImplementedException();
        //}
    }
}
