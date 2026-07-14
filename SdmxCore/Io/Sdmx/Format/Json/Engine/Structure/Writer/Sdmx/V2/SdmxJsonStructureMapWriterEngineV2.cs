// -----------------------------------------------------------------------
// <copyright file="SdmxJsonStructureMapWriterEngineV2.cs" company="EUROSTAT">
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

using System.Collections.Generic;
using Io.Sdmx.Api.Singleton;
using Io.Sdmx.Core.Sdmx.Api.Model.Structure;
using Io.Sdmx.Format.Json.Util;
using Io.Sdmx.Utils.Core.Application;
using Io.Sdmx.Utils.Json;
using Org.Sdmxsource.Json;
using Org.Sdmxsource.Sdmx.Api.Constants;
using Org.Sdmxsource.Sdmx.Api.Model.Objects.Mapping;
using Org.Sdmxsource.Sdmx.Api.Model.Objects.Time;
using Org.Sdmxsource.Util;

namespace Io.Sdmx.Format.Json.Engine.Structure.Writer.Sdmx.V2
{
    public class SdmxJsonStructureMapWriterEngineV2 : SdmxJsonMaintainableStructureWriterEngineV2<IStructureMapV3Object>, IFusionSingleton
    {
        private static SdmxJsonStructureMapWriterEngineV2 _instance;

        public static SdmxJsonStructureMapWriterEngineV2 Instance
        {
            get
            {
                if (_instance == null)
                {
                    _instance = new SdmxJsonStructureMapWriterEngineV2();
                    IFusionObjectStore.RegisterInstance(_instance);
                }
                return _instance;
            }
        }


        public void DestroyInstance()
        {
            _instance = null;
        }

        private SdmxJsonStructureMapWriterEngineV2() 
            : base(SdmxStructureType.GetFromEnum( SdmxStructureEnumType.StructureMapV30))
        {
        }
     
        protected override void WriteStructureInternal(JsonGenerator writer, IExternalMaintainableLinks externalLinks, IStructureMapV3Object maint)
        {
            SdmxJsonStaticHelper.WriteNonNullString(
                writer,
                "source",
                maint.SourceRef?.TargetUrn?.ToString());

            SdmxJsonStaticHelper.WriteNonNullString(
                writer,
                "target",
                maint.TargetRef?.TargetUrn?.ToString());

            WriteEpochMaps(maint.EpochMap, writer);
            WriteTimePatternMaps(maint.TimePatternMaps, writer);
            //TODO Frequency Format Mapping
            WriteComponentMaps(maint.ComponentMaps, writer);


            if (ObjectUtil.ValidMap(maint.FixedInputs) || ObjectUtil.ValidMap(maint.FixedOutputs))
            {
                writer.WriteArrayFieldStart("fixedValueMaps");
                WriteFixedValues(maint.FixedInputs, "source", writer);
                WriteFixedValues(maint.FixedOutputs, "target", writer);
                writer.WriteEndArray();
            }

        }

        private static void WriteEpochMaps(IList<IEpochMapObject> maps, JsonGenerator writer)
        {
            if (ObjectUtil.ValidCollection(maps))
            {
                writer.WriteArrayFieldStart("epochMaps");
                foreach (IEpochMapObject map in maps)
                {
                    writer.WriteStartObject();
                    writer.WriteStringField("basePeriod", map.BasePeriod.DateInSdmxFormat);
                    writer.WriteStringField("epochPeriod", map.EpochInterval.ToString());
                    WriteAbstractTimePatternMap(map, writer);
                    writer.WriteEndObject();
                }
                writer.WriteEndArray();
            }
        }

        private static void WriteTimePatternMaps(IList<ITimePatternMapObject> maps, JsonGenerator writer)
        {
            if (ObjectUtil.ValidCollection(maps))
            {
                writer.WriteArrayFieldStart("datePatternMaps");
                foreach (ITimePatternMapObject map in maps)
                {
                    writer.WriteStartObject();
                    writer.WriteStringField("sourcePattern", map.Pattern);
                    writer.WriteStringField("locale", map.Locale);
                    WriteAbstractTimePatternMap(map, writer);
                    writer.WriteEndObject();
                }
                writer.WriteEndArray();
            }
        }

        private static void WriteAbstractTimePatternMap(ITimeComponentMapObject map, JsonGenerator writer)
        {
            if (map.PeriodResolution != null)
            {
                string periodResolution = null;              
                switch (map.PeriodResolution)
                {
                    case PERIOD_POSITION.ENDOFPERIOD:
                        periodResolution = "endOfPeriod";
                        break;
                    case PERIOD_POSITION.MIDPERIOD:
                        periodResolution = "midPeriod";
                        break;
                    case PERIOD_POSITION.STARTOFPERIOD:
                        periodResolution = "startOfPeriod";
                        break;
                }
                writer.WriteStringField("resolvePeriod", periodResolution);
            }
            SdmxJsonStaticHelper.WriteAnnotable(writer, map);
            writer.WriteArrayFieldStart("mappedComponents");
            writer.WriteStartObject();
            writer.WriteStringField("source", map.SourceComponent);
            writer.WriteStringField("target", map.TargetComponent);
            writer.WriteEndObject();
            writer.WriteEndArray();

            if (map.OutputFrequencyId != null)
            {
                writer.WriteStringField("targetFrequencyID", map.OutputFrequencyId);
            }
            else if (map.OutputFrequencyDimId != null)
            {
                writer.WriteStringField("frequencyDimension", map.OutputFrequencyDimId);
            }
        }

        private static void WriteComponentMaps(IList<IComponentMapV3Object> maps, JsonGenerator writer)
        {
            if (ObjectUtil.ValidCollection(maps))
            {
                writer.WriteArrayFieldStart("componentMaps");
                foreach (IComponentMapV3Object map in maps)
                {
                    writer.WriteStartObject();
                    SdmxJsonStaticHelper.WriteAnnotable(writer, map);
                    JsonWriterUtil.WriteStringArray(writer, "source", map.SourceComponents);
                    JsonWriterUtil.WriteStringArray(writer, "target", map.TargetComponents);
                    if (map.RepresentationMapRef != null)
                    {
                        writer.WriteStringField("representationMap", map.RepresentationMapRef.TargetUrn.ToString());
                    }
                    writer.WriteEndObject();
                }
                writer.WriteEndArray();
            }
        }

        private static void WriteFixedValues(IDictionary<string, string> values, string refLabel, JsonGenerator writer)
        {
            foreach (string compId in values.Keys)
            {
                writer.WriteStartObject();
                writer.WriteStringField(refLabel, compId);
                JsonWriterUtil.WriteStringArray(writer, "values", [values[compId]]);
                writer.WriteEndObject();
            }
        }

    }

}