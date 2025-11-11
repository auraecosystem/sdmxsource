// -----------------------------------------------------------------------
// <copyright file="CrossSectionalWriterEngine.cs" company="EUROSTAT">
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
using System.Globalization;
using System.IO;
using System.Text;
using System.Xml;

using Estat.Sri.SdmxParseBase.Model;
using Estat.Sri.SdmxXmlConstants;

using Org.Sdmxsource.Sdmx.Api.Constants;
using Org.Sdmxsource.Sdmx.Api.Model.Header;
using Org.Sdmxsource.Sdmx.Api.Model.Objects.Base;
using Org.Sdmxsource.Sdmx.Api.Model.Objects.DataStructure;
using Org.Sdmxsource.Sdmx.DataParser.Properties;

namespace Org.Sdmxsource.Sdmx.DataParser.Engine
{
    /// <summary>
    ///     The cross sectional writer.
    /// </summary>
    /// <example>
    ///     A sample in C# for <see cref="CrossSectionalWriterEngine" />
    ///     <code source="..\ReUsingExamples\DataWriting\ReUsingCrossWriter.cs" lang="cs" />
    /// </example>
    public class CrossSectionalWriterEngine : DataStreamWriterBase, ICrossSectionalWriterEngine
    {
        /// <summary>
        ///     A flag indicating whether the writer should be closed.
        /// </summary>
        private readonly bool _closeXmlWriter;

        /// <summary>
        ///     The disposed
        /// </summary>
        private bool _disposed;

        /// <summary>
        ///     This field holds a value that indicates whether the dataset element is open.
        /// </summary>
        private bool _startedDataSet;

        /// <summary>
        ///     This field holds a value that indicates whether the XS Group element is open.
        /// </summary>
        private bool _startedGroup;

        /// <summary>
        ///     This field holds a value that indicates whether the observation element is open.
        /// </summary>
        private bool _startedObservation;

        /// <summary>
        ///     This field holds a value that indicates whether the Section element is open.
        /// </summary>
        private bool _startedSection;

        /// <summary>
        ///     The total observations written.
        /// </summary>
        private int _totalObservationsWritten;

        /// <summary>
        ///     The total sections written.
        /// </summary>
        private int _totalSectionsWritten;

        /// <summary>
        ///     The total cross sectional groups written.
        /// </summary>
        private int _totalXSGroupsWritten;

        private string _primaryMeasureName;

        /// <summary>
        ///     Initializes a new instance of the <see cref="CrossSectionalWriterEngine" /> class.
        /// </summary>
        /// <param name="writer">
        ///     The output <see cref="XmlWriter" />
        /// </param>
        /// <param name="sdmxVersion">
        ///     The SDMX Version.
        /// </param>
        public CrossSectionalWriterEngine(Stream writer, SdmxSchema sdmxVersion)
            : this(writer, sdmxVersion, Encoding.UTF8)
        {
        }

        /// <summary>
        ///     Initializes a new instance of the <see cref="CrossSectionalWriterEngine" /> class.
        /// </summary>
        /// <param name="writer">The output <see cref="XmlWriter" /></param>
        /// <param name="sdmxVersion">The SDMX Version.</param>
        /// <param name="encoding">The encoding.</param>
        public CrossSectionalWriterEngine(Stream writer, SdmxSchema sdmxVersion, Encoding encoding)
            : this(XmlWriter.Create(writer, new XmlWriterSettings { Encoding = encoding }), sdmxVersion)
        {
            _closeXmlWriter = true;
        }

        /// <summary>
        ///     Initializes a new instance of the <see cref="CrossSectionalWriterEngine" /> class.
        /// </summary>
        /// <param name="writer">
        ///     The output <see cref="XmlWriter" />
        /// </param>
        /// <param name="sdmxVersion">
        ///     The SDMX Version.
        /// </param>
        public CrossSectionalWriterEngine(XmlWriter writer, SdmxSchema sdmxVersion)
            : this(writer, sdmxVersion, false)
        {
        }

