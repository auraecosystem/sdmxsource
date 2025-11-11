// -----------------------------------------------------------------------
// <copyright file="SeriesDataWriter.cs" company="EUROSTAT">
//   Date Created : 2016-05-31
//   Copyright (c) 2012, 2016 by the European Union. 
// 
//     All rights reserved. This program and the accompanying materials are made
//    available under the terms of the GNU Lesser General Public License v 3.0
//    which accompanies this distribution, and is available at
//    http://www.gnu.org/licenses/lgpl.html
// 
//     This file is part of SdmxDataParser.
// 
//     SdmxDataParser is free software: you can redistribute it and/or modify
//     it under the terms of the GNU Lesser General Public License as published by
//     the Free Software Foundation, either version 3 of the License, or
//     (at your option) any later version.
// 
//     SdmxDataParser is distributed in the hope that it will be useful,
//     but WITHOUT ANY WARRANTY; without even the implied warranty of
//     MERCHANTABILITY or FITNESS FOR A PARTICULAR PURPOSE.  See the
//     GNU Lesser General Public License for more details.
// 
//     You should have received a copy of the GNU Lesser General Public License
//     along with SdmxDataParser.  If not, see <http://www.gnu.org/licenses/>.
//     
//     Contributors:
//     Metadata Technology - initial API and implementation
// </copyright>
// -----------------------------------------------------------------------

using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Reflection;
using Io.Sdmx.Utils.Json;
using log4net;

using Org.Sdmxsource.Json;
using Org.Sdmxsource.Sdmx.Api.Constants;
using Org.Sdmxsource.Sdmx.Api.Constants.InterfaceConstant;
using Org.Sdmxsource.Sdmx.Api.Manager.Retrieval;
using Org.Sdmxsource.Sdmx.Api.Model.Data;
using Org.Sdmxsource.Sdmx.Api.Model.Objects.Base;
using Org.Sdmxsource.Sdmx.Api.Model.SuperObjects.Base;
using Org.Sdmxsource.Sdmx.Api.Model.SuperObjects.DataStructure;
using Org.Sdmxsource.Sdmx.DataParser.Model;
using Org.Sdmxsource.Sdmx.Util.Date;
using Org.Sdmxsource.Translator;
using Org.Sdmxsource.Util;

namespace Org.Sdmxsource.Sdmx.DataParser.Engine.JsonSupport
{
    /// <summary>
    /// SeriesDataWriter class.
    /// </summary>
    public class JsonV20SeriesDataWriter : AbstractJsonV20DataWriter
    {
        /// <summary>
        /// The _log.
        /// </summary>
        private static readonly ILog _log = LogManager.GetLogger(MethodBase.GetCurrentMethod().DeclaringType);

        /// <summary>
        /// The _series array started.
        /// </summary>
        private bool _seriesArrayStarted;

        /// <summary>
        /// Initializes a new instance of the <see cref="SeriesDataWriter"/> class.
        /// </summary>
        /// <param name="jsonGenerator">
        /// The jsonGenerator.
        /// </param>
        /// <param name="superObjectRetrievalManager">
        /// The superObjectRetrievalManager.
        /// </param>
        /// <param name="objectRetrievalManager">
        /// The objectRetrievalManager.
        /// </param>
        /// <param name="translator">
        /// The translator.
        /// </param>
        /// <param name="useHierarchicalCodelists">Use Hierarchical codelists through dataflow/dsd annotation</param>
        public JsonV20SeriesDataWriter(
            JsonGenerator jsonGenerator,
            ISdmxSuperObjectRetrievalManager superObjectRetrievalManager,
            ISdmxObjectRetrievalManager objectRetrievalManager,
            ITranslator translator,
            bool useHierarchicalCodelists
            ) 
            : base(
                jsonGenerator, 
                superObjectRetrievalManager, 
                objectRetrievalManager, 
                translator,
                useHierarchicalCodelists
              )
        {
        }

        /// <summary>
        /// Starts the series.
        /// </summary>
        /// <param name="annotations">The annotations.</param>
        public override void StartSeries(params IAnnotation[] annotations)
        {
            base.StartSeries(annotations);

            if (!_seriesArrayStarted)
            {
                _log.Debug("{series}");
                JsonGenerator.WriteObjectFieldStart("series");

                _seriesArrayStarted = true;
            }
        }

        /// <summary>
        /// Closes series array object if it has already been started
        /// </summary>
        protected override void CloseSeries()
        {
            if (!_seriesArrayStarted)
            {
                return;
            }

            CloseObservations();

            // If series array has been started at the previous dataset then close it
             JsonGenerator.WriteEnd(); // Closes the last series key object written

            JsonGenerator.WriteEnd(); // Closes "series" object

            _seriesArrayStarted = false;
        }



