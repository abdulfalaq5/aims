using Aims.Application.Repositories;
using Aims.Application.Services.Contracts;
using Moq;
using System;
using Xunit;

namespace HCML.Tests.Data
{
    public class WorkpackGeneratorTests
    {
        [Fact]
        public void TestGetRcmIntervalTimeLine()
        {
            var uw = new Mock<IUnitOfWork>();
            var rcm = new Mock<IRCMAssetTaskRepository>();
            var manhour = new Mock<IManHourRepository>();


            IWorkpackGenerator wp = new WorkpackGenerator(uw.Object, rcm.Object, manhour.Object);

            DateTime start = DateTime.Parse("2021-06-29");

            (DateTime, TimeSpan) expected = (start.AddDays(365), TimeSpan.FromDays(1));
            (DateTime, TimeSpan) actual;
            actual = wp.GetRcmIntervalTimeLine(start, "1 days");

            (DateTime, TimeSpan) expected2 = (start.AddDays(365), TimeSpan.FromDays(14));
            (DateTime, TimeSpan) actual2 = wp.GetRcmIntervalTimeLine(start, "2 weeks");


            Assert.Equal(expected,actual);
            Assert.Equal(expected2, actual2);

        }
    }
}
