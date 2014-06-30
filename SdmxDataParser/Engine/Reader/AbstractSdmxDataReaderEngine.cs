// --------------------------------------------------------------------------------------------------------------------
// <copyright file="AbstractSdmxDataReaderEngine.cs" company="Eurostat">
//   Date Created : 2014-06-17
//   //   Copyright (c) 2014 by the European   Commission, represented by Eurostat.   All rights reserved.
//   //   Licensed under the European Union Public License (EUPL) version 1.1. 
//   //   If you do not accept this license, you are not allowed to make any use of this file.
// </copyright>
// <summary>
//   The abstract sdmx data reader engine.
// </summary>
// --------------------------------------------------------------------------------------------------------------------
namespace Org.Sdmxsource.Sdmx.DataParser.Engine.Reader
{
    using System;
    using System.Collections.Generic;
    using System.Globalization;
    using System.IO;
    using System.Xml;

    using Estat.Sri.SdmxXmlConstants;

    using log4net;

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
    using Org.Sdmxsource.Sdmx.Api.Util;
    using Org.Sdmxsource.Sdmx.SdmxObjects.Model.Header;
    using Org.Sdmxsource.Sdmx.SdmxObjects.Model.Objects.Base;
    using Org.Sdmxsource.Sdmx.Util.Objects.Reference;
    using Org.Sdmxsource.Sdmx.Util.Sdmx;
    using Org.Sdmxsource.Util.Url;

    /// <summary>
    ///     The abstract sdmx data reader engine.
    /// </summary>
    public abstract class AbstractSdmxDataReaderEngine : AbstractDataReaderEngine
    {
        #region Static Fields

        /// <summary>
        ///     The _log
        /// </summary>
        private static readonly ILog _log = LogManager.GetLogger(typeof(AbstractSdmxDataReaderEngine));

        #endregion

        #region Fields

        /// <summary>
        ///     The concept automatic component unique identifier
        /// </summary>
        private readonly IDictionary<string, string> _conceptToComponentId = new Dictionary<string, string>(StringComparer.Ordinal);

        /// <summary>
        ///     The _is two point one
        /// </summary>
        private readonly bool _isTwoPointOne;

        /// <summary>
        ///     The _flat observation
        /// </summary>
        private IObservation _flatObs;

        /// <summary>
        ///     The _group unique identifier
        /// </summary>
        private string _groupId;

        /// <summary>
        ///     The _last call.
        /// </summary>
        private LastCall _lastCall;

        /// <summary>
        ///     The _no series
        /// </summary>
        private bool _noSeries;

        /// <summary>
        ///     The _parse input stream
        /// </summary>
        private Stream _parseInputStream;

        /// <summary>
        ///     The _parser
        /// </summary>
        private XmlReader _parser;

        /// <summary>
        ///     The _run ahead parser
        /// </summary>
        private XmlReader _runAheadParser;

        /// <summary>
        ///     The _run ahead parser input stream
        /// </summary>
        private Stream _runAheadParserInputStream;

        #endregion

        #region Constructors and Destructors

        /// <summary>
        /// Initializes a new instance of the <see cref="AbstractSdmxDataReaderEngine"/> class.
        /// </summary>
        /// <param name="dataLocation">
        /// The data Location.
        /// </param>
        /// <param name="objectRetrieval">
        /// The SDMX Object Retrieval. giving the ability to retrieve DSDs for the datasets this
        ///     reader engine is reading.  This can be null if there is only one relevant DSD - in which case the
        ///     <paramref name="defaultDsd"/> should be provided.
        /// </param>
        /// <param name="defaultDataflow">
        /// The default Dataflow. (Optional)
        /// </param>
        /// <param name="defaultDsd">
        /// The default DSD. The default DSD to use if the <paramref name="objectRetrieval"/> is null, or
        ///     if the bean retrieval does not return the DSD for the given dataset.
        /// </param>
        /// <exception cref="System.ArgumentException">
        /// AbstractDataReaderEngine expects either a ISdmxObjectRetrievalManager or a
        ///     IDataStructureObject to be able to interpret the structures
        /// </exception>
        protected AbstractSdmxDataReaderEngine(IReadableDataLocation dataLocation, ISdmxObjectRetrievalManager objectRetrieval, IDataflowObject defaultDataflow, IDataStructureObject defaultDsd)
            : base(dataLocation, objectRetrieval, defaultDataflow, defaultDsd)
        {
            this._isTwoPointOne = SdmxMessageUtil.GetSchemaVersion(dataLocation) == SdmxSchemaEnumType.VersionTwoPointOne;
        }

