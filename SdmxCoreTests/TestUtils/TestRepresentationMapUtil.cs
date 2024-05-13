// -----------------------------------------------------------------------
// <copyright file="TestRepresentationMapUtil.cs" company="EUROSTAT">
//   Date Created : 2024-05-09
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

namespace SdmxCoreTests.TestUtils
{
    using Org.Sdmxsource.Sdmx.Api.Constants;
    using Org.Sdmxsource.Sdmx.Api.Model.Mutable.Mapping.V3;
    using Org.Sdmxsource.Sdmx.Api.Model.Objects.Reference;
    using Org.Sdmxsource.Sdmx.SdmxObjects.Model.Mutable.Mapping.V3;
    using Org.Sdmxsource.Sdmx.Util.Objects.Reference;

    /// <summary>
    ///  Used to generate test {@link IRepresentationMapObject} for test purposes
    /// </summary> 
    public class TestRepresentationMapUtil
    {

        public static IRepresentationMapMutableObject GenerateMap(IMaintainableRefObject reference, int sources, int targets)
        {
            return GenerateMap(reference, sources, targets, null);
        }

        /// <summary>  
        ///  Generates a structure map with the agencyid, id and verison from the {@link IMaintainableRefObject} 
        /// </summary>
        /// <param name=" reference"></param>
        /// <param name=" sources"> the number of source mappings (free text) that will be added </param>
        /// <param name=" sources"> the number of target mappings (free text) that will be added </param>
        /// <param name=" isCodelist"> null if no reference, true for codelist reference, false for valuelist reference </param>
        /// <returns>
        /// </returns> 
        public static IRepresentationMapMutableObject GenerateMap(IMaintainableRefObject reference, int sources, int targets, bool? isCodelist)
        {
            IRepresentationMapMutableObject mutableMap = new RepresentationMapMutableCore();
            mutableMap.AgencyId = reference.AgencyId;
            mutableMap.Id = reference.MaintainableId;
            mutableMap.Version = reference.Version;
            mutableMap.AddName("en", "Test: " + reference.MaintainableId);

            SdmxStructureEnumType st = !isCodelist.HasValue ? SdmxStructureEnumType.Null :
            isCodelist.Value ? SdmxStructureEnumType.CodeList : SdmxStructureEnumType.ValueList;
            for (int i = 0; i < sources; i++)
            {
                IStructureReference? sourceRef = st == SdmxStructureEnumType.Null ? null : new StructureReferenceImpl("ACY", "S" + i, "1.0", st);
                mutableMap.AddSourceRef(sourceRef);
            }
            for (int i = 0; i < targets; i++)
            {
                IStructureReference? targetRef = st == SdmxStructureEnumType.Null ? null : new StructureReferenceImpl("ACY", "T" + i, "1.0", st);
                mutableMap.AddTargetRef(targetRef);
            }

            return mutableMap;
        }

        /// <summary>
        ///  Single source to single target
        /// </summary>
        /// <param name=" sourceId"></param>
        /// <param name=" targetId"></param>
        /// <returns>
        /// </returns> 
        public static IRepresentationMapMutableObject GenerateMap(string acy, string id, string version)
        {
            IRepresentationMapMutableObject mutableMap = new RepresentationMapMutableCore();
            mutableMap.AgencyId = acy;
            mutableMap.Id = id;
            mutableMap.Version = version;
            mutableMap.AddName("en", "Test: " + id);
            return mutableMap;
        }

        /// <summary>
        ///  Adds a reference to a source codelist or value list
        /// </summary>
        /// <param name=" acy"></param>
        /// <param name=" id"></param>
        /// <param name=" version"></param>
        /// <param name=" isCodelist"> is true the source is a codelist otherwise it is a value list</param> 
        public static void AddSource(IRepresentationMapMutableObject mutableMap, string acy, string id, string version, bool isCodelist)
        {
            mutableMap.AddSourceRef(new StructureReferenceImpl(acy, id, version, isCodelist ? SdmxStructureEnumType.CodeList : SdmxStructureEnumType.ValueList));
        }

