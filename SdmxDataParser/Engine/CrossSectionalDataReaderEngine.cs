// -----------------------------------------------------------------------
// <copyright file="CrossSectionalDataReaderEngine.cs" company="EUROSTAT">
//   Date Created : 2014-07-16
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
using System.Linq;
using System.Xml;

using Estat.Sri.SdmxXmlConstants;
using Estat.Sri.SdmxXmlConstants.Builder;

using log4net;

using Org.Sdmxsource.Sdmx.Api.Constants;
using Org.Sdmxsource.Sdmx.Api.Constants.InterfaceConstant;
using Org.Sdmxsource.Sdmx.Api.Engine;
using Org.Sdmxsource.Sdmx.Api.Exception;
using Org.Sdmxsource.Sdmx.Api.Manager.Retrieval;
using Org.Sdmxsource.Sdmx.Api.Model.Data;
using Org.Sdmxsource.Sdmx.Api.Model.Header;
using Org.Sdmxsource.Sdmx.Api.Model.Objects.DataStructure;
using Org.Sdmxsource.Sdmx.Api.Model.Objects.Reference;
using Org.Sdmxsource.Sdmx.Api.Model.Objects.Registry;
using Org.Sdmxsource.Sdmx.Api.Util;
using Org.Sdmxsource.Sdmx.DataParser.Manager;
using Org.Sdmxsource.Sdmx.SdmxObjects.Model.Data;
using Org.Sdmxsource.Sdmx.SdmxObjects.Model.Header;
using Org.Sdmxsource.Sdmx.Util.Date;
using Org.Sdmxsource.Util.Io;

namespace Org.Sdmxsource.Sdmx.DataParser.Engine
{
    /// <summary>
    ///     Data reader of data in Cross Sectional format.
    /// </summary>
    /// <remarks>
    ///     The Reader is expected to be used by calling first
    ///     <see cref="MoveNextDataset" />(), then <see cref="MoveNextKeyable" />() , getNextKey(), then for each
    ///     <see cref="IKeyable" /> <see cref="MoveNextObservation" />(),
    ///     getNextObservation()
    ///     e.g.
    ///     <code lang="csharp">
    ///       IDataReaderEngine reader = new CrossSectionalDataReaderEngine(datalocation, dsd, dataflow);
    ///       reader.MoveNextDataSet();
    ///       while (reader.MoveNextKeyable()) {
    ///        IKeyable key = GetNextKey();
    ///        //use key ...
    ///        while (reader.MoveNextObservation()) {
    ///           IObservation obs = reader.GetNextObservation();
    ///           //use observation ...
    ///        }
    ///     }  
    ///  </code>
    ///     Ported/Based on the Java version CrossSectionalDataReaderEngine written by <c>Mihaela Munteanu</c>.
    /// </remarks>>
    public class CrossSectionalDataReaderEngine : IDataReaderEngine
    {
        /// <summary>
        ///     The _log
        /// </summary>
        private static readonly ILog _log = LogManager.GetLogger(typeof(CrossSectionalDataReaderEngine));

        /// <summary>
        /// The _sdmx schema version. Fixed to v2.0
        /// </summary>
        private static readonly SdmxSchema _sdmxSchemaVersion = SdmxSchema.GetFromEnum(SdmxSchemaEnumType.VersionTwo);

        /// <summary> The measure dimensions concepts available from DSD</summary>
        private readonly List<string> _availableCrossSectionalMeasures = new List<string>();

        /// <summary>
        ///     List with available dimensions from the DSD.
        ///     If an attribute from item tag is not in this list it is considered an attribute of the artefact.
        /// </summary>
        private readonly List<string> _availableDimensions = new List<string>();

        /// <summary>
        ///     List with available dimensions from the DSD.
        ///     If an attribute from item tag is not in this list it is considered an attribute of the artefact.
        /// </summary>
        private readonly List<string> _availableDataAttributes = new List<string>();

        /// <summary>
        ///     The concept automatic component unique identifier
        /// </summary>
        private readonly IDictionary<string, string> _conceptToComponentId =
            new Dictionary<string, string>(StringComparer.Ordinal);

        /// <summary> The given Dataflow </summary>
        private readonly IDataflowObject _dataflow;

        /// <summary> Dictionary with DataSet Attributes e.g. ("TAB_NUM","RQFI05V1"), ("REV_NUM", "1") </summary>
        private readonly Dictionary<string, string> _dataSetAttributes = new Dictionary<string, string>();

        /// <summary> Dictionary with DataSet concepts and values if there are any </summary>
        private readonly Dictionary<string, string> _dataSetConcepts = new Dictionary<string, string>();

        /// <summary> The given Data Structure </summary>
        private readonly ICrossSectionalDataStructureObject _defaultDsd;

        /// <summary> Dictionary with Group Attributes if there are any </summary>
        private readonly Dictionary<string, string> _groupAttributes = new Dictionary<string, string>();

        /// <summary> Dictionary with Group concepts and values e.g. ("FREQ","A"), ("COUNTRY","DK") </summary>
        private readonly Dictionary<string, string> _groupConcepts = new Dictionary<string, string>();

        /// <summary>
        ///     The _object retrieval.
        /// </summary>
        private readonly ISdmxObjectRetrievalManager _objectRetrieval;

