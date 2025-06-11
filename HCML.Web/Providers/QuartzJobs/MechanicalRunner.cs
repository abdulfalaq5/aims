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
    private ILogger  _logger;
    private readonly IMechanicalStaticRepository _mechanicalStaticRepository;

    public MechanicalRunner( IMechanicalStaticRepository mechanicalStaticRepository )
    {
        _logger = Log.ForContext<MechanicalRunner>();
        _mechanicalStaticRepository=mechanicalStaticRepository;
    }
    public Task Execute(IJobExecutionContext context)
    {

        JobDataMap dataMap = context.MergedJobDataMap;

        var componentIds = (int[])dataMap.Get("componentIds");

        IEnumerable<MechanicalComponentViewModel> mechanicalData = new List<MechanicalComponentViewModel>();
        if (componentIds.Contains(0))
        {
            _logger.Debug($"Run Mechanical components risk analysis on All components.");
            mechanicalData = _mechanicalStaticRepository.Get().ToList();
        }
        else
        {
            _logger.Debug($"Run Mechanical components risk analysis on {string.Join(',',componentIds)}.");
            mechanicalData = _mechanicalStaticRepository.Get(componentIds.ToArray()).ToList();
        }

        var fluidHmb = _mechanicalStaticRepository.GetFluidHmbData().ToList();
        foreach (var mechanicalStatic in mechanicalData.ToList())
        {
           var fluid = fluidHmb.FirstOrDefault(d => d.StreamNo == mechanicalStatic.HMB);
           if (fluid != null)
           {
               var hcFluidPropertyData = HcFluidPropertiesTable.Properties.FirstOrDefault(d => d.Component == fluid.RepFluid);
               mechanicalStatic.HcFluidProperty = hcFluidPropertyData;
               mechanicalStatic.FluidHmbData = fluid;
           }
           mechanicalStatic.RiskResult = new MechanicalStaticCalculator(mechanicalStatic, _logger).GetResult();

        }
        int res= _mechanicalStaticRepository.Update(mechanicalData.ToArray());
        _logger.Debug($"{res} components risk result updated.");
        return Task.CompletedTask;
    }
}