        /// <summary> 
        ///  Adds a reference to a target codelist or value list
        /// </summary>
        /// <param name=" acy"></param>
        /// <param name=" id"></param>
        /// <param name=" version"></param>
        /// <param name=" isCodelist"> is true the source is a codelist otherwise it is a value list</param> 
        public static void AddTarget(IRepresentationMapMutableObject mutableMap, string acy, string id, string version, bool isCodelist)
        {
            mutableMap.AddTargetRef(new StructureReferenceImpl(acy, id, version, isCodelist ? SdmxStructureEnumType.CodeList : SdmxStructureEnumType.ValueList));
        }

        /// <summary>
        ///  Creates a mapping from the source value to the target
        /// </summary>
        /// <param name=" mutableMap"></param>
        /// <param name=" values"> 
        ///  - a list of values to map starting with the source Value(s) and then target Value(s) e.g. if there are 2 source values in the mapping and one target then values
        ///  could look like:  "SOURCE1", "SOURCE2", "MAPPED_OUTPUT"</param>
        /// <returns>
        /// </returns> 
        public static IMappedRelationshipMutableObject MapValues(IRepresentationMapMutableObject mutableMap, params string[] values)
        {
            int sources = mutableMap.SourceRef.Count;

            IMappedRelationshipMutableObject mappedRelationship = mutableMap.AddMappedRelationship();
            int i = 0;
            foreach (string value in values)
            {
                if (i < sources)
                {
                    IMappedValueMutableObject mappedValueMutable = mappedRelationship.AddSourceValue();
                    mappedValueMutable.Value = value;
                    mappedValueMutable.RegEx = value.StartsWith("^");                                                        
                }
                else
                {
                    mappedRelationship.AddTargetValue(value);
                }
                i++;
            }
            //		mappedRelationship.addTargetValue(target).addSourceValue().setValue(source).setRegEx(source.startsWith("^"));
            return mappedRelationship;
        }

        /// <summary>
        ///  Creates a mapping from the source value to the targets
        /// </summary>
        /// <param name=" mutableMap"></param>
        /// <param name=" source"> if it starts with a ^ the mapped source will say it is a regex </param>
        /// <param name=" target"></param>
        /// <returns>
        /// </returns> 
        public static IMappedRelationshipMutableObject MapValuesMultiTarget(IRepresentationMapMutableObject mutableMap, string source, params string[] target)
        {
            IMappedRelationshipMutableObject mappedRelationship = mutableMap.AddMappedRelationship();
            foreach (string currentTarget in target)
            {
                mappedRelationship.AddTargetValue(currentTarget);
            }
            IMappedValueMutableObject mappedValueMutable = mappedRelationship.AddSourceValue();
            mappedValueMutable.Value = source;
            mappedValueMutable.RegEx = source.StartsWith("^");
            return mappedRelationship;
        }

        /// <summary> 
        ///  Creates a mapping from the source values to the target
        /// </summary>
        /// <param name=" mutableMap"></param>
        /// <param name=" target"></param>
        /// <param name=" source"></param>
        /// <returns>
        /// </returns> 
        public static IMappedRelationshipMutableObject MapValuesMultiSource(IRepresentationMapMutableObject mutableMap, string target, params string[] source)
        {
            IMappedRelationshipMutableObject mappedRelationship = mutableMap.AddMappedRelationship();
            foreach (string currentSource in source)
            {
                IMappedValueMutableObject mappedValueMutable = mappedRelationship.AddSourceValue();
                mappedValueMutable.Value = currentSource;
                mappedValueMutable.RegEx = currentSource.StartsWith("^");
            }
            mappedRelationship.AddTargetValue(target);
            return mappedRelationship;
        }
    }

}