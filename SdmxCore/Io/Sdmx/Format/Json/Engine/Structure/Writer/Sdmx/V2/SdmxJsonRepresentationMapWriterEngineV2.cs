// -----------------------------------------------------------------------
// <copyright file="SdmxJsonRepresentationMapWriterEngineV2.cs" company="EUROSTAT">
//   Date Created : 2026-03-17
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
    using System.Collections.Generic;
    using Io.Sdmx.Api.Singleton;
    using Io.Sdmx.Core.Sdmx.Api.Model.Structure;
    using Io.Sdmx.Format.Json.Util;
    using Io.Sdmx.Utils.Core.Application;
    using Org.Sdmxsource.Json;
    using Org.Sdmxsource.Sdmx.Api.Constants;
    using Org.Sdmxsource.Sdmx.Api.Model.Base;
    using Org.Sdmxsource.Sdmx.Api.Model.Objects.Mapping.V3;
    using Org.Sdmxsource.Sdmx.SdmxObjects.Model.Objects.Base;
    using Org.Sdmxsource.Sdmx.Util.Date;

    public class SdmxJsonRepresentationMapWriterEngineV2 : SdmxJsonMaintainableStructureWriterEngineV2<IRepresentationMapObject>, IFusionSingleton
    {
        private static SdmxJsonRepresentationMapWriterEngineV2 _instance;

        public static SdmxJsonRepresentationMapWriterEngineV2 Instance
        {
            get
            {
                if (_instance == null)
                {
                    _instance = new SdmxJsonRepresentationMapWriterEngineV2();
                    IFusionObjectStore.RegisterInstance(_instance);
                }
                return _instance;
            }

        }

        public void DestroyInstance()
        {
            _instance = null;
        }

        private SdmxJsonRepresentationMapWriterEngineV2()
            : base(SdmxStructureType.GetFromEnum(SdmxStructureEnumType.RepresentationMap))
        {
        }

        protected override void WriteStructureInternal(JsonGenerator writer, IExternalMaintainableLinks externalLinks, IRepresentationMapObject maint)
        {
            WriteSourceOrTargetMappings(maint.SourceRef, writer, true);
            WriteSourceOrTargetMappings(maint.TargetRef, writer, false);
            WriteMappedValues(maint.MappedValues, writer);
        }

        private static void WriteSourceOrTargetMappings(IList<IRepresentationMapRefObject> targets, JsonGenerator writer, bool isSource)
        {
            writer.WriteArrayFieldStart(isSource ? "source" : "target");
            foreach (IRepresentationMapRefObject map in targets)
            {
                writer.WriteStartObject();
                if (map.EnumerationRef == null)
                {
                    writer.WriteStringField("dataType", map.TextType.Sdmx3);
                }
                else
                {
                    writer.WriteStringField("codelist", map.EnumerationRef.TargetUrn.ToString());
                }
                writer.WriteEndObject();
            }
            writer.WriteEndArray();
        }

        private void WriteMappedValues(IList<IMappedRelationshipObject> maps, JsonGenerator writer)
        {
            writer.WriteArrayFieldStart("representationMappings");
            foreach (IMappedRelationshipObject map in maps)
            {
                WriteMappedValue(map, writer);
            }
            writer.WriteEndArray();
        }

        private void WriteMappedValue(IMappedRelationshipObject map, JsonGenerator writer)
        {
            writer.WriteStartObject();
            if (map.ValidityPeriod != null)
            {
                ISdmxPeriod period = map.ValidityPeriod;
                if (period.HasStartPeriod())
                {
                    //NOTE SDMX Schema for 3.0 expects a full date, 2008 is invalid, 2008-01-01 is okay
                    writer.WriteStringField("validFrom", DateUtil.FormatDate(period.GetStartPeriod().Date, TimeFormat.Date));
                }
                if (period.HasEndPeriod())
                {
                    //NOTE SDMX Schema for 3.0 expects a full date, 2008 is invalid, 2008-12-31 is okay
                    //NOTE SDMX Schema for 3.0 expects a full date, 2008 is invalid, 2008-01-01 is okay
                    var endPeriod = new SdmxDateCore(period.GetEndPeriod().PeriodEndDate.Date.ToString("yyyy-MM-dd"), false);
                    writer.WriteStringField("validTo", DateUtil.FormatDate(endPeriod.Date, TimeFormat.Date));
                }
            }
            SdmxJsonStaticHelper.WriteAnnotable(writer, map);
            WriteSourceValues(map.SourceValue, writer);
            WriteTargetValues(map.TargetValue, writer);
            writer.WriteEndObject();
        }

        private void WriteSourceValues(IList<IMappedValueObject> sourceValues, JsonGenerator writer)
        {
            writer.WriteArrayFieldStart("sourceValues");
            foreach (IMappedValueObject map in sourceValues)
            {
                WriteSourceValue(map, writer);
            }
            writer.WriteEndArray();
        }

        private void WriteSourceValue(IMappedValueObject sourceValue, JsonGenerator writer)
        {
            writer.WriteStartObject();
            if (sourceValue.IsRegEx)
            {
                writer.WriteBooleanField("isRegEx", sourceValue.IsRegEx);
            }
            if (sourceValue.StartIndex > 0)
            {
                writer.WriteNumberField("startIndex", sourceValue.StartIndex);
            }
            if (sourceValue.EndIndex > 0)
            {
                writer.WriteNumberField("endIndex", sourceValue.EndIndex);
            }
            writer.WriteStringField("value", sourceValue.Value);
            writer.WriteEndObject();
        }

        private void WriteTargetValues(IList<string> targetValues, JsonGenerator writer)
        {
            writer.WriteArrayFieldStart("targetValues");
            foreach (string target in targetValues)
            {
                writer.WriteString(target);
            }
            writer.WriteEndArray();
        }
    }

}