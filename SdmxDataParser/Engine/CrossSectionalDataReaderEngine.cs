// -----------------------------------------------------------------------
// <copyright file="CrossSectionalDataReaderEngine.cs" company="Eurostat">
//   Date Created : 2014-07-16
//   Copyright (c) 2014 by the European   Commission, represented by Eurostat.   All rights reserved.
// 
//   Licensed under the European Union Public License (EUPL) version 1.1. 
//   If you do not accept this license, you are not allowed to make any use of this file.
// </copyright>
// -----------------------------------------------------------------------
namespace Org.Sdmxsource.Sdmx.DataParser.Engine
{
    using System.Collections.Generic;
    using System.IO;
    using System.Xml;

    using Estat.Sri.SdmxXmlConstants.Builder;

    using Org.Sdmxsource.Sdmx.Api.Engine;
    using Org.Sdmxsource.Sdmx.Api.Manager.Retrieval;
    using Org.Sdmxsource.Sdmx.Api.Model.Data;
    using Org.Sdmxsource.Sdmx.Api.Model.Header;
    using Org.Sdmxsource.Sdmx.Api.Model.Objects.DataStructure;
    using Org.Sdmxsource.Sdmx.Api.Model.Objects.Registry;
    using Org.Sdmxsource.Sdmx.Api.Util;

    /// <summary>
    /// Data reader of data in Cross Sectional format.
    /// The Reader is expected to be used by calling first 
    /// moveNextDataSet(), then moveNextKeyable() , getNextKey(), then for each Keyable moveNextObservation(), getNextObservation()
    /// e.g.
    /// <code lang="csharp">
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
    /// Ported/Based on the Java version CrossSectionalDataReaderEngine written by Mihaela Munteanu.
    /// </summary>
    public class CrossSectionalDataReaderEngine : IDataReaderEngine
    {
        private readonly IXmlReaderBuilder _xmlReaderBuilder;

        /// <summary> The Readable source to be parsed </summary>
        private IReadableDataLocation dataLocation;

        /// <summary> The given Dataflow </summary>
        private IDataflowObject dataflow;

        /// <summary> The given Data Structure </summary>
        private IDataStructureObject dsd;

        /// <summary> Input Stream used for getting the current Items </summary>
        private Stream inputStream;

        /// <summary> Stream Reader used for getting the current Items </summary>
        private XmlReader parser;

        /// <summary> Input Stream used for checking ahead moveNext Items </summary>
        private Stream runAheadInputStream;

        /// <summary> Stream Reader for checking ahead moveNext Items </summary>
        private XmlReader runAheadParser;

        /// <summary> Dictionary with DataSet Attributes e.g. ("TAB_NUM","RQFI05V1"), ("REV_NUM", "1") </summary>
        private Dictionary<string, string> dataSetAttributes = new Dictionary<string, string>();

        /// <summary> Dictionary with DataSet concepts and values if there are any </summary>
        private Dictionary<string, string> dataSetConcepts = new Dictionary<string, string>();


        /// <summary> Dictionary with Group Attributes if there are any </summary>
        private Dictionary<string, string> groupAttributes = new Dictionary<string, string>();

        /// <summary> Dictionary with Group concepts and values e.g. ("FREQ","A"), ("COUNTRY","DK") </summary>
        private Dictionary<string, string> groupConcepts = new Dictionary<string, string>();

        /// <summary> Dictionary with Section Attributes e.g. (UNIT_MULT,"0"), (DECI,"0"), (UNIT,"PERS") </summary>
        private Dictionary<string, string> sectionAttributes = new Dictionary<string, string>();

        /// <summary> Dictionary with Section concepts and values e.g. ("FREQ","A"), ("COUNTRY","DK") </summary>
        private Dictionary<string, string> sectionConcepts = new Dictionary<string, string>();

        /// <summary> Dictionary with Observation Attributes e.g. ("OBS_STATUS","A") </summary>
        private Dictionary<string, string> observationAttributes = new Dictionary<string, string>();

        /// <summary> Dictionary with Observation concepts and values e.g. ("SEX", "F"), ("CAS", "003" ) </summary>
        private Dictionary<string, string> observationConcepts = new Dictionary<string, string>();

        /// <summary> List with available dimesions from the dsd. 
        ///      If an attribute from item tag is not in this list it is considered an attribute of the artefact. 
        /// </summary>
        private List<string> availableDimensions = new List<string>();

