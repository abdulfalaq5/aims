using Aims.Application.Repositories;
using AutoMapper;
using HCML.Mechanical.Models;
using HCML.Structure.Criteria;
using HCML.Structure.Impacts;
using HCML.Structure.Models;
using HCML.Structure.ViewModels;
using Serilog;
using System;
using System.Collections.Generic;
using System.Linq;

namespace Aims.Application.Services
{
    public interface IRbiCalculator<TCalculatorResult> where TCalculatorResult : class
    {
        
    }

    public class RiskCalculator
    {
        private IUnitOfWork _UnitOfWork;
        private CofCategory _cof = null!;
        private LofCategory _lof = null!;
        private PlatformViewModel _platform = null!;

        public IMapper Mapper { get; private set; } = null!;

        private readonly ILogger _logger = null!;

        public RiskCalculator(IUnitOfWork unitofwork, IMapper mapper)
        {
            _UnitOfWork = unitofwork;
            Mapper = mapper;
        }

        public static RiskCalculator GetInstance(PlatformViewModel platform, IUnitOfWork unitOfWork, IMapper mapper)
        {

            var impacts = new BaseImpacts(platform);
            var cof = new CofCategory(platform, impacts.People, impacts.Environmental, impacts.Production, impacts.BusinessReputation);
            //, unitOfWork.ConsequenceOfFailure);
            var lof = new LofCategory();
            var matrix = new RiskMatrix();


            //Instance = new RiskCalculator(unitOfWork, cof, lof, matrix);
            return new RiskCalculator(unitOfWork, cof, lof, matrix, platform, mapper);

        }
        private RiskCalculator(IUnitOfWork repository, CofCategory cOf, LofCategory lOf, RiskMatrix m, PlatformViewModel platform, IMapper mapper)
        {
            _UnitOfWork = repository;
            Cof = cOf;
            Lof = lOf;
            Matrix = m;
            _platform = platform;
            Mapper = mapper;
            _logger = Log.ForContext<RiskCalculator>();

        }

        public CofCategory Cof { private get => _cof; set => _cof = value; }
        public LofCategory Lof { private get => _lof; set => _lof = value; }
        public RiskMatrix Matrix { get => _matrix; set => _matrix = value; }

        private RiskMatrix _matrix = null!;

        public RBIAssesmentScore? CalcCofScore(AssesmentDataViewModel data, string? minimalCofScore, int methodologyId)
        {

            //var alldata = _UnitOfWork.AssesmentDataDetailRepository.Get(d => d.AssesmentDataID == data.AssesmentDataID).ToList();

            //var dataConsequence = alldata.Where(d => CofCriteria.CriteriaConsequence.Contains(d.Criteria) && d.Score >= 0).Select(d => d.ScoreLetter).ToList();
            //string res = dataConsequence.Min();

            string minCofScore = minimalCofScore ?? "";// _UnitOfWork.AssesmentDataDetailRepository.GetMinimalCofScore(data.AssesmentDataID);

            var cats = _UnitOfWork.AssesmentScoreRepository.Get(d => d.PlatformMethodologyID == methodologyId
           && d.AssesmentType == RBIAssesmentType.COF && d.BinLetter == minCofScore).FirstOrDefault();

            return cats;
        }

