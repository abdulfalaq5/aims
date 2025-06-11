using Aims.Application.Repositories.MechanicalStatics;
using Aims.Application.Repositories.Platforms;
using Aims.Application.Services.Contracts;
using Aims.DataPersistence;
using AutoMapper;
using HCML.Data.Models;
using HCML.Structure.Models;

namespace Aims.Application.Repositories
{
    public partial class UnitOfWork : IUnitOfWork
    {
        private IMapper _mapper;
        private AimsDb _context;
        public UnitOfWork(AimsDb context )
        {
            this._context = context; //context.CreateDbContext();
            //Platform= new PlatformRepository(context, );
            //MechanicalStatic = new MechanicalStaticRepository();

        }
        public UnitOfWork(AimsDb context, IMapper mapper)
        {
            this._context = context;//.CreateDbContext();
            this._mapper = mapper;
        }

        private HcmlDocumentRepository _hcmlDocumentRepository;

        public HcmlDocumentRepository HcmlDocumentRepository
        {
            get
            {
                if(_hcmlDocumentRepository==null)
                    _hcmlDocumentRepository = new HcmlDocumentRepository(_context,_mapper);
                return _hcmlDocumentRepository;
            }
        }

        #region HCML_SAP_tables

        private FunctionalLocRepository _functionalLocation;
        public FunctionalLocRepository FunctionalLocation
        {
            get
            {
                if (_functionalLocation is null)
                    _functionalLocation = new FunctionalLocRepository(_context, _mapper);
                return _functionalLocation;
            }
        }

        private IEquipmentRepository _equipment;
        public IEquipmentRepository Equipment
        {
            get
            {
                if (_equipment is null)
                    _equipment = new EquipmentRepository(_context);
                return _equipment;
            }
        }

        private GenericRepository<SyncOperation> _syncOperation;
        public GenericRepository<SyncOperation> SyncOperation
        {
            get
            {
                if (_syncOperation is null)
                    _syncOperation = new GenericRepository<SyncOperation>(_context, _mapper);
                return _syncOperation;
            }
        }
        private GenericRepository<WorkOrder> _workOrder;
        public GenericRepository<WorkOrder> WorkOrder
        {
            get
            {
                if (_workOrder is null)
                    _workOrder = new GenericRepository<WorkOrder>(_context, _mapper);
                return _workOrder;
            }
        }
        #endregion


        private AreaRepository _areaRepository;
        private GenericRepository<AimsUser> _userRepository;
        private GenericRepository<AimsRole> _roleRepository;
        private PlatformRepository _platformRepository;
        #region cof
        private PlatformDependencyRepository _platformDependencyRepository;
        public PlatformDependencyRepository PlatformDependencyRepository
        {
            get
            {
                if (_platformDependencyRepository == null)
                    _platformDependencyRepository = new PlatformDependencyRepository(_context, _mapper);
                return _platformDependencyRepository;
            }
        }
        private GenericRepository<CurrencyData> _currencyData;
        public GenericRepository<CurrencyData> CurrencyData
        {
            get
            {
                if (_currencyData == null)
                    _currencyData = new GenericRepository<CurrencyData>(_context, _mapper);
                return _currencyData;
            }
        }

        //private ConsequenceOfFailureRepository _consequenceOfFailure;
        //public ConsequenceOfFailureRepository ConsequenceOfFailure
        //{
        //    get
        //    {
        //        if (_consequenceOfFailure == null)
        //            _consequenceOfFailure = new ConsequenceOfFailureRepository(_context);
        //        return _consequenceOfFailure;
        //    }
        //}

        private GenericRepository<PlatformScoreWeight> _platformScore;
        public GenericRepository<PlatformScoreWeight> PlatformScoreWeight
        {
            get
            {
                if (_platformScore == null)
                    _platformScore = new GenericRepository<PlatformScoreWeight>(_context, _mapper);
                return _platformScore;
            }
        }

        #endregion

        #region inspection_data_repositories
        private InspectionDataRepository _inspectionDataRepository;
        public InspectionDataRepository InspectionDataRepository
        {
            get
            {
                if (_inspectionDataRepository == null)
                    _inspectionDataRepository = new InspectionDataRepository(_context, InspectionAnodeSurveyRepository,
                        InspectionDataMarineGrowthRepository, InspectionCathodicProtectionRepository,
                        InspectionDataScourSurveyRepository, InspectionDataWallThicknesRepository , _mapper);
                return _inspectionDataRepository;
            }
        }

        private InspectionDataAnodeSurveyRepository _inspectionAnodeSurveyRepository;
        public InspectionDataAnodeSurveyRepository InspectionAnodeSurveyRepository
        {
            get
            {
                if (_inspectionAnodeSurveyRepository == null)
                    _inspectionAnodeSurveyRepository = new InspectionDataAnodeSurveyRepository(_context, _mapper);
                return _inspectionAnodeSurveyRepository;
            }
        }

