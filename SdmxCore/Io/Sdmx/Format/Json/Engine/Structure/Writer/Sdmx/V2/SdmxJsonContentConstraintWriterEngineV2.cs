// -----------------------------------------------------------------------
// <copyright file="SdmxJsonContentConstraintWriterEngineV2.cs" company="EUROSTAT">
//   Date Created : 2024-11-06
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
namespace Io.Sdmx.Format.Json.Engine.Structure.Writer.Sdmx.V2
{
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using Io.Sdmx.Api.Singleton;
    using Io.Sdmx.Core.Sdmx.Api.Model.Structure;
    using Io.Sdmx.Format.Json.Util;
    using Io.Sdmx.Utils.Core.Application;
    using Org.Sdmxsource.Json;
    using Org.Sdmxsource.Sdmx.Api.Constants;
    using Org.Sdmxsource.Sdmx.Api.Model.Base;
    using Org.Sdmxsource.Sdmx.Api.Model.Objects.Base;
    using Org.Sdmxsource.Sdmx.Api.Model.Objects.Registry;
    using Org.Sdmxsource.Util;

    public class SdmxJsonContentConstraintWriterEngineV2 : SdmxJsonAbstractConstraintWriterEngineV2<IContentConstraintObject>, IFusionSingleton
    {

        private static SdmxJsonContentConstraintWriterEngineV2 _instance;

        public static SdmxJsonContentConstraintWriterEngineV2 Instance
        {
            get
            {
                if (_instance == null)
                {
                    _instance = new SdmxJsonContentConstraintWriterEngineV2();
                    IFusionObjectStore.RegisterInstance(_instance);
                }
                return _instance;
            }           
        }
      
        public void DestroyInstance()
        {
            _instance = null;
        }

        private SdmxJsonContentConstraintWriterEngineV2() 
            : base(SdmxStructureType.GetFromEnum(SdmxStructureEnumType.ContentConstraint))
        {
        }
  
        protected override void WriteStructureInternal(JsonGenerator jsonGenerator, IExternalMaintainableLinks externalLinks, IContentConstraintObject maint)
        {
            jsonGenerator.WriteStringField("role", maint.IsDefiningActualDataPresent ? "Actual" : "Allowed");
            if (!maint.IsExternalReference.IsTrue)
            {
                base.WriteStructureInternal(jsonGenerator, externalLinks, maint);
                WriteCubeRegion(GetAsList(maint), jsonGenerator, maint);
                WriteReleaseCalendar(maint.ReleaseCalendar, jsonGenerator);
            }
        }

        private static void WriteReleaseCalendar(IReleaseCalendar relCal, JsonGenerator jsonGenerator)
        {
            if (relCal != null)
            {
                jsonGenerator.WriteObjectFieldStart("releaseCalendar");
                SdmxJsonStaticHelper.WriteNonNullString(jsonGenerator, "offset", relCal.Offset);
                SdmxJsonStaticHelper.WriteNonNullString(jsonGenerator, "periodicity", relCal.Periodicity);
                SdmxJsonStaticHelper.WriteNonNullString(jsonGenerator, "tolerance", relCal.Tolerance);
                jsonGenerator.WriteEndObject();
            }
        }

        private void WriteCubeRegion(IList<ICubeRegion> asList, JsonGenerator jsonGenerator, IContentConstraintObject maint)
        {
            if (!asList.Any())
            {
                return;
            }
            jsonGenerator.WriteArrayFieldStart("cubeRegions");
            foreach (ICubeRegion IcubeRegionObject in asList)
            {
                jsonGenerator.WriteStartObject();
                jsonGenerator.WriteBooleanField("include", IsCubeIncluded(IcubeRegionObject, maint));
                WriteKeyValues(IcubeRegionObject.KeyValues, "keyValues", jsonGenerator);
                WriteKeyValues(IcubeRegionObject.AttributeValues, "components", jsonGenerator);
                jsonGenerator.WriteEndObject();
            }
            jsonGenerator.WriteEndArray();
        }

        private void WriteKeyValues(IList<IKeyValues> kvsList, string nodeName, JsonGenerator jsonGenerator)
        {
            if (!ObjectUtil.ValidCollection(kvsList))
            {
                return;
            }
            jsonGenerator.WriteArrayFieldStart(nodeName);
            foreach (IKeyValues kvs in kvsList)
            {
                WriteKeyValues(kvs, jsonGenerator);
            }
            jsonGenerator.WriteEndArray();
        }