        public RBIAssesmentScore? CalcLofScore(AssesmentDataViewModel data, AssesmentRunViewModel? run)
        {
            if (run == null)
                run = _UnitOfWork.AssesmentRunRepository.GetOne(data.AssesmentRunID);
            
            if (run == null)
            {
                return null; // Cannot calculate without run
            }

            //if(data.PlatformMethodologyID==0)
            var alldata = _UnitOfWork.AssessmentDataDetailRepository.Get(d => d.AssesmentDataID == data.AssesmentDataID).ToList();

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
            var cats = _UnitOfWork.AssesmentScoreRepository.Get(d => d.PlatformMethodologyID == run.PlatformMethodologyID
            && d.AssesmentType == RBIAssesmentType.LOF && total >= d.Lower && total <= d.Upper).FirstOrDefault();
            return cats;
        }
        //public AssesmentRunViewModel InsertRun(AssesmentDataViewModel data)
        //{
        //    var run = new AssesmentRun
        //    {
        //        Title = data.Title,
        //        OilPrice = data.OilPrice ?? 0,
        //        GasPrice = data.GasPrice ?? 0,
        //        PlatformMethodologyID = data.PlatformMethodology,
        //        FabricationCost = data.FabricationCost ?? 0,
        //        CreatedBy = data.CreatedBy,
        //        CreatedOn = DateTime.Now,
        //        Status = "In Progress"
        //    };
        //    _UnitOfWork.AssesmentRunRepository.Insert(run);
        //    int res = _UnitOfWork.Save();
        //    var vm = new AssesmentRunViewModel();
        //    if (res > 0)
        //        return Mapper.Map(run, vm);
        //    return null;
        //}
        public int RunCalculator(AssesmentDataViewModel data, AssesmentRunViewModel run)
        {
            try
            {
                int res = 0;
                var platform = Cof.CalculateImpacts(data, run);
                _UnitOfWork.PlatformRepository.EditCof(platform);


                data.AssesmentRunID = run.ID;

                var lastInsp = _UnitOfWork.InspectionDataRepository.LastInspection(platform.PlatformId);
                var methodology = _UnitOfWork.PlatformMethodologyRepository.GetById(run.PlatformMethodologyID);

                if (lastInsp == null)
                    return res;

                var scoreWeights = _UnitOfWork.PlatformScoreWeight.Get(d => d.PlatformMethodologyID == methodology.PlatformMethodologyID).ToList();

                CalcLofData(scoreWeights, data, platform, lastInsp);
                CalcCofData(scoreWeights, data);

               _UnitOfWork.AssesmentDataRepository.Add(data);

                res = _UnitOfWork.Save();
                string mincofscore = _UnitOfWork.AssessmentDataDetailRepository.GetMinimalCofScore(data.AssesmentDataID);
                var lofScore = CalcLofScore(data, run);
                var cofSCore = CalcCofScore(data, mincofscore, methodology.PlatformMethodologyID);

                if (lofScore != null && cofSCore != null)
                {
                    var riskLevel = Matrix.GetMatrix(lofScore.Bin, cofSCore.BinLetter);
                    var interval = Matrix.GetInterval(lofScore.Bin, cofSCore.BinLetter);

                    data.LofCategory = lofScore.Description;
                    data.CofCategory = cofSCore.Description;
                    data.LastInspectionYear = lastInsp.InspectionYear;
                    data.LastInspectionLevel = lastInsp.InspectionLevel;
                    data.CofBin = cofSCore.BinLetter;
                    data.LofBin = lofScore.Bin;

                    data.L1 = true;
                    data.L2 = true;
                    data.RiskLevel = riskLevel.Value;
                    data.InspectionInterval = interval.Value;
                    AssesmentDataInspectionDetailDto[] inspectionDetails = new AssesmentDataInspectionDetailDto[int.Parse(interval.Value)];
                    for (int i = 1; i <= int.Parse(interval.Value); i++)
                    {
                        var inspdetail = new AssesmentDataInspectionDetailDto {
                            AssesmentDataID = data.AssesmentDataID,
                            Year = lastInsp.InspectionYear + i, Inspected = false, InspectionLevel = "L1" };
                        if (i == int.Parse(interval.Value))
                            inspdetail.InspectionLevel = "L1,L2";

                        inspectionDetails[i - 1] = inspdetail;
                    }
                    data.IsActive = true;
                    data.AssesmentDataInspectionDetails = inspectionDetails;
                    res = _UnitOfWork.AssesmentDataRepository.Update(data);
                    res = _UnitOfWork.AssesmentDataInspectionDetailRepository.Add(inspectionDetails);
                }

                return res;
            }
            catch (Exception ex)
            {
                _logger.Error("Error :", ex);
                throw;
            }
        }
        public ConsequenceCriteria GetConsequenceCriteria(AssesmentDataViewModel data)
        {
            if (data == null)
            {
                throw new ArgumentNullException(nameof(data));
            }
            
            Platform? platform = _UnitOfWork.PlatformRepository.GetById(data.PlatformId);
            if (platform == null)
            {
                throw new InvalidOperationException($"Platform with ID {data.PlatformId} not found.");
            }
            
            List<AssesmentDataDetail> details = _UnitOfWork.AssessmentDataDetailRepository.Get(d => d.AssesmentDataID == data.AssesmentDataID &&
                                                             d.AssesmentType == RBIAssesmentType.COF).ToList();

            if (data.AssesmentRun == null || data.AssesmentRun.PlatformMethodologyID <= 0)
            {
                throw new InvalidOperationException($"AssesmentRun or PlatformMethodologyID is missing for AssesmentDataID {data.AssesmentDataID}");
            }

            var assesmentscores = _UnitOfWork.AssesmentScoreRepository.Get(d => d.PlatformMethodologyID == data.AssesmentRun.PlatformMethodologyID).ToList();
            var m = new ConsequenceCriteria(platform, details, Cof, assesmentscores);
            return m;
        }
        public LoadingSusceptibilityCriteria GetLoadingSusceptibilityCriteria(AssesmentDataViewModel data)
        {
            if (data == null)
            {
                throw new ArgumentNullException(nameof(data));
            }
            
            var lastInsp = _UnitOfWork.InspectionDataRepository.LastInspection(data.PlatformId);
            if (lastInsp == null)
            {
                // Return default instance if no inspection data
                return new LoadingSusceptibilityCriteria(
                    null, null, 0, 
                    Tuple.Create(0M, 0M), 
                    new FatiqueLifeAnalysis { ActualYears = 0, TargetYears = 0 }, 
                    new List<AssesmentDataDetail>(), 
                    new InspectionData { InspectionDataID = 0, InspectionYear = DateTime.Now.Year, InspectionLevel = "L1" }, 
                    Lof);
            }

            FatiqueLifeAnalysis? minFatiqueLife = _UnitOfWork.FatiqueLifeAnalysisRepository.MinFatiqueLife(data.PlatformId);
            if (minFatiqueLife == null)
            {
                minFatiqueLife = new FatiqueLifeAnalysis { ActualYears = 0, TargetYears = 0 };
            }

            var maxSeismic = _UnitOfWork.SeismicDataRepository.MaxSeismicData(data.PlatformId);
            var waveInDecks = _UnitOfWork.WaveInDeckRepository.GetWaveInDecks(data.PlatformId);
            WaveInDeckDto? waveInDeck = waveInDecks.FirstOrDefault(d => d.Description == WaveRecordDescriptions.AirGap);
            AirGapData? airgapData = null;
            if (waveInDeck != null)
            {
                airgapData = _UnitOfWork.WaveInDeckRepository.GetAirGapData(waveInDeck);
            }
            IEnumerable<AssesmentDataDetail> assesmentDetails = _UnitOfWork.AssessmentDataDetailRepository.Get(d => d.AssesmentDataID == data.AssesmentDataID &&
               LofCriteria.CriteriaLoadSusceptibility.Contains(d.Criteria)).ToList();
            Tuple<decimal, decimal> platformWeightChange = _UnitOfWork.PlatformWeightChangeRepository.CalculateWeightChange(data.PlatformId);

            var m = new LoadingSusceptibilityCriteria(waveInDeck, airgapData, maxSeismic, platformWeightChange, minFatiqueLife, assesmentDetails,
                 lastInsp, Lof);
            return m;
        }

