// -----------------------------------------------------------------------
// <copyright file="FlatDataWriter.cs" company="EUROSTAT">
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
using System.IO;
using System.Linq;
using System.Reflection;

using log4net;

using Org.Sdmxsource.Json;
using Org.Sdmxsource.Sdmx.Api.Constants;
using Org.Sdmxsource.Sdmx.Api.Manager.Retrieval;
using Org.Sdmxsource.Sdmx.Api.Model;
using Org.Sdmxsource.Sdmx.Api.Model.Data;
using Org.Sdmxsource.Sdmx.Api.Model.Objects.Base;
using Org.Sdmxsource.Sdmx.Api.Model.SuperObjects.DataStructure;
using Org.Sdmxsource.Sdmx.DataParser.Model;
using Org.Sdmxsource.Translator;

namespace Org.Sdmxsource.Sdmx.DataParser.Engine.JsonSupport
{
    /// <summary>
    /// FlatDataWriter class.
    /// </summary>
    public class JsonV10FlatDataWriter : AbstractJsonV10DataWriter
    {
        /// <summary>
        /// The log
        /// </summary>
        private static readonly ILog _log = LogManager.GetLogger(MethodBase.GetCurrentMethod().DeclaringType);

        /// <summary>
        /// The observations array started
        /// </summary>
        private bool _observationsArrayStarted;

        /// <summary>
        /// Initializes a new instance of the <see cref="FlatDataWriter"/> class.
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
        public JsonV10FlatDataWriter(JsonGenerator jsonGenerator, ISdmxSuperObjectRetrievalManager superObjectRetrievalManager, ITranslator translator)
            : base(jsonGenerator, superObjectRetrievalManager, translator)
        {
        }

        /// <summary>
        /// Writes the closing tags (only if needed) for the
        /// - observations object in the current dataSet object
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

                if (CurrentPosition == DataPosition.SeriesKey ||
                    CurrentPosition == DataPosition.SeriesKeyAttribute ||
                    CurrentPosition == DataPosition.Observation ||
                    CurrentPosition == DataPosition.ObservationAttribute ||
                    CurrentPosition == DataPosition.Dataset ||
                    CurrentPosition == DataPosition.DatasetAttribute)
                {
                    JsonGenerator.WriteEnd();

                    CloseObservations();
                }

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
        /// <param name="annotations">
        /// The annotations.
        /// </param>
        public override void StartSeries(params IAnnotation[] annotations)
        {
            base.StartSeries(annotations);

            if (!_observationsArrayStarted)
            {
                _log.Debug("{observations}");
                JsonGenerator.WriteObjectFieldStart("observations");

                _observationsArrayStarted = true;
            }
        }

        /// <summary>
        /// Closes observations array object if it has already been started
        /// </summary>
        protected override void CloseSeries()
        {
            if (!_observationsArrayStarted)
            {
                return;
            }

            // If observations array has been started at the previous dataset then close it
            JsonGenerator.WriteEndObject();

            _observationsArrayStarted = false;
        }

        /// <summary>
        /// Closes last observation written
        /// </summary>
        protected override void CloseObservations()
        {
            if (CurrentPosition != DataPosition.Observation && CurrentPosition != DataPosition.ObservationAttribute)
            {
                return;
            }

            JsonGenerator.WriteEnd();
        }

        /// <summary>
        /// Writes the attributes.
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
            JsonGenerator.WriteEndArray();

            _log.Debug("[observation]");
            JsonGenerator.WriteArrayFieldStart("observation");

            foreach (var attribute in CurrentDsdSuperObject.Attributes.Where(a => a.AttachmentLevel != AttributeAttachmentLevel.DataSet))
            {
                WriteComponent(attribute, -1);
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

            var position = 0;

            foreach (var dimension in DimensionsOrdered())
            {
                WriteComponent(dimension, position++);
            }

            JsonGenerator.WriteEndArray();
            _log.Debug("[/observation]");
        }

        /// <summary>
        /// Writes the series array into root -> structure -> dimensions.
        /// </summary>
        protected override void WriteDimensionsSeries()
        {
            JsonGenerator.WriteArrayFieldStart("series");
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
            WriteJsonObs(CurrentKey, obs);
        }

        /// <summary>
        /// The write json obs.
        /// </summary>
        /// <param name="currentKey">
        /// The current key.
        /// </param>
        /// <param name="obs">
        /// The obs.
        /// </param>
        private void WriteJsonObs(string currentKey, IObservation obs)
        {
            var seriesKey = obs.SeriesKey.GetKeyValue(_obsConceptId) == null
                ? currentKey + ":" + GetReportedIndex(_obsConceptId, obs.ObsTime)
                : currentKey;

            WriteJsonObs(obs, seriesKey);
        }

        /// <summary>
        /// The write json obs.
        /// </summary>
        /// <param name="obs">
        /// The obs.
        /// </param>
        /// <param name="seriesKey">
        /// The series key.
        /// </param>
        private void WriteJsonObs(IObservation obs, string seriesKey)
        {
            _log.Debug("['variable series key']");
            JsonGenerator.WriteArrayFieldStart(seriesKey);

            // Write the observation value as the first array field.
            WriteObservationValue(obs.ObservationValue);

            // Write the attribute values (or null).
            foreach (var attr in CurrentDsdSuperObject.Attributes.Where(a => a.AttachmentLevel != AttributeAttachmentLevel.DataSet))
            {
                var kv = obs.GetAttribute(attr.Id) ?? obs.SeriesKey.GetAttribute(attr.Id);

                var attrValue = kv != null ? 
                                        kv.Code : 
                                        attr.AttachmentLevel == AttributeAttachmentLevel.Group ? 
                                            GetGroupAttributeValue(attr.Id, obs.SeriesKey.Key, obs.ObsTime, true) : 
                                            null;

                if (attrValue == null)
                {
                    JsonGenerator.WriteNull();
                }
                else
                {
                    var idx = GetReportedIndex(attr.Id, attrValue);
                    JsonGenerator.WriteNumber(idx);
                }
            }

            // https://github.com/sdmx-twg/sdmx-json/blob/master/data-message/docs/1-sdmx-json-field-guide.md#observations

            WriteAnnotationReferences(obs.SeriesKey.Annotations);
            WriteAnnotationReferences(obs.Annotations);

            _log.Debug("[/'variable series key']");
            JsonGenerator.WriteEndArray();
        }
    }
}