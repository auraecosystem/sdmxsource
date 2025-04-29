// -----------------------------------------------------------------------
// <copyright file="AbstractTestReadingDataConstraint.cs" company="EUROSTAT">
//   Date Created : 2024-11-11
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
namespace SdmxCoreTests.Format.Json.Reader.Generic
{

    using NUnit.Framework;
    using Org.Sdmxsource.Sdmx.Api.Constants;
    using SdmxCore.Io.Sdmx.Parsers;
    using SdmxCoreTests.TestInstances;

    public abstract class AbstractTestReadingDataConstraint : AbstractReaderTests
    {

        public AbstractTestReadingDataConstraint(string format, IJsonStructureReaderManager writer) : base(SdmxStructureEnumType.ContentConstraint, format, writer)
        {
        }

        [Test]
        public void TestActualConstraint()
        {
            AssertReader(TestContentConstraintInstances.GetActualConstraint());
        }

        [Test]
        public void TestCascade()
        {
            AssertReader(TestContentConstraintInstances.GetCascade(true));
        }

        [Test]
        public void TestCubeConstraintWithValidity()
        {
            AssertReader(TestContentConstraintInstances.GetCubeConstraintWithValidity(true));
        }

        [Test]
        public void TestCubesRemovePrefix()
        {
            AssertReader(TestContentConstraintInstances.GetCubesRemovePrefix());
        }

        [Test]
        public void TestSeriesRemovePrefix()
        {
            AssertReader(TestContentConstraintInstances.GetSeriesRemovePrefix());
        }

        [Test]
        public void TestMultipleCubes()
        {
            AssertReader(TestContentConstraintInstances.GetMultipleCubes());
        }

        [Test]
        public void TestSeriesConstraint()
        {
            AssertReader(TestContentConstraintInstances.GetSeriesConstraint());
        }

        [Test]
        public void TestSeriesConstraintWithAttrValues()
        {
            AssertReader(TestContentConstraintInstances.GetSeriesConstraintWithAttrValues());
        }

        [Test]
        public void TestSeriesConstraintWithMultiValues()
        {
            AssertReader(TestContentConstraintInstances.GetSeriesConstraintWithMultiValues());
        }

        [Test]
        public void TestSeriesConstraintWithValidity()
        {           
            AssertReader(TestContentConstraintInstances.GetSeriesConstraintWithValidity());
        }


        /// <summary>
        /// Test parsing of time ranges from JSON.
        /// 
        /// Originally, the JsonTextReader automatically parsed ISO 8601 date strings (e.g., "1990-01-01T00:00:00")
        /// into DateTime objects, resulting in GetValueAsString() returning a reformatted date (e.g., "1/1/1990 12:00:00 AM").
        /// 
        /// This caused parsing to behave differently between environments.
        /// 
        /// To fix this, DateParseHandling was set to None, ensuring that GetValueAsString()
        /// always returns the raw JSON string without automatic DateTime conversion.
        /// 
        /// Parsing is now explicitly controlled and consistent across platforms.
        /// </summary>
        [Test]
        public void TestTimeRange()
        {
            AssertReader(TestContentConstraintInstances.GetTimeRange());
        }

    }

}