        /// <summary>
        /// Closes last observation written and observations object
        /// </summary>
        protected override void CloseObservations()
        {
            if (CurrentPosition != DataPosition.Observation && CurrentPosition != DataPosition.ObservationAttribute)
            {
                return;
            }

            JsonGenerator.WriteEnd(); // Closes observations object
        }

        /// <summary>
        /// Writes the attributes object.
        /// </summary>
        protected override void WriteStructureAttributes()
        {
            _log.Debug("{attributes}");
            StructureJsonGenerator.WriteObjectFieldStart("attributes");

            WriteStructureDatasetAttributes();
            WriteStructureDimensionGroupAttributes();

            StructureJsonGenerator.WriteArrayFieldStart("series");
            foreach (var attribute in CurrentDsdSuperObject.Attributes.Where(a => a.AttachmentLevel == AttributeAttachmentLevel.DimensionGroup))
            {
                if (attribute.AttachmentLevel == AttributeAttachmentLevel.DimensionGroup && attribute.DimensionReferences.Contains(DimensionAtObservation))
                {
                    continue;
                }

                WriteComponent(attribute, -1);
            }
            StructureJsonGenerator.WriteEndArray();

            _log.Debug("[observation]");
            StructureJsonGenerator.WriteArrayFieldStart("observation");
            foreach (var attr in DataStructureDefinition.GetObservationAttributes(DimensionAtObservation))
            {
                var superAttr = (IAttributeSuperObject)CurrentDsdSuperObject.GetComponentById(attr.Id);

                if (superAttr != null)
                {
                    WriteComponent(superAttr, -1);
                }
            }
            _log.Debug("[/observation]");
            StructureJsonGenerator.WriteEndArray();


            _log.Debug("{/attributes}");
            StructureJsonGenerator.WriteEndObject();
        }

        /// <summary>
        /// Writes the dataset array into root -> structure -> dimensions.
        /// </summary>
        protected override void WriteDimensionsDataset()
        {
            StructureJsonGenerator.WriteArrayFieldStart("dataSet");
            StructureJsonGenerator.WriteEndArray();
        }

        /// <summary>
        /// Writes the series array into root -> structure -> dimensions.
        /// </summary>
        protected override void WriteDimensionsSeries()
        {
            _log.Debug("[series]");
            StructureJsonGenerator.WriteArrayFieldStart("series");

            var position = 0;
            IDimensionSuperObject timeDimension = null;

            foreach (var dimension in CurrentDsdSuperObject.Dimensions)
            {
                if (dimension.Id.Equals(DimensionAtObservation))
                {
                    continue;
                }

                if (dimension.TimeDimension)
                {
                    // Always write the time dimension at the end.
                    timeDimension = dimension;
                }
                else
                {
                    WriteComponent(dimension, position);
                    position++;
                }
            }

            if (timeDimension != null)
            {
                WriteComponent(timeDimension, position);
            }

            _log.Debug("[/series]");
            StructureJsonGenerator.WriteEndArray();
        }

        /// <summary>
        /// Writes the observation array into root -> structure -> dimensions.
        /// </summary>
        protected override void WriteDimensionsObservation()
        {
            _log.Debug("[observation]");
            StructureJsonGenerator.WriteArrayFieldStart("observation");

            var dimension = DataStructureDefinition.GetDimension(DimensionAtObservation);
            var superObject = CurrentDsdSuperObject.GetDimensionById(DimensionAtObservation);

            // Note that a Dimensions' position is 1 indexed, but we need it 0-indexed, so subtract 1
            WriteComponent(dimension, superObject, dimension.Position - 1);

            _log.Debug("[/observation]");
            StructureJsonGenerator.WriteEndArray();
        }

        /// <summary>
        /// Writes the observation.
        /// </summary>
        /// <param name="obs">
        /// The observation.
        /// </param>
        protected override void WriteObs(IObservation obs)
        {
            WriteJsonObs(CurrentKey, PrevKey, obs);
            PrevKey = CurrentKey;
        }

