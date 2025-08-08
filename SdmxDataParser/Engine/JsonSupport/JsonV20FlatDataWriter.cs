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

namespace Org.Sdmxsource.Sdmx.DataParser.Engine.JsonSupport
{
    using System.Linq;
    using System.Reflection;

    using log4net;

    using Org.Sdmxsource.Json;
    using Org.Sdmxsource.Sdmx.Api.Constants;
    using Org.Sdmxsource.Sdmx.Api.Manager.Retrieval;
    using Org.Sdmxsource.Sdmx.Api.Model.Data;
    using Org.Sdmxsource.Sdmx.Api.Model.Objects.Base;
    using Org.Sdmxsource.Sdmx.Api.Model.SuperObjects.DataStructure;
    using Org.Sdmxsource.Sdmx.DataParser.Model;
    using Org.Sdmxsource.Sdmx.SdmxObjects.Model.SuperObjects.DataStructure;
    using Org.Sdmxsource.Translator;

    /// <summary>
    /// FlatDataWriter class.
    /// </summary>
    public class JsonV20FlatDataWriter : AbstractJsonV20DataWriter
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
        /// <param name="objectRetrievalManager">
        /// The objectRetrievalManager.
        /// </param>
        /// <param name="translator">
        /// The translator.
        /// </param>
        /// <param name="useHierarchicalCodelists">Use Hierarchical codelists through dataflow/dsd annotation</param>
        public JsonV20FlatDataWriter(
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
        /// <param name="annotations">
        /// The annotations.
        /// </param>
        public override void StartSeries(params IAnnotation[] annotations)
        {
            base.StartSeries(annotations);

            if (!this._observationsArrayStarted)
            {
                _log.Debug("{observations}");
                this.JsonGenerator.WriteObjectFieldStart("observations");

                this._observationsArrayStarted = true;
            }
        }

        /// <summary>
        /// Closes observations array object if it has already been started
        /// </summary>
        protected override void CloseSeries()
        {
            if (!this._observationsArrayStarted)
            {
                return;
            }

            // If observations array has been started at the previous dataset then close it
            this.JsonGenerator.WriteEndObject();

            this._observationsArrayStarted = false;
        }



        /// <summary>
        /// Closes last observation written
        /// </summary>
        protected override void CloseObservations()
        {
            if (this.CurrentPosition != DataPosition.Observation && this.CurrentPosition != DataPosition.ObservationAttribute)
            {
                return;
            }

            this.JsonGenerator.WriteEnd();
        }

        /// <summary>
        /// Writes the attributes.
        /// </summary>
        protected override void WriteStructureAttributes()
        {
            _log.Debug("{attributes}");
            this.StructureJsonGenerator.WriteObjectFieldStart("attributes");

            this.WriteStructureDatasetAttributes();
            this.WriteStructureDimensionGroupAttributes();

            this.StructureJsonGenerator.WriteArrayFieldStart("series");
            this.StructureJsonGenerator.WriteEndArray();

            this.StructureJsonGenerator.WriteArrayFieldStart("observation");
            foreach (var attribute in this.CurrentDsdSuperObject.Attributes.Where(a => a.AttachmentLevel != AttributeAttachmentLevel.DataSet && a.AttachmentLevel!= AttributeAttachmentLevel.Group))
            {
                this.WriteComponent(attribute, -1);
            }
            this.StructureJsonGenerator.WriteEndArray();

            _log.Debug("{/attributes}");
            this.StructureJsonGenerator.WriteEndObject();
        }

        /// <summary>
        /// Writes the dataset array into root -> structure -> dimensions.
        /// </summary>
        protected override void WriteDimensionsDataset()
        {
            this.StructureJsonGenerator.WriteArrayFieldStart("dataSet");
            this.StructureJsonGenerator.WriteEndArray();
        }

        /// <summary>
        /// Writes the series array into root -> structure -> dimensions.
        /// </summary>
        protected override void WriteDimensionsSeries()
        {
            this.StructureJsonGenerator.WriteArrayFieldStart("series");
            this.StructureJsonGenerator.WriteEndArray();
        }

        /// <summary>
        /// Writes the observation array into root -> structure -> dimensions.
        /// </summary>
        protected override void WriteDimensionsObservation()
        {
            _log.Debug("[observation]");
            this.StructureJsonGenerator.WriteArrayFieldStart("observation");

            var position = 0;

            foreach (var dimension in this.DimensionsOrdered())
            {
                this.WriteComponent(dimension, position++);
            }

            this.StructureJsonGenerator.WriteEndArray();
            _log.Debug("[/observation]");
        }

        /// <summary>
        /// Writes the observation.
        /// </summary>
        /// <param name="obs">
        /// The observation.
        /// </param>
        protected override void WriteObs(IObservation obs)
        {
            this.WriteJsonObs(this.CurrentKey, obs);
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
            var seriesKey = obs.SeriesKey.GetKeyValue(this._obsConceptId) == null
                ? (string.IsNullOrEmpty(currentKey) ? string.Empty : currentKey + ":") + this.GetReportedIndex(this._obsConceptId, obs.ObsTime)
                : currentKey;

            this.WriteJsonObs(obs, seriesKey);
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
            this.JsonGenerator.WriteArrayFieldStart(seriesKey);

            this.WriteMeasures(obs);

            // Write the observation value as the first array field.
            //this.WriteObservationValue(obs.ObservationValue);

            // Write the attribute values (or null).
            foreach (var attr in this.CurrentDsdSuperObject.Attributes.Where(
                a => a.AttachmentLevel != AttributeAttachmentLevel.DataSet
                     && a.AttachmentLevel != AttributeAttachmentLevel.Group))
            {
                var kv = obs.GetAttribute(attr.Id) ?? obs.SeriesKey.GetAttribute(attr.Id);

                var attrValue = kv?.Code;

                if (attrValue == null)
                {
                    this.JsonGenerator.WriteNull();
                }
                else
                {
                    var idx = this.GetReportedIndex(attr.Id, attrValue);
                    this.JsonGenerator.WriteNumber(idx);
                }
            }

            // https://github.com/sdmx-twg/sdmx-json/blob/master/data-message/docs/1-sdmx-json-field-guide.md#observations

            this.WriteAnnotationReferences(obs.SeriesKey.Annotations, this.JsonGenerator);
            this.WriteAnnotationReferences(obs.Annotations, this.JsonGenerator);

            _log.Debug("[/'variable series key']");
            this.JsonGenerator.WriteEndArray();
        }

        private void WriteMeasures(IObservation obs)
        {
            IPrimaryMeasureSuperObject primaryMeasure = (IPrimaryMeasureSuperObject)this.CurrentDsdSuperObject.PrimaryMeasure;

            if (primaryMeasure != null)
            {
                WriteMeasureValue(obs, primaryMeasure.Id);
            }

            foreach (IMeasureSuperObject attr in this.CurrentDsdSuperObject.Measures)
            {
                WriteMeasureValue(obs, attr.Id);
            }
        }
    }
}