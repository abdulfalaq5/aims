using HCML.Structure.Models;
using HCML.Structure.ViewModels;

namespace HCML.Structure.Impacts
{
    public class BaseImpacts
    {
        public BaseImpacts()
        {
        }
        public BaseImpacts(PlatformViewModel platform)
        {
            //_platform = platform;
        }

        public EnvironmentalImpacts Environmental
        {
            get
            {
                return new EnvironmentalImpacts();
            }
        }
        public
        ProductionLossImpacts Production
        {
            get
            {
                return new ProductionLossImpacts();
            }
        }


        public PeopleImpacts People
        {
            get
            {
                return new PeopleImpacts();
            }
        }
        public BusinessReputationImpacts BusinessReputation
        {
            get
            {
                return new BusinessReputationImpacts();
            }
        }
        //private PlatformViewModel _platform;

    }
}