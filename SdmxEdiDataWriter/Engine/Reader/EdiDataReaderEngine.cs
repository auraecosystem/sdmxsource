// -----------------------------------------------------------------------
// <copyright file="EdiReaderDataEngine.cs" company="Eurostat">
//   Date Created : 2014-07-22
//   Copyright (c) 2014 by the European   Commission, represented by Eurostat.   All rights reserved.
// 
//   Licensed under the European Union Public License (EUPL) version 1.1. 
//   If you do not accept this license, you are not allowed to make any use of this file.
// </copyright>
// -----------------------------------------------------------------------
namespace Org.Sdmxsource.Sdmx.EdiParser.Engine.Reader
{
    using System;
    using System.Collections.Generic;
    using System.Globalization;
    using System.IO;

    using Estat.Sri.SdmxEdiDataWriter.Constants;

    using Org.Sdmxsource.Sdmx.Api.Constants;
    using Org.Sdmxsource.Sdmx.Api.Constants.InterfaceConstant;
    using Org.Sdmxsource.Sdmx.Api.Engine;
    using Org.Sdmxsource.Sdmx.Api.Exception;
    using Org.Sdmxsource.Sdmx.Api.Manager.Retrieval;
    using Org.Sdmxsource.Sdmx.Api.Model.Data;
    using Org.Sdmxsource.Sdmx.Api.Model.Header;
    using Org.Sdmxsource.Sdmx.Api.Model.Objects.Base;
    using Org.Sdmxsource.Sdmx.Api.Model.Objects.DataStructure;
    using Org.Sdmxsource.Sdmx.Api.Model.Objects.Reference;
    using Org.Sdmxsource.Sdmx.Api.Model.Objects.Registry;
    using Org.Sdmxsource.Sdmx.EdiParser.Constants;
    using Org.Sdmxsource.Sdmx.EdiParser.Extension;
    using Org.Sdmxsource.Sdmx.EdiParser.Model.Reader;
    using Org.Sdmxsource.Sdmx.EdiParser.Util;
    using Org.Sdmxsource.Sdmx.SdmxObjects.Model.Data;
    using Org.Sdmxsource.Sdmx.Util.Date;
    using Org.Sdmxsource.Util;

    /// <summary>
    /// The SDMX-EDI (aka GESMES/TS) data reader.
    /// </summary>
    public class EdiDataReaderEngine : IDataReaderEngine
    {
        /// <summary>
        /// The observation confidentiality concept
        /// </summary>
        private string _obsConf = GesmesConstants.ObsConf;

        /// <summary>
        /// The sibling group
        /// </summary>
        private string _siblingGroup = EDIUtil.SiblingGroupId;

        /// <summary>
        /// The _disposed
        /// </summary>
        private bool _disposed;

        private IObservation currentObs;

        private IKeyable currentKey;

        private IDataStructureObject dataStructureBean;

        private IEdiDataReader ediDataReader;

        private string missingValue;

        private string [] dimensions;

        private string [] observations = null;

        private int currentObsPos = -1;

        private int keyablePosition = -1;

        private bool hasObsStatus;

        private bool hasObsConf;

        private bool hasObsPreBeak;

        private List<string> obsDates;

        private GesmesPeriod ediTimeFormat;


        private bool inFootNoteSection;

        //This is true when the reader has read the next key to see if it was the same as the previous
        //In this instance we do not want the user's call to moveNextKeyable() to actually do anything other then set this back to false, as the next key has already been read
        private bool lookedAhead = false;

        private bool hasCurrentKey = false;

        private IList<IKeyValue> datasetAttributes = new List<IKeyValue>();


        //Date Caches
        private IDictionary<string, string> dateMap = new Dictionary<string, string>(StringComparer.Ordinal); //EDI date string to date


        private IDictionary<TimeFormat, CachedTimeRanges> timeRangeCache = new Dictionary<TimeFormat, CachedTimeRanges>();


        private class CachedTimeRanges
        {
            private IDictionary<String, List<String>> timeRangeMap = new Dictionary<String, List<String>>(); //Edi Time period map to dates

            public IDictionary<String, List<String>> TimeRangeMap
            {
                get
                {
                    return timeRangeMap;
                }
            }
        }

        private IList<IEdiDataReader> ediDataReaders = new List<IEdiDataReader>();

        private int currentlyProcessingReaderIndex = -1;

        private IHeader header;

        private ISdmxObjectRetrievalManager beanRetrievalManager;

        private IDataflowObject dataflowBean;