        #endregion

        #region Enums

        /// <summary>
        ///     The last call.
        /// </summary>
        private enum LastCall
        {
            /// <summary>
            ///     The null.
            /// </summary>
            Null, 

            /// <summary>
            ///     The has next data set.
            /// </summary>
            HasNextDataSet, 

            /// <summary>
            ///     The has next OBS.
            /// </summary>
            HasNextObs, 

            /// <summary>
            ///     The has next series.
            /// </summary>
            HasNextSeries, 

            /// <summary>
            ///     The next OBS.
            /// </summary>
            NextObs, 

            /// <summary>
            ///     The next series.
            /// </summary>
            NextSeries
        }

        #endregion

        #region Properties

        /// <summary>
        ///     Gets or sets the group identifier.
        /// </summary>
        /// <value>
        ///     The group identifier.
        /// </value>
        protected string GroupId
        {
            get
            {
                return this._groupId;
            }

            set
            {
                this._groupId = value;
            }
        }

        /// <summary>
        ///     Gets a value indicating whether this instance is SDMXv2.1.
        /// </summary>
        /// <value>
        ///     <c>true</c> if this instance is SDMXv2.1; otherwise, <c>false</c>.
        /// </value>
        protected bool IsTwoPointOne
        {
            get
            {
                return this._isTwoPointOne;
            }
        }

        /// <summary>
        ///     Gets or sets the parser.
        /// </summary>
        /// <value>
        ///     The parser.
        /// </value>
        protected XmlReader Parser
        {
            get
            {
                return this._parser;
            }

            set
            {
                this._parser = value;
            }
        }

        /// <summary>
        ///     Gets or sets the run ahead parser.
        /// </summary>
        /// <value>
        ///     The run ahead parser.
        /// </value>
        protected XmlReader RunAheadParser
        {
            get
            {
                return this._runAheadParser;
            }

            set
            {
                this._runAheadParser = value;
            }
        }


        /// <summary>
        /// Gets a value indicating whether [no series].
        /// </summary>
        /// <value>
        ///   <c>true</c> if [no series]; otherwise, <c>false</c>.
        /// </value>
        protected bool NoSeries
        {
            get
            {
                return this._noSeries;
            }
        }

        #endregion

        #region Public Methods and Operators

        /// <summary>
        ///     Closes the reader engine, and releases all resources.
        /// </summary>
        public override void Close()
        {
            this.CloseStreams();
            if (this.DataLocation != null)
            {
                this.DataLocation.Close();
                this.DataLocation = null;
            }
        }

        /// <summary>
        ///     Moves the read position back to the start of the Data Set (<see cref="IDataReaderEngine.KeyablePosition" /> moved
        ///     back to -1)
        /// </summary>
        public override void Reset()
        {
            base.Reset();
            this.CloseStreams();
            this._lastCall = LastCall.Null;
            this.GroupId = null;
            this._flatObs = null;
            try
            {
                this._parseInputStream = this.DataLocation.InputStream;
                this.Parser = XmlReader.Create(
                    this._parseInputStream, 
                    new XmlReaderSettings { IgnoreComments = true, IgnoreProcessingInstructions = true, IgnoreWhitespace = true, NameTable = NameTableCache.Instance.NameTable });
                this._runAheadParserInputStream = this.DataLocation.InputStream;
                this.RunAheadParser = XmlReader.Create(
                    this._runAheadParserInputStream, 
                    new XmlReaderSettings { IgnoreComments = true, IgnoreProcessingInstructions = true, IgnoreWhitespace = true, NameTable = NameTableCache.Instance.NameTable });
                this.Header = this.ProcessHeader();
            }
            catch (XmlException e)
            {
                _log.Error("While reseting the reader and processing the header", e);
                this.Close();
                throw;
            }
        }

        #endregion

        #region Methods

        /// <summary>
        /// Gets the component identifier.
        /// </summary>
        /// <param name="componentId">
        /// The component identifier.
        /// </param>
        /// <returns>
        /// The component ID.
        /// </returns>
        protected string GetComponentId(string componentId)
        {
            if (this.IsTwoPointOne)
            {
                return componentId;
            }

            string actualComponentId;
            if (this._conceptToComponentId.TryGetValue(componentId, out actualComponentId))
            {
                return actualComponentId;
            }

            return componentId;
        }

