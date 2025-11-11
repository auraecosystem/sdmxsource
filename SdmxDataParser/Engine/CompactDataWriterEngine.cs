// -----------------------------------------------------------------------
// <copyright file="CompactDataWriterEngine.cs" company="EUROSTAT">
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

using Org.Sdmxsource.Sdmx.Api.Exception;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text;
using System.Xml;

using Estat.Sri.SdmxParseBase.Engine;
using Estat.Sri.SdmxParseBase.Model;
using Estat.Sri.SdmxXmlConstants;

using Org.Sdmxsource.Sdmx.Api.Constants;
using Org.Sdmxsource.Sdmx.Api.Model.Header;
using Org.Sdmxsource.Sdmx.Api.Model.Objects.Base;
using Org.Sdmxsource.Sdmx.Api.Model.Objects.DataStructure;
using Org.Sdmxsource.Sdmx.DataParser.Properties;
using Org.Sdmxsource.Sdmx.Util.Objects;
using Org.Sdmxsource.Sdmx.Util.Sdmx;

namespace Org.Sdmxsource.Sdmx.DataParser.Engine
{
    /// <summary>
    ///     This class is responsible for writing Compact SDMX-ML data messages
    /// </summary>
    /// <example>
    ///     A sample in C# for <see cref="CompactDataWriterEngine" />
    ///     <code source="..\ReUsingExamples\DataWriting\ReUsingCompactWriter.cs" lang="cs" />
    /// </example>
    public class CompactDataWriterEngine : DataWriterEngineBase
    {
        /// <summary>
        ///     A flag indicating whether the writer should be closed.
        /// </summary>
        private readonly bool _closeXmlWriter;

        /// <summary>
        ///     The component values
        /// </summary>
        private readonly List<KeyValuePair<string, string>> _componentVals = new List<KeyValuePair<string, string>>();

        /// <summary>
        ///     The namespace used in <c>DataSet</c>, <c>Series</c> and <c>Obs</c> elements. It depends on
        ///     <see cref="IoBase.TargetSchema" />
        /// </summary>
        private NamespacePrefixPair _compactNs;

        /// <summary>
        ///     The dataset annotations
        /// </summary>
        private IAnnotation[] _datasetAnnotations;

        /// <summary>
        ///     The _disposing
        /// </summary>
        private bool _disposed;

        /// <summary>
        ///     The group annotations
        /// </summary>
        private IAnnotation[] _groupAnnotations;

        /// <summary>
        ///     The OBS annotations
        /// </summary>
        private IAnnotation[] _obsAnnotations;

        /// <summary>
        ///     The observation concept. It is affected by SDMX version and the
        ///     <see cref="DataWriterEngineBase.IsCrossSectional" />
        /// </summary>
        private string _obsConcept;

        /// <summary>
        ///     The primary measure concept
        /// </summary>
        private string _primaryMeasureConcept;

        /// <summary>
        ///     The series annotations
        /// </summary>
        private IAnnotation[] _seriesAnnotations;

        /// <summary>
        ///     This field holds a value that indicates whether the dataset element is open.
        /// </summary>
        private bool _startedDataSet;

        /// <summary>
        ///     This field holds a value that indicates whether a group element is open.
        /// </summary>
        private bool _startedGroup;

        /// <summary>
        ///     This field holds a value that indicates whether a Observation element is open.
        /// </summary>
        private bool _startedObservation;

        /// <summary>
        ///     This field holds a value that indicates whether a series element is open.
        /// </summary>
        private bool _startedSeries;

        /// <summary>
        ///     This field holds the total number of groups written to <see cref="Writer.SdmxMLWriter" />
        /// </summary>
        private int _totalGroupsWritten;

        /// <summary>
        ///     This field holds the total number of observations written to <see cref="Writer.SdmxMLWriter" />
        /// </summary>
        private int _totalObservationsWritten;

        /// <summary>
        ///     This field holds the total number of series written to <see cref="Writer.SdmxMLWriter" />
        /// </summary>
        private int _totalSeriesWritten;

        /// <summary>
        ///     Initializes a new instance of the <see cref="CompactDataWriterEngine" /> class.
        /// </summary>
        /// <param name="writer">
        ///     The writer.
        /// </param>
        /// <param name="schema">
        ///     The schema.
        /// </param>
        public CompactDataWriterEngine(XmlWriter writer, SdmxSchema schema)
            : base(writer, schema)
        {
        }