        /// <summary>
        ///     Initializes a new instance of the <see cref="CrossSectionalWriterEngine" /> class.
        /// </summary>
        /// <param name="writer">
        ///     The output <see cref="XmlWriter" />
        /// </param>
        /// <param name="sdmxVersion">
        ///     The SDMX Version.
        /// </param>
        /// <param name="useEstatUrn">
        ///     The use ESTAT URN format.
        /// </param>
        /// <exception cref="ArgumentException">Not compatible sdmx version.</exception>
        public CrossSectionalWriterEngine(XmlWriter writer, SdmxSchema sdmxVersion, bool useEstatUrn)
            : base(writer, sdmxVersion)
        {
            if (sdmxVersion != SdmxSchemaEnumType.VersionTwo && sdmxVersion != SdmxSchemaEnumType.VersionOne)
            {
                throw new ArgumentException(Resources.ErrorCrossWith21, "sdmxVersion");
            }

            Namespaces.UseEstatUrn = useEstatUrn;
        }

        /// <summary>
        ///     Initializes a new instance of the <see cref="CrossSectionalWriterEngine" /> class.
        /// </summary>
        /// <param name="writer">
        ///     The output <see cref="XmlWriter" />
        /// </param>
        /// <param name="namespaces">
        ///     The output XML message namespaces.
        /// </param>
        /// <param name="sdmxSchema">
        ///     The SDMX version.
        /// </param>
        /// <exception cref="ArgumentException"><paramref name="sdmxSchema"/> not compatible.</exception>
        /// <exception cref="ArgumentNullException"><paramref name="sdmxSchema"/> is <see langword="null" />.</exception>
        public CrossSectionalWriterEngine(XmlWriter writer, SdmxNamespaces namespaces, SdmxSchema sdmxSchema)
            : base(writer, namespaces, sdmxSchema)
        {
            if (sdmxSchema == null)
            {
                throw new ArgumentNullException("sdmxSchema");
            }

            if (sdmxSchema.EnumType == SdmxSchemaEnumType.VersionTwoPointOne)
            {
                throw new ArgumentException(Resources.ErrorCrossWith21, "sdmxSchema");
            }
        }

        /// <summary>
        ///     Gets the total number of Cross Sectional Observations Written.
        /// </summary>
        public int TotalObservationsWritten
        {
            get
            {
                return _totalObservationsWritten;
            }
        }

        /// <summary>
        ///     Gets the total number of Cross Sectional Sections Written.
        /// </summary>
        public int TotalSectionsWritten
        {
            get
            {
                return _totalSectionsWritten;
            }
        }

        /// <summary>
        ///     Gets the total number of Cross Sectional Groups Written.
        /// </summary>
        public int TotalXSGroupsWritten
        {
            get
            {
                return _totalXSGroupsWritten;
            }
        }

