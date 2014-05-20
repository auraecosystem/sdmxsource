// -----------------------------------------------------------------------
// <copyright file="AbstractSdmxDataReaderEngine.cs" company="Eurostat">
//   Date Created : 2014-05-16
//   Copyright (c) 2014 by the European   Commission, represented by Eurostat.   All rights reserved.
// 
//   Licensed under the European Union Public License (EUPL) version 1.1. 
//   If you do not accept this license, you are not allowed to make any use of this file.
// </copyright>
// -----------------------------------------------------------------------
namespace Org.Sdmxsource.Sdmx.DataParser.Engine.Reader
{
    using System;
    using System.Collections;
    using System.Collections.Generic;
    using System.Globalization;
    using System.IO;
    using System.Runtime.Remoting.Channels;
    using System.Xml;

    using Estat.Sri.SdmxXmlConstants;

    using log4net;

    using Org.Sdmxsource.Sdmx.Api.Constants;
    using Org.Sdmxsource.Sdmx.Api.Constants.InterfaceConstant;
    using Org.Sdmxsource.Sdmx.Api.Manager.Retrieval;
    using Org.Sdmxsource.Sdmx.Api.Model.Data;
    using Org.Sdmxsource.Sdmx.Api.Model.Header;
    using Org.Sdmxsource.Sdmx.Api.Model.Objects.Base;
    using Org.Sdmxsource.Sdmx.Api.Model.Objects.DataStructure;
    using Org.Sdmxsource.Sdmx.Api.Model.Objects.Reference;
    using Org.Sdmxsource.Sdmx.Api.Util;
    using Org.Sdmxsource.Sdmx.SdmxObjects.Model.Header;
    using Org.Sdmxsource.Sdmx.SdmxObjects.Model.Objects.Base;
    using Org.Sdmxsource.Sdmx.Util.Date;
    using Org.Sdmxsource.Sdmx.Util.Objects.Reference;
    using Org.Sdmxsource.Sdmx.Util.Sdmx;

    public abstract class AbstractSdmxDataReaderEngine : AbstractDataReaderEngine
    {
        private static readonly ILog _log = LogManager.GetLogger(typeof(AbstractSdmxDataReaderEngine));

        private XmlReader _parser;

        private Stream _parseInputStream;

        private XmlReader _runAheadParser;

        private Stream _runAheadParserInputStream;

        private bool _isTwoPointOne;

        private string _groupId;

        private bool _noSeries;

        private IObservation _flatObs;

        private IDictionary<string, string> conceptToComponentId = new Dictionary<string, string>(StringComparer.Ordinal);

        private enum LastCall
        {
            Null,
            HasNextDataSet,
            HasNextObs,
            HasNextSeries,
            NextObs,
            NextSeries
        }

        private LastCall _lastCall;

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

        protected override void SetCurrentDsd(IDataStructureObject currentDsd)
        {
            base.SetCurrentDsd(currentDsd);
            foreach (var component in currentDsd.Components)
            {
                conceptToComponentId [component.ConceptRef.FullId] = component.Id;
            }
        }

        protected string GetComponentId(string componentId)
        {
            if (this._isTwoPointOne)
            {
                return componentId;
            }

            string actualComponentId;
            if (this.conceptToComponentId.TryGetValue(componentId, out actualComponentId))
            {
                return actualComponentId;
            }

            return componentId;
        }


        public override void Reset()
        {
            base.Reset();
            CloseStreams();
            this._lastCall = LastCall.Null;
            this._groupId = null;
            this._flatObs = null;
            try
            {
                this._parseInputStream = this.DataLocation.InputStream;
                this._parser = XmlReader.Create(this._parseInputStream, new XmlReaderSettings { IgnoreComments = true, IgnoreProcessingInstructions = true, IgnoreWhitespace = true, NameTable = NameTableCache.Instance.NameTable });
                this._runAheadParserInputStream = this.DataLocation.InputStream;
                this._runAheadParser = XmlReader.Create(this._runAheadParserInputStream, new XmlReaderSettings { IgnoreComments = true, IgnoreProcessingInstructions = true, IgnoreWhitespace = true, NameTable = NameTableCache.Instance.NameTable });
                this.Header = ProcessHeader();
            }
            catch (XmlException e)
            {
                this.Close();
                throw;
            }
        }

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

