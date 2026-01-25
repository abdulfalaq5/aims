using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using HCML.Structure.Impacts;
using HCML.Structure.Models;
using HCML.Structure.ViewModels;

namespace HCML.Structure.Criteria
{
    public class LoadingSusceptibilityCriteria {
        public Fatique Fatique { get; set; }
        public Seismic Seismic { get; set; }
        public WaveInDeckCriteria WaveInDeck { get; set; }
        public PlatformLoadChanges PlatformLoadChanges { get; set; }
        [DataType("decimal(10,3)")]
        public decimal TotalScore { get; private set; }

        // private InspectionData LastInspection;
        // private UnitOfWork _unitofwork;
        // private AssesmentData assesmentData;

        public LoadingSusceptibilityCriteria (
            //IUnitOfWork unitofwork,
            //FatiqueLifeAnalysis fatiqueLifeAnalysis,
            WaveInDeckDto? waveInDeck,
            AirGapData? airgapData,
            decimal maxSeismic,
            Tuple<decimal,decimal> weightIncrease,
            FatiqueLifeAnalysis minFatique,
            IEnumerable<AssesmentDataDetail> assesmentDetails,
//            PlatformViewModel platform, 
//            AssesmentData assesmentData, 
            InspectionData lastInspection, LofCategory lOfCategory) {
            // LastInspection = lastInspection;

            // _unitofwork = unitofwork;
            // this.assesmentData = assesmentData;

            string category = "";
            //var platform = unitofwork.PlatformRepository.GetById (assesmentData.PlatformId);
            // var details = unitofwork.AssesmentDataDetailRepository.Get (d => d.AssesmentDataID == assesmentData.AssesmentDataID &&
            //     LofCriteria.CriteriaLoadSusceptibility.Contains (d.Criteria)).ToList ();
            var details = assesmentDetails;
            var fatique = details.FirstOrDefault (d => d.Criteria == LofCriteria.Fatigue);
            //var minFatique = unitofwork.FatiqueLifeAnalysisRepository.MinFatiqueLife (assesmentData.PlatformId);
            if (fatique != null && minFatique != null && lastInspection != null)
            {
                lOfCategory.FatiqueAnalysisScores.TryGetValue(decimal.ToInt32(fatique.Score), out category);
                Fatique = new Fatique(minFatique.ActualYears, minFatique.TargetYears, lastInspection.Crack ?? "", category,
                    fatique.Criteria, fatique.Score, fatique.Weight ?? 0);
            }

            var seismic = details.FirstOrDefault (d => d.Criteria == LofCriteria.Seismic);
            //decimal maxSeismic = unitofwork.SeismicDataRepository.MaxSeismicData (assesmentData.PlatformId);
            if (seismic != null)
            {
                lOfCategory.SeismicScores.TryGetValue (decimal.ToInt32 (seismic.Score), out category);
                Seismic = new Seismic (maxSeismic, category, seismic.Criteria, seismic.Score, seismic.Weight ?? 0);
            }

            var airgap = details.FirstOrDefault (d => d.Criteria == LofCriteria.WaveinDeck);
            if (airgap != null)
            {
                lOfCategory.WaveinDecScores.TryGetValue (decimal.ToInt32 (airgap.Score), out category);
               
                // var waveindecks = unitofwork.WaveInDeckRepository.GetWaveInDecks (assesmentData.PlatformId);
                // var airgapValue = waveInDecks.FirstOrDefault (d => d.Description == WaveRecordDescriptions.AirGap);
                // var airgapData = unitofwork.WaveInDeckRepository.GetAirGapData (airgapValue);

                WaveInDeck = new WaveInDeckCriteria (waveInDeck, airgapData, category, airgap.Criteria, airgap.Score, airgap.Weight ?? 0);
            }

            var loadChanges = details.FirstOrDefault (d => d.Criteria == LofCriteria.PlatformLoadChanges);
            if (loadChanges != null)
            {
                //var weightIncrease = unitofwork.PlatformWeightChangeRepository.CalculateWeightChange (platform.PlatformId);
                lOfCategory.WeightChangeScores.TryGetValue (decimal.ToInt32 (loadChanges.Score), out category);
                PlatformLoadChanges = new PlatformLoadChanges (weightIncrease.Item2, category, loadChanges.Criteria, loadChanges.Score, loadChanges.Weight ?? 0);
            }

            var dataChar = details.Where (d => LofCriteria.CriteriaLoadSusceptibility.Contains (d.Criteria)).Select (d => new { CScore = (d.Score * d.Weight ?? 0) }).ToList ();
            TotalScore = dataChar.Sum (d => d.CScore);

        }
    }


    public class Fatique : AssesmentDataDetail
    {
        public Fatique(decimal actualFatique, decimal targetLife, string crack, string category, string criteria, decimal score, decimal weight)
        {
            ActualFatique = actualFatique;
            TargetLife = targetLife;
            if (TargetLife == 0)
                TargetLife = 0.00000001M;
            RatioActualTargetLife = ActualFatique / TargetLife;
            Crack = crack;
            Category = category;

            Criteria = criteria;
            Score = score;
            Weight = weight;
        }

        public decimal ActualFatique { get; set; }
        public decimal TargetLife { get; set; }
        public decimal RatioActualTargetLife { get; private set; }
        public string Crack { get; set; }
        public string Category { get; set; }

    }

    public class Seismic : AssesmentDataDetail
    {
        public Seismic(decimal pGa, string category, string criteria, decimal score, decimal weight)
        {
            Pga = pGa;
            Category = category;

            Criteria = criteria;
            Score = score;
            Weight = weight;
        }

        public decimal Pga { get; set; }
        public string Category { get; set; }

    }
    public class PlatformLoadChanges : AssesmentDataDetail
    {
        public PlatformLoadChanges(decimal platformWeightPercentageIncrease, string category, string criteria, decimal score, decimal weight)
        {
            PlatformWeightPercentageIncrease = platformWeightPercentageIncrease;
            Category = category;

            Criteria = criteria;
            Score = score;
            Weight = weight;
        }

        [Display(Name = "Precentage platform weight increase")]
        public decimal PlatformWeightPercentageIncrease { get; set; }
        public string Category { get; set; }

    }

    public class WaveInDeckCriteria : AssesmentDataDetail
    {
        public WaveInDeckCriteria(WaveInDeckDto? airgapValue, AirGapData? airGapData, string category, string criteria, decimal score, decimal weight)
        {
            AirGapValue = airgapValue;
            AirGapData = airGapData;
            Category = category;

            Criteria = criteria;
            Score = score;
            Weight = weight;
        }

        [Display(Name = "Air Gap (ft)")]
        public WaveInDeckDto? AirGapValue { get; set; }

        [Display(Name = "Description")]
        public AirGapData? AirGapData { get; set; }
        public string Category { get; set; }

    }
}