        /// <summary>
        ///     The lazy load key.
        /// </summary>
        /// <returns>
        ///     The <see cref="IKeyable" />.
        /// </returns>
        protected override IKeyable LazyLoadKey()
        {
            try
            {
                // If the last call was to read the next series, then we are reading the one after that, so move on,
                // Otherwise, if we're not on a series, group, or obs as series, move on
                if (this._lastCall == LastCall.NextSeries
                    || (this.DatasetPositionInternal != Api.Constants.DatasetPosition.Series && this.DatasetPositionInternal != Api.Constants.DatasetPosition.Group
                        && this.DatasetPositionInternal != Api.Constants.DatasetPosition.ObservationAsSeries))
                {
                    if (!this.MoveNextKeyable())
                    {
                        return null;
                    }
                }

                if (this.DatasetPositionInternal == Api.Constants.DatasetPosition.Group)
                {
                    IKeyable key = this.ProcessGroupNode();
                    if (_log.IsDebugEnabled)
                    {
                        _log.DebugFormat("Read Key {0}", key);
                    }

                    return key;
                }
                else if (this.DatasetPositionInternal == Api.Constants.DatasetPosition.Series || this.DatasetPositionInternal == Api.Constants.DatasetPosition.ObservationAsSeries)
                {
                    var key = this.ProcessSeriesNode();
                    this._flatObs = this.CurrentObs; // STORE THE OBSERVATION LOCALLY IN THIS CLASS THAT WAS CREATED AS PART OF GENERATING THE SERIES
                    if (_log.IsDebugEnabled)
                    {
                        _log.Debug(key);
                    }

                    return key;
                }

                return null;
            }
            catch (XmlException e)
            {
                throw new SdmxException("Unrecoverable error while reading SDMX data", e);
            }
            finally
            {
                this._lastCall = LastCall.NextSeries;
            }
        }

        /// <summary>
        ///     The lazy load observation.
        /// </summary>
        /// <returns>
        ///     The <see cref="IObservation" />.
        /// </returns>
        protected override IObservation LazyLoadObservation()
        {
            try
            {
                // There are no more observations, or even series return null
                if (!this.HasNext)
                {
                    return null;
                }

                // Series and Observation are on the same node (2.1
                if (this.DatasetPositionInternal == Api.Constants.DatasetPosition.ObservationAsSeries)
                {
                    // The current node is a series and obs node as one, the last call was to get the next observation, there is only one so this time we return null
                    if (this._lastCall == LastCall.NextObs)
                    {
                        return null;
                    }

                    // The current node is a series and obs node as one, the last call was not to process the next series but to move onto it, so we will process it now, to get the next observation
                    if (this._lastCall == LastCall.HasNextSeries)
                    {
                        this.ProcessSeriesNode();
                    }

                    // The series has now been processed, return the observation that resulted from that reading
                    return this._flatObs;
                }

                // If the user has not yet called has next observation, then make a call now to check and return the next obs, if there is one
                if (this._lastCall != LastCall.HasNextObs)
                {
                    if (this.MoveNextObservation())
                    {
                        return this.ProcessObsNode(this.Parser);
                    }

                    return null;
                }

                // The last call was has next observation, so make sure, the dataset position is on the observation node (i.e - there was a next one), and process it
                if (this.DatasetPositionInternal == Api.Constants.DatasetPosition.Observation)
                {
                    return this.ProcessObsNode(this.Parser);
                }

                // The last call was has next obs, and it returned false, so this call returns null
                return null;
            }
            catch (XmlException e)
            {
                throw new SdmxException("Unrecoverable error while reading SDMX data", e);
            }
            finally
            {
                this._lastCall = LastCall.NextObs;
            }
        }

        /// <summary>
        ///     Moves the next dataset internal.
        /// </summary>
        /// <returns>
        ///     True if there is another <c>Dataset</c>; otherwise false.
        /// </returns>
        protected override bool MoveNextDatasetInternal()
        {
            try
            {
                // If a check was made to hasNextSeries, the parser may have moved forward to the next dataset,
                if (this._lastCall != LastCall.HasNextDataSet && this.DatasetPositionInternal == Api.Constants.DatasetPosition.Dataset)
                {
                    return true;
                }

                // Set the dataset to null at this point, as it may be recreated
                this.DatasetHeader = null;
                while (this.Next(false))
                {
                    if (this.DatasetPositionInternal == Api.Constants.DatasetPosition.Dataset)
                    {
                        return true;
                    }
                }

                return false;
            }
            catch (XmlException e)
            {
                throw new SdmxException("Unrecoverable error while reading SDMX data", e);
            }
            finally
            {
                this._lastCall = LastCall.HasNextDataSet;
            }
        }

