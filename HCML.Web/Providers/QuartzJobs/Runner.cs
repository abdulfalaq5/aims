using Aims.Application.Repositories;
using AutoMapper;
using HCML.Structure.ViewModels;
using HCML.Web.Hubs;
using Quartz;
using Serilog;
using ILogger = Microsoft.Extensions.Logging.ILogger;

namespace HCML.Web.Providers.QuartzJobs
{
    public class RunDummyJob : IJob
    {
        private ILogger _logger;

        public RunDummyJob(ILogger<RunDummyJob> logger)
        {
            _logger= logger;
        }
        public Task Execute(IJobExecutionContext context)
        {
            _logger.LogInformation("Console writeline ini jobs.");
            return Task.CompletedTask;
        }
    }
    public class Runner : IJob
    {
        private IUnitOfWork _unitofwork;
        private IMapper _mapper;
        private readonly IServiceProvider _provider;
        private ILogger _logger;
        private NotificationHub _notification;

        public Runner(IServiceProvider provider, ILogger<Runner> logger)
        {
            _provider = provider;

            _logger = logger;
        }

        public async Task RunCalcAsync(Dictionary<int, string> platformids, int methodologyId, AssesmentRunViewModel run)
        {
            try
            {

                using (var scope = _provider.CreateScope())
                {
                    // Resolve the Scoped service
                    _mapper = scope.ServiceProvider.GetRequiredService<IMapper>();
                    _notification = scope.ServiceProvider.GetRequiredService<NotificationHub>();
                    _unitofwork = scope.ServiceProvider.GetRequiredService<IUnitOfWork>();


                    //var methodology = _unitofwork.PlatformMethodologyRepository.GetById(methodologyId);
                    //PlatformViewModel[] platforms = _unitofwork.PlatformRepository.GetPlatforms(platformids);

                    string[] platformNames = platformids.Select(d => d.Value).ToArray();

                    _logger.LogInformation($"Begin run Platform Calculator {string.Join(',', platformNames)}.");

                    //PlatformCalculator platformCalculator;
                    //foreach (var item in platforms)
                    //{
                    //     platformCalculator = new PlatformCalculator(item, methodology);

                    //    var res = platformCalculator.Result;
                    //    res.Title = run.Title;
                    //    res.CreatedBy =run.CreatedBy;
                    //    res.CreatedOn = DateTime.Now;
                    //    res.Year=run.Year;
                    //    run.AssesmentDatas.Add(res);
                    //}
                    run.PlatformMethodologyID = methodologyId;
                    _unitofwork.AssesmentRunRepository.RunCalculator(run, platformids.Select(d => d.Key).ToArray());
                    string msg = $"Successfully run Platform Calculator.";
                    string msgwithLink = $"Successfully run <a href='/RiskCalculator/PostProcessing'>Platform Calculator</a>.";
                    await _notification.SendSuccess("Platform Rbi Calculator", msg);
                    _logger.LogInformation(msg);
                }
            }
            catch (Exception ex)
            {
                await _notification.SendError("Platform Rbi Calculator", ex.ToString());
                _logger.LogError(ex, "Error : ");
                throw;
            }

        }



        public async Task Execute(IJobExecutionContext context)
        {
            JobDataMap dataMap = context.MergedJobDataMap;

            var platformids = (Dictionary<int, string>)dataMap.Get("platformids");
            var run = (AssesmentRunViewModel)dataMap.Get("run");
            int methodid = dataMap.GetInt("methodologyId");
            await RunCalcAsync(platformids, methodid, run);
        }


    }
}