        private InspectionCathodicProtectionRepository _inspectionCathodicProtectionRepository;
        public InspectionCathodicProtectionRepository InspectionCathodicProtectionRepository
        {
            get
            {
                if (_inspectionCathodicProtectionRepository == null)
                    _inspectionCathodicProtectionRepository = new InspectionCathodicProtectionRepository(_context, _mapper);
                return _inspectionCathodicProtectionRepository;
            }
        }
        private InspectionDataMarineGrowthRepository _inspectionDataMarineGrowthRepository;
        public InspectionDataMarineGrowthRepository InspectionDataMarineGrowthRepository
        {
            get
            {
                if (_inspectionDataMarineGrowthRepository == null)
                    _inspectionDataMarineGrowthRepository = new InspectionDataMarineGrowthRepository(_context, _mapper);
                return _inspectionDataMarineGrowthRepository;
            }
        }
        private InspectionDataScourSurveyRepository _inspectionDataScourSurveyRepository;
        public InspectionDataScourSurveyRepository InspectionDataScourSurveyRepository
        {
            get
            {
                if (_inspectionDataScourSurveyRepository == null)
                    _inspectionDataScourSurveyRepository = new InspectionDataScourSurveyRepository(_context, _mapper);
                return _inspectionDataScourSurveyRepository;
            }
        }
        private InspectionDataWallThicknesRepository _inspectionDataWallThicknesRepository;
        public InspectionDataWallThicknesRepository InspectionDataWallThicknesRepository
        {
            get
            {
                if (_inspectionDataWallThicknesRepository == null)
                    _inspectionDataWallThicknesRepository = new InspectionDataWallThicknesRepository(_context, _mapper);
                return _inspectionDataWallThicknesRepository;
            }
        }

        #endregion
        #region assesment_repositories
        private AssessmentDataDetailRepository _assesmentDataDetailRepository;
        public AssessmentDataDetailRepository AssessmentDataDetailRepository
        {
            get
            {
                if (_assesmentDataDetailRepository == null)
                {
                    _assesmentDataDetailRepository = new AssessmentDataDetailRepository(_context, _mapper);
                }
                return _assesmentDataDetailRepository;
            }
        }
        private AssesmentRunRepository _assesmentRunRepository;
        public AssesmentRunRepository AssesmentRunRepository
        {
            get
            {
                if (_assesmentRunRepository == null)
                    _assesmentRunRepository = new AssesmentRunRepository(_context,_mapper, AssesmentDataRepository, PlatformRepository, PlatformMethodologyRepository);
                return _assesmentRunRepository;
            }
        }
        private AssesmentDataInspectionDetailRepository _assesmentDataInspectionDetailRepository;
        public AssesmentDataInspectionDetailRepository AssesmentDataInspectionDetailRepository
        {
            get
            {
                if (_assesmentDataInspectionDetailRepository == null)
                {
                    _assesmentDataInspectionDetailRepository = new AssesmentDataInspectionDetailRepository(_context, _mapper);
                }
                return _assesmentDataInspectionDetailRepository;
            }
        }
        private AssesmentDataRepository _assesmentDataRepository;
        public AssesmentDataRepository AssesmentDataRepository
        {
            get
            {
                if (_assesmentDataRepository == null)
                {
                    _assesmentDataRepository = new AssesmentDataRepository(_context, _mapper);
                }
                return _assesmentDataRepository;
            }
        }

        private AssesmentScoreRepository _assesmentScoreRepository;
        public AssesmentScoreRepository AssesmentScoreRepository
        {
            get
            {
                if (_assesmentScoreRepository == null)
                    _assesmentScoreRepository = new AssesmentScoreRepository(_context, _mapper);

                return _assesmentScoreRepository;
            }
        }
        #endregion

        #region structureAnalysis

        private PileCapacityAnalysisRepository _pileCapacityAnalysisRepository;
        public PileCapacityAnalysisRepository PileCapacityAnalysisRepository
        {
            get
            {
                if (_pileCapacityAnalysisRepository == null)
                    _pileCapacityAnalysisRepository = new PileCapacityAnalysisRepository(_context, _mapper);
                return _pileCapacityAnalysisRepository;
            }
        }

        private FatiqueLifeAnalysisRepository _fatiqueLifeAnalysisRepository;
        public FatiqueLifeAnalysisRepository FatiqueLifeAnalysisRepository
        {
            get
            {
                if (_fatiqueLifeAnalysisRepository == null)
                    _fatiqueLifeAnalysisRepository = new FatiqueLifeAnalysisRepository(_context, _mapper);
                return _fatiqueLifeAnalysisRepository;
            }
        }


