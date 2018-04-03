// -----------------------------------------------------------------------
// <copyright file="TestDateUtil.cs" company="EUROSTAT">
//   Date Created : 2013-01-29
//   Copyright (c) 2012, 2016 by the European Union. 
//     All rights reserved. This program and the accompanying materials are made
//    available under the terms of the GNU Lesser General Public License v 3.0
//    which accompanies this distribution, and is available at
//    http://www.gnu.org/licenses/lgpl.html
//     This file is part of SdmxSourceUtilTests.
//     SdmxSourceUtilTests is free software: you can redistribute it and/or modify
//     it under the terms of the GNU Lesser General Public License as published by
//     the Free Software Foundation, either version 3 of the License, or
//     (at your option) any later version.
//     SdmxSourceUtilTests is distributed in the hope that it will be useful,
//     but WITHOUT ANY WARRANTY; without even the implied warranty of
//     MERCHANTABILITY or FITNESS FOR A PARTICULAR PURPOSE.  See the
//     GNU Lesser General Public License for more details.
//     You should have received a copy of the GNU Lesser General Public License
//     along with SdmxSourceUtilTests.  If not, see <http://www.gnu.org/licenses/>.
//     Contributors:
//     Metadata Technology - initial API and implementation
// </copyright>
// -----------------------------------------------------------------------
namespace SdmxSourceUtilTests
{
    using NUnit.Framework;

    using Org.Sdmxsource.Sdmx.Api.Constants;
    using Org.Sdmxsource.Sdmx.Util.Date;

    /// <summary>
    /// Test unit for <see cref="DateUtil"/> 
    /// </summary>
    [TestFixture]
    public class TestDateUtil
    {
        /// <summary>
        /// Test the <see cref="DateUtil.GetTimeFormatOfDate"/>
        /// </summary>
        /// <param name="dateStr">
        /// The date string.
        /// </param>
        /// <param name="timeFormat">
        /// The expected time Format.
        /// </param>
        [Test]
        [TestCase("2003", TimeFormatEnumType.Year)]
        [TestCase("1900", TimeFormatEnumType.Year)]
        [TestCase("2500", TimeFormatEnumType.Year)]
        [TestCase("2003-01", TimeFormatEnumType.Month)]
        [TestCase("2003-12", TimeFormatEnumType.Month)]
        [TestCase("2004-12", TimeFormatEnumType.Month)]
        [TestCase("2004-01", TimeFormatEnumType.Month)]
        [TestCase("2004-02", TimeFormatEnumType.Month)]
        [TestCase("2003-02", TimeFormatEnumType.Month)]
        [TestCase("2012-02", TimeFormatEnumType.Month)]
        [TestCase("2004-06", TimeFormatEnumType.Month)]
        [TestCase("2004-13", TimeFormatEnumType.Null, ExpectedException = typeof(Org.Sdmxsource.Sdmx.Api.Exception.SdmxSemmanticException))]
        [TestCase("2004-00", TimeFormatEnumType.Null, ExpectedException = typeof(Org.Sdmxsource.Sdmx.Api.Exception.SdmxSemmanticException))]
        [TestCase("2004-1", TimeFormatEnumType.Null, ExpectedException = typeof(Org.Sdmxsource.Sdmx.Api.Exception.SdmxSemmanticException))]
        [TestCase("2004-B3", TimeFormatEnumType.Null, ExpectedException = typeof(Org.Sdmxsource.Sdmx.Api.Exception.SdmxSemmanticException))]
        [TestCase("2004-Q5", TimeFormatEnumType.Null, ExpectedException = typeof(Org.Sdmxsource.Sdmx.Api.Exception.SdmxSemmanticException))]
        [TestCase("2004-Q0", TimeFormatEnumType.Null, ExpectedException = typeof(Org.Sdmxsource.Sdmx.Api.Exception.SdmxSemmanticException))]
        [TestCase("2004-Q", TimeFormatEnumType.Null, ExpectedException = typeof(Org.Sdmxsource.Sdmx.Api.Exception.SdmxSemmanticException))]
        [TestCase("20040", TimeFormatEnumType.Null, ExpectedException = typeof(Org.Sdmxsource.Sdmx.Api.Exception.SdmxSemmanticException))]
        [TestCase("2004-W02", TimeFormatEnumType.Week)]
        [TestCase("2004-01-00", TimeFormatEnumType.Null, ExpectedException = typeof(Org.Sdmxsource.Sdmx.Api.Exception.SdmxSemmanticException))]
        [TestCase("2004-00-01", TimeFormatEnumType.Null, ExpectedException = typeof(Org.Sdmxsource.Sdmx.Api.Exception.SdmxSemmanticException))]
        [TestCase("2004-13-01", TimeFormatEnumType.Null, ExpectedException = typeof(Org.Sdmxsource.Sdmx.Api.Exception.SdmxSemmanticException))]
        [TestCase("2004-02-30", TimeFormatEnumType.Null, ExpectedException = typeof(Org.Sdmxsource.Sdmx.Api.Exception.SdmxSemmanticException))]
        [TestCase("2004-09-31", TimeFormatEnumType.Null, ExpectedException = typeof(Org.Sdmxsource.Sdmx.Api.Exception.SdmxSemmanticException))]
        [TestCase("2004-08-32", TimeFormatEnumType.Null, ExpectedException = typeof(Org.Sdmxsource.Sdmx.Api.Exception.SdmxSemmanticException))]

