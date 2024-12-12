using HCML.Structure.Impacts;
using HCML.Structure.Models;
using HCML.Structure.ViewModels;
using HCML.Utility;
using Xunit;

namespace HCML.Tests.Structure
{
    public class CofCategoryTests : BaseFixture
    {
        private CofCategory cofCategory;
        protected PlatformViewModel _platform;

        public CofCategoryTests()
        {

            _platform = DefaultPlatformData;// UnitOfWork.PlatformRepository.Get().FirstOrDefault();
            var impacts = new BaseImpacts();

            cofCategory = new CofCategory(_platform,
                impacts.People, impacts.Environmental, impacts.Production, impacts.BusinessReputation);
            //, UnitOfWork.ConsequenceOfFailure );
        }

        [Fact]
        public void PlatformIsNotNull()
        {
            Assert.NotNull(_platform);
        }

        [Fact]
        public void PlatformOriginalWeightMTTest()
        {
            var expected
                = 2591.408M;
            var actual = _platform.GetOriginalWeightMT();
                Assert.Equal(expected,actual,3);
        }

        [Fact]
        public void PlatformOriginalWeightTest()
        {
            var expected
                = 5712.980M;
            var actual = _platform.GetOriginalWeight();
            Assert.Equal(expected, actual, 2);
        }
        [Fact]
        public void TotalProductionLossTest()
        {
            var expected = 39024415.92M;

            var a = new AssesmentRunViewModel { OilPrice=65, GasPrice=7, FabricationCost=15000};
            var actual =  cofCategory.TotalProductionLoss(a);

            Assert.Equal(expected, actual,2);
        }

        [Fact]
        public void TotalFinancialLossTest()
        {
            var expected = 38871116M;
            var actual = ConversionUtility.Fabrication_Loss_MT(_platform.GetOriginalWeightMT(), 15000);
            Assert.Equal(expected,actual,0);
        }
    }
}