        public PlatformPresentConditionCriteria GetPresentCondition(AssesmentDataViewModel data, PlatformCharacteristicCriteria characteristicCriteria)
        {
            var lastInsp = _UnitOfWork.InspectionDataRepository.LastInspection(data.PlatformId);
            
            // Null check for lastInsp - return null or handle gracefully
            if (lastInsp == null)
            {
                // If no inspection data, we can't calculate present condition
                // Return a default instance with zero values
                return new PlatformPresentConditionCriteria(
                    data, 
                    new InspectionData 
                    { 
                        InspectionDataID = 0, 
                        InspectionYear = DateTime.Now.Year, 
                        InspectionLevel = "L1",
                        NumOfFloodedMembers = 0,
                        NumOfMechanicalDamage = 0
                    },
                    _platform, 
                    Lof, 
                    0, 
                    new List<MarineGrowthDataMeasurement>(), 
                    0, 
                    0, 
                    new List<AssesmentDataDetail>(), 
                    characteristicCriteria);
            }
            
            decimal maxScourSurveyDepth = _UnitOfWork.InspectionDataScourSurveyRepository.MaxScourDepth(lastInsp.InspectionDataID);
            var marineGrowthRatio = _UnitOfWork.InspectionDataMarineGrowthRepository.Ratios(lastInsp.InspectionDataID) ?? new List<MarineGrowthDataMeasurement>();
            var lowestInspectionWallThicknessRatio = _UnitOfWork.InspectionDataWallThicknesRepository.MinRatioMeasurement(lastInsp.InspectionDataID);
            var avgAnodeSurveyDepletion = _UnitOfWork.InspectionAnodeSurveyRepository.AverageDepletion(lastInsp.InspectionDataID);

            var details = _UnitOfWork.AssessmentDataDetailRepository.Get(d => d.AssesmentDataID == data.AssesmentDataID &&
             LofCriteria.CriteriaPlatformPresentCondition.Contains(d.Criteria)).ToList() ?? new List<AssesmentDataDetail>();

            var m = new PlatformPresentConditionCriteria(data, lastInsp, _platform, Lof, maxScourSurveyDepth, marineGrowthRatio, lowestInspectionWallThicknessRatio
                , avgAnodeSurveyDepletion, details, characteristicCriteria);
            return m;
        }