        /// <summary> Dictionary with Observation Attributes e.g. ("OBS_STATUS","A") </summary>
        private readonly Dictionary<string, string> _observationAttributes = new Dictionary<string, string>();

        /// <summary> Dictionary with Observation concepts and values e.g. ("SEX", "F"), ("CAS", "003" ) </summary>
        private readonly Dictionary<string, string> _observationConcepts = new Dictionary<string, string>();

        /// <summary> Dictionary with Section Attributes e.g. (UNIT_MULT,"0"), (DECI,"0"), (UNIT,"PERS") </summary>
        private readonly Dictionary<string, string> _sectionAttributes = new Dictionary<string, string>();

        /// <summary> Dictionary with Section concepts and values e.g. ("FREQ","A"), ("COUNTRY","DK") </summary>
        private readonly Dictionary<string, string> _sectionConcepts = new Dictionary<string, string>();

        /// <summary>
        ///     The _XML builder
        /// </summary>
        private readonly IXmlReaderBuilder _xmlBuilder;

        /// <summary>
        ///     If there are Cross Sectional measures then observation tag looks like this: <PJANT value="34444" SEX="F" />
        /// </summary>
        private string _crossSectionalObservation;

        /// <summary>
        ///     The _current dataflow
        /// </summary>
        private IDataflowObject _currentDataflow;

        /// <summary>
        ///     The _current DSD
        /// </summary>
        private ICrossSectionalDataStructureObject _currentDsd;

        /// <summary>
        ///     The current key.
        /// </summary>
        private IKeyable _currentKey;

        /// <summary>
        ///     The _current observation.
        /// </summary>
        private IObservation _currentObs;

        /// <summary> The Readable source to be parsed </summary>
        private IReadableDataLocation _dataLocation;

        /// <summary>
        ///     The _dataset header
        /// </summary>
        private IDatasetHeader _datasetHeader;

        /// <summary>
        ///     The _disposed
        /// </summary>
        private bool _disposed;

        /// <summary>
        ///     The header bean.
        /// </summary>
        private IHeader _headerObject;

        /// <summary> Input Stream used for getting the current Items </summary>
        private Stream _inputStream;

        /// <summary> Flag to see if the Observation is built when <c>Keyable</c> is processed </summary>
        private bool _observationSetFromKeyable;

        /// <summary> The value of observation as it is read from parser </summary>
        private string _observationValue;

        /// <summary>
        ///     The OBS time
        /// </summary>
        private string _obsTime;

        /// <summary> Stream Reader used for getting the current Items </summary>
        private XmlReader _parser;

        /// <summary> The primary measure dimension </summary>
        private string _primaryMeasure;

        /// <summary> Input Stream used for checking ahead moveNext Items </summary>
        private Stream _runAheadInputStream;

        /// <summary> Stream Reader for checking ahead moveNext Items </summary>
        private XmlReader _runAheadParser;

        /// <summary>
        ///     The _time concept.
        /// </summary>
        private string _timeDimensionId = string.Empty;

        /// <summary>
        /// The dataset position
        /// </summary>
        private int _datasetPosition;

        /// <summary>
        /// The key position
        /// </summary>
        private int _keyPosition;

        /// <summary>
        /// The obs position
        /// </summary>
        private int _obsPosition;

        /// <summary>
        /// The current level
        /// </summary>
        private Level _currentLevel;

        /// <summary>
        /// The cross sectional component identifier
        /// </summary>
        private string _crossSectionalComponentId;

        /// <summary>
        /// Cross Sectional levels (copied from STRUVAL)
        /// </summary>
        private enum Level {
            None,
            Dataset,
            Key,
            Obs,
            Section,
            Group
        }

        /// <summary>
        ///     Initializes a new instance of the <see cref="CrossSectionalDataReaderEngine" /> class.
        /// </summary>
        /// <param name="dataLocation">
        ///     The data location.
        /// </param>
        /// <param name="dsd">
        ///     The DSD. giving the ability to retrieve DSDs for the datasets this reader engine is reading.  This
        ///     can be null if there is only one relevant DSD - in which case the default DSD should be provided
        /// </param>
        /// <param name="dataflow">
        ///     The dataflow.
        /// </param>
        public CrossSectionalDataReaderEngine(
            IReadableDataLocation dataLocation, 
            ICrossSectionalDataStructureObject dsd, 
            IDataflowObject dataflow)
            : this(dataLocation, null, dsd, dataflow)
        {
        }

        /// <summary>
        ///     Initializes a new instance of the <see cref="CrossSectionalDataReaderEngine" /> class.
        /// </summary>
        /// <param name="dataLocation">
        ///     The data location.
        /// </param>
        /// <param name="objectRetrieval">
        ///     The object retrieval.
        /// </param>
        /// <param name="defaultDsd">
        ///     The DSD. giving the ability to retrieve DSDs for the datasets this reader engine is reading.  This
        ///     can be null if there is only one relevant DSD - in which case the default DSD should be provided
        /// </param>
        /// <param name="dataflow">
        ///     The dataflow.
        /// </param>
        public CrossSectionalDataReaderEngine(
            IReadableDataLocation dataLocation, 
            ISdmxObjectRetrievalManager objectRetrieval, 
            ICrossSectionalDataStructureObject defaultDsd, 
            IDataflowObject dataflow)
        {
            _xmlBuilder = new XmlReaderBuilder();
            if (objectRetrieval == null && defaultDsd == null)
            {
                throw new ArgumentException(
                    "AbstractDataReaderEngine expects either a ISdmxObjectRetrievalManager or a IDataStructureObject to be able to interpret the structures");
            }

            _objectRetrieval = objectRetrieval;
            _dataLocation = dataLocation;
            _defaultDsd = defaultDsd;
            _dataflow = dataflow;

            Reset();
        }

