// -----------------------------------------------------------------------
// <copyright file="TestStructureMapUtil.cs" company="EUROSTAT">
//   DateTime Created : 2024-04-25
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

namespace SdmxCoreTests.TestUtils
{
    using Org.Sdmxsource.Sdmx.Api.Constants;
    using Org.Sdmxsource.Sdmx.Api.Model.Mutable.Mapping;
    using Org.Sdmxsource.Sdmx.Api.Model.Objects.Reference;
    using Org.Sdmxsource.Sdmx.SdmxObjects.Model.Mutable.Mapping;
    using Org.Sdmxsource.Sdmx.Util.Objects.Reference;

    // Assume similar StructureReferenceBean and SDMX_STRUCTURE_TYPE definitions are present

    // Assume some interfaces like IComponentMapMutableBean, IStructureMapMutableBean are defined elsewhere

    // Assume StructureMapMutableBean class is similar to IStructureMapMutableBean interface

    // Assume similar StructureMapBean and MaintainableBean classes are defined elsewhere

    public class TestStructureMapUtil
    {
        public static readonly IStructureReference SOURCE_DSD_REF = new StructureReferenceImpl("SOURCE_ACY", "SOURCE_DSD", "1.0", SdmxStructureEnumType.Dsd);
        public static readonly IStructureReference TARGET_DSD_REF = new StructureReferenceImpl("TARGET_ACY", "TARGET_DSD", "1.0", SdmxStructureEnumType.Dsd);
        public static readonly IStructureReference SOURCE_FLOW_REF = new StructureReferenceImpl("SOURCE_ACY", "SOURCE_FLOW", "1.0", SdmxStructureEnumType.Dataflow);
        public static readonly IStructureReference TARGET_FLOW_REF = new StructureReferenceImpl("TARGET_ACY", "TARGET_FLOW", "1.0", SdmxStructureEnumType.Dataflow);

        public static IStructureMapV3Mutable GenerateMap(bool isDSDSource)
        {
            var mutableMap = new StructureMapV3MutableCore();
            mutableMap.AgencyId = "ACY";
            mutableMap.Id = "ID";
            mutableMap.Version = "1.0.0";
            mutableMap.AddName("en", "Test");
            mutableMap.SetSourceRef(isDSDSource ? SOURCE_DSD_REF : SOURCE_FLOW_REF);
            mutableMap.SetTargetRef(isDSDSource ? TARGET_DSD_REF : TARGET_FLOW_REF);
            return mutableMap;
        }

        public static IStructureReference AddComponentMap(IStructureMapV3Mutable mutableMap, string source, string target, bool includeRepMap)
        {
            return AddComponentMap(mutableMap, source, target, includeRepMap, false);
        }

        public static IStructureReference AddComponentMap(IStructureMapV3Mutable mutableMap, string source, string target, bool includeRepMap, bool isRequired)
        {
            var compMap = mutableMap.AddComponentMap();
            compMap.AddSourceComponent(source).AddTargetComponent(target);
            if (includeRepMap)
            {
                return AddRepresentationMap(compMap);
            }
            return null;
        }

        public static IStructureReference AddMultiSourceComponentMap(IStructureMapV3Mutable mutableMap, string target, bool includeRepMap, params string[] sources)
        {
            var compMap = mutableMap.AddComponentMap();
            compMap.AddTargetComponent(target);
            foreach (string currentSource in sources)
            {
                compMap.AddSourceComponent(currentSource);
            }
            if (includeRepMap)
            {
                return AddRepresentationMap(compMap);
            }
            return null;
        }

        public static IStructureReference AddMultiTargetComponentMap(IStructureMapV3Mutable mutableMap, string source, bool includeRepMap, params string[] targets)
        {
            var compMap = mutableMap.AddComponentMap();
            compMap.AddSourceComponent(source);
            foreach (string currentTarget in targets)
            {
                compMap.AddTargetComponent(currentTarget);
            }
            if (includeRepMap)
            {
                return AddRepresentationMap(compMap);
            }
            return null;
        }

        private static IStructureReference AddRepresentationMap(IComponentMapV3MutableObject compMap)
        {
            string repMapId = string.Join("_", compMap.SourceComponents) + "_" + string.Join("_", compMap.TargetComponents);
            var repMaRef = new StructureReferenceImpl("ACY", repMapId, "1.0", SdmxStructureEnumType.RepresentationMapV30);
            compMap.SetRepresentationMapRef(repMaRef);
            return repMaRef;
        }
    }

}