        private PlatformWeightChangeRepository _platformWeightChangeRepository;
        public PlatformWeightChangeRepository PlatformWeightChangeRepository
        {
            get
            {
                if (_platformWeightChangeRepository == null)
                    _platformWeightChangeRepository = new PlatformWeightChangeRepository(_context, _mapper);
                return _platformWeightChangeRepository;
            }
        }
        private WaveInDeckRepository _waveInDeckRepository;
        public WaveInDeckRepository WaveInDeckRepository
        {
            get
            {
                if (_waveInDeckRepository == null)
                    _waveInDeckRepository = new WaveInDeckRepository(WaterDepthRepository, PlatformRepository, WaveRecordRepository);
                return _waveInDeckRepository;
            }
        }
        #endregion
        #region design_data_repositories


        private GenericRepository<PileCapacityData> _pileCapacityRepository;
        public GenericRepository<PileCapacityData> PileCapacityRepository
        {
            get
            {
                if (_pileCapacityRepository == null)
                    _pileCapacityRepository = new GenericRepository<PileCapacityData>(_context, _mapper);
                return _pileCapacityRepository;
            }
        }
        private SeismicDataRepository _seismicDataRepository;
        public SeismicDataRepository SeismicDataRepository
        {
            get
            {

                if (_seismicDataRepository == null)
                    _seismicDataRepository = new SeismicDataRepository(_context, _mapper);
                return _seismicDataRepository;
            }
        }


        private WaveRecordRepository _waveRecordRepository;

        public WaveRecordRepository WaveRecordRepository
        {
            get
            {
                if (_waveRecordRepository == null)
                    _waveRecordRepository = new WaveRecordRepository(_context, _mapper);
                return _waveRecordRepository;
            }
        }


        private GenericRepository<CorrosionAllowanceData> _corrosionAllowanceRepository;

        public GenericRepository<CorrosionAllowanceData> CorrosionAllowanceRepository
        {
            get
            {
                if (_corrosionAllowanceRepository == null)
                    _corrosionAllowanceRepository = new GenericRepository<CorrosionAllowanceData>(_context, _mapper);
                return _corrosionAllowanceRepository;
            }
        }
        private MarineGrowthDataRepository _marineGrowthRepository;

        public MarineGrowthDataRepository MarineGrowthRepository
        {
            get
            {
                if (_marineGrowthRepository == null)
                    _marineGrowthRepository = new MarineGrowthDataRepository(_context, _mapper);
                return _marineGrowthRepository;
            }
        }
        private WaterDepthRepository _waterDepthRepository;

        public WaterDepthRepository WaterDepthRepository
        {
            get
            {
                if (_waterDepthRepository == null)
                    _waterDepthRepository = new WaterDepthRepository(_context, _mapper);
                return _waterDepthRepository;
            }
        }
        #endregion

        #region platform_and_area_repositories

        public PlatformRepository PlatformRepository
        {
            get
            {
                if (_platformRepository == null)
                    _platformRepository = new PlatformRepository(_context, WaterDepthRepository,_mapper, WaveRecordRepository,
                        Equipment, InspectionDataRepository, SeismicDataRepository, MarineGrowthRepository, PileCapacityAnalysisRepository,
                        FatiqueLifeAnalysisRepository, PlatformWeightChangeRepository);
                return _platformRepository;
            }
        }
        public AreaRepository AreaRepository
        {
            get
            {
                if (_areaRepository == null)
                    _areaRepository = new AreaRepository(_context, _mapper);
                return _areaRepository;
            }
        }


        private ReportFileRepository _reportFileRepository;
        public ReportFileRepository ReportFileRepository
        {
            get
            {
                if (_reportFileRepository == null)
                {
                    _reportFileRepository = new ReportFileRepository(_context, _mapper);
                }
                return _reportFileRepository;
            }
        }
        private IAnomalyRegisterRepository _anomalyRegisterRepository;
        public IAnomalyRegisterRepository AnomalyRegisterRepository
        {
            get
            {
                if (_anomalyRegisterRepository == null)
                {
                    _anomalyRegisterRepository = new AnomalyRegisterRepository(_context, _mapper);
                }
                return _anomalyRegisterRepository;
            }
        }

        #endregion

        #region administration_repositories
        private PlatformMethodologyRepository _methodRepository;
        public PlatformMethodologyRepository PlatformMethodologyRepository
        {
            get
            {
                if (_methodRepository == null)
                    _methodRepository = new PlatformMethodologyRepository(_context, _mapper);
                return _methodRepository;
            }
        }
        private UserRepository _userMod;
        public UserRepository UserMod
        {
            get
            {
                if (_userMod == null)
                    _userMod = new UserRepository(_context);
                return _userMod;

            }
        }
        private GenericRepository<AimsUserRole> _userRoleRepository;
        public GenericRepository<AimsUserRole> UserRoleRepository
        {
            get
            {
                if (_userRoleRepository == null)
                    _userRoleRepository = new GenericRepository<AimsUserRole>(_context, _mapper);
                return _userRoleRepository;
            }
        }
        public GenericRepository<AimsUser> UserRepository
        {
            get
            {

                if (this._userRepository == null)
                    this._userRepository = new GenericRepository<AimsUser>(_context, _mapper);
                return _userRepository;
            }
        }

