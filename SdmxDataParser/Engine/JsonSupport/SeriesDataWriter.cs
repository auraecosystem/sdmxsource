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
    public class SeriesDataWriter : AbstractJsonDataWriter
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
        public SeriesDataWriter(JsonGenerator jsonGenerator, ISdmxSuperObjectRetrievalManager superObjectRetrievalManager, ITranslator translator)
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
                JsonGenerator.WriteEnd();
                JsonGenerator.WriteEnd();

                if (CurrentPosition == DataPosition.SeriesKey || CurrentPosition == DataPosition.SeriesKeyAttribute || CurrentPosition == DataPosition.Observation
                    || CurrentPosition == DataPosition.ObservationAttribute)
                {
                    JsonGenerator.WriteEnd();

                    if (CurrentPosition == DataPosition.Observation || CurrentPosition == DataPosition.ObservationAttribute)
                    {
                        JsonGenerator.WriteEnd();
                        JsonGenerator.WriteEnd();
                    }
                }

                WriteStructure();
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

            // All dimension and group attributes (not depending on dimension at observation) are reported at series level
            foreach (var dimension in DataStructureDefinition.Attributes.Where(a =>
                (a.AttachmentLevel == AttributeAttachmentLevel.DimensionGroup ||
                 a.AttachmentLevel == AttributeAttachmentLevel.Group) &&
                !a.DimensionReferences.Contains(DimensionAtObservation))
            )
            {
                var seriesAttributes = CurrentDsdSuperObject.Attributes.Where(a =>
                    a.AttachmentLevel == AttributeAttachmentLevel.DimensionGroup ||
                    a.AttachmentLevel == AttributeAttachmentLevel.Group);

                foreach (var attributeSuperObject in seriesAttributes)
                {
                    if (attributeSuperObject.Id.Equals(dimension.Id))
                    {
                        WriteComponent(attributeSuperObject, -1);
                        break;
                    }
                }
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
            JsonGenerator.WriteStringField("name", Translator.GetTranslation(superObject.Concept.Names));

            if (position >= 0)
            {
                JsonGenerator.WriteNumberField("keyPosition", position);
            }

            var isTime = component.Id.Equals(DimensionObject.TimeDimensionFixedId);

            JsonGenerator.WriteStringField("role", component.ConceptRef.FullId); //Todo: to check!

            _log.Debug("[values]");
            JsonGenerator.WriteArrayFieldStart("values");
            var allCodes = GetReportedValues(component.Id);

            foreach (var currentCode in allCodes)
            {
                _log.Debug("{}");
                JsonGenerator.WriteStartObject();
                var id = currentCode;
                var name = currentCode;

                if (isTime)
                {
                    var start = DateUtil.FormatDate(DateUtil.FormatDate(currentCode, true), TimeFormatEnumType.DateTime);
                    var end = DateUtil.FormatDate(DateUtil.FormatDate(currentCode, false), TimeFormatEnumType.DateTime);
                    JsonGenerator.WriteStringField("start", start);
                    JsonGenerator.WriteStringField("end", end);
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
                            name = Translator.GetTranslation(code.Names);
                        }
                    }
                }

                JsonGenerator.WriteStringField("id", id);
                JsonGenerator.WriteStringField("name", name);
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

                // All dimension and group attributes (not depending on dimension at observation) are reported at series level.
                var seriesAttributes = CurrentDsdSuperObject.Attributes.Where(a =>
                    a.AttachmentLevel == AttributeAttachmentLevel.DimensionGroup ||
                    a.AttachmentLevel == AttributeAttachmentLevel.Group);

                foreach (var sBean in seriesAttributes)
                {
                    var id = sBean.Id;

                    // If this is Time Series query against the Series Key.
                    var timeSeries = DimensionAtObservation.Equals(DimensionObject.TimeDimensionFixedId);
                    string value = null;

                    if (timeSeries)
                    {
                        if (obs.SeriesKey.GetAttribute(id) != null)
                        {
                            value = obs.SeriesKey.GetAttribute(id).Code;
                        }
                    }
                    else if (obs.GetAttribute(id) != null)
                    {
                        value = obs.GetAttribute(id).Code;
                    }

                    if (value == null)
                    {
                        JsonGenerator.WriteNull();
                    }
                    else
                    {
                        var reportedIndex = GetReportedIndex(id, value);
                        JsonGenerator.WriteNumber(reportedIndex);
                    }
                }

                _log.Debug("[/attributes]");
                JsonGenerator.WriteEndArray();

                _log.Debug("[annotations]");
                JsonGenerator.WriteArrayFieldStart("annotations");

                // Write the annotation values.
                foreach (var currentAnnotation in obs.SeriesKey.Annotations)
                {
                    if (!Annotations.Contains(currentAnnotation))
                    {
                        Annotations.Add(currentAnnotation);
                    }

                    var index = Annotations.IndexOf(currentAnnotation);
                    JsonGenerator.WriteNumber(index);
                }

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
            JsonGenerator.WriteRawValue(GetObservationValueRawJsonString(obs.ObservationValue));

            // Write the attribute values.
            IList<int?> obsAttrs = new List<int?>();

            foreach (var attr in CurrentDsdSuperObject.ObservationAttributes)
            {
                var kv = obs.GetAttribute(attr.Id) ?? obs.SeriesKey.GetAttribute(attr.Id);
                var attrValue = (kv != null) ? kv.Code : null;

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

            foreach (var currentAnnotation in obs.Annotations)
            {
                if (!Annotations.Contains(currentAnnotation))
                {
                    Annotations.Add(currentAnnotation);
                }

                var index = Annotations.IndexOf(currentAnnotation);
                JsonGenerator.WriteNumber(index);
            }

            _log.Debug("[/'variable series key']");
            JsonGenerator.WriteEndArray();
        }
    }
}