            while (this._parser.Read())
            {
                switch (this._parser.NodeType)
                {
                    case XmlNodeType.Element:
                        {
                            string nodeName = this._parser.LocalName;
                            ElementNameTable elementName;
                            if (Enum.TryParse(nodeName, out elementName))
                            {
                                switch (elementName)
                                {
                                    case ElementNameTable.ID:
                                        id = this._parser.ReadElementContentAsString();
                                        break;
                                    case ElementNameTable.Test:
                                        test = this._parser.ReadContentAsBoolean();
                                        break;
                                    case ElementNameTable.Prepared:
                                        prepared = this._parser.ReadContentAsDateTime();
                                        break;
                                    case ElementNameTable.Sender:
                                        sender = ProcessParty(elementName);
                                        break;
                                    case ElementNameTable.Receiver:
                                        receiver.Add(ProcessParty(elementName));
                                        break;
                                    case ElementNameTable.Name:
                                        AddItemToLang(name);
                                        break;
                                    case ElementNameTable.Structure:
                                        structure.Add(ProcessStructure());
                                        break;
                                    case ElementNameTable.DataProvider:
                                        dataProviderReference = ParseStructureReference(elementName, SdmxStructureEnumType.DataProvider);
                                        break;
                                    case ElementNameTable.DataSetAction:
                                        datasetAction = DatasetAction.GetAction(this._parser.ReadElementContentAsString());
                                        break;
                                    case ElementNameTable.DataSetID:
                                        datasetId = this._parser.ReadElementContentAsString();
                                        break;
                                    case ElementNameTable.Extracted:
                                        extracted = this._parser.ReadContentAsDateTime();
                                        break;
                                    case ElementNameTable.ReportingBegin:
                                        reportingBegin = this._parser.ReadContentAsDateTime();
                                        break;
                                    case ElementNameTable.ReportingEnd:
                                        reportingEnd = this._parser.ReadContentAsDateTime();
                                        break;
                                    case ElementNameTable.EmbargoDate:
                                        embargoDate = this._parser.ReadContentAsDateTime();
                                        break;
                                    case ElementNameTable.Source:
                                        AddItemToLang(source);
                                        break;
                                    case ElementNameTable.KeyFamilyAgency:
                                        dsdAgency = this._parser.ReadElementContentAsString();
                                        break;
                                    case ElementNameTable.KeyFamilyRef:
                                        dsdId = this._parser.ReadElementContentAsString();
                                        break;
                                }
                            }
                            
                        }
                        break;
                        case XmlNodeType.EndElement:
                        {
                            string nodeName = this._parser.LocalName;
                            if (ElementNameTable.Header.Is(nodeName))
                            {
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

            throw new ArgumentException("DataSet does not contain a Header");
        }

        /// <summary>
        /// Processes the structure at current position.
        /// </summary>
        /// <returns>
        /// The <see cref="IDatasetStructureReference"/>.
        /// </returns>
        private IDatasetStructureReference ProcessStructure()
        {
            string id = this._parser.GetAttribute(AttributeNameTable.structureID);
            string serviceUrl = this._parser.GetAttribute(AttributeNameTable.serviceURL);
            string structureUrl = this._parser.GetAttribute(AttributeNameTable.structureURL);
            string dimensionAtObservation = this._parser.GetAttribute(AttributeNameTable.dimensionAtObservation);

            IStructureReference structureReference = null;

            while (this._parser.Read())
            {
                switch (this._parser.NodeType)
                {
                    case XmlNodeType.Element:
                        ElementNameTable elementName;
                        if (Enum.TryParse(this._parser.LocalName, out elementName))
                        {
                            
                        }
                        break;
                    case XmlNodeType.EndElement:
                        break;
                        
                }
            }
        }

        /// <summary>
        /// Adds the text type at current position to <paramref name="texts"/>
        /// </summary>
        /// <param name="texts">The localized text collection.</param>
        private void AddItemToLang(ICollection<ITextTypeWrapper> texts)
        {
            string lang = this._parser.XmlLang;
            string value = this._parser.ReadElementContentAsString();
            texts.Add(new TextTypeWrapperImpl(lang, value, null));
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
            string id = this._parser.GetAttribute(AttributeNameTable.id);
            string timeZone = null;
            var nameMap = new List<ITextTypeWrapper>();
            var contacts = new List<IContact>();

            while (this._parser.Read())
            {
                switch (this._parser.NodeType)
                {
                    case XmlNodeType.Element:
                        {
                            ElementNameTable elementName;
                            if (Enum.TryParse(this._parser.LocalName, out elementName))
                            {
                                switch (elementName)
                                {
                                    case ElementNameTable.Name:
                                        this.AddItemToLang(nameMap);
                                        break;

                                        // NOTE .NET uses the correct "Timezone" name. In Java it uses the incorrect "TimeZone" which does not exist! PLEASE double check with SDMX v2.1 SDMXMessage.xsd before changing.
                                    case ElementNameTable.Timezone:
                                        timeZone = this._parser.ReadElementContentAsString();
                                        break;
                                    case ElementNameTable.Contact:
                                        contacts.Add(ProcessContact());
                                        break;
                                }
                            }
                        }
                        break;
                    case XmlNodeType.EndElement:
                        if (rootElementName.Is(this._parser.LocalName))
                        {
                            return new PartyCore(nameMap, id, contacts, timeZone);
                        }

                        break;
                }
            }

            // TODO : Possible bug in Java version 1.1.4. The code should never end up here.
            // return new PartyCore(nameMap, id, contacts, timeZone);
            throw new InvalidOperationException(string.Format(CultureInfo.InvariantCulture, "Could not find end element {0}", rootElementName));
        }

        /// <summary>
        /// Closes the streams.
        /// </summary>
        private void CloseStreams()
        {
            if (this._parser != null)
            {
                _parser.Close();
            }

            if (this._parseInputStream != null)
            {
                _parseInputStream.Close();
            }

            if (this._runAheadParser != null)
            {
                _runAheadParser.Close();
            }

            if (this._runAheadParserInputStream != null)
            {
                this._runAheadParserInputStream.Close();
            }
        }
    }
}