        /// <summary>
        /// Writes the component.
        /// </summary>
        /// <param name="component">The component.</param>
        /// <param name="superObject">The super object.</param>
        /// <param name="position">The position.</param>
        private void WriteComponent(IComponent component, IComponentSuperObject superObject, int position)
        {
            _log.Debug("{}");
            StructureJsonGenerator.WriteStartObject();
            StructureJsonGenerator.WriteStringField("id", component.Id);
            base.WriteLocalizedText("name","names", superObject.Concept.Names, StructureJsonGenerator, true);

            if (position >= 0)
            {
                StructureJsonGenerator.WriteNumberField("keyPosition", position);
            }

            var isTime = component.Id.Equals(DimensionObject.TimeDimensionFixedId);

            StructureJsonGenerator.WriteArrayFieldStart("roles");
            StructureJsonGenerator.WriteString(component.ConceptRef.FullId); // Todo: to check!
            StructureJsonGenerator.WriteEndArray();

            _log.Debug("[values]");
            StructureJsonGenerator.WriteArrayFieldStart("values");
            var allCodes = GetReportedValues(component.Id);

            foreach (var currentCode in allCodes)
            {
                _log.Debug("{}");
                StructureJsonGenerator.WriteStartObject();
                var id = currentCode;

                if (isTime)
                {
                    var start = DateUtil.FormatDate(DateUtil.FormatDate(currentCode, true), TimeFormatEnumType.DateTime);
                    var end = DateUtil.FormatDate(DateUtil.FormatDate(currentCode, false), TimeFormatEnumType.DateTime);
                    StructureJsonGenerator.WriteStringField("start", start);
                    StructureJsonGenerator.WriteStringField("end", end);
                    StructureJsonGenerator.WriteStringField("id", id);
                    WriteLocalizedText("name", "names", currentCode, StructureJsonGenerator);
                }
                else
                {
                    var codelist = superObject.GetCodelist(true);

                    if (codelist != null)
                    {
                        var code = codelist.GetCodeByValue(currentCode);

                        if (code != null)
                        {
                            id = code.Id;
                            StructureJsonGenerator.WriteStringField("id", id);
                            WriteLocalizedText("name", "names", code.Names, StructureJsonGenerator, true);
                        }
                        else
                        {
                            WriteLocalizedText("name", "names", currentCode, StructureJsonGenerator); //Add for default value the Code associated to default lang
                        }
                    }
                }

                _log.Debug("{/}");
                StructureJsonGenerator.WriteEndObject();
            }

            _log.Debug("[/values]");
            StructureJsonGenerator.WriteEndArray();
            _log.Debug("{/}");
            StructureJsonGenerator.WriteEndObject();
        }

        /// <summary>
        /// Writes the json obs.
        /// </summary>
        /// <param name="currentKey">
        /// The current key.
        /// </param>
        /// <param name="prevKey">
        /// The previous key.
        /// </param>
        /// <param name="obs">
        /// The obs.
        /// </param>
        private void WriteJsonObs(string currentKey, string prevKey, IObservation obs)
        {
            var idx = GetReportedIndex(DimensionAtObservation, obs.ObsTime);

            if (currentKey.Equals(prevKey))
            {
                WriteJsonObs(obs, idx);
            }
            else
            {
                // Close the previous key if there was one open.
                if (prevKey != null)
                {
                    // End current object.
                    _log.Debug("{/}");
                    JsonGenerator.WriteEndObject();

                    // End Observations.
                    _log.Debug("/observations]");
                    JsonGenerator.WriteEndObject();
                }

                var seriesIndex = currentKey;

                // Start Series.
                _log.Debug("{series}");
                JsonGenerator.WriteObjectFieldStart(seriesIndex);

                _log.Debug("[attributes]");
                JsonGenerator.WriteArrayFieldStart("attributes");

                var seriesAttributes = CurrentDsdSuperObject.Attributes.Where(a => a.AttachmentLevel == AttributeAttachmentLevel.DimensionGroup);
                var timeSeries = DimensionAtObservation.Equals(DimensionObject.TimeDimensionFixedId);

                foreach (var attribute in seriesAttributes)
                {
                    if (attribute.AttachmentLevel == AttributeAttachmentLevel.DimensionGroup && attribute.DimensionReferences.Contains(DimensionAtObservation))
                    {
                        continue;
                    }

                    string value = null;

                    // If this is Time Series query against the Series Key.
                    if (timeSeries)
                    {
                        var seriesAttribute = obs.SeriesKey.GetAttribute(attribute.Id);
                        value = seriesAttribute?.Code;
                    }
                    else
                    {
                        var obsAttribute = obs.GetAttribute(attribute.Id);

                        if (obsAttribute != null)
                        {
                            value = obs.GetAttribute(attribute.Id).Code;
                        }
                    }

                    if (value == null)
                    {
                        JsonGenerator.WriteNull();
                    }
                    else
                    {
                        var reportedIndex = GetReportedIndex(attribute.Id, value);
                        JsonGenerator.WriteNumber(reportedIndex);
                    }
                }

                _log.Debug("[/attributes]");
                JsonGenerator.WriteEndArray();

                _log.Debug("[annotations]");
                JsonGenerator.WriteArrayFieldStart("annotations");
                WriteAnnotationReferences(obs.SeriesKey.Annotations, JsonGenerator);
                _log.Debug("[/annotations]");
                JsonGenerator.WriteEndArray();

                _log.Debug("{observations}");
                JsonGenerator.WriteObjectFieldStart("observations");

                WriteJsonObs(obs, idx);
            }
        }

