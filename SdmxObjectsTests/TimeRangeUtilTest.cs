// -----------------------------------------------------------------------
// <copyright file="TimeRangeUtilTest.cs" company="EUROSTAT">
//   Date Created : 2024-4-9
//   Copyright (c) 2024 by the European Union. 
//     All rights reserved. This program and the accompanying materials are made
//    available under the terms of the GNU Lesser General Public License v 3.0
//    which accompanies this distribution, and is available at
//    http://www.gnu.org/licenses/lgpl.html
//     This file is part of SdmxObjectsTests.
//     SdmxObjectsTests is free software: you can redistribute it and/or modify
//     it under the terms of the GNU Lesser General Public License as published by
//     the Free Software Foundation, either version 3 of the License, or
//     (at your option) any later version.
//     SdmxObjectsTests is distributed in the hope that it will be useful,
//     but WITHOUT ANY WARRANTY; without even the implied warranty of
//     MERCHANTABILITY or FITNESS FOR A PARTICULAR PURPOSE.  See the
//     GNU Lesser General Public License for more details.
//     You should have received a copy of the GNU Lesser General Public License
//     along with SdmxObjectsTests.  If not, see <http://www.gnu.org/licenses/>.
//     Contributors:
//     Metadata Technology - initial API and implementation
// </copyright>
// -----------------------------------------------------------------------

using System.Collections.Generic;
using NUnit.Framework;
using Org.Sdmxsource.Sdmx.Api.Constants;
using Org.Sdmxsource.Sdmx.Api.Model.Objects.Base;
using Org.Sdmxsource.Sdmx.SdmxObjects.Model.Mutable.Base;
using Org.Sdmxsource.Sdmx.SdmxObjects.Model.Objects.Base;
using Org.Sdmxsource.Sdmx.SdmxObjects.Util;

namespace SdmxObjectsTests
{
    [TestFixture]
    internal class TimeRangeUtilTest
    {
        [TestCaseSource(nameof(GetComparisonTestCases))]
        public void CompareTimeRange(ITimeRange left, ITimeRange right, int expectedValue)
        {
            Assert.AreEqual(expectedValue, TimeRangeUtil.TimeRangeComparison(left, right));
        }

        [Test]
        public void ShouldMergeOverlap()
        {
            var list = new ITimeRange[]
            {
                Build("2004", "2005", true, true),
                Build("2005", "2006", true, true),
                Build("2005-01","2005-01", true, true),
                Build("2008-01","2008-12", false, false),
                Build("2008-02", "2009-05", false, false),
                Build("2008-05", "2009-01", false, false)
            };

            var merge = TimeRangeUtil.MergeOverlaps(TimeRangeUtil.Sort(list));
            Assert.AreEqual( 2, merge.Count);
            Assert.AreEqual("2004", merge[1].StartDate.DateInSdmxFormat);
            Assert.AreEqual("2006", merge[1].EndDate.DateInSdmxFormat);
            Assert.AreEqual("2008-01", merge[0].StartDate.DateInSdmxFormat);
            Assert.AreEqual("2009-05", merge[0].EndDate.DateInSdmxFormat);

        }

        [Test]
        public void ShouldIntersect1()
        {
            var list1 = new ITimeRange[]
            {
                Build("2004", "2005", true, true),
                Build("2005", "2006", true, true),
                Build("2005-01","2005-01", true, true),
                Build("2008-01","2008-12", false, false),
                Build("2008-02", "2009-05", false, false),
                Build("2008-05", "2009-01", false, false)
            };
            var list2 = new ITimeRange[]
            {
                Build(null, "2006", true, true),
                Build("2008-05", "2008-10", false, false)
            };

            IList<ITimeRange> intersect = TimeRangeUtil.Sort( TimeRangeUtil.Intersect(list1, list2));
            Assert.AreEqual(2, intersect.Count);
            
            Assert.AreEqual("2004", intersect[0].StartDate.DateInSdmxFormat);
            Assert.AreEqual("2006", intersect[0].EndDate.DateInSdmxFormat);
            Assert.AreEqual("2008-05", intersect[1].StartDate.DateInSdmxFormat);
            Assert.AreEqual("2008-10", intersect[1].EndDate.DateInSdmxFormat);
        }

        [TestCase(TimeFormatEnumType.Year, 3)]
        [TestCase(TimeFormatEnumType.Month, 41)]
        public void ShouldEstimate(TimeFormatEnumType timeFormatEnumType, int expectedEstimate)
        {
            var list1 = new ITimeRange[]
            {
                Build("2004", "2005", true, true),
                Build("2005", "2006", true, true),
                Build("2005-01","2005-01", true, true),
                Build("2008-01","2008-12", false, false),
                Build("2008-02", "2009-05", false, false),
                Build("2008-05", "2009-01", false, false)
            };
            var list2 = new ITimeRange[]
            {
                Build(null, "2006", true, true),
                Build("2008-05", "2008-10", false, false)
            };

            Assert.AreEqual(expectedEstimate, TimeRangeUtil.Estimate(list1, list2, TimeFormat.GetFromEnum(timeFormatEnumType)));
        }
        [TestCase(TimeFormatEnumType.Month, 4)]
        public void ShouldEstimate2(TimeFormatEnumType timeFormatEnumType, int expectedEstimate)
        {
            var list1 = new ITimeRange[]
            {
                Build("2006-12-30", "2007-04-30", true, true)
            };
            var list2 = new ITimeRange[]
            {
                Build("1990-01-01", "2007-04-30", true, true)
            };

            Assert.AreEqual(expectedEstimate, TimeRangeUtil.Estimate(list1, list2, TimeFormat.GetFromEnum(timeFormatEnumType)));
        }
        [TestCase(TimeFormatEnumType.Month, 208)]
        public void ShouldEstimateNoQuery(TimeFormatEnumType timeFormatEnumType, int expectedEstimate)
        {
            var list1 = new ITimeRange[]
            {
            };
            var list2 = new ITimeRange[]
            {
                Build("1990-01-01", "2007-04-30", true, true)
            };

            Assert.AreEqual(expectedEstimate, TimeRangeUtil.Estimate(list1, list2, TimeFormat.GetFromEnum(timeFormatEnumType)));
        }


