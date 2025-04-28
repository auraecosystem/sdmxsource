// -----------------------------------------------------------------------
// <copyright file="TestStructureMapInstances.cs" company="EUROSTAT">
//   Date Created : 2025-04-24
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
    using Org.Sdmxsource.Sdmx.Api.Model.Mutable.Mapping;
    using Org.Sdmxsource.Sdmx.Api.Model.Objects.Mapping;
    using SdmxCoreTests.TestUtils;

    public class TestStructureMapInstances
    {

        /// <summary> 
        /// </summary>
        /// <returns>
        /// maps COUNTRY to REF_AREA 
        /// </returns> 
        public static IStructureMapV3Object GetSingleCompoentMap(string mapId, bool includeRepMap)
        {
            IStructureMapV3Mutable mapMutable = TestStructureMapUtil.GenerateMap(false);
            mapMutable.Id = mapId;
            TestStructureMapUtil.AddComponentMap(mapMutable, "COUNTRY", "REF_AREA", true);
            return mapMutable.ImmutableInstance;
        }

        /// <summary> 
        /// </summary>
        /// <returns>
        /// maps SEIES_CODE from the source to multiple targets (individually) 
        /// </returns> 
        public static IStructureMapV3Object GetOne2ManySeriesCodeMap(string mapId, bool includeRepMap)
        {
            IStructureMapV3Mutable mapMutable = TestStructureMapUtil.GenerateMap(false);
            mapMutable.Id = mapId;
            TestStructureMapUtil.AddComponentMap(mapMutable, "SERIES_CODE", "FREQ", includeRepMap);
            TestStructureMapUtil.AddComponentMap(mapMutable, "SERIES_CODE", "REF_AREA", includeRepMap);
            TestStructureMapUtil.AddComponentMap(mapMutable, "SERIES_CODE", "INDICATOR", includeRepMap);
            TestStructureMapUtil.AddComponentMap(mapMutable, "SERIES_CODE", "DOMAIN", includeRepMap);

            return mapMutable.ImmutableInstance;
        }

        /// <summary> 
        /// </summary>
        /// <returns>
        /// maps SEIES_CODE from the source to multiple targets in one rule 
        /// </returns> 
        public static IStructureMapV3Object GetMultiTargetMapping(string mapId, bool includeRepMap)
        {
            IStructureMapV3Mutable mapMutable = TestStructureMapUtil.GenerateMap(false);
            mapMutable.Id = mapId;
            TestStructureMapUtil.AddMultiTargetComponentMap(mapMutable, "SERIES_CODE", includeRepMap, "FREQ", "REF_AREA", "INDICATOR", "DOMAIN");
            return mapMutable.ImmutableInstance;
        }

        /// <summary> 
        /// </summary>
        /// <returns>
        /// map with fixed source and fixed target 
        /// </returns> 
        public static IStructureMapV3Object GetFixedValueMap(string mapId)
        {
            IStructureMapV3Mutable smap = TestStructureMapUtil.GenerateMap(false).
                    AddFixedInput("REF_AREA", "UK").
                    AddFixedOutput("FREQ", "A");
            TestStructureMapUtil.AddComponentMap(smap, "OBS_VALUE", "OBS_VALUE", false);
            return smap.ImmutableInstance;
        }


        /// <summary> 
        /// </summary>
        /// <returns>
        /// map with epoch mapping (UNIX_TIME to TIME_PERIOD) output frequency is A 
        /// </returns> 
        public static IStructureMapV3Object GetEpochMapOutputFreqId(string mapId)
        {
            IStructureMapV3Mutable map = TestStructureMapUtil.GenerateMap(false);
       
            var epochMap = map.AddEpochMap();
            epochMap.BasePeriod = "1970";
            epochMap.EpochInterval = EPOCH.millisecond;
            epochMap.SourceComponent = "UNIX_TIME";
            epochMap.TargetComponent = "TIME_PERIOD";
            epochMap.OutputFrequencyId = "A";

            return map.ImmutableInstance;
        }

        /// <summary> 
        /// </summary>
        /// <returns>
        /// map with epoch mapping (UNIX_TIME to TIME_PERIOD) - output the frequency based on the FREQ Dim 
        /// </returns> 
        public static IStructureMapV3Object GetEpochMapOutputFreqDim(string mapId)
        {
            IStructureMapV3Mutable map = TestStructureMapUtil.GenerateMap(false);

            var epochMap = map.AddEpochMap();
            epochMap.BasePeriod = "1970";
            epochMap.EpochInterval = EPOCH.millisecond;
            epochMap.SourceComponent = "UNIX_TIME";
            epochMap.TargetComponent = "TIME_PERIOD";
            epochMap.OutputFrequencyDimId = "FREQ";
          
            return map.ImmutableInstance;
        }

        /// <summary> 
        /// </summary>
        /// <returns>
        /// time pattern mapping, DD/MM/yyyy  and yy using the common output freq of A, and DD MM mapping to M 
        /// </returns> 
        public static IStructureMapV3Object GetTimPatternMapping(string mapId)
        {
            IStructureMapV3Mutable map = TestStructureMapUtil.GenerateMap(false);
            var pattern1 = map.AddTimePatternMap();
            pattern1.Pattern = "DD/MM/yyyy";
            pattern1.SourceComponent = "D1";
            pattern1.TargetComponent = "TIME_PERIOD";
            pattern1.OutputFrequencyId = "A";
                          
            var pattern2 = map.AddTimePatternMap();
            pattern2.Pattern = "yy";
            pattern2.SourceComponent = "D1";
            pattern2.TargetComponent = "TIME_PERIOD";
            pattern2.OutputFrequencyId = "A";
          
            var pattern3 = map.AddTimePatternMap();
            pattern3.Pattern = "DD MM";
            pattern3.SourceComponent = "D1";
            pattern3.TargetComponent = "TIME_PERIOD";
            pattern3.OutputFrequencyId = "M";

            return map.ImmutableInstance;
        }

        /// <summary> 
        /// </summary>
        /// <returns>
        /// time pattern mapping, DD/MM/yyyy  and yy using the common output freq of A, and DD MM mapping to M 
        /// </returns> 
        public static IStructureMapV3Object GetTimePatternMappingResolvePeriod(string mapId)
        {
            IStructureMapV3Mutable map = TestStructureMapUtil.GenerateMap(false);
           
            var pattern1 = map.AddTimePatternMap();
            pattern1.Pattern = "DD/MM/yyyy";
            pattern1.SourceComponent = "D1";
            pattern1.TargetComponent = "TIME_PERIOD";
            pattern1.OutputFrequencyId = "A";
            pattern1.PeriodResolution = PERIOD_POSITION.STARTOFPERIOD;

            var pattern2 = map.AddTimePatternMap();
            pattern1.Pattern = "yy";
            pattern1.SourceComponent = "D1";
            pattern1.TargetComponent = "TIME_PERIOD";
            pattern1.OutputFrequencyId = "FREQ";
            pattern1.PeriodResolution = PERIOD_POSITION.MIDPERIOD;

            var pattern3 = map.AddTimePatternMap();
            pattern1.Pattern = "DD Mm";
            pattern1.SourceComponent = "D1";
            pattern1.TargetComponent = "TIME_PERIOD";
            pattern1.OutputFrequencyId = "M";
            pattern1.PeriodResolution = PERIOD_POSITION.ENDOFPERIOD;

            return map.ImmutableInstance;
        }

    }
}