        /// <summary>
        ///     Initializes a new instance of the <see cref="CompactDataWriterEngine" /> class.
        /// </summary>
        /// <param name="writer">
        ///     The writer.
        /// </param>
        /// <param name="namespaces">
        ///     The namespaces.
        /// </param>
        /// <param name="schema">
        ///     The schema.
        /// </param>
        public CompactDataWriterEngine(XmlWriter writer, SdmxNamespaces namespaces, SdmxSchema schema)
            : base(writer, namespaces, schema)
        {
        }

        /// <summary>
        ///     Initializes a new instance of the <see cref="CompactDataWriterEngine" /> class.
        /// </summary>
        /// <param name="outStream">The out stream.</param>
        /// <param name="schemaVersion">The schema version.</param>
        public CompactDataWriterEngine(Stream outStream, SdmxSchema schemaVersion)
            : this(outStream, schemaVersion, Encoding.UTF8)
        {
        }

        /// <summary>
        ///     Initializes a new instance of the <see cref="CompactDataWriterEngine" /> class.
        /// </summary>
        /// <param name="outStream">The out stream.</param>
        /// <param name="schemaVersion">The schema version.</param>
        /// <param name="encoding">The encoding.</param>
        public CompactDataWriterEngine(Stream outStream, SdmxSchema schemaVersion, Encoding encoding)
            : this(XmlWriter.Create(outStream, new XmlWriterSettings { Encoding = encoding }), schemaVersion)
        {
            _closeXmlWriter = true;
        }

        /// <summary>
        ///     Gets the total groups written
        /// </summary>
        public int TotalGroupsWritten
        {
            get
            {
                return _totalGroupsWritten;
            }
        }

        /// <summary>
        ///     Gets the total number of observation written
        /// </summary>
        public int TotalObservationsWritten
        {
            get
            {
                return _totalObservationsWritten;
            }
        }

        /// <summary>
        ///     Gets the total Series Written.
        /// </summary>
        public int TotalSeriesWritten
        {
            get
            {
                return _totalSeriesWritten;
            }
        }

        /// <summary>
        ///     Gets the data format namespace Suffix e.g. compact
        /// </summary>
        protected override BaseDataFormatEnumType DataFormatType
        {
            get
            {
                return BaseDataFormatEnumType.Compact;
            }
        }

        /// <summary>
        ///     Gets the default namespace
        /// </summary>
        protected override NamespacePrefixPair DefaultNS
        {
            get
            {
                return Namespaces.DataSetStructureSpecific;
            }
        }

        /// <summary>
        ///     Gets the Message element tag
        /// </summary>
        protected override string MessageElement
        {
            get
            {
                return
                    NameTableCache.GetElementName(
                        IsHigherThanTwoPoinZero ? ElementNameTable.StructureSpecificData : ElementNameTable.CompactData);
            }
        }

        /// <summary>
        ///     Starts a dataset with the data conforming to the DSD
        /// </summary>
        /// <param name="dataflow">Optional. The dataflow can be provided to give extra information about the dataset.</param>
        /// <param name="dsd">The <see cref="IDataStructureObject" /> for which the dataset will be created</param>
        /// <param name="header">The <see cref="IHeader" /> of the dataset</param>
        /// <param name="annotations">
        ///     Any additional annotations that are attached to the dataset, can be null if no annotations
        ///     exist
        /// </param>
        /// <exception cref="System.ArgumentNullException">if the <paramref name="dsd" /> is null</exception>
        public override void StartDataset(
            IDataflowObject dataflow, 
            IDataStructureObject dsd, 
            IDatasetHeader header, 
            params IAnnotation[] annotations)
        {
            base.StartDataset(dataflow, dsd, header, annotations);
            _primaryMeasureConcept = GetComponentId(dsd.PrimaryMeasure);
            _compactNs = !IsHigherThanTwoPoinZero ? Namespaces.DataSetStructureSpecific : NamespacePrefixPair.Empty;
            _obsConcept = GetObsConcept(dsd);

            // we must store the annotations because the element still open and attributes may be written.
            _datasetAnnotations = annotations;
        }

        private string GetObsConcept(IDataStructureObject dsd)
        {
            
            if(IsThree && DimensionAtObservationHelper.IsAllDimensions(DimensionAtObservation))
            {
                return DimensionAtObservationHelper.BuildEffectiveDimensionAtObservation(DimensionAtObservation, dsd);
            }
            return IsHigherThanTwoPoinZero ? DimensionAtObservation : ConceptRefUtil.GetConceptId(KeyFamily.TimeDimension.ConceptRef);
        }

