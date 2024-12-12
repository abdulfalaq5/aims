using Aims.Application.Repositories.MechanicalStatics;
using Aims.Application.Repositories.Pipelines;
using Aims.Application.Repositories.Platforms;
using Aims.Application.Services.Contracts;
using Aims.Application.ViewModels;
using HCML.Data.ViewModels;

namespace Aims.Application.Repositories;

public interface IWorkpackGenerator
{


    AssesmentDataRepository Platform { get; }
    IMechanicalStaticRepository MechanicalStatic { get; }
    PsvComponentRepository Psv { get; }

    PipelineRbiRunItemRepository Pipeline { get; }

    CraneRbiResultRepository Crane { get; }
    IRCMAssetTaskRepository RcmTasks { get; }
    IManHourRepository ManHour { get; }
    IEnumerable<WorkPackDto> Generate(DateTime startDate, string createdBy);
    IEnumerable<WorkPackDto> Generate(DateTime startDate, string createdBy,string[] types);

    (DateTime, TimeSpan) GetRcmIntervalTimeLine(DateTime start, string intervalReliabilityBased);
}