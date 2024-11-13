// -----------------------------------------------------------------------
// <copyright file="TestSdmxJsonReadContentConstraintV2.cs" company="EUROSTAT">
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
namespace SdmxCoreTests.Format.Json.Reader.V2
{
    using NUnit.Framework;
    using SdmxCore.Io.Sdmx.Parsers;
    using SdmxCoreTests.Format.Json.Reader.Generic;
    using SdmxCoreTests.TestInstances;

    /// <summary> 
    /// Reads in SDMX-JSON version 2.0 format - the files are in src/test/resources/engine/structure/SdmxJsonV2/DataConstraint 
    /// and the names follow the test names, which are in the abstract supertype 
    /// </summary> 
    public class TestSdmxJsonReadContentConstraintV2 : AbstractTestReadingDataConstraint
    {

        public TestSdmxJsonReadContentConstraintV2() : base("SdmxJsonV2", SdmxJsonStructureReaderManagerV2.Instance)
        {
        }

        // Note: this test is placed in this class and NOT at the Abstract level, since Fusion Json does not 
        // currently support loading in against Attributes / Components
        [Test]
        public void TestCubeConstraintOnComponent()
        {
            AssertReader(TestContentConstraintInstances.GetCubeConstraintOnComponent());
        }
    }

}