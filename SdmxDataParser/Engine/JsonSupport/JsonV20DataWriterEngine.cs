// -----------------------------------------------------------------------
// <copyright file="JsoncDataWriterEngine.cs" company="EUROSTAT">
//   Date Created : 2013-01-29
//   Copyright (c) 2012, 2016 by the European Union. 
//     All rights reserved. This program and the accompanying materials are made
//    available under the terms of the GNU Lesser General Public License v 3.0
//    which accompanies this distribution, and is available at
//    http://www.gnu.org/licenses/lgpl.html
//     This file is part of SdmxDataParser.
//     SdmxDataParser is free software: you can redistribute it and/or modify
//     it under the terms of the GNU Lesser General Public License as published by
//     the Free Software Foundation, either version 3 of the License, or
//     (at your option) any later version.
//     SdmxDataParser is distributed in the hope that it will be useful,
//     but WITHOUT ANY WARRANTY; without even the implied warranty of
//     MERCHANTABILITY or FITNESS FOR A PARTICULAR PURPOSE.  See the
//     GNU Lesser General Public License for more details.
//     You should have received a copy of the GNU Lesser General Public License
//     along with SdmxDataParser.  If not, see <http://www.gnu.org/licenses/>.
//     Contributors:
//     Metadata Technology - initial API and implementation
// </copyright>
// -----------------------------------------------------------------------
using System;
using System.Collections.Generic;
using System.IO;
using System.Text;

using log4net;

using Org.Sdmxsource.Json;
using Org.Sdmxsource.Sdmx.Api.Constants;
using Org.Sdmxsource.Sdmx.Api.Constants.InterfaceConstant;
using Org.Sdmxsource.Sdmx.Api.Engine;
using Org.Sdmxsource.Sdmx.Api.Manager.Retrieval;
using Org.Sdmxsource.Sdmx.Api.Model;
using Org.Sdmxsource.Sdmx.Api.Model.Data;
using Org.Sdmxsource.Sdmx.Api.Model.Header;
using Org.Sdmxsource.Sdmx.Api.Model.Objects.Base;
using Org.Sdmxsource.Sdmx.Api.Model.Objects.DataStructure;
using Org.Sdmxsource.Sdmx.Util.Date;
using Org.Sdmxsource.Translator;
using Org.Sdmxsource.Util;

namespace Org.Sdmxsource.Sdmx.DataParser.Engine.JsonSupport
{
    /// <summary>
    /// This class is responsible for writing SDMX-JSON data messages.
    /// </summary>
    public class JsonV20DataWriterEngine : IDataWriterEngine
    {
        /// <summary>
        /// The _log.
        /// </summary>
        private static readonly ILog _log = LogManager.GetLogger(System.Reflection.MethodBase.GetCurrentMethod().DeclaringType);

        /// <summary>
        /// The _json generator.
        /// </summary>
        private readonly JsonGenerator _jsonGenerator;

        /// <summary>
        /// The _super object retrieval manager.
        /// </summary>
        private readonly ISdmxSuperObjectRetrievalManager _superObjectRetrievalManager;

        private readonly ISdmxObjectRetrievalManager _objectRetrievalManager;

        /// <summary>
        /// The _translator.
        /// </summary>
        private readonly ITranslator _translator;

        private readonly bool _useHierarchicalCodelists;

        /// <summary>
        /// The _disposed.
        /// </summary>
        private bool _disposed;

        /// <summary>
        /// The _header.
        /// </summary>
        private IHeader _header;

        /// <summary>
        /// The _header written.
        /// </summary>
        private bool _headerWritten;

        /// <summary>
        /// The _internal writer.
        /// </summary>
        private AbstractJsonV20DataWriter _internalWriter;

        /// <summary>
        /// The _effective dimension
        /// </summary>
        private string _effectiveDimension;