        public PlatformCharacteristicCriteria GetCharacteristic(AssesmentDataViewModel data)
        {

            var details = _UnitOfWork.AssessmentDataDetailRepository.Get(d => d.AssesmentDataID == data.AssesmentDataID &&
             LofCriteria.CriteriaPlatformCharacteristic.Contains(d.Criteria)).ToList();
            var lowestSf = _UnitOfWork.PileCapacityAnalysisRepository.LowestSf(data.PlatformId);

            var m = new PlatformCharacteristicCriteria(data, details, lowestSf, _platform, Lof);

            return m;

        }
        private void CalcLofData(List<PlatformScoreWeight> scoreWeights, AssesmentDataViewModel data, PlatformViewModel platform, InspectionData lastInsp)
        {
            // var aDetails = new List<AssesmentDataDetail>();
            decimal lowestSf = _UnitOfWork.PileCapacityAnalysisRepository.LowestSf(platform.PlatformId);
            var avgAnode = _UnitOfWork.InspectionAnodeSurveyRepository.AverageDepletion(lastInsp.InspectionDataID);
            var maxDepth = _UnitOfWork.InspectionDataScourSurveyRepository.MaxScourDepth(lastInsp.InspectionDataID);
            var ratios = _UnitOfWork.InspectionDataMarineGrowthRepository.Ratios(lastInsp.InspectionDataID);
            var seismic = _UnitOfWork.SeismicDataRepository.MaxSeismicData(platform.PlatformId);
            var minWallThickness = _UnitOfWork.InspectionDataWallThicknesRepository.MinRatioMeasurement(lastInsp.InspectionDataID);
            var minFatiqueLife = _UnitOfWork.FatiqueLifeAnalysisRepository.MinFatiqueLife(platform.PlatformId);
            var weightChange = _UnitOfWork.PlatformWeightChangeRepository.CalculateWeightChange(platform.PlatformId);

            var waveInDecks = _UnitOfWork.WaveInDeckRepository.GetWaveInDecks(platform.PlatformId);
            var waveInDeck = waveInDecks.FirstOrDefault(d => d.Description == WaveRecordDescriptions.AirGap);
            AirGapData? airGapData = null;
            if (waveInDeck != null)
            {
                airGapData = _UnitOfWork.WaveInDeckRepository.GetAirGapData(waveInDeck);
            }

            foreach (var item in scoreWeights.Where(d => d.CategoryType == RBIAssesmentType.LOF))
            {
                var details = new AssesmentDataDetailDto();
                details.AssesmentDataID = data.AssesmentDataID;
                if (item.Category == LofCriteria.PlatformVintage)
                {
                    details.Criteria = LofCriteria.PlatformVintage;
                    details.Score = Lof.ScorePlatformVintage(platform.YearBuild);
                }
                else if (item.Category == LofCriteria.TypeofPlatform)
                {
                    details.Criteria = LofCriteria.TypeofPlatform;
                    details.Score = Lof.ScoreTypeOfPlatform(platform.PlatformFunction);
                }
                else if (item.Category == LofCriteria.NumberOfLegs)
                {
                    details.Criteria = LofCriteria.NumberOfLegs;
                    details.Score = Lof.ScoreNumberOfLeg(platform.NoOfLegs);
                }
                else if (item.Category == LofCriteria.BracingCombination)
                {
                    details.Criteria = LofCriteria.BracingCombination;
                    details.Score = Lof.ScoreBracingCombination(platform.BracingCombination);
                }
                else if (item.Category == LofCriteria.PileCapacity)
                {
                    details.Criteria = LofCriteria.PileCapacity;
                    details.Score = Lof.ScorePileCapacity(lowestSf);
                }
                else if (item.Category == LofCriteria.GroutedPiles)
                {
                    details.Criteria = LofCriteria.GroutedPiles;
                    details.Score = Lof.ScoreGroutedPiles(platform.GroutedPiles, platform.YearBuild);
                }
                else if (item.Category == LofCriteria.InspectionHistory)
                {
                    details.Criteria = LofCriteria.InspectionHistory;
                    details.Score = Lof.ScoreInspectionHistory(data.Year, lastInsp.InspectionYear, lastInsp.InspectionLevel);
                }
                else if (item.Category == LofCriteria.MechanicalDamage)
                {
                    details.Criteria = LofCriteria.MechanicalDamage;
                    details.Score = Lof.ScoreMechanicalDamage(lastInsp.NumOfMechanicalDamage, platform.BracingCombination);
                }
                else if (item.Category == LofCriteria.Corrosion)
                {
                    details.Criteria = LofCriteria.Corrosion;
                    var avgCp = lastInsp.AverageCathodicProtection;// _UnitOfWork.InspectionCathodicProtectionRepository.AverageCathodicProtection(lastInsp.InspectionDataID);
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
                    details.Score = Lof.ScoreScour(maxDepth, platform.ScourDepth);
                }
                else if (item.Category == LofCriteria.FloodedMembers)
                {
                    details.Criteria = LofCriteria.FloodedMembers;
                    details.Score = Lof.ScoreFloodedMembers(lastInsp.NumOfFloodedMembers, platform.BracingCombination);
                }
                else if (item.Category == LofCriteria.Fatigue)
                {
                    details.Criteria = LofCriteria.Fatigue;
                    details.Score = Lof.ScoreFatique(minFatiqueLife.ActualYears, minFatiqueLife.TargetYears, lastInsp.Crack);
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

            // return aDetails;
        }
        private void CalcCofData(List<PlatformScoreWeight> scoreWeights, AssesmentDataViewModel data)
        {
            // var aDetails = new List<AssesmentDataDetail>();
            foreach (var item in scoreWeights.Where(d => d.CategoryType == RBIAssesmentType.COF))
            {

                var details = new AssesmentDataDetailDto();
                details.AssesmentDataID = data.AssesmentDataID;

                // if (item.Category == CofCriteria.Health)
                // {
                //     details.Criteria = CofCriteria.Health;
                //     details.Score = Cof.ScoreHealth();
                //     data.HealthScore = details.Score;
                // }
                // else

                if (item.Category == CofCriteria.People)
                {
                    details.Criteria = CofCriteria.People;
                    details.ScoreLetter = Cof.ScorePeople();
                    data.PeopleScore = details.ScoreLetter;
                }
                else if (item.Category == CofCriteria.Environmental)
                {
                    details.Criteria = CofCriteria.Environmental;
                    details.ScoreLetter = Cof.ScoreEnvironmental();
                    data.EnvironmentalScore = details.ScoreLetter;
                }
                else if (item.Category == CofCriteria.Asset)
                {

                    // var asse = new[] { Cof.ScoreProduction(), Cof.ScoreFacility(run.FabricationCost) };
                    // data.ProductionScore = Cof.ScoreProduction();
                    // data.FacilityScore = Cof.ScoreFacility(run.FabricationCost);
                    var r = Cof.ScoreProduction();
                    details.ScoreLetter = r;
                    details.Criteria = CofCriteria.Asset;
                    data.AssetProductionScore = details.ScoreLetter;

                }
                else if (item.Category == CofCriteria.BusinessReputation)
                {
                    details.Criteria = CofCriteria.BusinessReputation;
                    details.ScoreLetter = Cof.ScoreBusinessReputation();
                    data.BusinessReputationScore = details.ScoreLetter;
                }

                details.AssesmentType = RBIAssesmentType.COF;
                data.AssesmentDataDetails.Add(details);
                // aDetails.Add(details);
            }
            // return aDetails;
        }
        public IEnumerable<RiskGrouping> GetRiskGroupings(int runid = 0, string? field = null)
        {
            var run = _UnitOfWork.AssesmentRunRepository.LastAssesmentRun();
            IEnumerable<Tuple<int, int>> data;
            if (field == null && runid == 0)
                data = _UnitOfWork.AssesmentDataRepository.LastAssesmentOnPlatforms(run.ID);
            else if (runid != 0 && field != null)
                data = _UnitOfWork.AssesmentDataRepository.LastAssesmentOnPlatforms(runid, field);
            else if (runid != 0 && field == null)
                data = _UnitOfWork.AssesmentDataRepository.LastAssesmentOnPlatforms(runid);
            else if (runid == 0)
                data = _UnitOfWork.AssesmentDataRepository.LastAssesmentOnPlatforms(run.ID, field??string.Empty);
            else
                data = _UnitOfWork.AssesmentDataRepository.LastAssesmentOnPlatforms();

            var result = GetMatrixData(data);
            return result;
        }

        public IEnumerable<RiskGrouping> LatestRiskGroupings(string? field)
        {
            IEnumerable<Tuple<int, int>> data;

            if (field == null)
                data = _UnitOfWork.AssesmentDataRepository.LatestAssesmentOnAllPlatforms();
            else
                data = _UnitOfWork.AssesmentDataRepository.LatestAssesmentOnAllPlatforms(field);

            var result = GetMatrixData(data);
            return result;
        }

        private IEnumerable<RiskGrouping> GetMatrixData(IEnumerable<Tuple<int, int>> data)
        {

            int[] assesments = data.Select(a => a.Item1).ToArray(); //new int[data.Count];
            int[] platformids = data.Select(a => a.Item2).ToArray(); //new int[data.Count];
            // for (int i = 0; i < data.Count; i++)
            // {
            //     assesments[i] = data[i].Item1;
            //     platformids[i] = data[i].Item2;

            // }
            //List<Tuple<int, int>> grouping = new List<Tuple<int, int>>();
            List<RiskData> grouping = new List<RiskData>();
            Dictionary<int, string> platforms = new Dictionary<int, string>(platformids.Length);

            var pl = _UnitOfWork.PlatformRepository.Get(de => platformids.Contains(de.PlatformId)).Select(da => new { da.PlatformId, da.Name }).ToArray();
            platforms = pl.ToDictionary(di => di.PlatformId, di => di.Name);

            var assesmentDatas = _UnitOfWork.AssesmentDataRepository.GetAll(assesments).ToList();
            foreach (var item in assesmentDatas)
            {
                var calcLofScore = CalcLofScore(item, null);
                var calcCofScore = CalcCofScore(item, null, item.AssesmentRun?.PlatformMethodologyID ?? 0);
                //grouping.Add(Tuple.Create((lof == null ? 0 : lof.Bin), (lof == null ? 0 : cof.Bin)));
                string? name;
                if (!platforms.TryGetValue(item.PlatformId, out name))
                    name = "";

                grouping.Add(new RiskData { Cof = (calcCofScore == null ? "I" : calcCofScore.BinLetter), Lof = (calcLofScore == null ? 0 : calcLofScore.Bin), PlatformName = name ?? "" });
                //Tuple.Create((lof == null ? 0 : lof.Bin), (lof == null ? 0 : cof.Bin)));

            }

            var d = (from g in grouping
                     group g by new { g.Lof, g.Cof } into bg
                     select new RiskGrouping { Lof = bg.Key.Lof, Cof = bg.Key.Cof, TotalPl = bg.Count(), PlatformNames = string.Join(",", bg.Select(da => da.PlatformName)) }
                     ).ToList();
            return d;
        }


    }

}