        /// <summary>
        /// Performs application-defined tasks associated with freeing, releasing, or resetting unmanaged resources.
        /// </summary>
        public void Dispose()
        {
            this.Dispose(true);

        }

        /// <summary>
        /// Initializes a new instance of the <see cref="T:System.Object"/> class.
        /// </summary>
        public EdiDataReaderEngine(IHeader header, IDataflowObject dataflow, IDataStructureObject dataStructureBean, IList<IEdiDataReader> ediDataReaders)
        {
            this.header = header;
            this.dataStructureBean = dataStructureBean;
            this.dataflowBean = dataflow;
            this.ediDataReaders = ediDataReaders;
        }


        /// <summary>
        /// Initializes a new instance of the <see cref="T:System.Object"/> class.
        /// </summary>
        public EdiDataReaderEngine(IHeader header, IDataflowObject dataflow, IDataStructureObject dataStructureBean, IEdiDataReader ediDataReader)
        {
            this.header = header;
            this.dataStructureBean = dataStructureBean;
            this.dataflowBean = dataflow;
            this.ediDataReaders.Add(ediDataReader);
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="T:System.Object"/> class.
        /// </summary>
        public EdiDataReaderEngine(IHeader header, ISdmxObjectRetrievalManager beanRetrievalManager, IList<IEdiDataReader> ediDataReaders)
        {
            this.beanRetrievalManager = beanRetrievalManager;
            this.header = header;
            this.ediDataReaders = ediDataReaders;
        }

        /// <summary>
        /// Releases unmanaged and - optionally - managed resources.
        /// </summary>
        /// <param name="managed"><c>true</c> to release both managed and unmanaged resources; <c>false</c> to release only unmanaged resources.</param>
        protected virtual void Dispose(bool managed)
        {
            if (!this._disposed)
            {
                if (managed)
                {

                }

                this._disposed = true;
            }
        }

        /// <summary>
        ///     Gets the header information for the current dataset.  This may contain references to the data structure, dataflow, or provision agreement that this data is for
        /// </summary>
        /// <value> </value>
        public IDatasetHeader CurrentDatasetHeader
        {
            get
            {
                return ediDataReader.DataSetHeaderObject;
            }
        }

        /// <summary>
        /// Gets a value indicating whether this instance is time series.
        /// </summary>
        /// <value>
        /// <c>true</c> if this instance is time series; otherwise, <c>false</c>.
        /// </value>
        public bool IsTimeSeries
        {
            get
            {
                return true;
            }
        }


        /// <summary>
        /// Gets the cross sectional concept.
        /// </summary>
        /// <value>
        /// The cross sectional concept.
        /// </value>
        public string CrossSectionalConcept
        {
            get
            {
                return DimensionObject.TimeDimensionFixedId;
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
                return this.currentKey;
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
                return this.dataflowBean;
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
                return this.currentObs;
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
                return this.dataStructureBean;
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
                return new List<IKeyValue>(this.datasetAttributes);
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
                return this.currentlyProcessingReaderIndex;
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
                return this.header;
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
                return this.keyablePosition;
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
                return this.currentObsPos;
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
                return null;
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
            if (beanRetrievalManager != null)
            {
                return new EdiDataReaderEngine(header, beanRetrievalManager, ediDataReaders);
            }
            return new EdiDataReaderEngine(header, dataflowBean, dataStructureBean, ediDataReaders);
        }

        /// <summary>
        ///     Gets a value indicating whether the there are any more datasets in the data source
        /// </summary>
        /// <returns>
        ///     The <see cref="bool" /> .
        /// </returns>
        public bool MoveNextDataset()
        {
            this.currentlyProcessingReaderIndex++;
            if (ediDataReaders.Count > this.currentlyProcessingReaderIndex)
            {
                ediDataReader = ediDataReaders [this.currentlyProcessingReaderIndex];
                this.Start();
                return true;
            }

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
            if (currentlyProcessingReaderIndex < 0)
            {
                if (!this.MoveNextDataset())
                {
                    return false;
                }
            }

            if (lookedAhead)
            {
                lookedAhead = false;
                return hasCurrentKey;
            }

            try
            {
                while (ediDataReader.MoveNext())
                {
                    this.keyablePosition++;
                    switch (ediDataReader.LineType)
                    {
                        case EdiPrefix.DatasetData:
                            ProcessEdiDataLine();
                            hasCurrentKey = true;
                            return true;
                        case EdiPrefix.DatasetFootnoteSection:
                            inFootNoteSection = true;
                            this.AssertMoveNext();
                            if (ProcessEDIAttributeSegment())
                            {
                                hasCurrentKey = true;
                                return true;
                            }

                            break;

                        case EdiPrefix.DatasetDataAttribute:
                            if (!inFootNoteSection)
                            {
                                throw new SdmxSemmanticException("Can not process attributes, no foot note section declared (FNS)");
                            }

                            ProcessEDIAttributeSegment();
                            hasCurrentKey = true;
                            return true;
                    }
                }
                hasCurrentKey = false;
                return false;
            }
            catch (Exception e)
            {
                if (ediDataReader.LineType == EdiPrefix.Null)
                {
                    throw new SdmxException("Error while processing EDI Segment (unknown prefix):  " + ediDataReader.CurrentLine, e);
                }

                throw new SdmxException("Error while processing EDI Segment:  " + ediDataReader.LineType.GetPrefix() + ediDataReader.CurrentLine, e);
            }
        }

        private bool ProcessEDIAttributeSegment()
        {

        }

        private void ProcessEdiDataLine()
        {
            this.currentObsPos = -1;

            // Observations becomes all of the observations for the series, unfortunately the first item in the array is the key & observation value
            // So we need to extract the first value and process it, and then replace the first value with the observation minus the key
            observations = EDIUtil.SplitOnPlus(ediDataReader.CurrentLine);
            String firstDataLine = observations [0];

            String [] dataLineSplit = EDIUtil.SplitOnColon(firstDataLine);

            // Get the series key from the ARR segment. 
            // Note: if this is a partial key, then it is assumed to be the deletion of the sibling group, as per the EDI Specification:
            // 2520 Deletion of a group of sibling series;
            // 2521 Rule: dates/periods/time ranges cannot be present in segment;
            // 2522 e.g. if :BE:XXX:YYY is the key of the sibling group (second position: frequency wildcarded: for
            // 2523 any frequency), then the segment
            // 2524 ARR++:BE:XXX:YYY'
            // 2525 implies the deletion of all series of the group (e.g. Q:BE:XXX:YYY and M:BE:XXX:YYY) and all
            // 2526 their attribute values at all
            List<IKeyValue> seriesKey = new List<IKeyValue>();
            if (dataLineSplit.Length < dimensions.Length)
            {
                throw new SdmxSemmanticException("Reported key '" + firstDataLine + "' is less then key length '" + dimensions.Length + "' ");
            }

            bool isGroup = false;
            for (int i = 0; i < dimensions.Length; i++)
            {
                String val = dataLineSplit [i];
                if (val.Length == 0)
                {
                    isGroup = true;
                }
                else
                {
                    seriesKey.Add(new KeyValueImpl(val, dimensions [i]));
                }
            }

            //observations[0] contained both the series key (or partial key) and the first observation, we want to extract from this ONLY the observation (not the series Key)
            // and store the in the first observation location observations[0] 
            observations [0] = null;
            string firstObservation = string.Empty;
            for (int i = dimensions.Length + 2; i < dataLineSplit.Length; i++)
            {
                firstObservation += dataLineSplit [i];
                if (dataLineSplit.Length > (i + 1))
                {
                    firstObservation += ":";
                }
            }

            if (ObjectUtil.ValidString(firstObservation))
            {
                observations [0] = firstObservation;
            }
            else
            {
                observations = null;
            }

            // At this point the observations array will have been populated. Validate it.
            ValidateObservation(observations);

            ProcessObservations(dataLineSplit);

            TimeFormat timeFormat = ediTimeFormat == null ? null : ediTimeFormat.SdmxTimeFormat;
            if (isGroup)
            {
                this.currentKey = new KeyableImpl(dataflowBean, dataStructureBean, seriesKey, null, _siblingGroup);
            }
            else
            {
                this.currentKey = new KeyableImpl(dataflowBean, dataStructureBean, seriesKey, null, timeFormat);
            }

        }

        private void ValidateObservation(string [] observations)
        {
            if (observations == null)
            {
                return;
            }

            foreach (var observation in observations)
            {
                // The values being passed in here are of the format:
   //    123:A
   // So everything after the first colon MUST be removed
   String aVal = EDIUtil.SplitOnColon(string)[0];
   if (aVal.Length > 15) {
    throw new SdmxSyntaxException("Illegal observation value - it exceeds 15 characters. Observation value: " + aVal+ ". Line being processed: " +  ediDataReader.getCurrentLine() + " within " + currentKey);
   }
   
   // Ensure that the value passed in is legal.
   // Legal values are: blank; a dash (indicates the absence of a value (EDI guide line 2035)); or a legal numeric.
   // Legal numerics means catering for decimals, negatives and the use of exponent (E)
                decimal obsValue;
                if (!(aVal.Equals("-") || aVal.Equals("")) && !Decimal.TryParse(aVal, NumberStyles.Float, CultureInfo.InvariantCulture, out obsValue)) {
    
     throw new SdmxSyntaxException("Illegal observation value. The observation: " + aVal + " is invalid. Observations must be valid numerics. Line being processed: " +  ediDataReader.CurrentLine);
    }
   
            }
        
    }
        /// <summary>
        /// Processes the observations by storing the observation dates in a list in the order in which the observations are reported.
        /// <p/>
        /// If there are no observations to process (as this could be a delete message deleting a series, or a group of series) then the obsDates list will be empty
        /// </summary> 
        private void ProcessObservations(string [] dataLineSplit)
        {
            obsDates = new List<string>();
            if (dataLineSplit.Length > dimensions.Length)
            {
                string reportedDate = dataLineSplit [dimensions.Length];
                string dateFormat = dataLineSplit [dimensions.Length + 1];
                ediTimeFormat = EdiTimeFormat.ParseString(dateFormat);

                // If there are no observations but we have a time range and this is a delete message,
                // then create observations with no value for each of the entries in the time range.
                if (observations == null && ediTimeFormat.RangeTimeFormat &&
                    CurrentDatasetHeader.Action.EnumType == DatasetActionEnumType.Delete)
                {
                    Date startDate = ediTimeFormat.ParseDate(reportedDate);
                    Date endDate = ediTimeFormat.ParseEndDate(reportedDate);
                    obsDates = DateUtil.CreateTimeValues(startDate, endDate, ediTimeFormat.SdmxTimeFormat);
                }
                else
                {
                    if (observations != null && observations.Length > 1)
                    {
                        ProcessObservationRange(reportedDate);
                    }
                    else
                    {
                        ProcessSingleObservation(reportedDate);
                    }
                }
            }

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

        /// <summary>
        /// Obtains the data structure information.
        /// </summary>
        private void ObtainDataStructureInformation()
        {
            var dimList = new List<String>();
            foreach (var currentDimension in dataStructureBean.GetDimensions(SdmxStructureEnumType.Dimension))
            {
                dimList.Add(currentDimension.Id);
            }
            foreach (var group in dataStructureBean.Groups)
            {
                if (group.Id.StartsWith("sibling", StringComparison.OrdinalIgnoreCase))
                {
                    this._siblingGroup = group.Id;
                }
            }
            dimensions = dimList.ToArray();
            this.DetermineObsAttributes();
        }

        /// <summary>
        /// Starts this instance.
        /// </summary>
        /// <exception cref="SdmxNoResultsException">Can not read EDI Data File - Data Structure can not be found: + maintainableRefObject</exception>
        private void Start()
        {
            ediDataReader = ediDataReaders [this.currentlyProcessingReaderIndex];
            ediDataReader.ResetReader();
            inFootNoteSection = false;
            this.missingValue = ediDataReader.MissingValue;
            IMaintainableRefObject maintainableRefObject = ediDataReader.DataSetHeaderObject.DataStructureReference.StructureReference.MaintainableReference;
            if (beanRetrievalManager != null)
            {
                this.dataStructureBean = beanRetrievalManager.GetMaintainableObject<IDataStructureObject>(maintainableRefObject);
            }
            if (dataStructureBean == null)
            {
                throw new SdmxNoResultsException("Can not read EDI Data File - Data Structure can not be found:" + maintainableRefObject);
            }

            // metadata specific convention ?
            if (dataStructureBean.GetAttribute(this._obsConf) == null)
            {
                if (dataStructureBean.GetAttribute("CONF_STATUS") != null)
                {
                    this._obsConf = "CONF_STATUS";
                }
            }

            this.datasetAttributes = ediDataReader.DatasetAttributes;
            this.ObtainDataStructureInformation();
        }

        /// <summary>
        /// Determines if a DSD has obs status, observation confidentiality and 
        /// observation pre-break attributes present as observation level attributes
        /// </summary>
        private void DetermineObsAttributes()
        {
            hasObsStatus = dataStructureBean.GetObservationAttribute(GesmesConstants.ObsStatus) != null;
            hasObsConf = dataStructureBean.GetObservationAttribute(this._obsConf) != null;
            hasObsPreBeak = dataStructureBean.GetObservationAttribute(GesmesConstants.ObsPreBreak) != null;
        }


        private void AssertMoveNext()
        {
            if (!ediDataReader.MoveNext())
            {
                throw new SdmxSyntaxException("Unexpected end of file" + ediDataReader.CurrentLine);
            }
        }
    }
}