        private void WriteKeyValues(IKeyValues kvs, JsonGenerator jsonGenerator)
        {
            jsonGenerator.WriteStartObject();
            SdmxJsonStaticHelper.WriteNonNullString(jsonGenerator, "id", kvs.Id);
            if (kvs.IsRemovePrefix)
            {
                jsonGenerator.WriteBooleanField("removePrefix", kvs.IsRemovePrefix);
            }
            WriteTimeRange(jsonGenerator, kvs.TimeRange);
            if (kvs.Values.Any())
            {
                jsonGenerator.WriteArrayFieldStart("values");
                WriteKeyValues(kvs, kvs.Values, kvs.CascadeValues, false, jsonGenerator);
                WriteKeyValues(kvs, kvs.CascadeExcludeRoot, kvs.CascadeValues, true, jsonGenerator);
                jsonGenerator.WriteEndArray();
            }
            jsonGenerator.WriteEndObject();
        }

        private static void WriteKeyValues(IKeyValues kvs, IList<string> codesToIterate, IList<string> cascade, bool excludeRoot, JsonGenerator jsonGenerator)
        {
            foreach (string val in codesToIterate)
            {
                jsonGenerator.WriteStartObject();
                jsonGenerator.WriteStringField("value", val);
                if (excludeRoot)
                {
                    jsonGenerator.WriteStringField("cascadeValues", "excluderoot");
                }
                else if (cascade.Contains(val))
                {
                    jsonGenerator.WriteBooleanField("cascadeValues", true);
                }
                if (kvs.GetValidityPeriod(val) != null)
                {
                    ISdmxPeriod period = kvs.GetValidityPeriod(val);
                    if (period.GetStartPeriod() != null)
                    {
                        jsonGenerator.WriteStringField("validFrom", period.GetStartPeriod().DateInSdmxFormat);
                    }
                    if (period.GetEndPeriod() != null)
                    {
                        jsonGenerator.WriteStringField("validTo", period.GetEndPeriod().DateInSdmxFormat);
                    }
                }
                jsonGenerator.WriteEndObject();
            }
        }

        private void WriteTimeRange(JsonGenerator jsonGenerator, ITimeRange timeRange)
        {
            if (timeRange == null)
            {
                return;
            }
            jsonGenerator.WriteObjectFieldStart("timeRange");
            ISdmxDate startDate = timeRange.StartDate;
            ISdmxDate endDate = timeRange.EndDate;
            if (timeRange.Range)
            {
                jsonGenerator.WriteObjectFieldStart("startPeriod");
                jsonGenerator.WriteStringField("period", startDate.DateInSdmxFormat);
                jsonGenerator.WriteBooleanField("isInclusive", timeRange.StartInclusive);
                jsonGenerator.WriteEndObject();

                jsonGenerator.WriteObjectFieldStart("endPeriod");
                jsonGenerator.WriteStringField("period", endDate.DateInSdmxFormat);
                jsonGenerator.WriteBooleanField("isInclusive", timeRange.EndInclusive);
                jsonGenerator.WriteEndObject();
            }
            else
            {
                if (startDate == null)
                {
                    jsonGenerator.WriteObjectFieldStart("afterPeriod");
                    jsonGenerator.WriteStringField("period", endDate.DateInSdmxFormat);
                    jsonGenerator.WriteBooleanField("isInclusive", timeRange.EndInclusive);
                    jsonGenerator.WriteEndObject();
                }
                else
                {
                    jsonGenerator.WriteObjectFieldStart("beforePeriod");
                    jsonGenerator.WriteStringField("period", startDate.DateInSdmxFormat);
                    jsonGenerator.WriteBooleanField("isInclusive", timeRange.StartInclusive);
                    jsonGenerator.WriteEndObject();
                }
            }
            jsonGenerator.WriteEndObject();
        }

        private IList<ICubeRegion> GetAsList(IContentConstraintObject maint)
        {
            IList<ICubeRegion> retList = new List<ICubeRegion>();
            ICubeRegion includeCube = maint.IncludedCubeRegion;
            ICubeRegion excludeCube = maint.ExcludedCubeRegion;
            if (includeCube != null)
            {
                retList.Add(includeCube);
            }

            if (excludeCube != null)
            {
                retList.Add(excludeCube);
            }
            return retList;
        }

        private bool IsCubeIncluded(ICubeRegion cube, IContentConstraintObject maint)
        {
            if (cube == maint.IncludedCubeRegion)
            {
                return true;
            }
            if (cube == maint.ExcludedCubeRegion)
            {
                return false;
            }
            throw new SystemException("Unable to parse CubeRegion");
        }
    }

}