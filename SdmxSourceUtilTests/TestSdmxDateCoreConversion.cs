// <copyright file="TestSdmxDateCoreConversion.cs" company="EUROSTAT">
//   Date Created : 2024-07-11
//   Copyright (c) 2012, 2019 by the European Union. 
// 
//     All rights reserved. This program and the accompanying materials are made
//    available under the terms of the GNU Lesser General Public License v 3.0
//    which accompanies this distribution, and is available at
//    http://www.gnu.org/licenses/lgpl.html
// 
//     This file is part of SdmxSourceUtilTests.
// 
//     SdmxSourceUtilTests is free software: you can redistribute it and/or modify
//     it under the terms of the GNU Lesser General Public License as published by
//     the Free Software Foundation, either version 3 of the License, or
//     (at your option) any later version.
// 
//     SdmxSourceUtilTests is distributed in the hope that it will be useful,
//     but WITHOUT ANY WARRANTY; without even the implied warranty of
//     MERCHANTABILITY or FITNESS FOR A PARTICULAR PURPOSE.  See the
//     GNU Lesser General Public License for more details.
// 
//     You should have received a copy of the GNU Lesser General Public License
//     along with SdmxSourceUtilTests.  If not, see <http://www.gnu.org/licenses/>.
//     
//     Contributors:
//     Metadata Technology - initial API and implementation
// </copyright>
// -----------------------------------------------------------------------
using NUnit.Framework;
using Org.Sdmxsource.Sdmx.Api.Constants;
using Org.Sdmxsource.Sdmx.Api.Model.Base;
using Org.Sdmxsource.Sdmx.SdmxObjects.Model.Objects.Base;

namespace Org.Sdmxsource.Sdmx.Sdmxobjects.Model.Objects.Base// -----------------------------------------------------------------------
{
    public class TestSdmxDateCoreConversion
    {
        [TestCase("2005-01", "2005-01-31")]
        [TestCase("2005", "2005-12-31")]
        [TestCase("2005-12-31", "2005-12-31")]
        public void ShouldConvertExclusiveStartToDate(string inputPeriod, string expectedDate)
        {
            ISdmxDate inputDate = SdmxDateCore.AsExclusiveStartPeriod(inputPeriod);
            ISdmxDate converted = inputDate.Convert(TimeFormat.GetFromEnum(TimeFormatEnumType.Date));          
            Assert.That(converted.DateInSdmxFormat, Is.EqualTo(expectedDate));
           
        }

        [TestCase("2005-01", "2005-01-01")]
        [TestCase("2005", "2005-01-01")]
        [TestCase("2005-12-31", "2005-12-31")]
        public void ShouldConvertEcxlusiveEndToDate(string inputPeriod, string expectedDate)
        {
            ISdmxDate inputDate = SdmxDateCore.AsExclusiveEndPeriod(inputPeriod);
            ISdmxDate converted = inputDate.Convert(TimeFormat.GetFromEnum(TimeFormatEnumType.Date));       
            Assert.That(converted.DateInSdmxFormat, Is.EqualTo(expectedDate));
        }

        [TestCase("2005-01", "2005-01-01")]
        [TestCase("2005", "2005-01-01")]
        [TestCase("2005-12-31", "2005-12-31")]
        public void ShouldConvertInclusiveStartToDate(string inputPeriod, string expectedDate)
        {
            ISdmxDate inputDate = SdmxDateCore.AsInclusiveStartPeriod(inputPeriod);
            ISdmxDate converted = inputDate.Convert(TimeFormat.Date);
            Assert.That(converted.DateInSdmxFormat.Equals(expectedDate), Is.True);          
        }

        [TestCase("2005-01-01", "2005")]
        //[TestCase("2005-01", "2005")]
        [TestCase("2005-12-31", "2006")] // Uncomment and adjust as necessary based on the FIXME comment in the original test.
        public void ShouldConvertExclusiveToYear(string inputPeriod, string expectedDate)
        {
            ISdmxDate inputDate = SdmxDateCore.AsExclusiveStartPeriod(inputPeriod);
            ISdmxDate converted = inputDate.Convert(TimeFormat.Year);
            Assert.That(converted.DateInSdmxFormat, Is.EqualTo(expectedDate));           
        }