        /// <summary>
        ///     Start a group with <paramref name="groupId" />
        /// </summary>
        /// <param name="groupId">The group id and the element name</param>
        /// <param name="annotations">
        ///     Annotations any additional annotations that are attached to the group, can be null if no
        ///     annotations exist
        /// </param>
        /// <exception cref="System.InvalidOperationException">Started a group after starting series.</exception>
        /// <exception cref="InvalidOperationException">Cannot call a StartGroup after StartSeries</exception>
        public override void StartGroup(string groupId, params IAnnotation[] annotations)
        {
            base.StartGroup(groupId, annotations);
            if (_startedSeries)
            {
                throw new InvalidOperationException(Resources.ErrorStartGroupAfterStartSeries);
            }

            FlushDataSetAnnotations21();
            EndGroup();

            // Store annotations for both 2.0 and 2.1 as a group doesn't have any other child elements
            _groupAnnotations = annotations;

            // TODO check java for namespace in 2.0 and 2.1
            if (IsHigherThanTwoPoinZero)
            {
                WriteStartElement(ElementNameTable.Group);
                string format = string.Format(
                    CultureInfo.InvariantCulture, 
                    "{0}:{1}", 
                    Namespaces.DataSetStructureSpecific.Prefix, 
                    groupId);
                WriteAttributeString(Namespaces.Xsi, AttributeNameTable.type, format);
            }
            else
            {
                WriteStartElement(Namespaces.DataSetStructureSpecific, groupId);
            }

            _startedGroup = true;
            _totalGroupsWritten++;
        }

        /// <summary>
        ///     Start a series
        /// </summary>
        /// <param name="annotations">
        ///     Any additional annotations that are attached to the series, can be null if no annotations
        ///     exist
        /// </param>
        public override void StartSeries(params IAnnotation[] annotations)
        {
            FlushDataSetAnnotations21();
            EndGroup();

            // check if there is an already open series element
            EndSeries();
            base.StartSeries(annotations);
            _startedSeries = true;
            if (IsFlat)
            {
                _componentVals.Clear();
            }
            else
            {
                // write the series element
                WriteStartElement(_compactNs, ElementNameTable.Series);

                _totalSeriesWritten++;
            }

            _seriesAnnotations = annotations;
        }

        /// <summary>
        ///     Write an <paramref name="attribute" /> and the <paramref name="valueRen" />
        /// </summary>
        /// <param name="attribute">
        ///     The attribute concept id
        /// </param>
        /// <param name="valueRen">
        ///     The value
        /// </param>
        public override void WriteAttributeValue(string attribute, string valueRen)
        {
            attribute = GetComponentId(attribute);
            base.WriteAttributeValue(attribute, valueRen);
            if (IsFlat && _startedSeries && !_startedObservation)
            {
                _componentVals.Add(new KeyValuePair<string, string>(attribute, valueRen));
            }
            else
            {
                WriteAttributeString(attribute, valueRen);
            }
        }

        /// <summary>
        ///     Write a group <paramref name="key" /> and the <paramref name="valueRen" />
        /// </summary>
        /// <param name="key">
        ///     The key. i.e. the dimension
        /// </param>
        /// <param name="valueRen">
        ///     The value
        /// </param>
        /// <exception cref="InvalidOperationException">Start Group has not be called or Start series started..</exception>
        public override void WriteGroupKeyValue(string key, string valueRen)
        {
            key = GetComponentId(key);
            base.WriteGroupKeyValue(key, valueRen);
            if (_startedGroup)
            {
                WriteAttributeString(key, valueRen);
            }
            else
            {
                throw new InvalidOperationException(Resources.ErrorStartGroupNotCalledOrStartSeriesStarted);
            }
        }

        /// <summary>
        ///     Writes an observation, the observation concept is assumed to be that which has been defined to be at the
        ///     observation level (as declared in the start dataset method DatasetHeaderObject).
        /// </summary>
        /// <param name="obsConceptValue">May be the observation time, or the cross section value</param>
        /// <param name="obsValue">The observation value - can be numerical</param>
        /// <param name="annotations">
        ///     Any additional annotations that are attached to the observation, can be null if no
        ///     annotations exist
        /// </param>
        /// <exception cref="System.ArgumentException">
        ///     Can not write observation, as no observation concept id was given, and this is writing a flat dataset.  +
        ///     Please use the method:
        ///     <c>
        ///         WriteObservation(string observationConceptId, string obsConceptValue, string primaryMeasureValue, params
        ///         IAnnotation[] annotations)
        ///     </c>
        /// </exception>
        public override void WriteObservation(string obsConceptValue, string obsValue, params IAnnotation[] annotations)
        {
            if (IsFlat)
            {
                throw new ArgumentException(
                    "Can not write observation, as no observation concept id was given, and this is writing a flat dataset. "
                    + "Please use the method: WriteObservation(string observationConceptId, string obsConceptValue, string primaryMeasureValue, params IAnnotation[] annotations)");
            }

            WriteObservation(_obsConcept, obsConceptValue, obsValue, annotations);
        }

