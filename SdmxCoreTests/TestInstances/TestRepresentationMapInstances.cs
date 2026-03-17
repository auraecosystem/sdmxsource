// -----------------------------------------------------------------------
// <copyright file="TestRepresentationMapInstances.cs" company="EUROSTAT">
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

using Org.Sdmxsource.Sdmx.Api.Constants;
using Org.Sdmxsource.Sdmx.Api.Model.Mutable.Mapping.V3;
using Org.Sdmxsource.Sdmx.Api.Model.Objects.Base;
using Org.Sdmxsource.Sdmx.Api.Model.Objects.Mapping.V3;
using Org.Sdmxsource.Sdmx.SdmxObjects.Model.Mutable.Mapping.V3;
using Org.Sdmxsource.Sdmx.Util.Objects.Reference;
using SdmxCoreTests.TestUtils;

namespace SdmxCoreTests.TestInstances
{
    public class TestRepresentationMapInstances
    {

        /// <summary>   
        ///    Source IDictionary has a Component which maps directly to one other component and the representation maps are 1:1    
        ///    Example   
        ///    COUNTRY => REF_AREA   
        ///    GB => GBR   
        ///    US => USA    
        ///    FR => FRA 
        /// </summary>
        /// <param name="isValueList"> null if no reference, true for valuelist reference, false for codelist reference </param> 
        public static IRepresentationMapObject Get1To1Mapping(bool? isValuelist)
        {
            IRepresentationMapMutableObject repMap = TestRepresentationMapUtil.GenerateMap(new MaintainableRefObjectImpl("ACY", "ONE2ONE_REPMAP", "1.0.0"), 1, 1, isValuelist);
            TestRepresentationMapUtil.MapValues(repMap, "GB", "GBR");
            TestRepresentationMapUtil.MapValues(repMap, "US", "USA");
            TestRepresentationMapUtil.MapValues(repMap, "FR", "FRA");
            return repMap.ImmutableInstance;
        }

        /// <summary> 
        /// Source mapping contains a rule that maps a single source code to multiple dimension outputs 
        /// SERIES_CODE  => FREQ,  REF_AREA,  INDICATOR,  DOMAIN
        ///  A => A  UK   EMP   EMPL 
        ///  B => A  UK   UEMP  EMPL 
        ///  C => M  UK   EMP   EMPL
        ///  D => M  UK   UEMP  EMPL 
        ///  E => A  FR   EMP   EMPL 
        ///  F => A  FR   UEMP  EMPL
        ///  G => A  UK   HOL   LES
        ///  H => A  FR   HOL   LES 
        ///  I => A  DE   HOL   LES
        /// </summary> 
        public static IRepresentationMapObject GetMultiTargetMapping()
        {
            IRepresentationMapMutableObject repMap = TestRepresentationMapUtil.GenerateMap(new MaintainableRefObjectImpl("ACY", "ONE2MANY_REPMAP", "1.0.0"), 1, 4);

            TestRepresentationMapUtil.MapValues(repMap, "A", "A", "UK", "EMP", "EMPL");
            TestRepresentationMapUtil.MapValues(repMap, "B", "A", "UK", "UEMP", "EMPL");
            TestRepresentationMapUtil.MapValues(repMap, "C", "M", "UK", "EMP", "EMPL");
            TestRepresentationMapUtil.MapValues(repMap, "D", "M", "UK", "UEMP", "EMPL");
            TestRepresentationMapUtil.MapValues(repMap, "E", "A", "FR", "EMP", "EMPL");
            TestRepresentationMapUtil.MapValues(repMap, "F", "A", "FR", "UEMP", "EMPL");
            TestRepresentationMapUtil.MapValues(repMap, "G", "A", "UK", "HOL", "LES");
            TestRepresentationMapUtil.MapValues(repMap, "H", "A", "FR", "HOL", "LES");
            TestRepresentationMapUtil.MapValues(repMap, "I", "A", "DE", "HOL", "LES");
            return repMap.ImmutableInstance;
        }

        public static IRepresentationMapObject GetRegEx()
        {
            IRepresentationMapMutableObject map = TestRepresentationMapUtil.GenerateMap(new MaintainableRefObjectImpl("ACY", "ID", "1.0.0"), 1, 1);
            TestRepresentationMapUtil.MapValues(map, "GB", "GBR").SourceValue[0].RegEx = true ;
            TestRepresentationMapUtil.MapValues(map, "US", "USA");
            return map.ImmutableInstance;
        }

        public static IRepresentationMapObject GetSubstringWithRegex()
        {
            IRepresentationMapMutableObject map = TestRepresentationMapUtil.GenerateMap(new MaintainableRefObjectImpl("ACY", "ID", "1.0.0"), 1, 1);          
            var test1 = TestRepresentationMapUtil.MapValues(map, "GB", "GBR").SourceValue[0];
            test1.StartIndex = 1;
            test1.RegEx = true;


            var test2 = TestRepresentationMapUtil.MapValues(map, "US", "USA").SourceValue[0];
            test2.EndIndex = 3;
            test2.RegEx = true;

            var test3 = TestRepresentationMapUtil.MapValues(map, "FR", "FRA").SourceValue[0];
            test3.StartIndex = 1;
            test3.RegEx = true;
            test3.EndIndex = 3;
            
            return map.ImmutableInstance;
        }

        public static IRepresentationMapObject GetMappingWithValidity()
        {
            IRepresentationMapMutableObject repMap = TestRepresentationMapUtil.GenerateMap(new MaintainableRefObjectImpl("ACY", "ONE2MANY_REPMAP", "1.0.0"), 1, 1);
            var map1 = repMap.AddMappedRelationship();
            map1.ValidTo = "2008-S2";
            map1.AddSourceValue().Value = "C";
            map1.AddTargetValue("Cx");

            var map2 = repMap.AddMappedRelationship();
            map2.ValidFrom = "2009";
            map2.AddTargetValue("Cxx");
            map2.AddSourceValue().Value = "C";
           
            return repMap.ImmutableInstance;
        }

        /// <summary> 
        /// </summary>
        /// <param name="isValuelist"></param>
        /// <returns>
        ///  a reverse of getMultiTargetMapping
        /// </returns> 
        public static IRepresentationMapObject GetMultiSourceMapping()
        {
            RepresentationMapMutableCore mutableInstance = (RepresentationMapMutableCore)GetMultiTargetMapping().MutableInstance;
            return mutableInstance.ReverseMapping(null).ImmutableInstance;    
        }
        internal static IRepresentationMapObject GetGitHubSample()
        {
            RepresentationMapMutableCore repMap =
                (RepresentationMapMutableCore)TestRepresentationMapUtil.GenerateMap(
                    new MaintainableRefObjectImpl("A.A", "$", "0.0"),
                    1,
                    1,
                    false);

            repMap.ExternalReference = TertiaryBool.ParseBoolean(true);
            //repMap.StartDate = /* parsed date object */;
            //repMap.EndDate = /* parsed date object */;

            repMap.AddName("en-GB-oed", "a");
            repMap.AddDescription("en-GB-oed", "a");

            var mapping = repMap.AddMappedRelationship();
            mapping.ValidFrom = "2017-11-16T11:04:00Z";
            mapping.ValidTo = "2017-11-16T11:04:00Z";

            var sourceValue = mapping.AddSourceValue();
            sourceValue.Value = "ABC";
            sourceValue.StartIndex = 92034568;
            sourceValue.RegEx = false;
            sourceValue.EndIndex = 55653822;

            mapping.AddTargetValue("ut eu ad aute in");

            return repMap.ImmutableInstance;
            
        }
    }
}