        /// <summary>
        /// Initializes a new instance of the <see cref="JsonDataWriterEngine"/> class.
        /// </summary>
        /// <param name="outStream">
        /// The output stream.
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
        public JsonV20DataWriterEngine(
            Stream outStream, 
            ISdmxSuperObjectRetrievalManager superObjectRetrievalManager, 
            ISdmxObjectRetrievalManager objectRetrievalManager, 
            ITranslator translator,
            bool useHierarchicalCodelists
         )
        {
            if (outStream == null)
            {
                throw new ArgumentNullException("outStream");
            }

            if (superObjectRetrievalManager == null)
            {
                throw new ArgumentNullException("superObjectRetrievalManager");
            }

            if (translator == null)
            {
                throw new ArgumentNullException("translator");
            }


            _jsonGenerator = new JsonGenerator(new StreamWriter(outStream, new UTF8Encoding(false)));

            _superObjectRetrievalManager = superObjectRetrievalManager;
            _objectRetrievalManager = objectRetrievalManager;
            _translator = translator;
            _useHierarchicalCodelists = useHierarchicalCodelists;
        }

        /// <summary>
        /// Writes the closing tags along with the structure.
        /// </summary>
        /// <param name="footer">
        /// The footer.
        /// </param>
        public void Close(params IFooterMessage[] footer)
        {
            Dispose();
        }

        /// <summary>
        /// Performs application-defined tasks associated with freeing, releasing, or resetting unmanaged resources.
        /// </summary>
        public void Dispose()
        {
            Dispose(true);
            GC.SuppressFinalize(this);
        }

        /// <summary>
        /// Starts the dataset.
        /// </summary>
        /// <param name="dataflow">
        /// The dataflow.
        /// </param>
        /// <param name="dsd">
        /// The data structure.
        /// </param>
        /// <param name="header">
        /// The header.
        /// </param>
        /// <param name="annotations">
        /// The annotations.
        /// </param>
        public void StartDataset(IDataflowObject dataflow, IDataStructureObject dsd, IDatasetHeader header, params IAnnotation[] annotations)
        {
            if (!_headerWritten)
            {
                // Start document
                _jsonGenerator.WriteStartObject();

                // Create the appropriate internal writer.
                string dimensionAtObservation = null;

                if (header != null && header.DataStructureReference != null)
                {
                    dimensionAtObservation = header.DataStructureReference.DimensionAtObservation;
                }

                if (!ObjectUtil.ValidString(dimensionAtObservation))
                {
                    dimensionAtObservation = DimensionObject.TimeDimensionFixedId;
                }

                if ( DatasetStructureReference.AllDimensions.Equals(dimensionAtObservation))
                {
                    _effectiveDimension = ComputeDimensionAtObs(dsd);
                    _internalWriter = new JsonV20FlatDataWriter(
                        _jsonGenerator, 
                        _superObjectRetrievalManager, 
                        _objectRetrievalManager, 
                        _translator,
                        _useHierarchicalCodelists
                    );
                }
                else
                {
                    _effectiveDimension = dimensionAtObservation;
                    _internalWriter = new JsonV20SeriesDataWriter(
                        _jsonGenerator, 
                        _superObjectRetrievalManager, 
                        _objectRetrievalManager, 
                        _translator,
                        _useHierarchicalCodelists
                    );
                }

                WriteDocumentHeader();
                _headerWritten = true;
            }

            _internalWriter.StartDataset(dataflow, dsd, header, annotations);
        }

        /// <summary>
        /// Start a group.
        /// </summary>
        /// <param name="groupId">
        /// The group id.
        /// </param>
        /// <param name="annotations">
        /// The annotations.
        /// </param>
        public void StartGroup(string groupId, params IAnnotation[] annotations)
        {
            _internalWriter.StartGroup(groupId, annotations);
        }

        /// <summary>
        /// Starts the series.
        /// </summary>
        /// <param name="annotations">
        /// The annotations.
        /// </param>
        public void StartSeries(params IAnnotation[] annotations)
        {
            _internalWriter.StartSeries(annotations);
        }

