using System;

namespace SdmxSourceUtilTests
{
    using NUnit.Framework;

    using Org.Sdmxsource.Sdmx.Util.Date;

    public class TestReportingTimePeriod
    {
        [Test]
        public void TestQuarterly()
        {
            var reportingPeriod = "2010-Q2";
            var reportingYearStartDate = "07-01";

            var startDate = new DateTime(2010,10,1);
            var endDate = new DateTime(2010,12,31).AddDays(1).Subtract(TimeSpan.FromSeconds(1));
            var timePeriod = new ReportingTimePeriod().Parse(reportingPeriod,reportingYearStartDate);
            Assert.That(timePeriod.Item1,Is.EqualTo(startDate));
            Assert.That(timePeriod.Item2,Is.EqualTo(endDate));
        }


        [Test]
        public void TestWeekly()
        {
            var reportingPeriod = "2011-W36";
            var reportingYearStartDate = "07-01";

            var startDate = new DateTime(2012,03,05);
            var endDate = new DateTime(2012, 03, 11).AddDays(1).Subtract(TimeSpan.FromSeconds(1));
            var timePeriod = new ReportingTimePeriod().Parse(reportingPeriod, reportingYearStartDate);
            Assert.That(timePeriod.Item1,Is.EqualTo(startDate));
            Assert.That(timePeriod.Item2,Is.EqualTo(endDate));

        }
    }
}
