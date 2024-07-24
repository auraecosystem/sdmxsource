// -----------------------------------------------------------------------
// <copyright file="AbstractTestReadingCodelist.cs" company="EUROSTAT">
//   Date Created : 2024-07-22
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
    using Org.Sdmxsource.Sdmx.Api.Constants;
    using SdmxCoreTests.TestInstances;
    public abstract class AbstractTestReadingCodelist : AbstractReaderTests
    {
        public AbstractTestReadingCodelist(SdmxSchema version, IStaxStructureReaderEngine writer)
                : base(SdmxStructureEnumType.CodeList, version, writer)
        {
        }


        [Test]
        public void TestGeographicSingleFeature()
        {
            AssertReader(TestGeographicCodelistInstances.GeographicCodelist);
        }

        [Test]
        public void TestGeographicMultipleFeature()
        {
            AssertReader(TestGeographicCodelistInstances.GeographicCodelists);
        }

        [Test]
        public void TestMultipleMixed()
        {
            AssertReader(TestGeographicCodelistInstances.GeographicCodelist,
                TestCodelistInstances.GetSexWithHierarchy(),
                 TestGeoGridCodelistInstances.GetSingleGeoCode());  //TestCodelistInstances.GetActivityWithDescriptions()
        }

        [Test]
        public void TestGeoGridSingleCode()
        {
            AssertReader(TestGeoGridCodelistInstances.GetSingleGeoCode());
        }

        [Test]
        public void TestCodelistExtended()
        {
            AssertReader(TestCodelistInstances.GetTestCodelistExtended());
        }

        [Test]
        public void TestDiscriminatedUnion()
        {
            AssertReader(TestCodelistInstances.GetTestDiscriminatedUnion());
        }



        [Test]
        public void TestGeospatialGeographicCodelist()
        {
            AssertReader(TestGeographicCodelistInstances.GetGeospatialGeographicCodelist());
        }

    }

}