        /// <summary>
        /// Writes the attribute value.
        /// </summary>
        /// <param name="id">
        /// The id.
        /// </param>
        /// <param name="valueRen">
        /// The value.
        /// </param>
        public void WriteAttributeValue(string id, string valueRen)
        {
            _internalWriter.WriteAttributeValue(id, valueRen);
        }

        public void WriteComplexAttributeValue(IKeyValue keyValue)
        {
            _internalWriter.WriteComplexAttributeValue(keyValue);
        }

        public void WriteComplexMeasureValue(IKeyValue keyValue)
        {
            WriteComplexAttributeValue(keyValue);
        }

        /// <summary>
        /// Writes the group key value.
        /// </summary>
        /// <param name="id">
        /// The id.
        /// </param>
        /// <param name="valueRen">
        /// The value.
        /// </param>
        public void WriteGroupKeyValue(string id, string valueRen)
        {
            _internalWriter.WriteGroupKeyValue(id, valueRen);
        }

        /// <summary>
        /// Writes the header.
        /// </summary>
        /// <param name="header">
        /// The header.
        /// </param>
        public void WriteHeader(IHeader header)
        {
            _header = header;

            // Don't attempt to write the header yet, since the internalWriter object has not been set up.
            // The header will be written by the JSON DataWriterEngines before the first Dataset is written.
        }

        public void WriteMeasureValue(string id, string value)
        {
            WriteAttributeValue(id, value);
        }

        /// <summary>
        /// Writes the observation.
        /// </summary>
        /// <param name="obsConceptValue">
        /// The observation concept value.
        /// </param>
        /// <param name="obsValue">
        /// The observation value.
        /// </param>
        /// <param name="annotations">
        /// The annotations.
        /// </param>
        public void WriteObservation(string obsConceptValue, string obsValue, params IAnnotation[] annotations)
        {
            _internalWriter.WriteObservation(_effectiveDimension, obsConceptValue, obsValue, annotations);
        }

        /// <summary>
        /// Writes the observation.
        /// </summary>
        /// <param name="observationConceptId">
        /// The observation concept id.
        /// </param>
        /// <param name="obsConceptValue">
        /// The observation concept value.
        /// </param>
        /// <param name="obsValue">
        /// The observation value.
        /// </param>
        /// <param name="annotations">
        /// The annotations.
        /// </param>
        public void WriteObservation(string observationConceptId, string obsConceptValue, string obsValue, params IAnnotation[] annotations)
        {
            _internalWriter.WriteObservation(observationConceptId, obsConceptValue, obsValue, annotations);
        }

        /// <summary>
        /// Writes the observation.
        /// </summary>
        /// <param name="obsTime">
        /// The observation time.
        /// </param>
        /// <param name="obsValue">
        /// The observation value.
        /// </param>
        /// <param name="sdmxSwTimeFormat">
        /// The SDMX time format.
        /// </param>
        /// <param name="annotations">
        /// The annotations.
        /// </param>
        public void WriteObservation(DateTime obsTime, string obsValue, TimeFormat sdmxSwTimeFormat, params IAnnotation[] annotations)
        {
            _internalWriter.WriteObservation(obsTime, obsValue, sdmxSwTimeFormat, annotations);
        }

        public void WriteObservation(string obsConceptValue, params IAnnotation[] annotations)
        {
            _internalWriter.WriteObservation(obsConceptValue,null,annotations);
        }

        /// <summary>
        /// Writes the series key value.
        /// </summary>
        /// <param name="id">
        /// The id.
        /// </param>
        /// <param name="valueRen">
        /// The value.
        /// </param>
        public void WriteSeriesKeyValue(string id, string valueRen)
        {
            _internalWriter.WriteSeriesKeyValue(id, valueRen);
        }

        /// <summary>
        /// Releases unmanaged and - optionally - managed resources.
        /// </summary>
        /// <param name="disposable">
        /// <c>true</c> to release both managed and unmanaged resources; <c>false</c> to release only unmanaged resources.
        /// </param>
        protected virtual void Dispose(bool disposable)
        {
            if (!_disposed)
            {
                if (disposable)
                {
                    if (_internalWriter != null)
                    {
                        _internalWriter.Close();
                    }

                    if (_jsonGenerator != null)
                    {
                        _jsonGenerator.Close();
                    }
                }

                _disposed = true;
            }
        }

