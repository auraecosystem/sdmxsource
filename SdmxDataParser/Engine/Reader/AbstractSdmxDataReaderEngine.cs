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
    using System.Collections.Generic;
    using System.IO;
    using System.Xml;

    using log4net;

    using Org.Sdmxsource.Sdmx.Api.Constants;
    using Org.Sdmxsource.Sdmx.Api.Manager.Retrieval;
    using Org.Sdmxsource.Sdmx.Api.Model.Data;
    using Org.Sdmxsource.Sdmx.Api.Model.Header;
    using Org.Sdmxsource.Sdmx.Api.Model.Objects.DataStructure;
    using Org.Sdmxsource.Sdmx.Api.Util;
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

        private IDictionary<string, string>  conceptToComponentId = new Dictionary<string, string>(StringComparer.Ordinal);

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
                conceptToComponentId[component.ConceptRef.FullId] = component.Id;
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
                this._parser = XmlReader.Create(this._parseInputStream);
                this._runAheadParserInputStream = this.DataLocation.InputStream;
                this._runAheadParser = XmlReader.Create(this._runAheadParserInputStream);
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
            throw new NotImplementedException();
        }
    }
}