        [TestCase("2005-01-01", "2005-01")]
        [TestCase("2005-04", "2005-04")]
        [TestCase("2005", "2005-01")]
        [TestCase("2005-12-31", "2005-12")]
        [TestCase("2005-12-20", "2005-12")]
        public void ShouldConvertExclusiveEndToMonth(string inputPeriod, string expectedDate)
        {
            ISdmxDate inputDate = SdmxDateCore.AsExclusiveEndPeriod(inputPeriod);
            ISdmxDate converted = inputDate.Convert(TimeFormat.Month);
            Assert.That(converted.DateInSdmxFormat, Is.EqualTo(expectedDate));
        }

        [TestCase("2005-01-01", "2005-01")]
        [TestCase("2005-04", "2005-04")]
        [TestCase("2005", "2005-12")]
        [TestCase("2005-12-31", "2005-12")]
        public void ShouldConvertInclusiveEndToMonth(string inputPeriod, string expectedDate)
        {
            ISdmxDate inputDate = SdmxDateCore.AsInclusiveEndPeriod(inputPeriod);
            ISdmxDate converted = inputDate.Convert(TimeFormat.Month);
            Assert.That(converted.DateInSdmxFormat, Is.EqualTo(expectedDate));
        }

        [TestCase("2023-02-28", TimeFormatEnumType.QuarterOfYear, "2023-Q2")]
        [TestCase("2023-04-01", TimeFormatEnumType.QuarterOfYear, "2023-Q2")]
        [TestCase("2023-02-28", TimeFormatEnumType.HalfOfYear, "2023-S2")]
        [TestCase("2023-07-01", TimeFormatEnumType.HalfOfYear, "2023-S2")]
        [TestCase("2023-02-28", TimeFormatEnumType.ThirdOfYear, "2023-T2")]
        [TestCase("2023-05-01", TimeFormatEnumType.ThirdOfYear, "2023-T2")]
        [TestCase("2023-02-28", TimeFormatEnumType.ReportingMonth, "2023-M03")]
        [TestCase("2023-03-01", TimeFormatEnumType.ReportingMonth, "2023-M03")]
        [TestCase("2023-02-28", TimeFormatEnumType.ReportingYear, "2024-A1")]
        [TestCase("2023-01-01", TimeFormatEnumType.ReportingYear, "2023-A1")]
        [TestCase("2023-02-28", TimeFormatEnumType.Week, "2023-W10")]
        [TestCase("2023-02-27", TimeFormatEnumType.Week, "2023-W09")]
        public void ShouldConvertInclusiveStartToPeriod(string inputPeriod, TimeFormatEnumType targetFormat, string expectedPeriod)
        {
            ISdmxDate inputDate = SdmxDateCore.AsInclusiveStartPeriod(inputPeriod);
            ISdmxDate converted = inputDate.Convert(TimeFormat.GetFromEnum(targetFormat));
            Assert.That(converted.DateInSdmxFormat, Is.EqualTo(expectedPeriod));
        }

        [TestCase("2023-02-28", TimeFormatEnumType.QuarterOfYear, "2023-Q1")]
        [TestCase("2023-04-01", TimeFormatEnumType.QuarterOfYear, "2023-Q2")]
        [TestCase("2023-02-28", TimeFormatEnumType.HalfOfYear, "2023-S1")]
        [TestCase("2023-07-01", TimeFormatEnumType.HalfOfYear, "2023-S2")]
        [TestCase("2023-02-28", TimeFormatEnumType.ThirdOfYear, "2023-T1")]
        [TestCase("2023-05-01", TimeFormatEnumType.ThirdOfYear, "2023-T2")]
        [TestCase("2023-02-28", TimeFormatEnumType.ReportingMonth, "2023-M02")]
        [TestCase("2023-03-01", TimeFormatEnumType.ReportingMonth, "2023-M03")]
        [TestCase("2023-02-28", TimeFormatEnumType.ReportingYear, "2023-A1")]
        [TestCase("2023-01-01", TimeFormatEnumType.ReportingYear, "2023-A1")]
        [TestCase("2023-02-28", TimeFormatEnumType.Week, "2023-W09")]
        [TestCase("2023-02-27", TimeFormatEnumType.Week, "2023-W09")]
        public void ShouldConvertInclusiveEndToPeriod(string inputPeriod, TimeFormatEnumType targetFormat, string expectedPeriod)
        {
            ISdmxDate inputDate = SdmxDateCore.AsInclusiveEndPeriod(inputPeriod);
            ISdmxDate converted = inputDate.Convert(TimeFormat.GetFromEnum(targetFormat));
            Assert.That(converted.DateInSdmxFormat, Is.EqualTo(expectedPeriod));
        }
    }

}