        /// <summary>
        /// The write contact details.
        /// </summary>
        /// <param name="partyObject">
        /// The party object.
        /// </param>
        private void WriteContactDetails(IParty partyObject)
        {
            string senderId = "unknown";
            string senderName = "unknown";
            IList<ITextTypeWrapper> textTypeWrapper = null;

            if (partyObject != null)
            {
                senderId = partyObject.Id;

                if (ObjectUtil.ValidCollection(partyObject.Name))
                {
                    textTypeWrapper = partyObject.Name;
                }
            }
                
            _jsonGenerator.WriteStringField("id", senderId);

            if(textTypeWrapper != null)
            {
                _internalWriter.WriteLocalizedText("name", "names", textTypeWrapper, _jsonGenerator, true);
            }
            else
            {
                _internalWriter.WriteLocalizedText("name", "names", senderName, _jsonGenerator);
            }
        }

        /// <summary>
        /// The write document header.
        /// </summary>
        private void WriteDocumentHeader()
        {
            string id;
            DateTime prepared;
            bool isTest;

            if (_header != null)
            {
                id = _header.Id;
                prepared = _header.Prepared.GetValueOrDefault(DateTime.Now);
                isTest = _header.Test;
            }
            else
            {
                id = Guid.NewGuid().ToString();
                prepared = DateTime.Now;
                isTest = false;
            }

            _log.Debug("{meta}");
            _jsonGenerator.WriteObjectFieldStart("meta");
            _jsonGenerator.WriteStringField("schema", SdmxConstants.DataJsonV20);
            _jsonGenerator.WriteStringField("id", id);
            _jsonGenerator.WriteStringField("prepared", DateUtil.FormatDateUTC(prepared));
            _jsonGenerator.WriteBooleanField("test", isTest);
            
            _jsonGenerator.WriteArrayFieldStart("contentLanguages");

            foreach (var lang in _translator.SelectedLanguages)
            {
                _jsonGenerator.WriteString(lang);
            }

            _jsonGenerator.WriteEndArray();

            WriteSender();
            WriteReceiver();

            _jsonGenerator.WriteEndObject();
            _log.Debug("{/meta}");

            _headerWritten = true;
        }

        /// <summary>
        /// The write receiver.
        /// </summary>
        private void WriteReceiver()
        {
            if (_header == null || !ObjectUtil.ValidCollection(_header.Receiver))
            {
                // Do not write receiver since it's empty.
                return;
            }

            _log.Debug("{receiver}");

            _jsonGenerator.WriteObjectFieldStart("receiver");

            // Simply use the first receiver.
            IParty receiver = _header.Receiver[0];
            WriteContactDetails(receiver);

            _log.Debug("{/receiver}");
            _jsonGenerator.WriteEndObject();
        }

        /// <summary>
        /// The write sender.
        /// </summary>
        private void WriteSender()
        {
            _log.Debug("{sender}");
            _jsonGenerator.WriteObjectFieldStart("sender");

            IParty sender = null;
            if (_header != null)
            {
                sender = _header.Sender;
            }

            WriteContactDetails(sender);

            _log.Debug("{/sender}");
            _jsonGenerator.WriteEndObject();
        }

        private static string ComputeDimensionAtObs(IDataStructureObject dsd)
        {
            // It cannot be null
            string dimensionAtObservation = null;
            IList<IDimension> measures = dsd.GetDimensions(
                SdmxStructureEnumType.MeasureDimension,
                SdmxStructureEnumType.Dimension,
                SdmxStructureEnumType.TimeDimension
            );

            if (ObjectUtil.ValidCollection(measures))
            {
                dimensionAtObservation = measures[measures.Count - 1].Id;
            }
            return dimensionAtObservation;
        }

    }
}