// -----------------------------------------------------------------------
// <copyright file="SdmxJsonContentConstraintReaderEngineV2.cs" company="EUROSTAT">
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
namespace SdmxCore.Io.Sdmx.Format.Json.Engine.Structure.Reader.V2
{
    using System;
    using System.Collections.Generic;
    using System.Globalization;
    using global::Io.Sdmx.Api.Singleton;
    using global::Io.Sdmx.Utils.Core.Application;
    using Org.Sdmxsource.Sdmx.Api.Constants;
    using Org.Sdmxsource.Sdmx.Api.Manager.Retrieval;
    using Org.Sdmxsource.Sdmx.Api.Model.Mutable.Base;
    using Org.Sdmxsource.Sdmx.Api.Model.Mutable.Registry;
    using Org.Sdmxsource.Sdmx.Api.Model.Objects.Base;
    using Org.Sdmxsource.Sdmx.SdmxObjects.Model.Mutable.Base;
    using Org.Sdmxsource.Sdmx.SdmxObjects.Model.Mutable.Registry;
    using Org.Sdmxsource.Sdmx.SdmxObjects.Model.Objects.Base;
    using Org.Sdmxsource.Sdmx.Util.Objects;
    using Org.Sdmxsource.Util;

    public class SdmxJsonContentConstraintReaderEngineV2 :
        SdmxJsonAbstractConstraintReaderEngineV2, IFusionSingleton
    {

        private static SdmxJsonContentConstraintReaderEngineV2 _instance;

        public static SdmxJsonContentConstraintReaderEngineV2 Instance
        {
            get
            {
                if (_instance == null)
                {
                    _instance = new SdmxJsonContentConstraintReaderEngineV2();
                    IFusionObjectStore.RegisterInstance(_instance);
                }
                return _instance;

            }
        }

        public void DestroyInstance()
        {
            _instance = null;
        }

        private SdmxJsonContentConstraintReaderEngineV2()
            : base(SdmxStructureEnumType.DataConstraint)
        {
        }

        protected override IMaintainableObject Build(JsonReader jReader, ISdmxObjectRetrievalManager objectRetrievalManager)
        {
            IContentConstraintMutableObject ret = new ContentConstraintMutableCore();
            while (jReader.MoveNext())
            {
                if (jReader.IsEndObject())
                {
                    break;
                }
                if (base.ReadConstraint(ret, jReader))
                {
                    continue;
                }
                string fieldName = jReader.GetCurrentFieldName();
                string value = jReader.GetValueAsString();

                switch (fieldName)
                {
                    case "role":
                        ret.IsDefiningActualDataPresent = value.Equals("Actual");
                        break;
                    case "cubeRegions":
                        IList<DescribedCube> cubes = ReadCubeReg(jReader);
                        foreach (DescribedCube describedSube in cubes)
                        {
                            if (describedSube.IsIncluded)
                            {
                                ret.IncludedCubeRegion = describedSube.Cube;
                            }
                            else
                            {
                                ret.ExcludedCubeRegion = describedSube.Cube;
                            }
                        }
                        break;
                    case "releaseCalendar":
                        IDictionary<string, string> relCalObj = jReader.ReadStringMap();
                        IReleaseCalendarMutableObject relCalMut = new ReleaseCalendarMutableCore();
                        string offset = relCalObj["offset"];
                        string periodicity = relCalObj["periodicity"];
                        string tolerance = relCalObj["tolerance"];
                        if (ObjectUtil.ValidString(offset))
                        {
                            relCalMut.Offset = offset;
                        }
                        if (ObjectUtil.ValidString(periodicity))
                        {
                            relCalMut.Periodicity = periodicity;
                        }
                        if (ObjectUtil.ValidString(tolerance))
                        {
                            relCalMut.Tolerance = tolerance;
                        }
                        ret.ReleaseCalendar = relCalMut;
                        break;
                }
            }

            MaintainableUtil<IMaintainableObject>.CheckForNonFinalAnnotation(ret);

            return ret.ImmutableInstance;
        }

        private IList<IKeyValuesMutable> ReadKeyValues(JsonReader jReader)
        {
            IList<IKeyValuesMutable> ret = new List<IKeyValuesMutable>();
            while (jReader.MoveNext())
            {
                if (jReader.IsEndArray())
                {
                    break;
                }
                IKeyValuesMutable kv = new KeyValuesMutableImpl();
                while (jReader.MoveNext())
                {
                    if (jReader.IsEndObject())
                    {
                        break;
                    }
                    string currentFieldName = jReader.GetCurrentFieldName();
                    switch (currentFieldName)
                    {
                        case "id":
                            kv.Id = jReader.GetValueAsString();
                            break;
                        case "values":
                            ReadValues(kv, jReader);
                            break;
                        case "removePrefix":
                            kv.IsRemovePrefix = jReader.GetValueAsBoolean() ?? false;
                            break;
                        case "timeRange":
                            ReadTimeRange(kv, jReader);
                            break;
                        default:
                            continue;
                    }
                }
                ret.Add(kv);
            }
            return ret;
        }

        private void ReadValues(IKeyValuesMutable kv, JsonReader jReader)
        {
            while (jReader.MoveNext())
            {
                if (jReader.IsEndArray())
                {
                    break;
                }
                if (jReader.IsStartObject())
                {
                    ReadValue(kv, jReader);
                }
            }
        }

        private void ReadValue(IKeyValuesMutable kv, JsonReader jReader)
        {
            string constrainedValue = null;
            bool excludeRoot = false;
            bool cascade = false;
            string validFrom = null;
            string validTo = null;
            while (jReader.MoveNext())
            {
                if (jReader.IsEndObject())
                {
                    break;
                }
                string value = jReader.GetValueAsString();
                switch (jReader.GetCurrentFieldName())
                {
                    case "value":
                        constrainedValue = value;
                        break;
                    case "validFrom":
                        validFrom = value;
                        break;
                    case "validTo":
                        validTo = value;
                        break;
                    case "cascadeValues":
                        if (value.Equals("excluderoot"))
                        {
                            excludeRoot = true;
                        }
                        else if (value.Equals("true", StringComparison.OrdinalIgnoreCase))
                        {
                            cascade = true;
                        }
                        break;
                }
            }
            if (!excludeRoot)
            {
                kv.AddValue(constrainedValue);
                if (cascade)
                {
                    kv.AddCascade(constrainedValue);
                }
            }
            else
            {
                kv.AddCascade(constrainedValue);
            }
            if (ObjectUtil.ValidOneString(validFrom, validTo))
            {
                kv.SetValidity(constrainedValue, validFrom, validTo);
            }
        }

        private IList<DescribedCube> ReadCubeReg(JsonReader jReader)
        {
            IList<DescribedCube> ret = new List<DescribedCube>();
            while (jReader.MoveNext())
            {
                if (jReader.IsEndArray())
                {
                    break;
                }
                if (!jReader.IsStartObject())
                {
                    continue;
                }
                DescribedCube cubeWrapper = new DescribedCube(new CubeRegionMutableCore());
                while (jReader.MoveNext())
                {
                    if (jReader.IsEndObject())
                    {
                        break;
                    }
                    string fieldName = jReader.GetCurrentFieldName();
                    switch (fieldName)
                    {
                        case "include":
                            cubeWrapper.IsIncluded = jReader.GetValueAsBoolean() ?? false;
                            break;
                        case "components":
                            IList<IKeyValuesMutable> attras = ReadKeyValues(jReader);
                            cubeWrapper.Cube.AttributeValues = attras;
                            break;
                        case "keyValues":
                            IList<IKeyValuesMutable> kvs = ReadKeyValues(jReader);
                            cubeWrapper.Cube.KeyValues = kvs;
                            break;
                    }
                }
                ret.Add(cubeWrapper);
            }
            return ret;
        }

        //NOTE SDMXSOURCE_SDMXCORE CHANGE added this method to properly handle time period values
        private void ReadTimeRange(IKeyValuesMutable kv, JsonReader jReader)
        {
            ITimeRangeMutableObject timeRangeBean = new TimeRangeMutableCore();
            while (jReader.MoveNext())
            {
                if (jReader.IsEndObject())
                {
                    break;
                }
                string currentFieldName = jReader.GetCurrentFieldName();
                switch (currentFieldName)
                {
                    case "startPeriod":
                        ReadDateValue(timeRangeBean, jReader, true);
                        break;
                    case "endPeriod":
                        ReadDateValue(timeRangeBean, jReader, false);
                        break;
                    default:
                        continue;
                }
            }
            if (timeRangeBean.StartDate != null && timeRangeBean.EndDate != null)
            {
                // if we do not set the is range to true only the start date value will be returned
                timeRangeBean.IsRange = true;
            }
            kv.TimeRange = timeRangeBean;
        }

        private void ReadDateValue(ITimeRangeMutableObject timeRangeBean, JsonReader jReader, bool isStart)
        {
            string date = null;
            bool? isInclusive = null;
            while (jReader.MoveNext())
            {
                if (jReader.IsEndObject())
                {
                    break;
                }
                switch (jReader.GetCurrentFieldName())
                {
                    case "period":
                        if (DateTime.TryParse(jReader.GetValueAsString(), CultureInfo.InvariantCulture, DateTimeStyles.None, out DateTime dateTime))
                        {
                            date = dateTime.ToString("yyyy-MM-ddTHH:mm:ss");
                        }
                        break;
                    case "isInclusive":
                        isInclusive = jReader.GetValueAsBoolean();
                        break;
                }
            }
            if (isStart)
            {
                if (date != null)
                {
                    timeRangeBean.StartDate = new SdmxDateCore(date);
                }
                if (isInclusive != null)
                {
                    timeRangeBean.IsStartInclusive = isInclusive ?? default;
                }
            }
            else
            {
                if (date != null)
                {
                    timeRangeBean.EndDate = new SdmxDateCore(date);
                }
                if (isInclusive != null)
                {
                    timeRangeBean.IsEndInclusive = isInclusive ?? default;
                }
            }
        }

        /// <summary> 
        /// 
        /// Describes if this Cube region is "included" or not 
        /// </summary> 
        private class DescribedCube
        {
            private readonly ICubeRegionMutableObject _cube;

            public DescribedCube(ICubeRegionMutableObject cube)
            {
                this._cube = cube;
            }

            public bool IsIncluded { get; set; }
            public ICubeRegionMutableObject Cube => _cube;
        }
    }

}