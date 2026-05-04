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

using Io.Sdmx.Format.Ml.Api.Engine;
using NUnit.Framework;
using Org.Sdmxsource.Sdmx.Api.Constants;
using Org.Sdmxsource.Sdmx.Api.Model.Mutable.Mapping.V3;
using Org.Sdmxsource.Sdmx.Api.Model.Objects.Mapping.V3;
using Org.Sdmxsource.Sdmx.SdmxObjects.Model.Mutable.Base;
using Org.Sdmxsource.Sdmx.SdmxObjects.Model.Mutable.Mapping.V3;
using Org.Sdmxsource.Sdmx.Util.Objects.Reference;
using SdmxCore.Io.Sdmx.Parsers;
using SdmxCoreTests.TestInstances;
using SdmxCoreTests.TestUtils;

namespace SdmxCoreTests.Format.Json.Reader.Generic
{
    public abstract class AbstractTestReadingHierarchy : AbstractReaderTests
    {

        public AbstractTestReadingHierarchy(string format, IJsonStructureReaderManager writer)
           : base(SdmxStructureEnumType.HierarchyV30, format, writer)
        {
        }

        [Test]
        public void TestHierarchy()
        {
            AssertReader(TestHierarchyInstances.GetHierarchy());
        }

        [Test]
        public void TestHCL()
        {
            AssertReader(TestHierarchyInstances.TestHCL());
        }

        [Test]
        public void TestLevels()
        {
            AssertReader(TestHierarchyInstances.TestLevels());
        }

        [Test]
        public void TestFormalLevels()
        {
            AssertReader(TestHierarchyInstances.TestFormalLevels());
        }

        [Test]
        public void TestMultipleHCLs()
        {
            AssertReader(TestHierarchyInstances.TestMultipleHCLs());
        }
    }
}