namespace HCML.Tests.MechanicalRepos
{
    public class RCMRespositoryTest : BaseFixture
    {

        public RCMRespositoryTest()
        {
            var connectionString = HCMLAppSettings.Instance.DefaultConnectionString;
            //var conOptionsBuilder = new DbContextOptionsBuilder<AimsDb>().UseMySql(connectionString);
            //this.UnitOfWork = new UnitOfWork(new AimsDb( conOptionsBuilder.Options));
        }

        //[Fact]
        //public void InsertTest()
        //{
        //    var model = new RCMAsset()
        //    {
        //        SAPNumber = 101
        //        // , Name = "ask", Supplier = "aksd", PartNumber = "askdk",  SimilarTo = "asd"
        //        // , AlternatePartNumber = "asldlas", URD = "askks"
        //    };
        //    UnitOfWork.RcmRepository.Insert(model);
        //    int res= UnitOfWork.Save();
        //      Assert.NotEqual(1,res);

        //}


    }
}