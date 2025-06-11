using Aims.Application.Repositories.MechanicalStatics;
using Aims.Application.Services.Contracts;
using HCML.Mechanical.Models;

namespace Aims.Application.Repositories
{
    public partial class UnitOfWork 
    {

        private PsvComponentRepository _psvComponentRepository;
        public PsvComponentRepository PsvComponentRepository{
            get{
                if(_psvComponentRepository==null)
                    _psvComponentRepository = new PsvComponentRepository(_context, _mapper,AreaRepository, Equipment, MechanicalStaticRepository);
        
                return _psvComponentRepository;
            }
        }

        private MechanicalComponentInspectionRepository _mechanicalComponentInspectionRepository;

        public MechanicalComponentInspectionRepository MechanicalComponentInspectionRepository
        {
            get
            {
                if(_mechanicalComponentInspectionRepository==null)
                    _mechanicalComponentInspectionRepository = new MechanicalComponentInspectionRepository(_context, MechanicalStaticRepository, _mapper);
                return _mechanicalComponentInspectionRepository;
            }
        }

        private IMechanicalStaticRepository _mechanicalStaticRepository;
        public IMechanicalStaticRepository MechanicalStaticRepository
        {
            get
            {
                if(_mechanicalStaticRepository==null)
                    _mechanicalStaticRepository = new MechanicalStaticRepository(_context,_mapper, AreaRepository,FluidHmbDataRepository
                        ,Equipment);
                return _mechanicalStaticRepository;
            }
        }

        private HCFluidPropertiesRepository _hcFluidPropertiesRepository;

        public HCFluidPropertiesRepository HcFluidPropertiesRepository
        {
            get
            {
                if(_hcFluidPropertiesRepository==null)
                    _hcFluidPropertiesRepository = new HCFluidPropertiesRepository(_context,_mapper);
                return _hcFluidPropertiesRepository;
            }
        }

        private FluidHmbDataRepository _fluidHmbData;
        public FluidHmbDataRepository FluidHmbDataRepository
        {
            get
            {
                if (_fluidHmbData == null)
                    _fluidHmbData = new FluidHmbDataRepository(_context,_mapper);// GenericRepository<FluidHMBData>(context);
                return _fluidHmbData;
            }
        }

        private GenericRepository<ComponentPof> _componentPof;
        public GenericRepository<ComponentPof> ComponentPofRepository{
            get{
                if(_componentPof == null)
                    _componentPof = new GenericRepository<ComponentPof>(_context, _mapper);
                return _componentPof;
            }
        }

         private GenericRepository<ComponentCof> _componentCof;
        public GenericRepository<ComponentCof> ComponentCofRepository{
            get{
                if(_componentCof == null)
                    _componentCof = new GenericRepository<ComponentCof>(_context, _mapper);
                return _componentCof;
            }
        }

        private AssetIntegrityRepository _assetIntegrityRepository;
        public AssetIntegrityRepository AssetIntegrity
        {
            get
            {
                if(_assetIntegrityRepository==null)
                    _assetIntegrityRepository = new AssetIntegrityRepository(_mapper, Equipment, MechanicalStaticRepository,_context, WorkPack);

                return _assetIntegrityRepository;
            }
        }
        private WorkPackRepository _WorkPack;
        public WorkPackRepository WorkPack {
            get{
                if(_WorkPack==null){
                    _WorkPack = new WorkPackRepository(_context, _mapper);
                }
                return _WorkPack;
            }
        }

        private ItpmFpsoRepository itpmFpsoRepository;
        public ItpmFpsoRepository ItpmFpso
        {
            get
            {
                if(itpmFpsoRepository==null)
                    itpmFpsoRepository = new ItpmFpsoRepository(_context,_mapper);
                return itpmFpsoRepository;
            }
        }

        private ItpmAllAssetRepository itpmAllAssetRepository;
        public ItpmAllAssetRepository ItpmAllAsset
        {
            get
            {
                if(itpmAllAssetRepository == null)
                    itpmAllAssetRepository = new ItpmAllAssetRepository(_context, _mapper);
                return itpmAllAssetRepository;
            }
        }

    }
}