        [Test]
        public void ShouldIntersect2()
        {
            var list1 = new ITimeRange[]
            {
                Build("2004", "2005", true, true),
                Build("2005", "2006", true, true),
                Build("2005-01","2005-01", true, true),
                Build("2008-05", "2009-01", false, false)
            };
            var list2 = new ITimeRange[]
            {
                Build("2003", "2006", true, true),
                Build("2008-05", "2009-10", false, false)
            };

            IList<ITimeRange> intersect = TimeRangeUtil.Sort( TimeRangeUtil.Intersect(list1, list2));
            Assert.AreEqual(2, intersect.Count);
            
            Assert.AreEqual("2004", intersect[0].StartDate?.DateInSdmxFormat);
            Assert.AreEqual("2006", intersect[0].EndDate.DateInSdmxFormat);
            Assert.AreEqual("2008-05", intersect[1].StartDate.DateInSdmxFormat);
            Assert.AreEqual("2009-01", intersect[1].EndDate.DateInSdmxFormat);
        }

        [Test]
        public void ShouldIntersect3()
        {
            var list1 = new ITimeRange[]
            {
                Build("2004", "2005", true, true),
                Build("2005", "2006", true, true),
                Build("2005-01","2005-01", true, true),
                Build("2008-05", "2009-01", false, false)
            };
            var list2 = new ITimeRange[]
            {
                Build("2003", "2004", true, false),
                Build("2008-05", null, true, false)
            };

            IList<ITimeRange> intersect = TimeRangeUtil.Sort( TimeRangeUtil.Intersect(list1, list2));
            Assert.AreEqual(1, intersect.Count);
            
            Assert.AreEqual("2008-05", intersect[0].StartDate.DateInSdmxFormat);
            Assert.AreEqual("2009-01", intersect[0].EndDate.DateInSdmxFormat);
        }


        private static IEnumerable<TestCaseData> GetComparisonTestCases()
        {
            // SetName used to make Visual Studio Test Explorer work
            yield return new TestCaseData(Build("2004", "2005", true, true), Build("2005", "2006", true, true), -1).SetName("CompareTimeRange(1)");
            yield return new TestCaseData(Build("2004", "2005", true, true), Build("2005", "2006", false, true), -1).SetName("CompareTimeRange(2)");
            yield return new TestCaseData(Build("2004", "2005", true, true), Build("2005", "2006", false, false), -1).SetName("CompareTimeRange(3)");
            yield return new TestCaseData(Build("2004", "2005", true, true), Build("2005", "2006", true, false), -1).SetName("CompareTimeRange(4)");
            yield return new TestCaseData(Build("2004-04", "2005-08", true, true), Build("2005-04", "2005-08", true, true), -1).SetName("CompareTimeRange(5)");
            yield return new TestCaseData(Build("2004-04", "2005-08", true, true), Build("2004-04", "2005-08", true, true), 0).SetName("CompareTimeRange(6)");
            yield return new TestCaseData(Build("2014-04", "2015-08", true, true), Build("2004-04", "2005-08", true, true), 1).SetName("CompareTimeRange(7)");
            yield return new TestCaseData(Build("2004-04", "2005-08", false, true), Build("2004-04", "2005-08", true, true), 1).SetName("CompareTimeRange(8)");
            yield return new TestCaseData(Build("2004-04", "2005-08", true, true), Build("2004-04", "2005-08", false, true), -1).SetName("CompareTimeRange(9)");
            yield return new TestCaseData(Build("2004-04", "2005-08", true, true), Build("2004-04", "2005-08", false, true), -1).SetName("CompareTimeRange(10)");
            yield return new TestCaseData(Build(null, "2005-08", true, true), Build("2004-04", "2005-08", false, true), -1).SetName("CompareTimeRange(11)");
            yield return new TestCaseData(Build("2004-Q4", "2005-Q2", true, false), Build("2004-Q4", "2005-Q2", true, false), 0).SetName("CompareTimeRange(12)");
            yield return new TestCaseData(Build("2004-Q4", null, true, false), Build("2004-Q4", "2005-Q2", true, false), 1).SetName("CompareTimeRange(13)");
            yield return new TestCaseData(Build("2004-Q4", null, true, false), Build("2004-Q4", null, true, false), 0).SetName("CompareTimeRange(14)");
            yield return new TestCaseData(Build("2005-Q1", null, true, false), Build("2004-Q4", null, true, false), 1).SetName("CompareTimeRange(15)");
            yield return new TestCaseData(Build(null, "2005-Q1",  true, false), Build(null, "2004-Q4", true, false), 1).SetName("CompareTimeRange(16)");
        }

        private static ITimeRange Build(string startDate, string endDate, bool startInclusive, bool endInclusive)
        {
            var mutable = new TimeRangeMutableCore
            {
                StartDate = string.IsNullOrEmpty(startDate) ? null : new SdmxDateCore(startDate),
                EndDate = string.IsNullOrEmpty(endDate) ? null : new SdmxDateCore(endDate),
                IsStartInclusive = startInclusive,
                IsEndInclusive = endInclusive,
            };
            mutable.IsRange = mutable.StartDate != null && mutable.EndDate != null;
            return mutable.CreateImmutableInstance(null);
        }
    }
}
