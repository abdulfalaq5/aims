using Aims.Application.Services;
using Aims.Application.Services.Contracts;
using HCML.Mechanical.Constant;
using HCML.Mechanical.ViewModels;
using Quartz;
using Serilog;
using ILogger = Serilog.ILogger;


namespace HCML.Web.Providers.QuartzJobs;

public class MechanicalRunner : IJob
{
    private ILogger _logger;
    private readonly IMechanicalStaticRepository _mechanicalStaticRepository;

    public MechanicalRunner(IMechanicalStaticRepository mechanicalStaticRepository)
    {
        _logger = Log.ForContext<MechanicalRunner>();
        _mechanicalStaticRepository = mechanicalStaticRepository;
    }

    public Task Execute(IJobExecutionContext context)
    {
        var dataMap = context.MergedJobDataMap;
        var componentIds = dataMap.Get("componentIds") as int[] ?? Array.Empty<int>();

        IEnumerable<MechanicalComponentViewModel> mechanicalData;

        if (componentIds.Contains(0))
        {
            _logger.Debug("Run Mechanical components risk analysis on All components.");
            mechanicalData = _mechanicalStaticRepository.Get().ToList();
        }
        else
        {
            _logger.Debug($"Run Mechanical components risk analysis on {string.Join(',', componentIds)}.");
            mechanicalData = _mechanicalStaticRepository.Get(componentIds).ToList();
        }

        _logger.Debug("Memanggil _mechanicalStaticRepository.Get()");


        _logger.Debug("Jumlah data hasil Get(): {Count}", mechanicalData.Count());



        var fluidHmb = _mechanicalStaticRepository.GetFluidHmbData().ToList();
        foreach (var mechanicalStatic in mechanicalData)
        {
            var fluid = fluidHmb.FirstOrDefault(d => d.StreamNo == mechanicalStatic.HMB);
            if (fluid != null)
            {
                mechanicalStatic.HcFluidProperty = HcFluidPropertiesTable.Properties
                    .FirstOrDefault(d => d.Component == fluid.RepFluid);
                mechanicalStatic.FluidHmbData = fluid;
            }

            mechanicalStatic.RiskResult = new MechanicalStaticCalculator(mechanicalStatic, _logger).GetResult();
            _logger.Debug($"mechanicalStatic: {string.Join(',', mechanicalStatic.RiskResult)}.");
        }

        int res = _mechanicalStaticRepository.Update(mechanicalData.ToArray());
        _logger.Debug($"{res} components risk result updated.");
        return Task.CompletedTask;
    }
}