        //// no validation takes place here[TestCase("2003-02-29", TimeFormatEnumType.Null, ExpectedException = typeof(Org.Sdmxsource.Sdmx.Api.Exception.SdmxSemmanticException))]
        [TestCase("2012-02-29T24:00:00", TimeFormatEnumType.Null, ExpectedException = typeof(Org.Sdmxsource.Sdmx.Api.Exception.SdmxSemmanticException))]
        [TestCase("2012-02-29 13:00:00", TimeFormatEnumType.Null, ExpectedException = typeof(Org.Sdmxsource.Sdmx.Api.Exception.SdmxSemmanticException))]
        [TestCase("2004-Q2", TimeFormatEnumType.QuarterOfYear)]
        [TestCase("2004-Q1", TimeFormatEnumType.QuarterOfYear)]
        [TestCase("2004-Q2", TimeFormatEnumType.QuarterOfYear)]
        [TestCase("2004-Q3", TimeFormatEnumType.QuarterOfYear)]
        [TestCase("2012-Q2", TimeFormatEnumType.QuarterOfYear)]
        [TestCase("2012-Q3", TimeFormatEnumType.QuarterOfYear)]
        [TestCase("2004-Q4", TimeFormatEnumType.QuarterOfYear)]
        [TestCase("2004-B1", TimeFormatEnumType.HalfOfYear)]
        [TestCase("2004-B2", TimeFormatEnumType.HalfOfYear)]
        [TestCase("2004-S1", TimeFormatEnumType.HalfOfYear)]
        [TestCase("2004-S2", TimeFormatEnumType.HalfOfYear)]
        [TestCase("2004-W3", TimeFormatEnumType.Week)]
        [TestCase("2004-W33", TimeFormatEnumType.Week)]
        [TestCase("2004-W52", TimeFormatEnumType.Week)]
        [TestCase("2004-W53", TimeFormatEnumType.Week)]
        [TestCase("2003-W53", TimeFormatEnumType.Week)]