        /// <summary> The measure dimensions concepts available from DSD</summary>
        private List<string> availableMeasureDimensions = new List<string>();

        /// <summary> The measure dimensions concepts available from DSD</summary>
        private IList<string> availableCrossSectionalMeasures = new List<string>();

        /// <summary> The primary measure dimension </summary>
        private string primaryMeasure;

        /// <summary> The value of observation as it is read from parser </summary>
        private string observationValue;

        /// <summary> If there are Cross Sectional measures then observation tag looks like this: <PJANT value="34444" SEX="F"/> </summary>     
        private string crossSectionalObservation;

        private ISdmxObjectRetrievalManager _objectRetrieval;


        private IObservation currentObs;
        private IKeyable currentKey;

        private IHeader headerBean;

        /// <summary> Flag to see if the Observation is built when Keyable is processed </summary>
        private bool observationSetFromKeyable = false;

        /// <summary>
        /// Initializes a new instance of the <see cref="CrossSectionalDataReaderEngine"/> class.
        /// </summary>
        /// <param name="dataLocation">The data location.</param>
        /// <param name="dsd">The DSD. giving the ability to retrieve DSDs for the datasets this reader engine is reading.  This can be null if there is only one relevant DSD - in which case the default DSD should be provided</param>
        /// <param name="dataflow">The dataflow.</param>
        public CrossSectionalDataReaderEngine(IReadableDataLocation dataLocation, IDataStructureObject dsd, IDataflowObject dataflow)
            : this(dataLocation, null, dsd, dataflow)
        {
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="CrossSectionalDataReaderEngine"/> class.
        /// </summary>
        /// <param name="dataLocation">The data location.</param>
        /// <param name="objectRetrieval">The object retrieval.</param>
        /// <param name="dsd">The DSD. giving the ability to retrieve DSDs for the datasets this reader engine is reading.  This can be null if there is only one relevant DSD - in which case the default DSD should be provided</param>
        /// <param name="dataflow">The dataflow.</param>
        public CrossSectionalDataReaderEngine(IReadableDataLocation dataLocation, ISdmxObjectRetrievalManager objectRetrieval, IDataStructureObject dsd, IDataflowObject dataflow)
        {
            this._xmlReaderBuilder = new XmlReaderBuilder();
            this._objectRetrieval = objectRetrieval;
            this.dataLocation = dataLocation;
            this.dsd = dsd;
            this.dataflow = dataflow;

            this.inputStream = dataLocation.InputStream;
            this.parser = this._xmlReaderBuilder.Build(this.inputStream);
            this.runAheadInputStream = dataLocation.InputStream;
            this.runAheadParser = this._xmlReaderBuilder.Build(this.runAheadInputStream);

        }

        /// <summary>
        ///     Gets the header information for the current dataset.  This may contain references to the data structure, dataflow, or provision agreement that this data is for
        /// </summary>
        /// <value> </value>
        public IDatasetHeader CurrentDatasetHeader
        {
            get
            {
                throw new System.NotImplementedException();
            }
        }

        /// <summary>
        ///     Gets the current Keyable entry in the dataset, if there has been no initial call to moveNextKeyable, then null will be returned.
        /// </summary>
        /// <value> </value>
        public IKeyable CurrentKey
        {
            get
            {
                throw new System.NotImplementedException();
            }
        }

        /// <summary>
        /// Gets the dataflow that this reader engine is currently reading data for.
        /// This is not guaranteed to return a DataflowBean, as it may be unknown or not applicable, in this case null will be returned
        /// Note this will return null unless there has been a call to moveNextDataset(), this Dataflow returned by this method call may change when reading a new dataset
        /// </summary>
        public IDataflowObject Dataflow
        {
            get
            {
                throw new System.NotImplementedException();
            }
        }

        /// <summary>
        ///     Gets the current Observation for the current Key-able.
        ///     <p />
        ///     Gets null if any of the following conditions are met:
        ///     <ul>
        ///         <li><see cref="IDataReaderEngine.CurrentKey"/> returns null</li>
        ///         <li><see cref="IDataReaderEngine.CurrentKey"/> returns a Key-able which defines a GroupKey</li>
        ///         <li><see cref="IDataReaderEngine.MoveNextKeyable"/> has been called with no subsequent call to <see cref="IDataReaderEngine.MoveNextObservation"/></li>
        ///         <li><see cref="IDataReaderEngine.MoveNextObservation"/> was called and returned false</li>
        ///     </ul>
        /// </summary>
        /// <value> the next observation value </value>
        public IObservation CurrentObservation
        {
            get
            {
                throw new System.NotImplementedException();
            }
        }

        /// <summary>
        ///     Gets the data structure definition that this reader engine is currently reading data for
        ///     <p />
        ///     Note this will return null unless there has been a call to moveNextDataset(), this KeyFamily returned by this method call may change when reading a new dataset
        /// </summary>
        /// <value> </value>
        public IDataStructureObject DataStructure
        {
            get
            {
                throw new System.NotImplementedException();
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
                throw new System.NotImplementedException();
            }
        }

        /// <summary>
        ///     Gets the current dataset index the iterator position is at within the data source.
        ///     <p />
        ///     Index starts at -1, (no datasets have been read)
        /// </summary>
        /// <value> </value>
        public int DatasetPosition
        {
            get
            {
                throw new System.NotImplementedException();
            }
        }

        /// <summary>
        ///     Gets the header of the datasource that this reader engine is reading data for.  The header is related to the message and not an individual dataset
        /// </summary>
        /// <value> </value>
        public IHeader Header
        {
            get
            {
                throw new System.NotImplementedException();
            }
        }

        /// <summary>
        ///     Gets the current Keyable index the iterator position is at within the Data Set
        ///     <p />
        ///     Index starts at -1 - (no Keys have been Read)
        /// </summary>
        public int KeyablePosition
        {
            get
            {
                throw new System.NotImplementedException();
            }
        }

        /// <summary>
        ///     Gets the current Observation index the iterator position is at within the current Keyable being read.
        ///     <p />
        ///     Index starts at -1 (no observations have been read - meaning getCurrentObservation() will return null
        /// </summary>
        /// <value> </value>
        public int ObsPosition
        {
            get
            {
                throw new System.NotImplementedException();
            }
        }

        /// <summary>
        /// Gets the provision agreement that this data is for.
        /// </summary>
        /// <value>
        /// The provision agreement.
        /// </value>
        /// <remarks>This is not guaranteed to return a ProvisionAgreementBean, as it may be unknown or not applicable, in this case null will be returned
        /// Note this will return null unless there has been a call to <see cref="IDataReaderEngine.MoveNextDataset"/>, this Provision Agreement returned by this method call may change when reading a new dataset
        /// </remarks>
        public IProvisionAgreementObject ProvisionAgreement
        {
            get
            {
                throw new System.NotImplementedException();
            }
        }

        /// <summary>
        ///     Closes the reader engine, and releases all resources.
        /// </summary>
        public void Close()
        {
            throw new System.NotImplementedException();
        }

        /// <summary>
        /// Copies the entire dataset that the reader is reading, to the output stream (irrespective of current position)
        /// </summary>
        /// <param name="outputStream">
        /// output stream to copy data to
        /// </param>
        public void CopyToOutputStream(Stream outputStream)
        {
            throw new System.NotImplementedException();
        }

        /// <summary>
        ///     Creates a copy of this data reader engine, the copy is another iterator over the same source data
        /// </summary>
        /// <returns>
        ///     The <see cref="IDataReaderEngine" /> .
        /// </returns>
        public IDataReaderEngine CreateCopy()
        {
            throw new System.NotImplementedException();
        }

        /// <summary>
        ///     Gets a value indicating whether the there are any more datasets in the data source
        /// </summary>
        /// <returns>
        ///     The <see cref="bool" /> .
        /// </returns>
        public bool MoveNextDataset()
        {
            throw new System.NotImplementedException();
        }

        /// <summary>
        ///     Gets a value indicating whether the there are any more keys in the dataset
        /// </summary>
        /// <returns>
        ///     The <see cref="bool" /> .
        /// </returns>
        public bool MoveNextKeyable()
        {
            throw new System.NotImplementedException();
        }

        /// <summary>
        ///     If this reader is in a series, this will return true if the series has any more observation values.
        /// </summary>
        /// <returns> true if series has more observation values </returns>
        public bool MoveNextObservation()
        {
            throw new System.NotImplementedException();
        }

        /// <summary>
        ///     Moves the read position back to the start of the Data Set (<see cref="IDataReaderEngine.KeyablePosition"/> moved back to -1)
        /// </summary>
        public void Reset()
        {
            throw new System.NotImplementedException();
        }
    }
}