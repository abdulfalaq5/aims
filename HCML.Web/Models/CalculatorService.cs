using st=HCML.Structure.Models;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

namespace HCML.Web.Models
{
    public class CalculatorService : IHostedService
    {
        public IServiceProvider Services { get; }

        private readonly ILogger _logger;
        private  List<st.Platform> _platform;
        private  st.AssesmentData model;
        private  AssesmentDataDto data;

        public CalculatorService(IServiceProvider services,
            ILogger<CalculatorService> logger, List<st.Platform> platforms, st.AssesmentData _model, AssesmentDataDto _data)
        {
            Services = services;
            _logger = logger;
            _platform = platforms;
            model = _model;
            data = _data;
        }
        public Task StartAsync(CancellationToken cancellationToken)
        {
            //throw new NotImplementedException();
            _logger.LogInformation("Starting calculator...");
            DoWork();
            return Task.CompletedTask;
        }
        private void DoWork()
        {

            _logger.LogInformation(
                "Calculator is working.");

            using (var scope = Services.CreateScope())
            {
                var scopedProcessingService =
                    scope.ServiceProvider
                        .GetRequiredService<IScopedProcessingService>();

                scopedProcessingService.DoWork(_platform, model,data);
            }
        }

        public Task StopAsync(CancellationToken cancellationToken)
        {
            //throw new NotImplementedException();
            return Task.CompletedTask;
        }
    }
    internal interface IScopedProcessingService
    {
        void DoWork( List<st.Platform> platforms, st.AssesmentData _model, AssesmentDataDto _data);
        //void 
    }

    //internal class ScopedCalcService : IScopedProcessingService
    //{
    //    private  UnitOfWork _unitofwork;
    //    private  List<Platform> _platform;
    //    private  AssesmentData model;
    //    private  AssesmentDataDto data;
    //    public ScopedCalcService(UnitOfWork unitOfWork)
    //    {
    //        _unitofwork = unitOfWork;

    //    }
    //    public void DoWork( List<Platform> platforms, AssesmentData _model, AssesmentDataDto _data)
    //    {
    //        _platform = platforms;
    //        model = _model;
    //        data = _data;

    //        var cal = new RiskCalculator(_unitofwork);
    //        var matrix = new RiskMatrix();
    //        //var model = new AssesmentData();
    //        cal.Matrix = matrix;
    //        //_mapper.Map(data, model);

    //        var methodology = _unitofwork.PlatformMethodologyRepository.GetByID(data.PlatformMethodology);
    //        //model.PlatformMethodologyID = data.PlatformMethodology;

    //        //var title = $"RBA/{methodology.MethodologyName}/{model.Year}/{string.Format("{0:yyyyMMMdd HH:mm:ss}", DateTime.Now)}";
    //        //model.Title = title;
    //        //model.CreatedBy = User.Identity.Name;
    //        //model.CreatedOn = DateTime.Now;
    //        //List<Platform> pl = new List<Platform>();
    //        //pl = _unitofwork.PlatformRepository.Get(d => data.Platforms.Contains(d.PlatformId)).ToList();
    //        //if (data.Platforms.Contains(0))
    //        //{
    //        //    var platforms = EligiblePlatforms().Select(d => d.PlatformId).ToArray();
    //        //    pl = _unitofwork.PlatformRepository.Get(d => platforms.Contains(d.PlatformId)).ToList();
    //        //    //pl = EligiblePlatforms().ToList();
    //        //}
    //        var run = new AssesmentRun { Title = data.Title, OilPrice = data.OilPrice, GasPrice = data.GasPrice, PlatformMethodologyID = data.PlatformMethodology, FabricationCost = data.FabricationCost };
    //        cal.InsertRun(run);
    //        foreach (var platform in _platform)
    //        {
    //            var impacts = new Impacts(platform);
    //            var cof = new COFCategory(platform, impacts.SafetyImpacts, impacts.Health, impacts.Environmental, impacts.Production, impacts.Facitility, impacts.BusinessReputation, _unitofwork.ConsequenceOfFailure);

    //            //var cof = new COFCategory(platform, new SafetyImpacts(platform.NumOfWorkforceAffected, platform.NumOfPublicAffected), new HealthImpacts(), new EnvironmentalImpacts(),
    //            //new ProductionLossImpacts(), new FacilityLossImpacts(), new BusinessReputationImpacts());
    //            var lof = new LOFCategory(platform);
    //            cal.Lof = lof;
    //            cal.Cof = cof;
    //            model.PlatformId = platform.PlatformId;
    //            cal.RunCalculator(model, run);

    //            //model = new AssesmentData();
    //            cal.Matrix = matrix;
    //            //_mapper.Map(data, model);
    //            //model.PlatformMethodologyID = data.PlatformMethodology;

    //            //model.Title =title;
    //            //model.CreatedBy = User.Identity.Name;
    //            model.CreatedOn = DateTime.Now;

    //        }
    //    }
    //}
}