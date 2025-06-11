using Aims.Application.Repositories;
using HCML.Proto.Base;
using Serilog;
using ILogger = Serilog.ILogger;

namespace HCML.Web.Providers
{
    public class IndexingSerarchableJob : IMyRecurringJob
    {
        // private AIMSDb _db;
        private readonly IUnitOfWork _unitofwork;
        // private IViewRenderer _viewRenderer;
        // private ISearchManager _searchManager;
        private ILogger logger;

        //public IndexingSerarchableJob(IViewRenderer viewRenderer, AIMSDb db, UnitOfWork unitOfWork, ISearchManager searchManager, IMapper mapper)
        public IndexingSerarchableJob( IUnitOfWork unitOfWork)
        {
            // _db = db;
            _unitofwork = unitOfWork;
            logger = Log.ForContext<IndexingSerarchableJob>();
            // _viewRenderer = viewRenderer;
            // _searchManager = searchManager;
            // _mapper = mapper;
        }
        public async Task Run()
        {
            logger.Information("Run Indexing platform ");

            //var platform = _unitofwork.PlatformRepository.Get();
            //foreach (var item in platform)
            //{
            //    logger.Information($"Platform :{item.Name}");
            //}
            await Task.Run(()=> {
                logger.Information("Indexing platforms");
                },System.Threading.CancellationToken.None);
            // var dto = new PlatformDto();
            // var searchabl = platform.Select(x => new SearchablePlatform(_mapper.Map(x,dto),_viewRenderer)).ToArray<Searchable>();
            // _searchManager.AddToIndex(searchabl);
        }
    }
}