        /// <summary>
        ///     Gets the header information for the current dataset.  This may contain references to the data structure, dataflow,
        ///     or provision agreement that this data is for
        /// </summary>
        /// <value> </value>
        public IDatasetHeader CurrentDatasetHeader
        {
            get
            {
                return _datasetHeader;
            }
        }

        /// <summary>
        ///     Gets the current action defined in the dataset header.
        /// </summary>
        /// <value> </value>
        public DatasetAction CurrentAction
        {
            get
            {
                return _datasetHeader?.Action;
            }
        }

        /// <summary>
        ///     Gets the current <see cref="IKeyable" /> entry in the dataset, if there has been no initial call to
        ///     <see cref="MoveNextKeyable" />, then null will be returned.
        /// </summary>
        public IKeyable CurrentKey
        {
            get
            {
                return _currentKey;
            }
        }

        /// <summary>
        ///     Gets the current Observation for the current Key-able.
        ///     <p />
        ///     Gets null if any of the following conditions are met:
        ///     <ul>
        ///         <li><see cref="IDataReaderEngine.CurrentKey" /> returns null</li>
        ///         <li><see cref="IDataReaderEngine.CurrentKey" /> returns a Key-able which defines a GroupKey</li>
        ///         <li>
        ///             <see cref="IDataReaderEngine.MoveNextKeyable" /> has been called with no subsequent call to
        ///             <see cref="IDataReaderEngine.MoveNextObservation" />
        ///         </li>
        ///         <li><see cref="IDataReaderEngine.MoveNextObservation" /> was called and returned false</li>
        ///     </ul>
        /// </summary>
        /// <value> the next observation value </value>
        public IObservation CurrentObservation
        {
            get
            {
                return _currentObs;
            }
        }

        /// <summary>
        ///     Gets the dataflow that this reader engine is currently reading data for.
        ///     This is not guaranteed to return a DataflowBean, as it may be unknown or not applicable, in this case null will be
        ///     returned
        ///     Note this will return null unless there has been a call to <see cref="MoveNextDataset" />(), this Dataflow returned
        ///     by this method
        ///     call may change when reading a new dataset
        /// </summary>
        public IDataflowObject Dataflow
        {
            get
            {
                return _currentDataflow??_dataflow;
            }
        }

        /// <summary>
        ///     Gets the attributes available for the current dataset
        /// </summary>
        /// <value> a copy of the list, returns an empty list if there are no dataset attributes </value>
        public IList<IKeyValue> DatasetAttributes
        {
            get
            {
                return
                    new List<IKeyValue>(_dataSetAttributes.Select(pair => new KeyValueImpl(pair.Value, pair.Key)));
            }
        }

        /// <summary>
        ///     Gets the current dataset index the iterator position is at within the data source.
        ///     <p />
        ///     Index starts at -1, (no datasets have been read)
        /// </summary>
        /// <value> </value>
        /// <exception cref="NotSupportedException" accessor="get">Not implemented</exception>
        public int DatasetPosition
        {
            get
            {
                return _datasetPosition;
            }
        }

        /// <summary>
        ///     Gets the data structure definition that this reader engine is currently reading data for
        ///     <p />
        ///     Note this will return null unless there has been a call to <see cref="MoveNextDataset" />(), this KeyFamily
        ///     returned by this
        ///     method call may change when reading a new dataset
        /// </summary>
        /// <value> </value>
        public IDataStructureObject DataStructure
        {
            get
            {
                return _currentDsd;
            }
        }

        /// <summary>
        ///     Gets the header of the data-source that this reader engine is reading data for.  The header is related to the
        ///     message and not an individual dataset
        /// </summary>
        /// <value> </value>
        public IHeader Header
        {
            get
            {
                return _headerObject;
            }
        }

        /// <summary>
        ///     Gets the current <c>Keyable</c> index the iterator position is at within the Data Set
        ///     <p />
        ///     Index starts at -1 - (no Keys have been Read)
        /// </summary>
        public int KeyablePosition
        {
            get
            {
                return _keyPosition;
            }
        }

        /// <summary>
        ///     Gets the current Observation index the iterator position is at within the current <c>Keyable</c> being read.
        ///     <p />
        ///     Index starts at -1 (no observations have been read - meaning getCurrentObservation() will return null
        /// </summary>
        /// <value> </value>
        public int ObsPosition
        {
            get
            {
                return _obsPosition;
            }
        }

        /// <summary>
        ///     Gets the provision agreement that this data is for.
        /// </summary>
        /// <value>
        ///     The provision agreement.
        /// </value>
        /// <remarks>
        ///     This is not guaranteed to return a ProvisionAgreementBean, as it may be unknown or not applicable, in this case
        ///     null will be returned
        ///     Note this will return null unless there has been a call to <see cref="IDataReaderEngine.MoveNextDataset" />, this
        ///     Provision Agreement returned by this method call may change when reading a new dataset
        /// </remarks>
        public IProvisionAgreementObject ProvisionAgreement
        {
            get
            {
                return null;
            }
        }

