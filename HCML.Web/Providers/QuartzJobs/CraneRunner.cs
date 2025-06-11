using Aims.Application.Repositories;
using AutoMapper;
using HCML.Web.Hubs;
using Quartz;
using Serilog;
using ILogger = Serilog.ILogger;

namespace HCML.Web.Providers.QuartzJobs
{
    public class CraneRunner : IJob
    {
        public async Task Execute(IJobExecutionContext context)
        {
            JobDataMap dataMap = context.MergedJobDataMap;

            int methodid = dataMap.GetInt("methodologyId");
            string createdBy = dataMap.GetString("createdBy");
            await CalculateCraneAsync(methodid, createdBy);
        }

        private readonly IServiceProvider _provider;
        private IUnitOfWork _unitofwork;
        private IMapper _mapper;
        private ILogger _logger;
        private NotificationHub _notification;

        public CraneRunner(IServiceProvider provider)
        {
            _provider = provider;
            _logger = Log.ForContext<CraneRunner>();

        }

        /// <summary>
        /// Run Crane RBI Calculator.
        /// </summary>
        /// <param name="craneMethodologyId">Methodology ID to use for calculation.</param>
        /// <param name="createdBy">Name of the user who runs the calculator.</param>
        public async Task CalculateCraneAsync(int craneMethodologyId, string createdBy)
        {
            using (var scope = _provider.CreateScope())
            {
                _mapper = scope.ServiceProvider.GetRequiredService<IMapper>();
                _notification = scope.ServiceProvider.GetRequiredService<NotificationHub>();
                _unitofwork = scope.ServiceProvider.GetRequiredService<IUnitOfWork>();


                var cranes = _unitofwork.CraneRepository.GetAll();

                int res = _unitofwork.CraneRbiRunRepository.RunCalculator(cranes, craneMethodologyId, createdBy);
                string msg = $"Successfully run Crane Calculator.";
                if (res > 0)
                {
                    _logger.Information(msg);
                    await _notification.SendSuccess("Crane Rbi Calculator", msg);

                }
                else
                {
                    msg = $"Failed to run Crane Calculator.";
                    _logger.Error(msg);
                    await _notification.SendError("Crane Rbi Calculator", msg);

                }
            }
        }
    }
}