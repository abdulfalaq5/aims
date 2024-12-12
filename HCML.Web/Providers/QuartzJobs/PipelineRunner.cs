using Aims.Application.Repositories;
using AutoMapper;
using HCML.Pipeline.ViewModels;
using HCML.Web.Hubs;
using Quartz;
using Serilog;
using ILogger = Serilog.ILogger;

namespace HCML.Web.Providers.QuartzJobs
{
    [DisallowConcurrentExecution]
    public class PipelineRunner : IJob
    {
        public async Task Execute(IJobExecutionContext context)
        {

            JobDataMap dataMap = context.MergedJobDataMap;

            int methodid = dataMap.GetInt("methodologyId");
            string createdBy = dataMap.GetString("createdBy");


            await CalculatePipelineAsync(methodid, createdBy);
        }

        private IUnitOfWork _unitofwork;
        private IMapper _mapper;
        private ILogger _logger;
        private NotificationHub _notification;
        private readonly IServiceProvider _provider;


        public PipelineRunner(IServiceProvider provider)
        {
            _provider = provider;
            _logger = Log.ForContext<PipelineRunner>();

        }
        //public PipelineRunner()
        //{
        //    _logger = Log.ForContext<PipelineRunner>();

        //}
        //public PipelineRunner(IUnitOfWork unitofwork, IMapper mapper, NotificationHub notification)
        //{
        //    _unitofwork = unitofwork;
        //    _mapper = mapper;
        //    _notification = notification;
        //    //_provider = provider;
        //    _logger = Log.ForContext<PipelineRunner>();

        //}



        /// <summary>
        /// Run Pipeline RBI Calculator
        /// </summary>
        /// <param name="methodologyId">Methodology ID to use for calculation.</param>
        /// <param name="createdBy">Name of the user who runs the calculator.</param>
        public async Task CalculatePipelineAsync(int methodologyId, string createdBy)
        {
            try
            {
                // Create a new scope
                using (var scope = _provider.CreateScope())
                {

                    //Resolve the Scoped service
                    _mapper = scope.ServiceProvider.GetRequiredService<IMapper>();
                    _notification = scope.ServiceProvider.GetRequiredService<NotificationHub>();
                    _unitofwork = scope.ServiceProvider.GetRequiredService<IUnitOfWork>();
                    //_unitofwork = new UnitOfWork(aims, _mapper);


                    PipelineRbiRunViewModel data = new PipelineRbiRunViewModel()
                    {
                        PipelineMethodologyId = methodologyId,
                        CreatedBy = createdBy,
                        CreatedOn = DateTime.Now
                    };
                    var p = _unitofwork.PipelineRbiRunRepository.Create(data);
                    string msg = $"Successfully run Pipeline Calculator.";
                    if (p > 0)
                    {
                        _logger.Information(msg);
                        await _notification.SendSuccess("Pipeline Rbi Calculator", msg);

                    }
                    else
                    {
                        msg = $"Failed to run Pipeline Calculator.";
                        _logger.Error(msg);
                        await _notification.SendError("Pipeline Rbi Calculator", msg);

                    }
                }
            }
            catch (Exception ex)
            {
                _logger.Error(ex, "Error : ");
            }
        }
    }
}