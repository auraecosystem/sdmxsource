// -----------------------------------------------------------------------
// <copyright file="TestSdmxDateImplStaticConstructor.cs" company="EUROSTAT">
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

namespace Org.Sdmxsource.Sdmx.Sdmxobjects.Model.Objects.Base
{
    using System;
    using NUnit.Framework;
    using Org.Sdmxsource.Sdmx.SdmxObjects.Model.Objects.Base;

    [TestFixture]
    public class TestSdmxDateImplStaticConstructor
    {
        [TestCase("2005-01", 2005, 1, 31)]
        [TestCase("2005", 2005, 12, 31)]
        [TestCase("2005-12-31", 2005, 12, 31)]
        public void ShouldExclusiveStartHaveEndPeriod(string inputPeriod, int expectedYear, int expectedMonth, int expectedDayOfMonth)
        {
            var inputDate = SdmxDateCore.AsExclusiveStartPeriod(inputPeriod);
            Assert.AreEqual(inputDate.DateWithOffset, inputDate.LastMomentOfPeriod);

            var offsetDateTime = new DateTimeOffset(inputDate.DateWithOffset.Ticks, TimeSpan.Zero);

            var expectedDateTime = new DateTimeOffset(
                expectedYear,
                expectedMonth,
                expectedDayOfMonth, offsetDateTime.Hour, offsetDateTime.Minute, offsetDateTime.Second,
                TimeSpan.Zero);
            Assert.AreEqual(inputDate.DateWithOffset, expectedDateTime);
        }

        [TestCase("2005-01", 2005, 1, 1)]
        [TestCase("2005", 2005, 1, 1)]
        [TestCase("2005-12-31", 2005, 12, 31)]
        public void ShouldInclusiveStartHaveStartPeriod(string inputPeriod, int expectedYear, int expectedMonth, int expectedDayOfMonth)
        {
            var inputDate = SdmxDateCore.AsInclusiveStartPeriod(inputPeriod);
            Assert.AreEqual(inputDate.DateWithOffset, inputDate.FirstMomentOfPeriod);

            var offsetDateTime = new DateTimeOffset(inputDate.DateWithOffset.Ticks, TimeSpan.Zero);

            var expectedDateTime = new DateTimeOffset(
                expectedYear,
                expectedMonth,
                expectedDayOfMonth, offsetDateTime.Hour, offsetDateTime.Minute, offsetDateTime.Second,
                TimeSpan.Zero);
            Assert.AreEqual(inputDate.DateWithOffset, expectedDateTime);
        }

        [TestCase("2005-01", 2005, 1, 1)]
        [TestCase("2005", 2005, 1, 1)]
        [TestCase("2005-12-31", 2005, 12, 31)]
        public void ShouldExclusiveEndHaveStartPeriod(string inputPeriod, int expectedYear, int expectedMonth, int expectedDayOfMonth)
        {
            var inputDate = SdmxDateCore.AsExclusiveEndPeriod(inputPeriod);
            Assert.AreEqual(inputDate.DateWithOffset, inputDate.FirstMomentOfPeriod);

            var offsetDateTime = new DateTimeOffset(inputDate.DateWithOffset.Ticks, TimeSpan.Zero);

            var expectedDateTime = new DateTimeOffset(
                expectedYear,
                expectedMonth,
                expectedDayOfMonth, offsetDateTime.Hour, offsetDateTime.Minute, offsetDateTime.Second,
                TimeSpan.Zero);
            Assert.AreEqual(inputDate.DateWithOffset, expectedDateTime);
        }

        [TestCase("2005-01", 2005, 1, 31)]
        [TestCase("2005", 2005, 12, 31)]
        [TestCase("2005-12-31", 2005, 12, 31)]
        public void ShouldInclusiveEndHaveEndPeriod(string inputPeriod, int expectedYear, int expectedMonth, int expectedDayOfMonth)
        {
            var inputDate = SdmxDateCore.AsInclusiveEndPeriod(inputPeriod);
            Assert.AreEqual(inputDate.DateWithOffset, inputDate.LastMomentOfPeriod);

            var offsetDateTime = new DateTimeOffset(inputDate.DateWithOffset.Ticks, TimeSpan.Zero);

            var expectedDateTime = new DateTimeOffset(
                expectedYear,
                expectedMonth,
                expectedDayOfMonth, offsetDateTime.Hour, offsetDateTime.Minute, offsetDateTime.Second,
                TimeSpan.Zero);
            Assert.AreEqual(inputDate.DateWithOffset, expectedDateTime);
        }
    }

}