        /// <summary>
        ///     Gets the data format namespace Suffix e.g. compact
        /// </summary>
        protected override BaseDataFormatEnumType DataFormatType
        {
            get
            {
                return BaseDataFormatEnumType.CrossSectional;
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
        ///     Gets the dimension at observation.
        /// </summary>
        ///// TODO Waiting for SN and SLI response on what will be used in the registry
        protected override string DimensionAtObservation
        {
            get
            {
                return null;
            }
        }

        /// <summary>
        ///     Gets the Message element tag
        /// </summary>
        protected override string MessageElement
        {
            get
            {
                return NameTableCache.GetElementName(ElementNameTable.CrossSectionalData);
            }
        }

        /// <summary>
        ///     Close writer
        /// </summary>
        public void Close()
        {
            Dispose();
        }

        /// <summary>
        ///     Performs application-defined tasks associated with freeing, releasing, or resetting unmanaged resources.
        /// </summary>
        public void Dispose()
        {
            Dispose(true);
            GC.SuppressFinalize(this);
        }

        /// <summary>
        ///     Starts a dataset with the data conforming to the <paramref name="dsd" />
        /// </summary>
        /// <param name="dataflow">
        ///     The <see cref="IDataflowObject" />
        /// </param>
        /// <param name="dsd">
        ///     The <see cref="ICrossSectionalDataStructureObject" />
        /// </param>
        /// <param name="header">
        ///     The Dataset attributes
        /// </param>
        /// <exception cref="System.ArgumentNullException">
        ///     if the <paramref name="dsd" /> is null
        /// </exception>
        public void StartDataset(
            IDataflowObject dataflow, 
            ICrossSectionalDataStructureObject dsd, 
            IDatasetHeader header)
        {
            if (dsd == null)
            {
                throw new ArgumentNullException("dsd");
            }

            base.StartDataset(dataflow, dsd, header);
            if (dsd.CrossSectionalMeasures.Count == 0)
            {
                _primaryMeasureName = dsd.PrimaryMeasure.ConceptRef.ChildReference.Id;
            }
        }

        /// <summary>
        ///     Start a Cross Sectional Section
        /// </summary>
        public void StartSection()
        {
            CheckDataSet("Can not StartSection, no call has been made to StartDataset");
            if (!_startedGroup)
            {
                StartXSGroup();
            }

            EndSection();

            // <biscs:Section
            WriteStartElement(Namespaces.DataSetStructureSpecific, ElementNameTable.Section);
            _startedSection = true;
            _totalSectionsWritten++;
        }

        /// <summary>
        ///     Start a Cross Sectional group
        /// </summary>
        public void StartXSGroup()
        {
            CheckDataSet("Can not StartXSGroup, no call has been made to StartDataset");
            EndGroup();

            // <biscs:Group
            WriteStartElement(Namespaces.DataSetStructureSpecific, ElementNameTable.Group);
            _startedGroup = true;
            _totalXSGroupsWritten++;
        }

        /// <summary>
        ///     Write a Cross Sectional Measure with <paramref name="measure" /> and <paramref name="value" />
        /// </summary>
        /// <param name="measure">
        ///     The measure concept. This will be used as element tag. In case Primary Measure is used, use the PrimaryMeasure
        ///     concept.
        /// </param>
        /// <param name="value">
        ///     The measure value
        /// </param>
        public void StartXSObservation(string measure, string value)
        {
            CheckDataSet("Can not StartXSObservation, no call has been made to StartDataset");
            if (!_startedSection)
            {
                throw new InvalidOperationException(Resources.ErrorStartSectionNotCalled);
            }

            EndObservation();

            if (!string.IsNullOrEmpty(_primaryMeasureName))
            {
                WriteStartElement(Namespaces.DataSetStructureSpecific, _primaryMeasureName);
            }
            else
            {
                WriteStartElement(Namespaces.DataSetStructureSpecific, measure);
            }
            
            TryWriteAttribute(AttributeNameTable.value, string.IsNullOrEmpty(value) ? DefaultObs : value);
            _startedObservation = true;
            _totalObservationsWritten++;
        }

        /// <summary>
        ///     Write an <paramref name="attribute" /> and the <paramref name="value" />
        /// </summary>
        /// <param name="attribute">
        ///     The attribute concept id
        /// </param>
        /// <param name="value">
        ///     The value
        /// </param>
        public void WriteAttributeValue(string attribute, string value)
        {
            attribute = GetComponentId(attribute);
            CheckDataSet("Can not WriteAttributeValue, no call has been made to StartDataset");
            WriteAttributeString(attribute, value);
        }

        /// <summary>
        ///     Write a Cross Sectional DataSet <paramref name="key" /> and the <paramref name="value" />
        /// </summary>
        /// <param name="key">
        ///     The key. i.e. the dimension
        /// </param>
        /// <param name="value">
        ///     The value
        /// </param>
        public void WriteDataSetKeyValue(string key, string value)
        {
            key = GetComponentId(key);
            CheckDataSet("Can not WriteXSDataSetKeyValue, no call has been made to StartDataset");
            WriteAttributeString(key, value);
        }

        /// <summary>
        ///     Write a Cross Sectional section <paramref name="key" /> and the <paramref name="value" />
        /// </summary>
        /// <param name="key">
        ///     The key. i.e. the dimension
        /// </param>
        /// <param name="value">
        ///     The value
        /// </param>
        public void WriteSectionKeyValue(string key, string value)
        {
            key = GetComponentId(key);
            CheckDataSet("Can not WriteSectionKeyValue, no call has been made to StartDataset");
            if (!_startedSection)
            {
                throw new InvalidOperationException(Resources.ErrorStartSectionNotCalled);
            }

            WriteAttributeString(key, value);
        }

        /// <summary>
        ///     Write a Cross Sectional Group <paramref name="key" /> and the <paramref name="value" />
        /// </summary>
        /// <param name="key">
        ///     The key. i.e. the dimension
        /// </param>
        /// <param name="value">
        ///     The value
        /// </param>
        public void WriteXSGroupKeyValue(string key, string value)
        {
            key = GetComponentId(key);
            CheckDataSet("Can not WriteXSGroupKeyValue, no call has been made to StartDataset");
            if (!_startedGroup)
            {
                throw new InvalidOperationException(Resources.ErrorStartGroupNotCalled);
            }

            WriteAttributeString(key, value);
        }

        /// <summary>
        ///     Write a Cross Sectional measure <paramref name="key" /> and the <paramref name="value" />
        /// </summary>
        /// <param name="key">
        ///     The key. i.e. the dimension
        /// </param>
        /// <param name="value">
        ///     The value
        /// </param>
        public void WriteXSObservationKeyValue(string key, string value)
        {
            key = GetComponentId(key);
            CheckDataSet("Can not WriteXSObservationKeyValue, no call has been made to StartDataset");
            if (!_startedObservation)
            {
                throw new InvalidOperationException(Resources.ErrorStartObsNotCalled);
            }

            WriteAttributeString(key, value);
        }

        /// <summary>
        ///     Build the Artefact specific URN
        /// </summary>
        /// <param name="namespacePrefix">
        ///     The namespace Prefix.
        /// </param>
        /// <param name="artefactForHeader">
        ///     The artefact specified in the header. Unused for crossSectional data
        /// </param>
        /// <returns>
        ///     The <see cref="NamespacePrefixPair" />.
        /// </returns>
        protected override NamespacePrefixPair BuildArtefactSpecificUrn(string namespacePrefix, IMaintainableObject artefactForHeader)
        {
            if (TargetSchema.EnumType != SdmxSchemaEnumType.VersionTwoPointOne && Namespaces.UseEstatUrn)
            {
                Namespace = string.Format(
                    CultureInfo.InvariantCulture, 
                    "{0}{1}:{2}:{3}:cross", 
                    "urn:estat:sdmx.infomodel.keyfamily.KeyFamily=", 
                    KeyFamily.AgencyId, 
                    KeyFamily.Id, 
                    KeyFamily.Version);
            }
            else
            {
                // TODO explict measure possibly in a different implementation ?
                Namespace = string.Format(CultureInfo.InvariantCulture, "{0}:cross", KeyFamily.Urn);
            }

            return new NamespacePrefixPair(Namespace, NamespacePrefix);
        }

        /// <summary>
        ///     Releases unmanaged and - optionally - managed resources.
        /// </summary>
        /// <param name="disposable">
        ///     <c>true</c> to release both managed and unmanaged resources; <c>false</c> to release only
        ///     unmanaged resources.
        /// </param>
        protected virtual void Dispose(bool disposable)
        {
            if (!_disposed)
            {
                if (disposable)
                {
                    EndObservation();
                    EndSection();
                    EndGroup();
                    EndDataSet();
                    CloseMessageTag();
                    if (_closeXmlWriter)
                    {
                        SdmxMLWriter.Close();
                    }

                    _disposed = true;
                }
            }
        }

        /// <summary>
        ///     Conditionally end DataSet element
        /// </summary>
        protected override void EndDataSet()
        {
            base.EndDataSet();
            if (_startedDataSet)
            {
                _startedDataSet = false;
            }
        }

        /// <summary>
        ///     Gets the dimension at observation.
        /// </summary>
        /// <param name="header">
        ///     The dataset header.
        /// </param>
        /// <returns>
        ///     The dimension at observation
        /// </returns>
        protected override string GetDimensionAtObservation()
        {
            return null;
        }

        /// <inheritdoc />
        /// <summary>
        ///     Conditionally start the DataSet if <see cref="F:Org.Sdmxsource.Sdmx.DataParser.Engine.CrossSectionalWriterEngine._startedDataSet" /> is false
        /// </summary>
        /// <param name="header">
        ///     The Dataset header
        /// </param>
        /// <param name="dataflow"></param>
        protected override void WriteFormatDataSet(IDatasetHeader header, IDataflowObject dataflow)
        {
            if (_startedDataSet)
            {
                return;
            }

            WriteStartElement(Namespaces.DataSetStructureSpecific, ElementNameTable.DataSet);
            WriteDataSetHeader(header);
            if (dataflow != null && !IsHigherThanTwoPoinZero)
            {
                WriteDataflowValues(dataflow);
            }
            _startedDataSet = true;
        }

        /// <summary>
        ///     Conditionally end group element
        /// </summary>
        private void EndGroup()
        {
            EndSection();

            if (_startedGroup)
            {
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
                WriteEndElement();
                _startedObservation = false;
            }
        }

        /// <summary>
        ///     Conditionally end series
        /// </summary>
        private void EndSection()
        {
            EndObservation();

            if (_startedSection)
            {
                // in which case close it
                WriteEndElement();
                _startedSection = false;
            }
        }
    }
}