        /// <inheritdoc />
        public override void WriteObservation(string obsConceptValue, params IAnnotation[] annotations)
        {
            if (IsThree || KeyFamily.IsCompatible(SdmxSchema.GetFromEnum(SdmxSchemaEnumType.VersionTwoPointOne)))
            {
                WriteObservation(_obsConcept, obsConceptValue, null, annotations);
            }
            else
            {
                throw new SdmxSemmanticException("Error while closing Comp node, this function is usable only in SDMX 3.0");
            }
        }

        /// <summary>
        ///     Write the <paramref name="observationConceptId" /> and the <paramref name="primaryMeasureValue" />
        /// </summary>
        /// <param name="observationConceptId">The observation component ID</param>
        /// <param name="obsConceptValue">The co</param>
        /// <param name="primaryMeasureValue">The primary measure value</param>
        /// <param name="annotations">The annotations.</param>
        /// <exception cref="System.InvalidOperationException"><see cref="StartSeries" /> not called for SDMX v2.0 dataset</exception>
        public override void WriteObservation(
            string observationConceptId, 
            string obsConceptValue, 
            string primaryMeasureValue, 
            params IAnnotation[] annotations)
        {
            FlushSeriesAnnotations21();

            observationConceptId = GetComponentId(observationConceptId);
            base.WriteObservation(observationConceptId, obsConceptValue, primaryMeasureValue, annotations);

            if (!_startedSeries && !IsHigherThanTwoPoinZero)
            {
                throw new InvalidOperationException(Resources.ErrorStartSeriesNotCalled);
            }

            EndObservation();

            WriteStartElement(_compactNs, ElementNameTable.Obs);
            if (IsFlat)
            {
                foreach (var keyValuePair in _componentVals)
                {
                    WriteAttributeString(keyValuePair.Key, keyValuePair.Value);
                }
            }
          
            if (_datasetHeader != null && _datasetHeader.DataStructureReference.IsExplicitMeasures && IsHigherThanTwoPoinZero)
            {
                WriteAttributeString(Namespaces.Xsi, AttributeNameTable.type, string.Format(
                    CultureInfo.InvariantCulture,
                    "{0}:{1}",
                    Namespaces.DataSetStructureSpecific.Prefix,
                    obsConceptValue));
            }
            else
            {
                if (!_componentVals.Any(x=>x.Key.Equals(observationConceptId)))
                {
                    WriteAttributeString(observationConceptId, obsConceptValue);
                }
            }

            TryWriteAttribute(_primaryMeasureConcept, string.IsNullOrEmpty(primaryMeasureValue) ? DefaultObs : primaryMeasureValue);

            _startedObservation = true;
            _totalObservationsWritten++;

            // Store annotations for both 2.0 and 2.1 since Observation doesn't have any child elements.
            if (!IsFlat)
            {
                _obsAnnotations = annotations; // STORE THE ANNOTATIONS
            }
            else
            {
                var mergedSeriesObsAnnotations = new List<IAnnotation>();
                if (_seriesAnnotations != null)
                {
                    mergedSeriesObsAnnotations.AddRange(_seriesAnnotations);
                }

                if (annotations != null)
                {
                    mergedSeriesObsAnnotations.AddRange(annotations);
                }

                _obsAnnotations = mergedSeriesObsAnnotations.ToArray();
            }
        }

        /// <summary>
        ///     Write a series <paramref name="key" /> and the <paramref name="value" />
        /// </summary>
        /// <param name="key">
        ///     The key. i.e. the dimension
        /// </param>
        /// <param name="value">
        ///     The value
        /// </param>
        public override void WriteSeriesKeyValue(string key, string value)
        {
            key = GetComponentId(key);
            base.WriteSeriesKeyValue(key, value);
            if (IsFlat)
            {
                _componentVals.Add(new KeyValuePair<string, string>(key, value));
            }
            else
            {
                if (!_startedSeries)
                {
                    StartSeries();
                }

                WriteAttributeString(key, value);
            }
        }

        protected override void StartComp(string id, string type)
        {
            base.StartComp(id, type);
            if (_complexStarted)
            {
                WriteStartElement(ElementNameTable.Comp);
                WriteAttributeString("id", id);
                SdmxMLWriter.WriteAttributeString("xsi","type", Namespaces.Xsi.NS, DefaultPrefix + ":" + type);
            }
        }

