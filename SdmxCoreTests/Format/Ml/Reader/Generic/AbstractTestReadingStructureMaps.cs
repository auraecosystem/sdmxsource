// -----------------------------------------------------------------------
// <copyright file="AbstractTestReadingStructureMaps.cs" company="EUROSTAT">
//   Date Created : 2023-04-26
//   Copyright (c) 2012, 2016 by the European Union. 
//     All rights reserved. This program and the accompanying materials are made
//    available under the terms of the GNU Lesser General Public License v 3.0
//    which accompanies this distribution, and is available at
//    http://www.gnu.org/licenses/lgpl.html
//     This file is part of SdmxAPI.
//     SdmxAPI is free software: you can redistribute it and/or modify
//     it under the terms of the GNU Lesser General Public License as published by
//     the Free Software Foundation, either version 3 of the License, or
//     (at your option) any later version.
//     SdmxAPI is distributed in the hope that it will be useful,
//     but WITHOUT ANY WARRANTY; without even the implied warranty of
//     MERCHANTABILITY or FITNESS FOR A PARTICULAR PURPOSE.  See the
//     GNU Lesser General Public License for more details.
//     You should have received a copy of the GNU Lesser General Public License
//     along with SdmxAPI.  If not, see <http://www.gnu.org/licenses/>.
//     Contributors:
//     Metadata Technology - initial API and implementation
// </copyright>
// -----------------------------------------------------------------------

namespace SdmxCoreTests.Format.Ml.Reader.Generic
{
    using Io.Sdmx.Format.Ml.Api.Engine;
    using NUnit.Framework;
    using SdmxCoreTests.Format.Ml.Reader;
    using Org.Sdmxsource.Sdmx.Api.Constants;
    using SdmxCoreTests.TestInstances;
    using SdmxCoreTests.TestUtils;

    public abstract class AbstractTestReadingStructureMaps : AbstractReaderTests
    {
        protected AbstractTestReadingStructureMaps(SdmxSchema version, IStaxStructureReaderEngine writer)
           : base(SdmxStructureEnumType.StructureMapV30, version, writer)
        {
        }


        [Test]
        public void TestSimpleComponentMaps()
        {
            var mutableMap = TestStructureMapUtil.GenerateMap(true);
            TestStructureMapUtil.AddComponentMap(mutableMap, "IN", "OUT", false, false);
            TestStructureMapUtil.AddComponentMap(mutableMap, "IN_2", "OUT_2", true, false);
            AssertReader(mutableMap.ImmutableInstance);
        }

        [Test]
        public void TestMultiSourceComponentMaps()
        {
            var mutableMap = TestStructureMapUtil.GenerateMap(true);
            TestStructureMapUtil.AddMultiSourceComponentMap(mutableMap, "OUT", false, "INA", "INB", "INC");
            AssertReader(mutableMap.ImmutableInstance);
        }

        [Test]
        public void TestMultiTargetComponentMaps()
        {
            var mutableMap = TestStructureMapUtil.GenerateMap(true);
            TestStructureMapUtil.AddMultiTargetComponentMap(mutableMap, "IN", false, "OUTA", "OUTB", "OUTC");
            AssertReader(mutableMap.ImmutableInstance);
        }

        [Test]
        public void TestTimePatternMap1FreqId()
        {
            var mutableMap = TestStructureMapUtil.GenerateMap(true);
            var pattern = mutableMap.AddTimePatternMap();
            pattern.Pattern = "MMM YYYY";
            pattern.OutputFrequencyId = "M";
            pattern.SourceComponent = "D2";
            pattern.TargetComponent = "D2";
            AssertReader(mutableMap.ImmutableInstance);
        }

        [Test]
        public void TestTimePatternMap2FreqId()
        {
            var mutableMap = TestStructureMapUtil.GenerateMap(true);
            var pattern = mutableMap.AddTimePatternMap();
            pattern.Pattern = "MM-YYYY";
            pattern.OutputFrequencyId = "A";
            pattern.SourceComponent = "D2";
            pattern.TargetComponent = "D2";
            AssertReader(mutableMap.ImmutableInstance);
        }

        [Test]
        public void TestTimePatternMapFreqDim()
        {
            var mutableMap = TestStructureMapUtil.GenerateMap(true);
            var pattern = mutableMap.AddTimePatternMap();
            pattern.Pattern = "MM-YYYY";
            pattern.OutputFrequencyId = "FREQ";
            pattern.SourceComponent = "TIME_IN";
            pattern.TargetComponent = "TIME_OUT";
            AssertReader(mutableMap.ImmutableInstance);
        }

        [Test]
        public void TestTimePatternMapPeriodResolution()
        {
            var mutableMap = TestStructureMapUtil.GenerateMap(true);
            var pattern = mutableMap.AddTimePatternMap();
            pattern.Pattern = "MM-YYYY";
            pattern.OutputFrequencyId = "FREQ";
            pattern.SourceComponent = "TIME_IN";
            pattern.TargetComponent = "TIME_OUT";
            pattern.PeriodResolution = PERIOD_POSITION.MIDPERIOD;
            AssertReader(mutableMap.ImmutableInstance);
        }

        [Test]
        public void TestEpochMapMillis()
        {
            var mutableMap = TestStructureMapUtil.GenerateMap(true);
            var epoch = mutableMap.AddEpochMap();
            epoch.BasePeriod = "1970";
            epoch.EpochInterval = EPOCH.MILLISECOND;
            epoch.OutputFrequencyId = "FREQ";
            epoch.SourceComponent = "TIME_IN";
            epoch.TargetComponent = "TIME_OUT";
            epoch.PeriodResolution = PERIOD_POSITION.STARTOFPERIOD;
            AssertReader(mutableMap.ImmutableInstance);
        }

        [Test]
        public void TestFixedOutput()
        {
            var mutableMap = TestStructureMapUtil.GenerateMap(true);
            mutableMap.AddFixedOutput("OUT", "FIXED");
            AssertReader(mutableMap.ImmutableInstance);
        }

        [Test]
        public void TestFixedInput()
        {
            var mutableMap = TestStructureMapUtil.GenerateMap(true);
            mutableMap.AddFixedInput("IN", "FIXED");
            AssertReader(mutableMap.ImmutableInstance);
        }
    }
}
