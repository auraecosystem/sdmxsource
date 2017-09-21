using System;

namespace SdmxSourceUtilTests
{
    using System.Xml;

    using NUnit.Framework;

    using Org.Sdmxsource.Sdmx.Util.Date;

    public class TestReportingTimePeriod
    {
        [Test]
        public void TestQuarterly()
        {
            var reportingPeriod = "2010-Q2";
            var reportingYearStartDate = "--07-01";

            var startDate = new DateTime(2010,9,30,21,0,0);
            var timePeriod = new ReportingTimePeriod().Parse(reportingPeriod,reportingYearStartDate);
            Assert.That(timePeriod.PeriodStart,Is.EqualTo(startDate));
            Assert.That(timePeriod.Frequency,Is.EqualTo("Q"));
        }


        [Test]
        public void TestWeekly()
        {
            var reportingPeriod = "2011-W36";
            var reportingYearStartDate = "--07-01";

            var startDate = new DateTime(2012,02,27,21,0,0);
            var timePeriod = new ReportingTimePeriod().Parse(reportingPeriod, reportingYearStartDate);
            Assert.That(timePeriod.PeriodStart,Is.EqualTo(startDate));
            Assert.That(timePeriod.Frequency,Is.EqualTo("W"));

        }


        [Test]
        public void TestMonthly()
        {
            var reportingPeriod = "2001-M1";
            var reportingYearStartDate = "--07-01";

            var startDate = new DateTime(2001, 6, 30,21,0,0);
            var timePeriod = new ReportingTimePeriod().Parse(reportingPeriod, reportingYearStartDate);
            Assert.That(timePeriod.PeriodStart, Is.EqualTo(startDate));
            Assert.That(timePeriod.Frequency, Is.EqualTo("M"));

        }


        [Test]
        public void TestDaily()
        {
            var reportingPeriod = "2016-D005";
            var reportingYearStartDate = "--02-29";
           
            var startDate = new DateTime(2016, 3, 3,22,0,0);
            var timePeriod = new ReportingTimePeriod().Parse(reportingPeriod, reportingYearStartDate);
            Assert.That(timePeriod.PeriodStart, Is.EqualTo(startDate));
            Assert.That(timePeriod.Frequency, Is.EqualTo("D"));

        }

        [Test]
        public void TestReportingStartDate()
        {
            var reportingPeriod = "2016-S2";
            var reportingYearStartDate = "--11-01-04:00";

            var startDate = new DateTime(2017, 5, 1, 4, 0, 0);
            var timePeriod = new ReportingTimePeriod().Parse(reportingPeriod, reportingYearStartDate);
            Assert.That(timePeriod.PeriodStart, Is.EqualTo(startDate));
            Assert.That(timePeriod.Frequency, Is.EqualTo("S"));
        }


        [Test]
        public void TestReportingStartDateZ()
        {
            var reportingPeriod = "2016-T2";
            var reportingYearStartDate = "--11-01Z";

            var startDate = new DateTime(2017, 3, 1);
            var timePeriod = new ReportingTimePeriod().Parse(reportingPeriod, reportingYearStartDate);
            Assert.That(timePeriod.PeriodStart, Is.EqualTo(startDate));
            Assert.That(timePeriod.Frequency, Is.EqualTo("T"));
        }


        [Test]
        public void TestAnnualy()
        {
            var reportingPeriod = "2016-A1";
            var reportingYearStartDate = "--11-15";

            var startDate = new DateTime(2016, 11, 14,22,0,0);
            var timePeriod = new ReportingTimePeriod().Parse(reportingPeriod, reportingYearStartDate);
            Assert.That(timePeriod.PeriodStart, Is.EqualTo(startDate));
            Assert.That(timePeriod.Frequency, Is.EqualTo("A"));
        }
    }
}