        /// <summary>
        ///     Moves the next key-able (internal).
        /// </summary>
        /// <returns>
        ///     True if there is another <c>Key-able</c>; otherwise false.
        /// </returns>
        protected override bool MoveNextKeyableInternal()
        {
            try
            {
                if (this.DatasetPositionInternal == Api.Constants.DatasetPosition.Dataset && this._lastCall != LastCall.HasNextDataSet)
                {
                    return false;
                }

                // If a check was made to hasNextObservation, the parser may have moved forward to the next series as obs,
                // and this may not yet have been processed, in which case check to see if a call has been made to hasNextKeyable since the last 
                // call to hasNextObservation
                if (this._lastCall == LastCall.HasNextObs
                    && (this.DatasetPositionInternal == Api.Constants.DatasetPosition.ObservationAsSeries || this.DatasetPositionInternal == Api.Constants.DatasetPosition.Series
                        || this.DatasetPositionInternal == Api.Constants.DatasetPosition.Group))
                {
                    return true;
                }

                while (this.Next(false))
                {
                    if (this.DatasetPositionInternal == Api.Constants.DatasetPosition.Series || this.DatasetPositionInternal == Api.Constants.DatasetPosition.Group
                        || this.DatasetPositionInternal == Api.Constants.DatasetPosition.ObservationAsSeries)
                    {
                        return true;
                    }

                    if (this.DatasetPositionInternal == Api.Constants.DatasetPosition.Dataset)
                    {
                        return false;
                    }
                }

                return false;
            }
            catch (XmlException e)
            {
                throw new SdmxException(innerException: e, errorMessage: "Unrecoverable error while reading SDMX data");
            }
            catch (SdmxException e)
            {
                throw new SdmxException(innerException: e, errorMessage: "Error while attempting to read key");
            }
            finally
            {
                this._lastCall = LastCall.HasNextSeries;
            }
        }

        /// <summary>
        ///     Moves the next observation internal.
        /// </summary>
        /// <returns>
        ///     True if there is another <c>observation</c>; otherwise false.
        /// </returns>
        protected override bool MoveNextObservationInternal()
        {
            try
            {
                this.CurrentObs = null; // Set the current observation to null, this is so when the user reads the observation it can generate it on demand 

                // If we are at the end of the file, then return false, there is no point in processing anything
                if (!this.HasNext)
                {
                    return false;
                }

                // If the dataset position is an observation that is also acting as a series, then the following rules apply;
                // 1. The user has made a call on hasNextSeries, this has returned true, but they have not processed the series, in this case, we need to process the series to extract the observation
                // 2. The user's last call was readNextSeries, in which case there will be an observation, as the series IS also the observation
                // 3. The user's last call was hasNextObservation, or readNextObs in both cases we return false, as there is only one observation here 
                if (this.DatasetPositionInternal == Api.Constants.DatasetPosition.ObservationAsSeries)
                {
                    if (this._lastCall == LastCall.HasNextSeries)
                    {
                        this.ProcessSeriesNode();
                        return true;
                    }

                    if (this._lastCall == LastCall.NextSeries)
                    {
                        return true;
                    }

                    // We have read the next obs, or already made this call, set the position to null and return false
                    this.DatasetPositionInternal = Api.Constants.DatasetPosition.Null;
                    return false;
                }

                if (this.Next(true))
                {
                    return this.DatasetPositionInternal == Api.Constants.DatasetPosition.Observation;
                }

                return false;
            }
            catch (XmlException e)
            {
                throw new SdmxException("Unrecoverable error while reading SDMX data", e);
            }
            catch (SdmxException e)
            {
                throw new SdmxException("Error while attempting to read observation", e);
            }
            finally
            {
                this._lastCall = LastCall.HasNextObs;
            }
        }

        /// <summary>
        /// Move to the next OBS.
        /// </summary>
        /// <param name="includeObs">
        /// if set to <c>true</c> [include OBS].
        /// </param>
        /// <returns>
        /// True if it successfully moves to the next OBS; otherwise false;
        /// </returns>
        protected abstract bool Next(bool includeObs);

        /// <summary>
        ///     Processes the group node.
        /// </summary>
        /// <returns>
        ///     The <see cref="IKeyable" />.
        /// </returns>
        protected abstract IKeyable ProcessGroupNode();

        /// <summary>
        /// Processes the OBS node.
        /// </summary>
        /// <param name="parser">
        /// The parser.
        /// </param>
        /// <returns>
        /// The <see cref="IObservation"/>.
        /// </returns>
        protected abstract IObservation ProcessObsNode(XmlReader parser);

        /// <summary>
        ///     Processes the series node.
        /// </summary>
        /// <returns>
        ///     The <see cref="IKeyable" />.
        /// </returns>
        protected abstract IKeyable ProcessSeriesNode();

