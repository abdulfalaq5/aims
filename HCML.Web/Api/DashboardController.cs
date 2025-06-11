using Aims.Application.Repositories;
using AutoMapper;
using HCML.Mechanical.ViewModels;
using HCML.Proto;
using HCML.Utility;
using HCML.Web.Models;
using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;
using System.Linq;
using Aims.Application.Services;
using Aims.Application.ViewModels;
using Serilog;
using ILogger = Serilog.ILogger;

namespace HCML.Web.Api
{
    public class DashboardController : BaseAPIController
    {
        private readonly ILogger _logger;

        public DashboardController(IUnitOfWork ofWork, IMapper mapper) : base(ofWork, mapper)
        {
            _logger = Log.ForContext<DashboardController>();
        }

        /// <summary>
        /// Risk Summary to show in Dashboard for Pipeline, PLatform, MechanicalStatic
        /// </summary>
        /// <returns></returns>
        public IActionResult NewAssetRiskSummary()
        {
            var mechanicalstatic = MechanicalStaticSummary();
            var rcm = RcmSummary();
            return Ok(new { mechanical = mechanicalstatic, rcm = rcm });
        }

        public IActionResult ItpmPlatformYears()
        {
            string[] data = _unitofwork.ItpmAllAsset.AllYears();
            return Ok(data);
        }
        public IActionResult ItpmPlatform(int year)
        {
            var data = _unitofwork.ItpmAllAsset.ItpmAllAsset(DateTimeUtil.StartYear(year), DateTimeUtil.EndYear(year));
            ChartData chart = ChartData.FromIntegrity(data);
            return Ok(chart);
        }

        public IActionResult ItpmSummaryYears()
        {
            string[] data = _unitofwork.ItpmFpso.AllYears();
            return Ok(data);
        }

        public IActionResult ITPMSummary(int year )
        {
            
            var itpm = _unitofwork.ItpmFpso.ItpmFpso(DateTimeUtil.StartYear(year), DateTimeUtil.EndYear(year));
            //ChartData data = ChartData.ITPMSummary();
            ChartData data = ChartData.FromIntegrity(itpm);
            return Ok(data);
        }



        public IActionResult mechanicalassesment(int componentid)
        {
            var data = _unitofwork.MechanicalStaticRepository.GetById(componentid);
            var vm = new MechanicalComponentViewModel();
            _mapper.Map(data, vm);
            vm.RiskResult = new MechanicalStaticCalculator(vm, _logger).GetResult();
            return Ok(new { lof = vm.RiskResult.Pof.ProbabilityRatingRbiDate, cof = vm.RiskResult.Cof.Rating, totalPl = 1 });
        }



        private IEnumerable<SimplifiedRiskSummary> MechanicalStaticSummary()
        {
            //var data = _unitofwork.MechanicalStaticRepository.Get();
            ////IEnumerable<MechanicalComponentViewModel> viewmodel = new List<MechanicalComponentViewModel>();
            ////_mapper.Map(data, viewmodel);
            //var da = data
            //    //.GroupBy(d => new { COF = d.CalculateCof.Rating, POF = d.CalculatePof.ProbabilityRatingRbiDate })
            //    .GroupBy(d=> d.RiskRankingRbiDate)
            //    .Select(d=> new SimplifiedRiskSummary(d.Key.Code, d.Count())
            //    ).ToArray();
            //    //.Select(d => new AssetRisk(d.Key.POF, d.Key.COF, d.Count(),
            //    //    d.Select(d => d.StaticComponentID).ToArray())).ToList();
            //return da;

            var d = _unitofwork.MechanicalStaticRepository.MechanicalStaticSummary();
            return d;
        }

        private IEnumerable<SimplifiedRiskSummary> RcmSummary()
        {
            var vm = _unitofwork.RcmRepository.Get();
            //IEnumerable<RCMAssetViewModel> vm = new List<RCMAssetViewModel>();
            //_mapper.Map(data, vm);
            var da = vm
                .GroupBy(d => new { 
                    Rank=d.RiskCategory
                    }
                //COF = d.cof[0],
                //LOF = d.cof[1],
                )
                .Select(d =>
                    new SimplifiedRiskSummary(new RiskRanking(d.Key.Rank).Code, d.Count())
                ).ToList();
            //.Select(d => new AssetRisk(decimal.Parse(d.Key.LOF), d.Key.COF, d.Count(),
            //    d.Select(d => d.id).ToArray()));
            return da;
        }



        public IActionResult SummaryData()
        {
            var d = ChartData.PlatformDefaultData();
            return Ok(d);
        }

       
    }
}