        /// <summary>
        /// Writes the json obs.
        /// </summary>
        /// <param name="obs">The obs.</param>
        /// <param name="idx">The index.</param>
        private void WriteJsonObs(IObservation obs, int idx)
        {
            var seriesKey = idx.ToString(CultureInfo.InvariantCulture);
            _log.Debug("['variable series key']");
            JsonGenerator.WriteArrayFieldStart(seriesKey);

            // Write the observation value as the first array field.
            WriteObservationValue(obs.ObservationValue);

            

            // Write the attribute values.
            IList<int?> obsAttrs = new List<int?>();

            var seriesAttributes = CurrentDsdSuperObject.Attributes.Where(a => a.AttachmentLevel == AttributeAttachmentLevel.DimensionGroup);

            foreach (var attribute in seriesAttributes)
            {
                if (attribute.AttachmentLevel == AttributeAttachmentLevel.DimensionGroup && !attribute.DimensionReferences.Contains(DimensionAtObservation))
                {
                    continue;
                }

                var kv = obs.GetAttribute(attribute.Id) ?? obs.SeriesKey.GetAttribute(attribute.Id);
                var attrValue = kv?.Code;

                if (string.IsNullOrEmpty(attrValue))
                {
                    obsAttrs.Add(null);
                }
                else
                {
                    var index = GetReportedIndex(attribute.Id, attrValue);
                    obsAttrs.Add(index);
                }
            }

            foreach (var attr in CurrentDsdSuperObject.Measures)
            {
                var kv = obs.GetAttribute(attr.Id) ?? obs.SeriesKey.GetAttribute(attr.Id);

                //Code is for simple values and we also need to check for multiple values
                var attrValue = kv?.Code;

                if (!string.IsNullOrEmpty(attrValue))
                {
                    JsonGenerator.WriteRawValue(attrValue);
                }
                else if (kv?.ComplexNodeValues != null && kv.ComplexNodeValues.Count > 0)
                {
                    //we have array values
                    JsonWriterUtil.WriteStringArray(JsonGenerator, null, kv.ComplexNodeValues.Select(x => x.Code).ToArray());
                }
                else
                {
                    JsonGenerator.WriteNull();
                }
            }

            foreach (var attr in CurrentDsdSuperObject.ObservationAttributes)
            {
                var kv = obs.GetAttribute(attr.Id) ?? obs.SeriesKey.GetAttribute(attr.Id);
                var attrValue = kv?.Code;

                if (!string.IsNullOrEmpty(attrValue))
                {
                    var index = GetReportedIndex(attr.Id, attrValue);
                    obsAttrs.Add(index);
                }
                else if (kv?.ComplexNodeValues != null && kv.ComplexNodeValues.Count > 0)
                {
                    //we have array values
                    var indexes = new List<int>();
                    foreach(var item in kv.ComplexNodeValues)
                    {
                        attrValue = item.Code;
                        var indexComplex = GetReportedIndex(attr.Id, attrValue);
                        indexes.Add(indexComplex);
                    }
                    
                    JsonWriterUtil.WriteNumberArray(JsonGenerator, null, indexes.ToArray());
                }
                else
                {
                    obsAttrs.Add(null);
                }
            }

            // Only write out the attributes, if they are not all null and there are no annotations following.
            if (ObjectUtil.ValidCollection(obsAttrs))
            {
                if (obsAttrs.Any(a => a.HasValue) || obs.Annotations.Count > 0)
                {
                    foreach (var attrIdx in obsAttrs)
                    {
                        if (!attrIdx.HasValue)
                        {
                            JsonGenerator.WriteNull();
                        }
                        else
                        {
                            JsonGenerator.WriteNumber(attrIdx.Value);
                        }
                    }
                }
            }

            WriteAnnotationReferences(obs.Annotations, JsonGenerator);

            _log.Debug("[/'variable series key']");
            JsonGenerator.WriteEndArray();
        }
    }
}