        /// <summary>
        ///     Closes the reader engine, and releases all resources.
        /// </summary>
        public void Close()
        {
            Dispose();
        }

        /// <summary>
        ///     Copies the entire dataset that the reader is reading, to the output stream (irrespective of current position)
        /// </summary>
        /// <param name="outputStream">
        ///     output stream to copy data to
        /// </param>
        public void CopyToOutputStream(Stream outputStream)
        {
            StreamUtil.CopyStream(_dataLocation.InputStream, outputStream);
        }

        /// <summary>
        ///     Creates a copy of this data reader engine, the copy is another iterator over the same source data
        /// </summary>
        /// <returns>
        ///     The <see cref="IDataReaderEngine" /> .
        /// </returns>
        public IDataReaderEngine CreateCopy()
        {
            return new CrossSectionalDataReaderEngine(_dataLocation, _defaultDsd, _dataflow);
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
        ///     Gets a value indicating whether the there are any more datasets in the data source
        /// </summary>
        /// <returns>
        ///     The <see cref="bool" /> .
        /// </returns>
        public bool MoveNextDataset()
        {
            _obsPosition = -1;
            _keyPosition = -1;
            ResetObservationFields();

            do
            {
                if (_currentLevel == Level.Dataset)
                {
                    ProcessDataset();
                    _currentLevel = Level.None;
                    _datasetPosition++;
                    return true;
                }
            }
            while (Next(Level.Dataset));

            return false;
        }

        /// <summary>
        ///     Gets a value indicating whether the there are any more keys in the dataset
        /// </summary>
        /// <returns>
        ///     The <see cref="bool" /> .
        /// </returns>
        public bool MoveNextKeyable()
        {
            // TODO inherit AbstractDataReaderEngine
            try
            {
                ResetObservationFields();
                var found = MoveNextKeyableInternal();
                _obsPosition = -1;
                if (found)
                {
                    _keyPosition++;
                }

                return found;
            }
            catch (XmlException e)
            {
                throw new SdmxSyntaxException("Error while trying to get Next <c>Keyable</c> from data source", e);
            }
        }

        /// <summary>
        ///     If this reader is in a series, this will return true if the series has any more observation values.
        /// </summary>
        /// <returns> true if series has more observation values </returns>
        public bool MoveNextObservation()
        {
            try
            {
                var found = MoveNextObservationInternal();
                if (found)
                {
                    _obsPosition++;
                }

                return found;
            }
            catch (XmlException e)
            {
                throw new SdmxException("Error while trying to get Next Observation from data source", e);
            }
        }

        /// <summary>
        ///     Moves the read position back to the start of the Data Set (<see cref="IDataReaderEngine.KeyablePosition" /> moved
        ///     back to -1)
        /// </summary>
        /// <exception cref="XmlException">XML Parsing error.</exception>
        public void Reset()
        {
            try
            {
                _inputStream = _dataLocation.InputStream;
                _parser = _xmlBuilder.Build(_inputStream);
                _runAheadInputStream = _dataLocation.InputStream;
                _runAheadParser = _xmlBuilder.Build(_runAheadInputStream);

                IHeaderRetrievalManager headerRetrievalManager = new DataHeaderRetrievalManager(
                    _runAheadParser, 
                    _defaultDsd);
                _headerObject = headerRetrievalManager.Header;
                _datasetPosition = -1;
                _keyPosition = -1;
                _obsPosition = -1;
            }
            catch (XmlException e)
            {
                _log.Error("While reseting the reader and processing the header", e);
                throw;
            }
        }

        /// <summary>
        ///     Releases unmanaged and - optionally - managed resources.
        /// </summary>
        /// <param name="managed">
        ///     <c>true</c> to release both managed and unmanaged resources; <c>false</c> to release only
        ///     unmanaged resources.
        /// </param>
        protected virtual void Dispose(bool managed)
        {
            if (!_disposed)
            {
                return;
            }

            if (managed)
            {
                CloseStreams();
                if (_dataLocation != null)
                {
                    _dataLocation.Close();
                    _dataLocation = null;
                }
            }

            _disposed = true;
        }

        /// <summary>
        /// Move to the Next specified requested level.
        /// </summary>
        /// <param name="requestedLevel">The requested level.</param>
        /// <returns><c>true</c> if requested level is found; otherwise false.</returns>
        private bool Next(Level requestedLevel)
        {
            _currentLevel = Level.None;
            while (_runAheadParser.Read())
            {
                var nodeType = _runAheadParser.NodeType;
                string nodeName;
                switch (nodeType)
                {
                    case XmlNodeType.Element:
                        {
                            nodeName = _runAheadParser.LocalName;
                            if (ElementNameTable.DataSet.Is(nodeName))
                            {
                                _currentLevel = Level.Dataset;
                                return (requestedLevel == Level.Dataset);
                            }
                            else if (ElementNameTable.Group.Is(nodeName))
                            {
                                _currentLevel = Level.Group;
                                switch (requestedLevel)
                                {
                                    case Level.Key:
                                        return true;
                                    case Level.Obs:
                                        return false;
                                }
                            }
                            else if (ElementNameTable.Section.Is(nodeName))
                            {
                                _currentLevel = Level.Section;
                                switch (requestedLevel)
                                {
                                    case Level.Key:
                                        return true;
                                    case Level.Obs:
                                        return false;
                                }
                            }
                            else if (IsMeasureNode(nodeName))
                            {
                                switch (requestedLevel)
                                {
                                    case Level.Key:
                                    case Level.Obs:
                                        _currentLevel = requestedLevel;
                                        return true;
                                }
                            }
                        }

                        break;
                    case XmlNodeType.EndElement:
                        _currentLevel = Level.None;
                        nodeName = _runAheadParser.LocalName;
                        if (ElementNameTable.Section.Is(nodeName) || ElementNameTable.Group.Is(nodeName))
                        {
                            if (requestedLevel == Level.Obs)
                            {
                                return false;
                            }
                        }
                        else if (ElementNameTable.DataSet.Is(nodeName))
                        {
                            if (requestedLevel != Level.Dataset)
                            {
                                return false;
                            }
                        }
                        else if (ElementNameTable.CrossSectionalData.Is(nodeName))
                        {
                            return false;
                        }

                        break;
                }
            }

            return false;
        }

        /// <summary>
        ///     Moves the next <see cref="IKeyable" />.
        /// </summary>
        /// <returns>true if there is a next <see cref="IKeyable" />.</returns>
        private bool MoveNextKeyableInternal()
        {
            while (_runAheadParser.Read())
            {
                switch (_runAheadParser.NodeType)
                {
                    case XmlNodeType.Element:
                        {
                            string nodeName = _runAheadParser.LocalName;

                            if (ElementNameTable.DataSet.Is(nodeName))
                            {
                                if (_datasetPosition == -1)
                                {
                                    ProcessDataset();
                                    _currentLevel = Level.None;
                                    _datasetPosition++;
                                }
                            }
                            else if (ElementNameTable.Group.Is(nodeName))
                            {
                                ProcessAttributes(_groupConcepts, _groupAttributes);
                            }
                            else if (ElementNameTable.Section.Is(nodeName))
                            {
                                ProcessAttributes(_sectionConcepts, _sectionAttributes);
                            }
                            else if (IsMeasureNode(nodeName))
                            {
                                ProcessObservation(nodeName);

                                BuildCurrentKey();
                                BuildCurrentObservation();
                                _observationSetFromKeyable = true;
                                return true;
                            }
                        }

                        break;

                    case XmlNodeType.EndElement:
                        {
                            string nodeName = _runAheadParser.LocalName;
                            ResetComponentMaps(nodeName);
                            if (_observationValue != null)
                            {
                                if (ElementNameTable.Section.Is(nodeName) || ElementNameTable.Group.Is(nodeName)
                                    || ElementNameTable.DataSet.Is(nodeName))
                                {
                                    return false;
                                }
                            }

                            if (ElementNameTable.CrossSectionalData.Is(nodeName))
                            {
                                return false;
                            }
                        }

                        break;
                }
            }

            return true;
        }

        /// <summary>
        /// Processes the dataset.
        /// </summary>
        private void ProcessDataset()
        {
            _datasetHeader = new DatasetHeaderCore(_runAheadParser, Header);
            DetermineCurrentDataStructure();
            ProcessAttributes(_dataSetConcepts, _dataSetAttributes);

            var measureDim = _currentDsd.GetDimensions(SdmxStructureEnumType.MeasureDimension).FirstOrDefault();
            if (measureDim != null)
            {
                _crossSectionalComponentId = measureDim.Id;
            }
            else
            {
                var crossSectionalAttachObservation = _currentDsd.GetCrossSectionalAttachObservation(SdmxStructureType.GetFromEnum(SdmxStructureEnumType.Dimension)).FirstOrDefault() 
                    ?? _currentDsd.GetCrossSectionalAttachSection(true, SdmxStructureType.GetFromEnum(SdmxStructureEnumType.Dimension)).FirstOrDefault()
                    ?? _currentDsd.GetCrossSectionalAttachGroup(true, SdmxStructureType.GetFromEnum(SdmxStructureEnumType.Dimension)).FirstOrDefault()
                    ?? _currentDsd.GetDimensions().First();


                _crossSectionalComponentId = crossSectionalAttachObservation.Id;
            }

            var currentRef = _datasetHeader.DataStructureReference;
            var normalizedRef = new DatasetStructureReferenceCore(currentRef.Id, currentRef.StructureReference, currentRef.ServiceUrl, currentRef.StructureUrl, _crossSectionalComponentId);
            _datasetHeader = _datasetHeader.ModifyDataStructureReference(normalizedRef);
        }

        /// <summary>
        ///     The move next observation internal.
        /// </summary>
        /// <returns>
        ///     The <see cref="bool" />.
        /// </returns>
        protected bool MoveNextObservationInternal()
        {
            if (_observationSetFromKeyable)
            {
                _observationSetFromKeyable = false;
                return true;
            }

            if (_crossSectionalObservation == null)
            {
                return false;
            }

            ResetObservationFields();
            while (_runAheadParser.Read())
            {
                switch (_runAheadParser.NodeType)
                {
                    case XmlNodeType.Element:
                        {
                            string nodeName = _runAheadParser.LocalName;
                            if (IsMeasureNode(nodeName))
                            {
                                ProcessObservation(nodeName);

                                BuildCurrentObservation();

                                return true;
                            }

                            break;
                        }

                    case XmlNodeType.EndElement:
                        {
                            string nodeName = _runAheadParser.LocalName;
                            if (_observationValue != null && IsMeasureNode(nodeName))
                            {
                                return false;
                            }

                            if (ElementNameTable.Section.Is(nodeName) || ElementNameTable.Group.Is(nodeName)
                                || ElementNameTable.DataSet.Is(nodeName)
                                || ElementNameTable.CrossSectionalData.Is(nodeName))
                            {
                                return false;
                            }
                        }

                        break;
                }

                BuildCurrentObservation();
            }

            return false;
        }

        /// <summary>
        ///     Sets the current DSD.
        /// </summary>
        /// <param name="currentDsd">
        ///     The current DSD.
        /// </param>
        /// <exception cref="ArgumentNullException"><paramref name="currentDsd"/> is <see langword="null" />.</exception>
        protected void SetCurrentDsd(ICrossSectionalDataStructureObject currentDsd)
        {
            if (currentDsd == null)
            {
                throw new ArgumentNullException("currentDsd");
            }

            _currentDsd = currentDsd;
            foreach (var component in currentDsd.Components)
            {
                _conceptToComponentId[component.ConceptRef.FullId] = component.Id;
            }

            _availableDimensions.AddRange(
                currentDsd.GetDimensions(SdmxStructureEnumType.Dimension).Select(dimension => dimension.Id));
            _availableCrossSectionalMeasures.AddRange(
                currentDsd.CrossSectionalMeasures.Select(measure => measure.Id));
            _primaryMeasure = currentDsd.PrimaryMeasure.ConceptRef.ChildReference.Id;
            _availableDataAttributes.AddRange(
                currentDsd.Attributes.Select(a => a.Id));
            if (currentDsd.TimeDimension != null)
            {
                _timeDimensionId = currentDsd.TimeDimension.Id;
            }

            // If the current dataset header does not reference a DSD then amend it
            var datasetHeader = _datasetHeader;
            if (datasetHeader != null && datasetHeader.DataStructureReference == null)
            {
                IDatasetStructureReference datasetStructureReference =
                    new DatasetStructureReferenceCore(currentDsd.AsReference);
                _datasetHeader = _datasetHeader.ModifyDataStructureReference(datasetStructureReference);
            }
        }

        /// <summary>
        ///     Builds the current key.
        /// </summary>
        private void BuildCurrentKey()
        {
            var conceptKeys = new List<IKeyValue>();
            foreach (var key in _dataSetConcepts)
            {
                IKeyValue keyValue = new KeyValueImpl(key.Value, key.Key);
                conceptKeys.Add(keyValue);
            }

            foreach (var key in _groupConcepts)
            {
                IKeyValue keyValue = new KeyValueImpl(key.Value, key.Key);
                conceptKeys.Add(keyValue);
            }

            foreach (var key in _sectionConcepts)
            {
                IKeyValue keyValue = new KeyValueImpl(key.Value, key.Key);
                conceptKeys.Add(keyValue);
            }

            foreach (var key in _observationConcepts)
            {
                if (!key.Key.Equals(_crossSectionalComponentId))
                {
                    IKeyValue keyValue = new KeyValueImpl(key.Value, key.Key);
                    conceptKeys.Add(keyValue);
                }
            }

            var attributeKeys = new List<IKeyValue>();
            foreach (var key in _dataSetAttributes)
            {
                IKeyValue keyValue = new KeyValueImpl(key.Value, key.Key);
                attributeKeys.Add(keyValue);
            }

            foreach (var key in _groupAttributes)
            {
                IKeyValue keyValue = new KeyValueImpl(key.Value, key.Key);
                attributeKeys.Add(keyValue);
            }

            foreach (var key in _sectionAttributes)
            {
                IKeyValue keyValue = new KeyValueImpl(key.Value, key.Key);
                attributeKeys.Add(keyValue);
            }

            if (!string.IsNullOrWhiteSpace(_timeDimensionId) && !string.IsNullOrWhiteSpace(_obsTime))
            {
                TimeFormat timeFormat = DateUtil.GetTimeFormatOfDate(_obsTime, _sdmxSchemaVersion);
                _currentKey = new KeyableImpl(
                    _dataflow, 
                    _currentDsd, 
                    conceptKeys, 
                    attributeKeys, 
                    timeFormat, 
                    _crossSectionalComponentId, 
                    _obsTime);
            }
            else
            {
                _currentKey = new KeyableImpl(
                    _dataflow, 
                    _currentDsd, 
                    conceptKeys, 
                    attributeKeys, 
                    null,
                    _crossSectionalComponentId,
                    string.Empty);
            }
        }

        /// <summary>
        ///     Builds the current observation.
        /// </summary>
        private void BuildCurrentObservation()
        {
            var attributes = new List<IKeyValue>();

            foreach (var key in _observationAttributes)
            {
                IKeyValue keyValue = new KeyValueImpl(key.Value, key.Key);
                attributes.Add(keyValue);
            }

            IKeyValue crossSectionValue;
            if (_crossSectionalObservation != null)
            {
                crossSectionValue = new KeyValueImpl(
                    _crossSectionalObservation, 
                    _crossSectionalComponentId);
            }
            else
            {
                var crossValue = _observationConcepts[_crossSectionalComponentId];
                crossSectionValue = new KeyValueImpl(crossValue, _crossSectionalComponentId);
            }

            _currentObs = new ObservationImpl(
                _currentKey, 
                _currentKey.ObsTime, 
                _observationValue, 
                attributes, 
                crossSectionValue);
        }

        /// <summary>
        ///     Closes the streams.
        /// </summary>
        private void CloseStreams()
        {
            if (_parser != null)
            {
                _parser.Close();
            }

            if (_inputStream != null)
            {
                _inputStream.Close();
            }

            if (_runAheadParser != null)
            {
                _runAheadParser.Close();
            }

            if (_runAheadInputStream != null)
            {
                _runAheadInputStream.Close();
            }
        }

        /// <summary>
        ///     Determines the current data structure.
        /// </summary>
        /// <exception cref="SdmxNoResultsException">
        ///     Could not read dataset, the data set references dataflow '+errorString+' which could not be resolved
        ///     or
        ///     Could not read dataset, the data set references provision '+errorString+' which could not be resolved
        ///     or
        ///     Could not read dataset, the data set references dataflow '+errorString+' which could not be resolved
        ///     or
        ///     Can not read dataset, the data set references the DSD ' + errorString + ' which could not be resolved
        ///     or
        ///     Can not read dataset, the data set does no reference any data structures, and there was no default data structure
        ///     definition provided
        /// </exception>
        /// <exception cref="SdmxNotImplementedException">Can not write dataset for structure of type:  + sRef</exception>
        private void DetermineCurrentDataStructure()
        {
            // 1. Set the current DSD to null before trying to resolve it
            _currentDsd = null;
            _currentDataflow = null;

            IDatasetStructureReference datasetStructureReference = null;
            if (_datasetHeader != null)
            {
                datasetStructureReference = _datasetHeader.DataStructureReference;
                if (datasetStructureReference == null && _headerObject != null
                    && _headerObject.Structures.Count == 1)
                {
                    datasetStructureReference = _headerObject.Structures[0];
                }
            }

            if (datasetStructureReference != null)
            {
                var structureReference = datasetStructureReference.StructureReference;

                string errorString = structureReference.MaintainableReference.ToString();

                // Provision, Flow, DSD or MSD
                switch (structureReference.TargetReference.EnumType)
                {
                    case SdmxStructureEnumType.Dsd:
                        if (_defaultDsd != null && structureReference.IsMatch(_defaultDsd))
                        {
                            SetCurrentDsd(_defaultDsd);
                        }
                        else if (_objectRetrieval != null)
                        {
                            SetCurrentDsd(structureReference.MaintainableReference);
                        }

                        break;
                    case SdmxStructureEnumType.Dataflow:
                        if (_objectRetrieval != null)
                        {
                            _currentDataflow =
                                _objectRetrieval.GetMaintainableObject<IDataflowObject>(
                                    structureReference.MaintainableReference);
                            if (_currentDataflow == null)
                            {
                                throw new SdmxNoResultsException(
                                    "Could not read dataset, the data set references dataflow '" + errorString
                                    + "' which could not be resolved");
                            }

                            SetCurrentDsd(_currentDataflow.DataStructureRef.MaintainableReference);
                        }
                        else
                        {
                            // Use the "header" values 
                            SetCurrentDsd(_defaultDsd);
                            _currentDataflow = _dataflow;
                        }

                        break;
                    default:
                        throw new SdmxNotImplementedException(
                            "Can not write dataset for structure of type: " + structureReference);
                }

                if (_currentDsd == null)
                {
                    throw new SdmxNoResultsException(
                        "Can not read dataset, the data set references the DSD '" + errorString
                        + "' which could not be resolved");
                }
            }
            else if (_defaultDsd == null)
            {
                throw new SdmxNoResultsException(
                    "Can not read dataset, the data set does no reference any data structures, and there was no default data structure definition provided");
            }
            else
            {
                if (_dataflow != null)
                {
                    SetCurrentDataflow(_dataflow);
                }
                else
                {
                    SetCurrentDsd(_defaultDsd);
                }
            }
        }

        /// <summary>
        ///     Gets the component identifier.
        /// </summary>
        /// <param name="componentId">
        ///     The component identifier.
        /// </param>
        /// <returns>
        ///     The component ID.
        /// </returns>
        private string GetComponentId(string componentId)
        {
            string actualComponentId;
            if (_conceptToComponentId.TryGetValue(componentId, out actualComponentId))
            {
                return actualComponentId;
            }

            return componentId;
        }

        /// <summary>
        ///     Determines whether the specified node name is a measure node.
        /// </summary>
        /// <param name="nodeName">
        ///     Name of the node.
        /// </param>
        /// <returns>
        ///     The <see cref="bool" />.
        /// </returns>
        private bool IsMeasureNode(string nodeName)
        {
            return nodeName.Equals(_primaryMeasure) || nodeName.Equals(PrimaryMeasure.FixedId) || _availableCrossSectionalMeasures.Contains(nodeName);
        }

        /// <summary>
        ///     Processes the attributes.
        /// </summary>
        /// <param name="setConcepts">
        ///     The set concepts.
        /// </param>
        /// <param name="setAttributes">
        ///     The set attributes.
        /// </param>
        private void ProcessAttributes(
            IDictionary<string, string> setConcepts, 
            IDictionary<string, string> setAttributes)
        {
            int attributesNumber = _runAheadParser.AttributeCount;
            for (int i = 0; i < attributesNumber; i++)
            {
                _runAheadParser.MoveToAttribute(i);
                var attribName = GetComponentId(_runAheadParser.LocalName);
                var attribValue = _runAheadParser.Value;
                if (_availableDimensions.Contains(attribName))
                {
                    setConcepts.Add(attribName, attribValue);
                }
                else if (string.Equals(attribName, _timeDimensionId))
                {
                    _obsTime = attribValue;
                }
                else if (_availableDataAttributes.Contains(attribName))
                {
                    setAttributes.Add(attribName, attribValue);
                }
            }

            _runAheadParser.MoveToElement();
        }

        /// <summary>
        ///     Processes the observation.
        /// </summary>
        /// <param name="nodeName">
        ///     Name of the node.
        /// </param>
        private void ProcessObservation(string nodeName)
        {
            int attributesNumber = _runAheadParser.AttributeCount;
            for (int i = 0; i < attributesNumber; i++)
            {
                _runAheadParser.MoveToAttribute(i);
                var attribName = GetComponentId(_runAheadParser.LocalName);
                var attribValue = _runAheadParser.Value;
                if (!AttributeNameTable.value.FastToString().Equals(attribName))
                {
                    if (_availableDimensions.Contains(attribName))
                    {
                        _observationConcepts.Add(attribName, attribValue);
                    }
                    else if (string.Equals(attribName, _timeDimensionId))
                    {
                        _obsTime = attribValue;
                    }
                    else
                    {
                        // TODO FIXME no check if it is an attribute
                        _observationAttributes.Add(attribName, attribValue);
                    }
                }
                else
                {
                    // the value should be added as obs value
                    _observationValue = attribValue;
                }
            }

            if (!nodeName.Equals(_primaryMeasure))
            {
                _observationConcepts.Add(_crossSectionalComponentId, nodeName);
                _crossSectionalObservation = nodeName;
            }
        }

        /// <summary>
        ///     Resets the component maps.
        /// </summary>
        /// <param name="nodeName">Name of the node.</param>
        private void ResetComponentMaps(string nodeName)
        {
            ElementNameTable tag;
            if (Enum.TryParse(nodeName, false, out tag))
            {
                switch (tag)
                {
                    case ElementNameTable.DataSet:
                        _dataSetConcepts.Clear();
                        _dataSetAttributes.Clear();
                        goto case ElementNameTable.Group;
                    case ElementNameTable.Group:
                        _groupConcepts.Clear();
                        _groupAttributes.Clear();
                        goto case ElementNameTable.Section;

                    case ElementNameTable.Section:
                        _sectionConcepts.Clear();
                        _sectionAttributes.Clear();
                        break;
                }
            }
        }

        /// <summary>
        ///     Resets the observation fields.
        /// </summary>
        private void ResetObservationFields()
        {
            _observationValue = null;
            _crossSectionalObservation = null;
            _observationConcepts.Clear();
            _observationAttributes.Clear();
        }

        /// <summary>
        ///     Sets the current dataflow.
        /// </summary>
        /// <param name="currentDataflow">
        ///     The current dataflow.
        /// </param>
        private void SetCurrentDataflow(IDataflowObject currentDataflow)
        {
            _currentDataflow = currentDataflow;

            // If the current dataset header does not reference a Dataflow then amend it
            if (_datasetHeader == null)
            {
                _datasetHeader = new DatasetHeaderCore(
                    Guid.NewGuid().ToString(), 
                    DatasetActionEnumType.Information, 
                    new DatasetStructureReferenceCore(currentDataflow.AsReference));
            }
            else if (_datasetHeader.DataProviderReference == null)
            {
                IDatasetStructureReference datasetStructureReference =
                    new DatasetStructureReferenceCore(currentDataflow.AsReference);
                _datasetHeader = _datasetHeader.ModifyDataStructureReference(datasetStructureReference);
            }

            if (_defaultDsd != null && _defaultDsd.Urn.Equals(currentDataflow.DataStructureRef.TargetUrn))
            {
                SetCurrentDsd(_defaultDsd);
            }
            else if (_objectRetrieval != null)
            {
                SetCurrentDsd(
                    _objectRetrieval.GetMaintainableObject<IDataStructureObject>(
                        currentDataflow.DataStructureRef.MaintainableReference) as ICrossSectionalDataStructureObject);
            }
        }

        /// <summary>
        ///     Sets the current DSD.
        /// </summary>
        /// <param name="dsdRef">
        ///     The DSD preference.
        /// </param>
        /// <exception cref="SdmxNoResultsException">
        ///     Can not read dataset, the data set references the DSD which could
        ///     not be resolved
        /// </exception>
        private void SetCurrentDsd(IMaintainableRefObject dsdRef)
        {
            var dsd =
                _objectRetrieval.GetMaintainableObject<IDataStructureObject>(dsdRef) as
                ICrossSectionalDataStructureObject;
            if (dsd == null)
            {
                throw new SdmxNoResultsException(
                    "Can not read dataset, the data set references the DSD '" + dsdRef + "' which could not be resolved");
            }

            SetCurrentDsd(dsd);
        }
    }
}