        /// <summary>
        /// Sets the current DSD.
        /// </summary>
        /// <param name="currentDsd">
        /// The current DSD.
        /// </param>
        protected override void SetCurrentDsd(IDataStructureObject currentDsd)
        {
            base.SetCurrentDsd(currentDsd);
            foreach (var component in currentDsd.Components)
            {
                this._conceptToComponentId[component.ConceptRef.FullId] = component.Id;
            }
        }

        /// <summary>
        /// Adds the text type at current position to <paramref name="texts"/>
        /// </summary>
        /// <param name="texts">
        /// The localized text collection.
        /// </param>
        /// <param name="value">
        /// The value.
        /// </param>
        /// <param name="lang">
        /// The language.
        /// </param>
        private static void AddItemToLang(ICollection<ITextTypeWrapper> texts, string value, string lang)
        {
            texts.Add(new TextTypeWrapperImpl(lang, value, null));
        }

        /// <summary>
        /// Processes the structure reference urn.
        /// </summary>
        /// <param name="sdmxStructureEnumType">
        /// Type of the SDMX structure.
        /// </param>
        /// <param name="text">
        /// The text.
        /// </param>
        /// <returns>
        /// The <see cref="IStructureReference"/>.
        /// </returns>
        /// <exception cref="SdmxSemmanticException">
        /// Dataset Structure reference invalid, reference does not match
        ///     <paramref name="sdmxStructureEnumType"/>
        /// </exception>
        private static IStructureReference ProcessStructureReferenceUrn(SdmxStructureEnumType sdmxStructureEnumType, string text)
        {
            IStructureReference structureReference = null;
            string urn = text;
            if (!string.IsNullOrWhiteSpace(urn))
            {
                structureReference = new StructureReferenceImpl(urn);
                if (structureReference.TargetReference != sdmxStructureEnumType)
                {
                    throw new SdmxSemmanticException(
                        string.Format(
                            CultureInfo.InvariantCulture, 
                            "Dataset Structure reference invalid '{0}' , expecting a reference to '{1}' but got '{2}'", 
                            urn, 
                            SdmxStructureType.GetFromEnum(sdmxStructureEnumType), 
                            structureReference.TargetReference.StructureType));
                }
            }

            return structureReference;
        }

        /// <summary>
        ///     Closes the streams.
        /// </summary>
        private void CloseStreams()
        {
            if (this.Parser != null)
            {
                this.Parser.Close();
            }

            if (this._parseInputStream != null)
            {
                this._parseInputStream.Close();
            }

            if (this.RunAheadParser != null)
            {
                this.RunAheadParser.Close();
            }

            if (this._runAheadParserInputStream != null)
            {
                this._runAheadParserInputStream.Close();
            }
        }

        /// <summary>
        /// Parses the structure reference.
        /// </summary>
        /// <param name="rootElementName">
        /// Name of the root element.
        /// </param>
        /// <param name="sdmxStructureEnumType">
        /// Type of the SDMX structure.
        /// </param>
        /// <exception cref="SdmxSemmanticException">
        /// DataSet structure reference incomplete, missing agencyId
        ///     or
        ///     Dataset structure reference incomplete, missing maintainableParentId
        ///     or
        ///     Dataset Structure reference invalid, reference does not match <paramref name="sdmxStructureEnumType"/>
        ///     or
        ///     Dataset structure reference invalid, could not process reference, no Ref node or URN node found
        /// </exception>
        /// <returns>
        /// The <see cref="IStructureReference"/>.
        /// </returns>
        private IStructureReference ParseStructureReference(ElementNameTable rootElementName, SdmxStructureEnumType sdmxStructureEnumType)
        {
            IStructureReference structureReference = null;
            string text = null;
            while (this.Parser.Read())
            {
                if (this.Parser.NodeType == XmlNodeType.Element)
                {
                    ElementNameTable elementName;
                    if (Enum.TryParse(this.Parser.LocalName, out elementName))
                    {
                        switch (elementName)
                        {
                            case ElementNameTable.Ref:
                                {
                                    structureReference = this.ProcessStructureReferenceRef(sdmxStructureEnumType);
                                }

                                break;
                        }
                    }
                }
                else if (this.Parser.NodeType == XmlNodeType.Text)
                {
                    text = this.Parser.Value;
                }
                else if (this.Parser.NodeType == XmlNodeType.EndElement)
                {
                    string localname = this.Parser.LocalName;
                    if (rootElementName.Is(localname))
                    {
                        return structureReference;
                    }

                    if (ElementNameTable.URN.Is(localname))
                    {
                        structureReference = ProcessStructureReferenceUrn(sdmxStructureEnumType, text);
                    }
                }
            }

            throw new SdmxSemmanticException("Dataset structure reference invalid, could not process reference, no Ref node or URN node found");
        }

