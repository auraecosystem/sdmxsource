// -----------------------------------------------------------------------
// <copyright file="StaxStructureMapWriterEngineV3.cs" company="EUROSTAT">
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

namespace SdmxCore.Io.Sdmx.Format.Ml.Engine.Structure.Writer.V3.StructureMap
{
    using System;
    using System.Collections.Generic;
    using System.Xml;
    using global::Io.Sdmx.Api.Singleton;
    using global::Io.Sdmx.Core.Sdmx.Api.Model.Structure;
    using global::Io.Sdmx.Format.Ml.Engine.Structure.Writer.V3.Util;
    using global::Io.Sdmx.Format.Ml.Engine.Structure.Writer.V3;
    using global::Io.Sdmx.Utils.Core.Xml;
    using Org.Sdmxsource.Sdmx.Api.Model.Objects.Mapping;
    using Org.Sdmxsource.Sdmx.Api.Model.Objects.Time;
    using Org.Sdmxsource.Sdmx.Api.Constants;
    using global::Io.Sdmx.Format.Ml.Engine.Structure.Writer.V3.Provision;
    using global::Io.Sdmx.Utils.Core.Application;

    public class StaxStructureMapWriterEngineV3 : AbstractV3Writer<IStructureMapV3Object>, IFusionSingleton
    {
        private static StaxStructureMapWriterEngineV3 _instance;

        private StaxStructureMapWriterEngineV3() { }

        public static StaxStructureMapWriterEngineV3 Instance
        {
            get
            {
                if (_instance == null)
                {
                    _instance = new StaxStructureMapWriterEngineV3();
                    IFusionObjectStore.RegisterInstance(_instance);
                }
                return _instance;
            }
        }

        public void DestroyInstance()
        {
            _instance = null;
        }

        protected override string RootNodeName => "StructureMap";

        protected override void WriteMaintainableInternal(IStructureMapV3Object maint, IExternalMaintainableLinks externalLinks, StaxWriter writer)
        {
            StaxRefUtilV3.WriteReference(maint.SourceRef, writer, "Source");
            StaxRefUtilV3.WriteReference(maint.TargetRef, writer, "Target");

            WriteEpochMaps(maint.EpochMap, writer);
            WriteTimePatternMaps(maint.TimePatternMaps, writer);
            //TODO Frequency Format Mapping
            WriteComponentMaps(maint.ComponentMaps, writer);
            WriteFixedValues(maint.FixedInputs, "Source", writer);
            WriteFixedValues(maint.FixedOutputs, "Target", writer);

        }

        private void WriteEpochMaps(List<IEpochMapObject> maps, StaxWriter writer)
        {
            foreach (IEpochMapObject map in maps)
            {
                writer.WriteStartElement(Ns, "EpochMap");
                writer.WriteAttribute("basePeriod", map.BasePeriod.DateInSdmxFormat);
                writer.WriteAttribute("epochPeriod", map.EpochInterval.ToString().ToLower());
                WriteAbstractTimePatternMap(map, writer);
                writer.WriteEndElement(); //End FixedValueMap
            }
        }

        private void WriteTimePatternMaps(List<ITimePatternMapObject> maps, StaxWriter writer)
        {
            foreach (ITimePatternMapObject map in maps)
            {
                writer.WriteStartElement(Ns, "DatePatternMap");
                writer.WriteAttribute("sourcePattern", map.Pattern);
                writer.WriteAttribute("locale", map.Locale);
                writer.WriteAttribute("id", map.OutputFrequencyId);
                WriteAbstractTimePatternMap(map, writer);
                writer.WriteEndElement(); //End EpochMap
            }
        }

        private void WriteFrequencyFormatMaps(IList<IEpochMapObject> maps, StaxWriter writer)
        {
            foreach (IEpochMapObject map in maps)
            {
                writer.WriteStartElement(Ns, "EpochMap");
                writer.WriteAttribute("basePeriod", map.BasePeriod.DateInSdmxFormat); 
                writer.WriteAttribute("epochPeriod", map.EpochInterval.ToString());
                WriteAbstractTimePatternMap(map, writer);
                writer.WriteEndElement(); //End FixedValueMap
            }
        }

        private void WriteAbstractTimePatternMap(ITimeComponentMapObject map, StaxWriter writer)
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
                writer.WriteAttribute("resolvePeriod", periodResolution);
            }
            StaxAnnotableWriterUtilV3.WriteObject(map, writer);
            WriteCompRef(map.SourceComponent, writer, "Source");
            WriteCompRef(map.TargetComponent, writer, "Target");

            if (map.OutputFrequencyId != null)
            {
                writer.WriteElement(Ns, "TargetFrequencyID", map.OutputFrequencyId);
            }
            else if (map.OutputFrequencyDimId != null)
            {
                WriteCompRef(map.OutputFrequencyDimId, writer, "FrequencyDimension");
            }
        }

        private void WriteComponentMaps(List<IComponentMapV3Object> maps, StaxWriter writer)
        {
            foreach (IComponentMapV3Object map in maps)
            {
                writer.WriteStartElement(Ns, "ComponentMap");
                StaxAnnotableWriterUtilV3.WriteObject(map, writer);
                foreach (string source in map.SourceComponents)
                {
                    WriteCompRef(source, writer, "Source");
                }
                foreach (string target in map.TargetComponents)
                {
                    WriteCompRef(target, writer, "Target");
                }
                if (map.RepresentationMapRef != null)
                {
                    StaxRefUtilV3.WriteReference(map.RepresentationMapRef, writer, "RepresentationMap");
                }
                writer.WriteEndElement(); //End ComponentMap
            }
        }

        private void WriteFixedValues(Dictionary<string, string> values, string refLabel, StaxWriter writer)
        {
            foreach (string compId in values.Keys)
            {
                writer.WriteStartElement(Ns, "FixedValueMap");
                WriteCompRef(compId, writer, refLabel);
                writer.WriteElement(Ns, "Value", values[compId]);
                writer.WriteEndElement(); //End FixedValueMap
            }
        }

        private void WriteCompRef(string compId, StaxWriter writer, string label)
        {
            writer.WriteElement(Ns, label, compId);
        }
    }
}