        //// TODO support 3rd of year.
        [TestCase("2003-T1", TimeFormatEnumType.ThirdOfYear)]
        [TestCase("2003-T2", TimeFormatEnumType.ThirdOfYear)]
        [TestCase("2003-T3", TimeFormatEnumType.ThirdOfYear)]
        [TestCase("2003-T4", TimeFormatEnumType.ThirdOfYear, ExpectedException = typeof(Org.Sdmxsource.Sdmx.Api.Exception.SdmxSemmanticException))]
        [TestCase("2003-T11", TimeFormatEnumType.ThirdOfYear, ExpectedException = typeof(Org.Sdmxsource.Sdmx.Api.Exception.SdmxSemmanticException))]
        [TestCase("2003-T01", TimeFormatEnumType.ThirdOfYear, ExpectedException = typeof(Org.Sdmxsource.Sdmx.Api.Exception.SdmxSemmanticException))]
        [TestCase("2003-01-02", TimeFormatEnumType.Date)]
        [TestCase("2003-01-01", TimeFormatEnumType.Date)]
        [TestCase("2012-01-01", TimeFormatEnumType.Date)]
        [TestCase("2012-03-01", TimeFormatEnumType.Date)]
        [TestCase("2003-03-01", TimeFormatEnumType.Date)]
        [TestCase("2012-02-29", TimeFormatEnumType.Date)]
        [TestCase("2002-02-28", TimeFormatEnumType.Date)]
        [TestCase("2003-12-31", TimeFormatEnumType.Date)]
        [TestCase("2012-12-31", TimeFormatEnumType.Date)]
        [TestCase("2012-12-31T23:59:59", TimeFormatEnumType.Hour)]
        [TestCase("2012-12-31T00:00:00", TimeFormatEnumType.Hour)]
        [TestCase("2012-01-01T00:00:00", TimeFormatEnumType.Hour)]
        [TestCase("2012-01-01T13:00:00", TimeFormatEnumType.Hour)]
        [TestCase("2012-01-01T13:00:59", TimeFormatEnumType.Hour)]
        [TestCase("1920-01", TimeFormatEnumType.Month)]
        [TestCase("1920-M01", TimeFormatEnumType.ReportingMonth)]
        [TestCase("1920-A1", TimeFormatEnumType.ReportingYear)]
        [TestCase("1920-D001", TimeFormatEnumType.ReportingDay)]
        [TestCase("1920-D365", TimeFormatEnumType.ReportingDay)]
        [TestCase("1920-M12", TimeFormatEnumType.ReportingMonth)]
        [TestCase("1920-01-04/P1Y", TimeFormatEnumType.TimeRange)]
        [TestCase("1920-01-04/P1Y3D", TimeFormatEnumType.TimeRange)]
        [TestCase("1920-01-04/P9M", TimeFormatEnumType.TimeRange)]
        [TestCase("1920-01-04/P7D", TimeFormatEnumType.TimeRange)]
        [TestCase("1920-01-04T12:40:30/P7D", TimeFormatEnumType.TimeRange)]
        [TestCase("1920-01-04T12:40:30/P2Y5M9DT12H", TimeFormatEnumType.TimeRange)]
        [TestCase("1920-01-04T12:40:30/PT1H5M2.2S", TimeFormatEnumType.TimeRange)]
        [TestCase("1920-M00", TimeFormatEnumType.ReportingMonth, ExpectedException = typeof(Org.Sdmxsource.Sdmx.Api.Exception.SdmxSemmanticException))]
        [TestCase("190-M01", TimeFormatEnumType.ReportingMonth, ExpectedException = typeof(Org.Sdmxsource.Sdmx.Api.Exception.SdmxSemmanticException))]
        [TestCase("1990-M13", TimeFormatEnumType.ReportingMonth, ExpectedException = typeof(Org.Sdmxsource.Sdmx.Api.Exception.SdmxSemmanticException))]
        [TestCase("1990-M0001", TimeFormatEnumType.ReportingMonth, ExpectedException = typeof(Org.Sdmxsource.Sdmx.Api.Exception.SdmxSemmanticException))]
        [TestCase("1990-A11", TimeFormatEnumType.ReportingYear, ExpectedException = typeof(Org.Sdmxsource.Sdmx.Api.Exception.SdmxSemmanticException))]
        [TestCase("1990-A", TimeFormatEnumType.ReportingYear, ExpectedException = typeof(Org.Sdmxsource.Sdmx.Api.Exception.SdmxSemmanticException))]
        [TestCase("1990-A0", TimeFormatEnumType.ReportingYear, ExpectedException = typeof(Org.Sdmxsource.Sdmx.Api.Exception.SdmxSemmanticException))]
        [TestCase("1990-D1", TimeFormatEnumType.ReportingDay, ExpectedException = typeof(Org.Sdmxsource.Sdmx.Api.Exception.SdmxSemmanticException))]
        [TestCase("1990-D11", TimeFormatEnumType.ReportingDay, ExpectedException = typeof(Org.Sdmxsource.Sdmx.Api.Exception.SdmxSemmanticException))]
        [TestCase("1990-D1111", TimeFormatEnumType.ReportingDay, ExpectedException = typeof(Org.Sdmxsource.Sdmx.Api.Exception.SdmxSemmanticException))]
        [TestCase("1990-D0001", TimeFormatEnumType.ReportingDay, ExpectedException = typeof(Org.Sdmxsource.Sdmx.Api.Exception.SdmxSemmanticException))]
        [TestCase("1990-D366", TimeFormatEnumType.ReportingDay, ExpectedException = typeof(Org.Sdmxsource.Sdmx.Api.Exception.SdmxSemmanticException))]
        [TestCase("1990-W366", TimeFormatEnumType.Week, ExpectedException = typeof(Org.Sdmxsource.Sdmx.Api.Exception.SdmxSemmanticException))]
        [TestCase("1990-001-02/P1Y", TimeFormatEnumType.TimeRange, ExpectedException = typeof(Org.Sdmxsource.Sdmx.Api.Exception.SdmxSemmanticException))]
        [TestCase("190-01-02/P1Y", TimeFormatEnumType.TimeRange, ExpectedException = typeof(Org.Sdmxsource.Sdmx.Api.Exception.SdmxSemmanticException))]
        [TestCase("1990-01-02/1Y", TimeFormatEnumType.TimeRange, ExpectedException = typeof(Org.Sdmxsource.Sdmx.Api.Exception.SdmxSemmanticException))]
        [TestCase("1990-01-02/P1M1Y", TimeFormatEnumType.TimeRange, ExpectedException = typeof(Org.Sdmxsource.Sdmx.Api.Exception.SdmxSemmanticException))]
        [TestCase("1990-01-02/-P9D", TimeFormatEnumType.TimeRange, ExpectedException = typeof(Org.Sdmxsource.Sdmx.Api.Exception.SdmxSemmanticException))]
        [TestCase("1990-01-02/P", TimeFormatEnumType.TimeRange, ExpectedException = typeof(Org.Sdmxsource.Sdmx.Api.Exception.SdmxSemmanticException))]
        public void TestGetTimeFormatOfDate(string dateStr, TimeFormatEnumType timeFormat)
        {
            var timeFormatOfDate = DateUtil.GetTimeFormatOfDate(dateStr);
            Assert.NotNull(timeFormatOfDate);
            Assert.AreEqual(timeFormat, timeFormatOfDate.EnumType);
        }
    }
}