        /// <summary>
        ///     Processes the contact.
        /// </summary>
        /// <exception cref="SdmxSyntaxException">
        ///     End element Contact not found.
        /// </exception>
        /// <returns>
        ///     The <see cref="IContact" />.
        /// </returns>
        private IContact ProcessContact()
        {
            var name = new List<ITextTypeWrapper>();
            var role = new List<ITextTypeWrapper>();
            var departments = new List<ITextTypeWrapper>();
            var email = new List<string>();
            var fax = new List<string>();
            var telephone = new List<string>();
            var uri = new List<string>();
            var x400 = new List<string>();
            string text = null;
            string xmlLang = null;
            while (this.Parser.Read())
            {
                if (this.Parser.NodeType == XmlNodeType.Element)
                {
                    xmlLang = this.Parser.XmlLang;
                }
                else if (this.Parser.NodeType == XmlNodeType.Text)
                {
                    text = this.Parser.LocalName;
                }
                else if (this.Parser.NodeType == XmlNodeType.EndElement)
                {
                    string nodeName = this.Parser.LocalName;
                    ElementNameTable elementName;
                    if (Enum.TryParse(nodeName, out elementName))
                    {
                        switch (elementName)
                        {
                            case ElementNameTable.Name:
                                AddItemToLang(name, text, xmlLang);
                                break;

                            case ElementNameTable.Role:
                                AddItemToLang(role, text, xmlLang);
                                break;
                            case ElementNameTable.Department:
                                AddItemToLang(departments, text, xmlLang);
                                break;
                            case ElementNameTable.Telephone:
                                telephone.Add(text);
                                break;
                            case ElementNameTable.Fax:
                                fax.Add(text);
                                break;
                            case ElementNameTable.X400:
                                x400.Add(text);
                                break;
                            case ElementNameTable.URI:
                                uri.Add(text);
                                break;
                            case ElementNameTable.Email:
                                email.Add(text);
                                break;
                            case ElementNameTable.Contact:
                                return new ContactCore(name, role, departments, email, fax, telephone, uri, x400);
                        }
                    }
                }
            }

            throw new SdmxSyntaxException("End element </Contact> not found.");
        }