        public GenericRepository<AimsRole> RoleRepository
        {
            get
            {

                if (this._roleRepository == null)
                    this._roleRepository = new GenericRepository<AimsRole>(_context, _mapper);
                return _roleRepository;
            }
        }

        public string CurrentUser
        {
            get
            {
                if (_currentUser == null) return "";
                return _currentUser;
            }
            set => _currentUser = value;
        }


        private string _currentUser;


        private UserManualRepository _userManualRepository;
        public UserManualRepository UserManualRepository
        {
            get
            {
                if (_userManualRepository == null)
                    _userManualRepository = new UserManualRepository(_context, _mapper);
                return _userManualRepository;
            }
        }

        private IRcmRepository _rcmRepository;
        public IRcmRepository RcmRepository
        {
            get
            {

                if (_rcmRepository == null)
                    _rcmRepository = new RcmRepository(_context);
                return _rcmRepository;
            }
        }

        private RcmMaintenanceTaskListRepository _rcmTaskListRepository;

        public RcmMaintenanceTaskListRepository RcmMaintenanceTaskListRepository
        {
            get
            {
                if (_rcmTaskListRepository == null)
                    _rcmTaskListRepository = new RcmMaintenanceTaskListRepository(_context, _mapper);
                return _rcmTaskListRepository;
            }
        }

        private RcmRecertificationTaskListRepository _rcmRecertificationTaskListRepository;

        public RcmRecertificationTaskListRepository RcmRecertificationTaskListRepository
        {
            get
            {
                if (_rcmRecertificationTaskListRepository == null)
                    _rcmRecertificationTaskListRepository = new RcmRecertificationTaskListRepository(_context, _mapper);
                return _rcmRecertificationTaskListRepository;
            }
        }
        #endregion

        #region crane
        private CraneRbiRunRepository _craneRbiRunRepo;
        public CraneRbiRunRepository CraneRbiRunRepository
        {
            get
            {
                if (_craneRbiRunRepo == null)
                    _craneRbiRunRepo = new CraneRbiRunRepository(_context, _mapper, CraneMethodologyRepository,
                        CraneRbiResultRepository);
                return _craneRbiRunRepo;
            }
        }

        private CraneRbiResultRepository _craneRbiResultRepository;
        public CraneRbiResultRepository CraneRbiResultRepository
        {
            get
            {
                if (_craneRbiResultRepository == null)
                    _craneRbiResultRepository = new CraneRbiResultRepository(_context, _mapper, CraneRepository);

                return _craneRbiResultRepository;
            }
        }

        private CraneReportFileRepository _craneReportFileRepository;

        public CraneReportFileRepository CraneReportFileRepository
        {
            get
            {
                if (_craneReportFileRepository == null)
                    _craneReportFileRepository = new CraneReportFileRepository(_context, _mapper);

                return _craneReportFileRepository;
            }
        }

        private CraneRepository _craneRepository;

        public CraneRepository CraneRepository
        {
            get
            {
                if (_craneRepository == null)
                    _craneRepository = new CraneRepository(_context, _mapper,Equipment);
                return _craneRepository;
            }
        }

        private CraneComponentInspectionRepository _componentInspectionRepository;

        public CraneComponentInspectionRepository CraneComponentInspectionRepository
        {
            get
            {
                if (_componentInspectionRepository == null)
                    _componentInspectionRepository = new CraneComponentInspectionRepository(_context, _mapper);
                return _componentInspectionRepository;
            }
        }

        private CraneMethodologyRepository _craneMethodology;

        public CraneMethodologyRepository CraneMethodologyRepository
        {
            get
            {
                if (_craneMethodology == null)
                    _craneMethodology = new CraneMethodologyRepository(_context, _mapper);
                return _craneMethodology;
            }
        }
        #endregion

        public Task<int> SaveAsync()
        {
            return _context.SaveChangesAsync(CurrentUser);
        }

        public int Save()
        {
            return _context.SaveChanges(CurrentUser);
        }

        private bool _disposed;

        protected virtual void Dispose(bool disposing)
        {
            if (!this._disposed)
            {
                if (disposing)
                {
                    //_context.Dispose();
                }
            }
            

            this._disposed = true;
        }

        public void Dispose()
        {
            Dispose(true);
            //GC.SuppressFinalize(this);
        }
    }
}
