using Aims.Application.Repositories.Pipelines;
using HCML.Data.Models;

namespace Aims.Application.Repositories
{
    public partial class UnitOfWork : IUnitOfWork
    {
        private FreeSpanRepository _spanRepository;

        public FreeSpanRepository FreeSpanRepository
        {
            get
            {
                if (_spanRepository == null)
                    _spanRepository = new FreeSpanRepository(_context, _mapper);
                return _spanRepository;
            }
        }

        private DamageHistoryRepository _damageHistoryRepo;

        public DamageHistoryRepository DamageHistoryRepository
        {
            get
            {
                if (_damageHistoryRepo == null)
                {
                    _damageHistoryRepo =
                        new DamageHistoryRepository(_context, _mapper, PipelineSectionRepository);
                }

                return _damageHistoryRepo;
            }
        }

        private PipelineRepository _pipelineRepository;

        public PipelineRepository PipelineRepository
        {
            get
            {
                if (_pipelineRepository == null)
                    _pipelineRepository = new PipelineRepository(_context, _mapper, Equipment);
                return _pipelineRepository;
            }
        }

        private PipelineMethodologyRepository _pipelineMethodologyRepository;

        public PipelineMethodologyRepository PipelineMethodologyRepository
        {
            get
            {
                if (_pipelineMethodologyRepository == null)
                    _pipelineMethodologyRepository = new PipelineMethodologyRepository(_context, _mapper);
                return _pipelineMethodologyRepository;
            }
        }

        private PipelineMethodologyInspectionRepository _pipelineMethodologyInspectionRepository;
        public PipelineMethodologyInspectionRepository PipelineMethodologyInspectionRepository
        {
            get
            {
                if(_pipelineMethodologyInspectionRepository==null)
                    _pipelineMethodologyInspectionRepository = new PipelineMethodologyInspectionRepository(_context, _mapper);

                return _pipelineMethodologyInspectionRepository;
            }
        }
        
        private PipelineRbiRunDataRepository _pipelineRbiRunDataRepository;
        public PipelineRbiRunDataRepository PipelineRbiRunDataRepository
        {
            get
            {
                if(_pipelineRbiRunDataRepository == null)
                    _pipelineRbiRunDataRepository = new PipelineRbiRunDataRepository(_context, _mapper);
                
                return _pipelineRbiRunDataRepository;
            }
        }
        private PipelineRbiRunItemRepository _pipelineRbiRunItemRepository;
        public PipelineRbiRunItemRepository PipelineRbiRunItemRepository
        {
            get
            {
                if(_pipelineRbiRunItemRepository == null)
                    _pipelineRbiRunItemRepository = new PipelineRbiRunItemRepository(_context, _mapper);

                return _pipelineRbiRunItemRepository;
            }
        }

        private PipelineRbiRunInspectionDetailRepository _pipelineRbiRunInspectionDetailRepository;

        public PipelineRbiRunInspectionDetailRepository PipelineRbiRunInspectionDetailRepository
        {
            get
            {
                if(_pipelineRbiRunInspectionDetailRepository==null)
                    _pipelineRbiRunInspectionDetailRepository = new PipelineRbiRunInspectionDetailRepository(_context,_mapper);
                return _pipelineRbiRunInspectionDetailRepository;
            }
        }
        private PipelineRbiRunRepository _pipelineRbiRunRepository;
        public PipelineRbiRunRepository PipelineRbiRunRepository
        {
            get
            {
                if(_pipelineRbiRunRepository== null)
                    _pipelineRbiRunRepository = new PipelineRbiRunRepository(_context, _mapper,PipelineRepository, 
                        PipelineMethodologyRepository,PipelineRbiRunItemRepository);
                return _pipelineRbiRunRepository;
            }
        }
        
        private PipelineSectionRepository _pipelineSectionRepository;
        public PipelineSectionRepository PipelineSectionRepository
        {
            get
            {
                if (_pipelineSectionRepository == null)
                    _pipelineSectionRepository = new PipelineSectionRepository(_context, _mapper, PipelineRepository);
                return _pipelineSectionRepository;
            }
        }

        private PipelineMarineGrowthRepo _pipelineMarineGrowthRepo;


        private PipelineCathodicProtectionRepo _pipelineCathodicProtectionRepo;

        public PipelineCathodicProtectionRepo PipelineCathodicProtectionRepo
        {
            get
            {
                if (_pipelineCathodicProtectionRepo == null)
                    _pipelineCathodicProtectionRepo = new PipelineCathodicProtectionRepo(_context, _mapper);
                return _pipelineCathodicProtectionRepo;
            }
        }

        public PipelineMarineGrowthRepo PipelineMarineGrowthRepo
        {
            get
            {
                if (_pipelineMarineGrowthRepo == null)
                    _pipelineMarineGrowthRepo = new PipelineMarineGrowthRepo(_context, _mapper);
                return _pipelineMarineGrowthRepo;
            }
        }

        private SapNotificationRepository _sapNotificationRepository;
        public SapNotificationRepository SapNotification
        {
            get
            {
                if(_sapNotificationRepository==null)
                    _sapNotificationRepository = new SapNotificationRepository(_context, _mapper, WorkPack, AssetIntegrity, AnomalyRegisterRepository, Equipment);
                return _sapNotificationRepository;
            }
        }

        private GenericRepository<SapNotificationV2> _sapNotificationV2Repository;
        public GenericRepository<SapNotificationV2> SapNotificationV2
        {
            get
            {
                if(_sapNotificationV2Repository==null)
                    _sapNotificationV2Repository = new GenericRepository<SapNotificationV2>(_context, _mapper);
                return _sapNotificationV2Repository;
            }
        }

        private GenericRepository<ReliabilityData> _reliabilityDataRepository;
        public GenericRepository<ReliabilityData> ReliabilityData
        {
            get
            {
                if(_reliabilityDataRepository==null)
                    _reliabilityDataRepository = new GenericRepository<ReliabilityData>(_context, _mapper);
                return _reliabilityDataRepository;
            }
        }

    }
}