        /// <summary>
        ///     Processes the header.
        /// </summary>
        /// <exception cref="System.ArgumentException">
        ///     DataSet does not contain a Header
        /// </exception>
        /// <returns>
        ///     The <see cref="IHeader" />.
        /// </returns>
        private IHeader ProcessHeader()
        {
            var additionalAttributes = new Dictionary<string, string>(StringComparer.Ordinal);
            IStructureReference dataProviderReference = null;
            var structure = new List<IDatasetStructureReference>();

            DatasetAction datasetAction = null;
            string id = null;
            string datasetId = null;
            DateTime? embargoDate = null;
            DateTime? extracted = null;
            DateTime? prepared = null;
            DateTime? reportingBegin = null;
            DateTime? reportingEnd = null;
            var name = new List<ITextTypeWrapper>();
            var source = new List<ITextTypeWrapper>();
            var receiver = new List<IParty>();
            IParty sender = null;
            bool test = false;
            string dsdId = null;
            string dsdAgency = null;
            string text = null;
            string xmlLang = null;
            while (this.Parser.Read())
            {
                if (this.Parser.NodeType == XmlNodeType.Element)
                {
                    string nodeName = this.Parser.LocalName;
                    xmlLang = this.Parser.XmlLang;
                    ElementNameTable elementName;
                    if (Enum.TryParse(nodeName, out elementName))
                    {
                        switch (elementName)
                        {
                            case ElementNameTable.Sender:
                                sender = this.ProcessParty(elementName);
                                break;
                            case ElementNameTable.Receiver:
                                receiver.Add(this.ProcessParty(elementName));
                                break;
                            case ElementNameTable.Structure:
                                structure.Add(this.ProcessStructure());
                                break;
                            case ElementNameTable.DataProvider:
                                dataProviderReference = this.ParseStructureReference(elementName, SdmxStructureEnumType.DataProvider);
                                break;
                        }
                    }
                }
                else if (this.Parser.NodeType == XmlNodeType.Text)
                {
                    text = this.Parser.Value;
                }
                else if (this.Parser.NodeType == XmlNodeType.EndElement)
                {
                    string nodeName = this.Parser.LocalName;
                    ElementNameTable elementName;
                    if (Enum.TryParse(nodeName, out elementName))
                    {
                        switch (elementName)
                        {
                            case ElementNameTable.ID:
                                id = text;
                                break;
                            case ElementNameTable.Test:
                                test = XmlConvert.ToBoolean(text);
                                break;
                            case ElementNameTable.Prepared:
                                prepared = XmlConvert.ToDateTime(text, XmlDateTimeSerializationMode.RoundtripKind);
                                break;
                            case ElementNameTable.Name:
                                AddItemToLang(name, text, xmlLang);
                                break;
                            case ElementNameTable.DataSetAction:
                                datasetAction = DatasetAction.GetAction(text);
                                break;
                            case ElementNameTable.DataSetID:
                                datasetId = text;
                                break;
                            case ElementNameTable.Extracted:
                                extracted = XmlConvert.ToDateTime(text, XmlDateTimeSerializationMode.RoundtripKind);
                                break;
                            case ElementNameTable.ReportingBegin:
                                reportingBegin = XmlConvert.ToDateTime(text, XmlDateTimeSerializationMode.RoundtripKind);
                                break;
                            case ElementNameTable.ReportingEnd:
                                reportingEnd = XmlConvert.ToDateTime(text, XmlDateTimeSerializationMode.RoundtripKind);
                                break;
                            case ElementNameTable.EmbargoDate:
                                embargoDate = XmlConvert.ToDateTime(text, XmlDateTimeSerializationMode.RoundtripKind);
                                break;
                            case ElementNameTable.Source:
                                AddItemToLang(source, text, xmlLang);
                                break;
                            case ElementNameTable.KeyFamilyAgency:
                                dsdAgency = text;
                                break;
                            case ElementNameTable.KeyFamilyRef:
                                dsdId = text;
                                break;
                            case ElementNameTable.Header:
                                if (!string.IsNullOrWhiteSpace(dsdId))
                                {
                                    if (this.DefaultDsd != null && dsdId.Equals(this.DefaultDsd.Id))
                                    {
                                        structure.Add(new DatasetStructureReferenceCore(this.DefaultDsd.AsReference));
                                    }
                                    else
                                    {
                                        structure.Add(new DatasetStructureReferenceCore(new StructureReferenceImpl(dsdAgency, dsdId, MaintainableObject.DefaultVersion, SdmxStructureEnumType.Dsd)));
                                    }
                                }

                                return new HeaderImpl(
                                    additionalAttributes, 
                                    structure, 
                                    dataProviderReference, 
                                    datasetAction, 
                                    id, 
                                    datasetId, 
                                    embargoDate, 
                                    extracted, 
                                    prepared, 
                                    reportingBegin, 
                                    reportingEnd, 
                                    name, 
                                    source, 
                                    receiver, 
                                    sender, 
                                    test);
                        }
                    }
                }
            }

            throw new ArgumentException("DataSet does not contain a Header");
        }

        /// <summary>
        /// Processes the party.
        /// </summary>
        /// <param name="rootElementName">
        /// Name of the root element.
        /// </param>
        /// <exception cref="System.InvalidOperationException">
        /// Could not find end element specified at <paramref name="rootElementName"/>
        /// </exception>
        /// <returns>
        /// The <see cref="IParty"/>.
        /// </returns>
        private IParty ProcessParty(ElementNameTable rootElementName)
        {
            bool isEmptyElement = this.Parser.IsEmptyElement;
            string id = this.Parser.GetAttribute(AttributeNameTable.id);
            string timeZone = null;
            var nameMap = new List<ITextTypeWrapper>();
            var contacts = new List<IContact>();
            string text = null;
            string xmlLang = null;
            if (!isEmptyElement)
            {
                while (this.Parser.Read())
                {
                    if (this.Parser.NodeType == XmlNodeType.Element)
                    {
                        xmlLang = this.Parser.XmlLang;
                        ElementNameTable elementName;
                        if (Enum.TryParse(this.Parser.LocalName, out elementName))
                        {
                            switch (elementName)
                            {
                                case ElementNameTable.Contact:
                                    contacts.Add(this.ProcessContact());
                                    break;
                            }
                        }
                    }
                    else if (this.Parser.NodeType == XmlNodeType.Text)
                    {
                        text = this.Parser.Value;
                    }
                    else if (this.Parser.NodeType == XmlNodeType.EndElement)
                    {
                        if (rootElementName.Is(this.Parser.LocalName))
                        {
                            break;
                        }

                        ElementNameTable elementName;
                        if (Enum.TryParse(this.Parser.LocalName, out elementName))
                        {
                            switch (elementName)
                            {
                                case ElementNameTable.Name:
                                    AddItemToLang(nameMap, text, xmlLang);
                                    break;

                                    // NOTE .NET uses the correct "Timezone" name. In Java it uses the incorrect "TimeZone" which does not exist! PLEASE double check with SDMX v2.1 SDMXMessage.xsd before changing.
                                case ElementNameTable.Timezone:
                                    timeZone = text;
                                    break;
                            }
                        }
                    }
                }
            }

            return new PartyCore(nameMap, id, contacts, timeZone);
        }