        /// <summary>
        ///     Releases unmanaged and - optionally - managed resources.
        /// </summary>
        /// <param name="disposable">
        ///     <c>true</c> to release both managed and unmanaged resources; <c>false</c> to release only
        ///     unmanaged resources.
        /// </param>
        protected override void Dispose(bool disposable)
        {
            if (!_disposed)
            {
                if (disposable)
                {
                    EndGroup();
                    EndObservation();
                    EndSeries();
                    EndDataSet();
                    if (IsHigherThanTwoPoinZero)
                    {
                        WriteFooter(FooterMessage);
                    }

                    switch (SdmxMLWriter.WriteState)
                    {
                        case WriteState.Start:
                        case WriteState.Closed:
                        case WriteState.Error:
                            break;
                        default:
                            CloseMessageTag();
                            break;
                    }

                    if (_closeXmlWriter)
                    {
                        SdmxMLWriter.Close();
                    }
                }

                _disposed = true;
            }

            base.Dispose(disposable);
        }

        /// <summary>
        ///     Conditionally end DataSet element
        /// </summary>
        protected override void EndDataSet()
        {
            if (!IsHigherThanTwoPoinZero)
            {
                WriteAnnotations(ElementNameTable.Annotations, _datasetAnnotations);
                _datasetAnnotations = null;
            }

            base.EndDataSet();
            if (_startedDataSet)
            {
                _startedDataSet = false;
            }
        }

        /// <summary>
        ///     Conditionally start the DataSet if <see cref="_startedDataSet" /> is false
        /// </summary>
        /// <param name="header">
        ///     The dataset header
        /// </param>
        /// <param name="dataflow"></param>
        protected override void WriteFormatDataSet(IDatasetHeader header, IDataflowObject dataflow)
        {
            if (_startedDataSet)
            {
                EndGroup();
                EndObservation();
                EndSeries();
                EndDataSet();
            }

            NamespacePrefixPair dataSetNS = !IsHigherThanTwoPoinZero
                                                ? Namespaces.DataSetStructureSpecific
                                                : Namespaces.Message;
            WriteStartElement(dataSetNS, ElementNameTable.DataSet);
            WriteDataSetHeader(header, dataflow);
            if (dataflow != null && !IsHigherThanTwoPoinZero)
            {
                WriteDataflowValues(dataflow);
            }
            _startedDataSet = true;
        }

        /// <summary>
        /// Flushes the data set annotations for SDMX v21.
        /// </summary>
        private void FlushDataSetAnnotations21()
        {
            if (IsHigherThanTwoPoinZero && _datasetAnnotations != null)
            {
                WriteAnnotations(ElementNameTable.Annotations, _datasetAnnotations);
                _datasetAnnotations = null;
            }
        }

        /// <summary>
        /// Flushes the series annotations for SDMX v2.1
        /// </summary>
        private void FlushSeriesAnnotations21()
        {
            if (_seriesAnnotations != null && IsHigherThanTwoPoinZero && !IsFlat)
            {
                WriteAnnotations(ElementNameTable.Annotations, _seriesAnnotations);
                _seriesAnnotations = null;
            }
        }

        /// <summary>
        ///     Conditionally end group element
        /// </summary>
        private void EndGroup()
        {
            if (_startedGroup)
            {
                WriteAnnotations(ElementNameTable.Annotations, _groupAnnotations);
                _groupAnnotations = null;

                WriteEndElement();
                _startedGroup = false;
            }
        }

        /// <summary>
        ///     Conditionally end observation
        /// </summary>
        private void EndObservation()
        {
            if (_startedObservation)
            {
                WriteAnnotations(ElementNameTable.Annotations, _obsAnnotations);
                _obsAnnotations = null;

                WriteEndElement();
                _startedObservation = false;
            }
        }

        /// <summary>
        ///     Conditionally end series
        /// </summary>
        private void EndSeries()
        {
            // save it before it gets reset by EndObservation. 
            var hasObservation = _startedObservation;

            EndObservation();

            if (_startedSeries)
            {
                if (!IsHigherThanTwoPoinZero)
                {
                    WriteAnnotations(ElementNameTable.Annotations, _seriesAnnotations);
                    _seriesAnnotations = null;
                }
                else if (!hasObservation)
                {
                    // we need this in case we need to write only series. e.g. details=nodata or serieskeyonly
                    // if we have written an observation then we don't need to call this here as annotations go before observations in 2.1
                    // but if we didn't we need to call this
                    FlushSeriesAnnotations21();
                }

                if (!IsFlat)
                {
                    // in which case close it
                    WriteEndElement();
                }

                _startedSeries = false;
            }
        }
    }
}
