using Aims.Application.Repositories;
using HCML.Proto.Base;
using HCML.Web.Models;
using Serilog;
using ILogger = Serilog.ILogger;

namespace HCML.Web.Providers
{
    public sealed class ExportInspectionPlan : IMyRecurringJob
    {
        private readonly IUnitOfWork _unitofwork;
        private ILogger logger;
        public ExportInspectionPlan(IUnitOfWork unitOfWork)
        {
            _unitofwork = unitOfWork;
            logger = Log.ForContext<ExportInspectionPlan>();
        }
        public async Task Run()
        {
            try
            {
                var mechanicals = _unitofwork.MechanicalStaticRepository.InspectionAssessment();
                var dto = mechanicals.Select(da => new ExportInspectionPlanDto(da.Key, da.Value)).ToList();

                var path = Path.Combine(Directory.GetCurrentDirectory(), "Export");
                logger.Information($"Exporting mechanicalstatic into {path}.");
                if (!Directory.Exists(path))
                    Directory.CreateDirectory(path);
                string filePath = Path.Combine(path, $"mechanicalstatic-{DateTime.Now.ToString("yyyy-MMMM-dd-mm")}.csv");
                if (!dto.Any())
                    return;
                 await ExportData.Run(dto, filePath);
                logger.Information($" Exported Mechanical : {dto.Count} rows into file : {filePath}");
            }
            catch (Exception ex)
            {
                logger.Error(ex, "Error : ");
            }
        }
    }

}