        /// <summary>
        ///     Processes the structure at current position.
        /// </summary>
        /// <returns>
        ///     The <see cref="IDatasetStructureReference" />.
        /// </returns>
        private IDatasetStructureReference ProcessStructure()
        {
            string id = this.Parser.GetAttribute(AttributeNameTable.structureID);
            string serviceUrl = this.Parser.GetAttribute(AttributeNameTable.serviceURL);
            string structureUrl = this.Parser.GetAttribute(AttributeNameTable.structureURL);
            string dimensionAtObservation = this.Parser.GetAttribute(AttributeNameTable.dimensionAtObservation);

            IStructureReference structureReference = null;

            while (this.Parser.Read())
            {
                if (this.Parser.NodeType == XmlNodeType.Element)
                {
                    ElementNameTable elementName;
                    if (Enum.TryParse(this.Parser.LocalName, out elementName))
                    {
                        switch (elementName)
                        {
                            case ElementNameTable.ProvisionAgreement:
                                structureReference = this.ParseStructureReference(elementName, SdmxStructureEnumType.ProvisionAgreement);
                                break;
                            case ElementNameTable.StructureUsage:
                                structureReference = this.ParseStructureReference(elementName, SdmxStructureEnumType.Dataflow);
                                break;
                            case ElementNameTable.Structure:
                                structureReference = this.ParseStructureReference(elementName, SdmxStructureEnumType.Dsd);
                                break;
                        }
                    }
                }
                else if (this.Parser.NodeType == XmlNodeType.EndElement)
                {
                    if (ElementNameTable.Structure.Is(this.Parser.LocalName))
                    {
                        break;
                    }
                }
            }

            if (structureReference == null)
            {
                throw new SdmxSyntaxException(
                    "Dataset Header.Structure expected to have one of the following nodes present (ProvisionAgreement|StructureUsage|Structure) to reference either a provision agreement, dataflow, or data structure definition");
            }

            if (string.Equals(dimensionAtObservation, DimensionAtObservation.GetFromEnum(DimensionAtObservationEnumType.All).Value))
            {
                this._noSeries = true;
            }

            return new DatasetStructureReferenceCore(id, structureReference, serviceUrl.ToUri(), structureUrl.ToUri(), dimensionAtObservation);
        }

        /// <summary>
        /// Processes the structure reference preference.
        /// </summary>
        /// <param name="sdmxStructureEnumType">
        /// Type of the SDMX structure.
        /// </param>
        /// <exception cref="SdmxSemmanticException">
        /// DataSet structure reference incomplete, missing agencyId
        ///     or
        ///     Dataset structure reference incomplete, missing maintainableParentId
        /// </exception>
        /// <returns>
        /// The <see cref="IStructureReference"/>.
        /// </returns>
        private IStructureReference ProcessStructureReferenceRef(SdmxStructureEnumType sdmxStructureEnumType)
        {
            string agencyId = this.Parser.GetAttribute(AttributeNameTable.agencyID);
            string id = this.Parser.GetAttribute(AttributeNameTable.id);
            string maintainableId = this.Parser.GetAttribute(AttributeNameTable.maintainableParentID);
            string version = this.Parser.GetAttribute(AttributeNameTable.version);
            if (string.IsNullOrWhiteSpace(agencyId))
            {
                throw new SdmxSemmanticException("DataSet structure reference incomplete, missing agencyId");
            }

            if (!SdmxStructureType.GetFromEnum(sdmxStructureEnumType).IsMaintainable)
            {
                if (!string.IsNullOrWhiteSpace(maintainableId))
                {
                    throw new SdmxSemmanticException("Dataset structure reference incomplete, missing maintainableParentId");
                }

                return new StructureReferenceImpl(agencyId, maintainableId, version, sdmxStructureEnumType, id);
            }

            return new StructureReferenceImpl(agencyId, id, version, sdmxStructureEnumType); // Maintainable Reference
        }

        #endregion
    }
}