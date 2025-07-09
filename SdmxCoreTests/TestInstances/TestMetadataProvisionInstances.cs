// -----------------------------------------------------------------------
// <copyright file="TestMetadataProvisionInstances.cs" company="EUROSTAT">
//   Date Created : 2025-07-07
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
namespace SdmxCoreTests.TestInstances
{
    using Org.Sdmxsource.Sdmx.Api.Constants;
    using Org.Sdmxsource.Sdmx.Api.Model.Objects.MetadataStructure;
    using Org.Sdmxsource.Sdmx.Api.Model.Objects.Reference;
    using Org.Sdmxsource.Sdmx.Util.Objects.Reference;
    using SdmxCoreTests.TestUtils;

    public class TestMetadataProvisionInstances
    {

        /// <summary> 
        /// Generates a metadataflow with a single target of type 'type' all other target properties are wildcarded 
        /// </summary>
        /// <param name=" type"> 
        /// </param> 
        public static IMetadataProvisionAgreement SingleWildcardTargetOfType(SdmxStructureEnumType type)
        {
            return TestMetadataProvisionUtil.GenerateProvision("ACY", "MDF", "DP1", new StructureReferenceImpl(SdmxStructureType.GetFromEnum(type)));
        }


        /// <summary> 
        /// Can link to anything 
        /// </summary> 
        public static IMetadataProvisionAgreement SingleWildcardAnyStructure()
        {
            return TestMetadataProvisionUtil.GenerateProvision("ACY", "MDF", "DP1", new StructureReferenceImpl(SdmxStructureType.GetFromEnum(SdmxStructureEnumType.Any)));
        }

        public static IMetadataProvisionAgreement SingleAbsoluteTargetOfType(SdmxStructureEnumType type)
        {
            return TestMetadataProvisionUtil.GenerateProvision("ACY", "MDF", "DP2", new StructureReferenceImpl("ACY", "TGT", "1.0.0", type));
        }

        public static IMetadataProvisionAgreement MultipleTargets()
        {
            IStructureReference ref1 = new StructureReferenceImpl("ACY", "DF1", "1.0.0", SdmxStructureEnumType.Dataflow);
            IStructureReference ref2 = new StructureReferenceImpl("ACY", "CL_REF_AREA", "1.0.0", SdmxStructureEnumType.Code, "UK");
            IStructureReference ref3 = new StructureReferenceImpl("ACY", "CS", "1.0.0", SdmxStructureEnumType.Concept, "INDICATOR");
            return TestMetadataProvisionUtil.GenerateProvision("ACY", "MDF", "DP3", ref1, ref2, ref3);
        }
    }

}