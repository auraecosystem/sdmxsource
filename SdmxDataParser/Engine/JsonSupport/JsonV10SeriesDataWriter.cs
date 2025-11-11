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

using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Reflection;

using log4net;

using Org.Sdmxsource.Json;
using Org.Sdmxsource.Sdmx.Api.Constants;
using Org.Sdmxsource.Sdmx.Api.Constants.InterfaceConstant;
using Org.Sdmxsource.Sdmx.Api.Manager.Retrieval;
using Org.Sdmxsource.Sdmx.Api.Model;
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
    public class JsonV10SeriesDataWriter : AbstractJsonV10DataWriter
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
        /// <param name="translator">
        /// The translator.
        /// </param>
        public JsonV10SeriesDataWriter(JsonGenerator jsonGenerator, ISdmxSuperObjectRetrievalManager superObjectRetrievalManager, ITranslator translator)
            : base(jsonGenerator, superObjectRetrievalManager, translator)
        {
        }

        /// <summary>
        /// Writes the closing tags (only if needed) for the
        /// - observations object in the current series object
        /// - current series object
        /// - series object in the current dataSet object
        /// - current dataSet object
        /// - dataSets array
        /// along with the structure.
        /// </summary>
        /// <param name="footer">
        /// The footer.
        /// </param>
        public override void Close(params IFooterMessage[] footer)
        {
            base.Close(footer);

            try
            {
                CloseDataSet(true);

                JsonGenerator.WriteEnd(); // Closes dataSets array

                WriteStructure();

                WriteErrors();
            }
            catch (IOException e)
            {
                throw new ArgumentException("Illegal argument", e);
            }
            finally
            {
                JsonGenerator.Close();
            }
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
        protected override void WriteAttributes()
        {
            _log.Debug("{attributes}");
            JsonGenerator.WriteObjectFieldStart("attributes");
            JsonGenerator.WriteArrayFieldStart("dataSet");

            foreach (var attr in DataStructureDefinition.DatasetAttributes)
            {
                var superAttr = (IAttributeSuperObject)CurrentDsdSuperObject.GetComponentById(attr.Id);

                if (superAttr != null)
                {
                    WriteComponent(superAttr, -1);
                }
            }

            JsonGenerator.WriteEndArray();

            JsonGenerator.WriteArrayFieldStart("series");

            var seriesAttributes = CurrentDsdSuperObject.Attributes.Where(a =>
                a.AttachmentLevel == AttributeAttachmentLevel.DimensionGroup ||
                a.AttachmentLevel == AttributeAttachmentLevel.Group).ToList();

            foreach (var attribute in DataStructureDefinition.Attributes.Where(a =>
                a.AttachmentLevel == AttributeAttachmentLevel.DimensionGroup || a.AttachmentLevel == AttributeAttachmentLevel.Group))
            {
                if (attribute.AttachmentLevel == AttributeAttachmentLevel.DimensionGroup && attribute.DimensionReferences.Contains(DimensionAtObservation))
                {
                    continue;
                }

                if (attribute.AttachmentLevel == AttributeAttachmentLevel.Group)
                {
                    var group = CurrentDsdSuperObject.Groups.First(x => x.Id.Equals(attribute.AttachmentGroup));

                    if (group.Dimensions.Any(x => x.Id.Equals(DimensionAtObservation)))
                    {
                        continue;
                    }
                }

                WriteComponent(seriesAttributes.First(x => x.Id.Equals(attribute.Id)), -1);
            }

            JsonGenerator.WriteEndArray();

            _log.Debug("[observation]");
            JsonGenerator.WriteArrayFieldStart("observation");

            foreach (var attr in DataStructureDefinition.GetObservationAttributes(DimensionAtObservation))
            {
                var superAttr = (IAttributeSuperObject)CurrentDsdSuperObject.GetComponentById(attr.Id);

                if (superAttr != null)
                {
                    WriteComponent(superAttr, -1);
                }
            }

            _log.Debug("[/observation]");
            JsonGenerator.WriteEndArray();

            _log.Debug("{/attributes}");
            JsonGenerator.WriteEndObject();
        }

        /// <summary>
        /// Writes the dataset array into root -> structure -> dimensions.
        /// </summary>
        protected override void WriteDimensionsDataset()
        {
            JsonGenerator.WriteArrayFieldStart("dataset");
            JsonGenerator.WriteEndArray();
        }

        /// <summary>
        /// Writes the observation array into root -> structure -> dimensions.
        /// </summary>
        protected override void WriteDimensionsObservation()
        {
            _log.Debug("[observation]");
            JsonGenerator.WriteArrayFieldStart("observation");

            var dimension = DataStructureDefinition.GetDimension(DimensionAtObservation);
            var superObject = CurrentDsdSuperObject.GetDimensionById(DimensionAtObservation);

            // Note that a Dimensions' position is 1 indexed, but we need it 0-indexed, so subtract 1
            WriteComponent(dimension, superObject, dimension.Position - 1);

            _log.Debug("[/observation]");
            JsonGenerator.WriteEndArray();
        }

        /// <summary>
        /// Writes the series array into root -> structure -> dimensions.
        /// </summary>
        protected override void WriteDimensionsSeries()
        {
            _log.Debug("[series]");
            JsonGenerator.WriteArrayFieldStart("series");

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
            JsonGenerator.WriteEndArray();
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
            JsonGenerator.WriteStartObject();
            JsonGenerator.WriteStringField("id", component.Id);
            base.WriteLocalizedText("name","names", superObject.Concept.Names);

            if (position >= 0)
            {
                JsonGenerator.WriteNumberField("keyPosition", position);
            }

            var isTime = component.Id.Equals(DimensionObject.TimeDimensionFixedId);

            JsonGenerator.WriteArrayFieldStart("roles");
            JsonGenerator.WriteString(component.ConceptRef.FullId); // Todo: to check!
            JsonGenerator.WriteEndArray();

            _log.Debug("[values]");
            JsonGenerator.WriteArrayFieldStart("values");
            var allCodes = GetReportedValues(component.Id);

            foreach (var currentCode in allCodes)
            {
                _log.Debug("{}");
                JsonGenerator.WriteStartObject();
                var id = currentCode;

                if (isTime)
                {
                    var start = DateUtil.FormatDate(DateUtil.FormatDate(currentCode, true), TimeFormatEnumType.DateTime);
                    var end = DateUtil.FormatDate(DateUtil.FormatDate(currentCode, false), TimeFormatEnumType.DateTime);
                    JsonGenerator.WriteStringField("start", start);
                    JsonGenerator.WriteStringField("end", end);
                    JsonGenerator.WriteStringField("id", id);
                    WriteLocalizedText("name", "names", currentCode);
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
                            JsonGenerator.WriteStringField("id", id);
                            WriteLocalizedText("name", "names", code.Names, true);
                        }
                        else
                        {
                            WriteLocalizedText("name", "names", currentCode); //Add for default value the Code associated to default lang
                        }
                    }
                }

                _log.Debug("{/}");
                JsonGenerator.WriteEndObject();
            }

            _log.Debug("[/values]");
            JsonGenerator.WriteEndArray();
            _log.Debug("{/}");
            JsonGenerator.WriteEndObject();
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

                var seriesAttributes = CurrentDsdSuperObject.Attributes.Where(a =>
                    a.AttachmentLevel == AttributeAttachmentLevel.DimensionGroup ||
                    a.AttachmentLevel == AttributeAttachmentLevel.Group);

                var timeSeries = DimensionAtObservation.Equals(DimensionObject.TimeDimensionFixedId);

                foreach (var attribute in seriesAttributes)
                {
                    if (attribute.AttachmentLevel == AttributeAttachmentLevel.DimensionGroup && attribute.DimensionReferences.Contains(DimensionAtObservation))
                    {
                        continue;
                    }

                    if (attribute.AttachmentLevel == AttributeAttachmentLevel.Group)
                    {
                        var group = CurrentDsdSuperObject.Groups.First(x => x.Id.Equals(attribute.AttachmentGroup));

                        if (group.Dimensions.Any(x => x.Id.Equals(DimensionAtObservation)))
                        {
                            continue;
                        }
                    }

                    string value = null;

                    // If this is Time Series query against the Series Key.
                    if (timeSeries)
                    {
                        var seriesAttribute = obs.SeriesKey.GetAttribute(attribute.Id);

                        if (seriesAttribute != null)
                        {
                            value = seriesAttribute.Code;
                        }
                        else
                        {
                            // If group attribute check if there has been value provided in a group-typed keyable
                            var attributeValue = GetGroupAttributeValue(attribute.Id, obs.SeriesKey.Key, obs.ObsTime, false);

                            if (!string.IsNullOrEmpty(attributeValue))
                            {
                                value = attributeValue;
                            }
                        }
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
                WriteAnnotationReferences(obs.SeriesKey.Annotations);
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

            var seriesAttributes = CurrentDsdSuperObject.Attributes.Where(a =>
                a.AttachmentLevel == AttributeAttachmentLevel.DimensionGroup ||
                a.AttachmentLevel == AttributeAttachmentLevel.Group);

            var timeSeries = DimensionAtObservation.Equals(DimensionObject.TimeDimensionFixedId);

            foreach (var attribute in seriesAttributes)
            {
                if (attribute.AttachmentLevel == AttributeAttachmentLevel.DimensionGroup && !attribute.DimensionReferences.Contains(DimensionAtObservation))
                {
                    continue;
                }

                if (attribute.AttachmentLevel == AttributeAttachmentLevel.Group)
                {
                    var group = CurrentDsdSuperObject.Groups.First(x => x.Id.Equals(attribute.AttachmentGroup));

                    if (!group.Dimensions.Any(x => x.Id.Equals(DimensionAtObservation)))
                    {
                        continue;
                    }
                }

                var kv = obs.GetAttribute(attribute.Id) ?? obs.SeriesKey.GetAttribute(attribute.Id);
                var attrValue = kv?.Code ?? GetGroupAttributeValue(attribute.Id, obs.SeriesKey.Key, obs.ObsTime, false);

                if (attrValue == null)
                {
                    obsAttrs.Add(null);
                }
                else
                {
                    var index = GetReportedIndex(attribute.Id, attrValue);
                    obsAttrs.Add(index);
                }
            }

            foreach (var attr in CurrentDsdSuperObject.ObservationAttributes)
            {
                var kv = obs.GetAttribute(attr.Id) ?? obs.SeriesKey.GetAttribute(attr.Id);
                var attrValue = kv?.Code;

                if (attrValue == null)
                {
                    obsAttrs.Add(null);
                }
                else
                {
                    var index = GetReportedIndex(attr.Id, attrValue);
                    obsAttrs.Add(index);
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

            WriteAnnotationReferences(obs.Annotations);

            _log.Debug("[/'variable series key']");
            JsonGenerator.WriteEndArray();
        }
    }
}