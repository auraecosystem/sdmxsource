/*******************************************************************************
 *  This software and the accompanying materials of the FMR tools are licensed under the
 *  Apache Licence, version 2.0 (the “Licence”) which accompanies the distribution and is
 *  available at: http://www.apache.org/licenses/LICENSE-2.0
 *  You may not use this file except in compliance with the Licence.
 *  This file is part of the FMR tools and source code libraries.
 *  The software is distributed on an “AS IS” BASIS, WITHOUT WARRANTIES OR
 *  CONDITIONS OF ANY KIND, either express or implied. See the Apache 2.0 Licence for
 *  more details regarding permissions and limitations under the Licence.
 * Copyright © 2022, Bank for International Settlements
 ******************************************************************************/

namespace SdmxCoreTests.Format.Json.Reader.Generic
{
    using NUnit.Framework;
    using Org.Sdmxsource.Sdmx.Api.Constants;
    using SdmxCore.Io.Sdmx.Parsers;
    using SdmxCoreTests.TestInstances;

    public abstract class AbstractTestReadingStructureMap : AbstractReaderTests
    {

        public AbstractTestReadingStructureMap(string format, IJsonStructureReaderManager writer) : base(SdmxStructureEnumType.StructureMapV30, format, writer)
        {
        }

        [Test]
        public void TestMultiTargetCoded()
        {
            AssertReader(TestStructureMapInstances.GetMultiTargetMapping("MAP", true));
        }

        [Test]
        public void TestMultiTargetNonCoded()
        {
            AssertReader(TestStructureMapInstances.GetMultiTargetMapping("MAP", false));
        }

        [Test]
        public void TestOne2Many()
        {
            AssertReader(TestStructureMapInstances.GetOne2ManySeriesCodeMap("MAP", false));
        }

        [Test]
        public void TestSingleComponentMap()
        {
            AssertReader(TestStructureMapInstances.GetSingleCompoentMap("MAP", true));
        }

        [Test]
        public void TestMultiTargetNoRepMap()
        {
            AssertReader(TestStructureMapInstances.GetMultiTargetMapping("MAP", false));
        }

        [Test]
        public void TestMultiTargetWithRepMap()
        {
            AssertReader(TestStructureMapInstances.GetMultiTargetMapping("MAP", true));
        }

        [Test]
        public void TestFixedValueMap()
        {
            AssertReader(TestStructureMapInstances.GetFixedValueMap("MAP"));
        }

        [Test]
        public void TestTimPatternMapping()
        {
            AssertReader(TestStructureMapInstances.GetTimPatternMapping("MAP"));
        }

        [Test]
        public void TestEpochMapOutputFreqDim()
        {
            AssertReader(TestStructureMapInstances.GetEpochMapOutputFreqDim("MAP"));
        }

        [Test]
        public void TestEpochMapOutputFreqId()
        {
            AssertReader(TestStructureMapInstances.GetEpochMapOutputFreqId("MAP"));
        }
    }

}