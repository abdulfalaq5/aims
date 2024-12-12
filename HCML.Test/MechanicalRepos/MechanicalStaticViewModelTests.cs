using HCML.Mechanical.Constant;
using HCML.Mechanical.Constants;
using HCML.Mechanical.ViewModels;
using Xunit;

namespace HCML.Tests.MechanicalRepos
{
    public class MechanicalStaticViewModelTests : BaseAssetTest
    {
        private MechanicalComponentViewModel model;

        public MechanicalStaticViewModelTests()
        {
            this.model = new MechanicalComponentViewModel()
            {

            };
        }

        [Fact]
        public override void AssetIdentifierTest()
        {
            //Arrange
            model.SiteName = "BD";
            model.Area = "OF";
            model.FacilityName = "WHP";
            model.SystemID = "01";
            model.CC = "CL01";
            model.PipingTagNo = "4-PG-A-019-HPS30-P";
            var expected = "BD-OF-WHP-01-CL01-4-PG-A-019-HPS30-P";
            //act
            string actual = model.Identifier;

            //Assert
            Assert.Equal(expected, actual);
        }



        [Fact]
        public void GetExternalThinningGoverningExternalThinningMechanismTest()
        {
            model.Cladding = false;
            model.ExternalThinning = false;
            model.Insulation = true;
            model.MaterialSpec = "Alloy825";
            var expected = "N/A";

            var actual= ComponentCategories.GetExternalThinningGoverningExternalThinningMechanism(model.ExternalThinning, model.Insulation,
                model.Cladding, model.MaterialSpec);

            Assert.Equal(expected, actual);
        }
    }
}