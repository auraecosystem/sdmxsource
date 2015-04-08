// --------------------------------------------------------------------------------------------------------------------
// <copyright file="DataQueryManagerImpl.cs" company="Eurostat">
//   Date Created : 2013-04-19
//   //   Copyright (c) 2013 by the European   Commission, represented by Eurostat.   All rights reserved.
//   //   Licensed under the European Union Public License (EUPL) version 1.1. 
//   //   If you do not accept this license, you are not allowed to make any use of this file.
// </copyright>
// <summary>
//   Description of DataQueryManagerImpl.
// </summary>
// --------------------------------------------------------------------------------------------------------------------
namespace SdmxWebService
{
    using System.IO;
    using System.Web;


    using Org.Sdmxsource.Sdmx.Api.Engine;
    using Org.Sdmxsource.Sdmx.Api.Manager.Parse;
    using Org.Sdmxsource.Sdmx.Api.Manager.Retrieval;
    using Org.Sdmxsource.Sdmx.Api.Manager.Retrieval.Data;
    using Org.Sdmxsource.Sdmx.Api.Manager.Retrieval.Rest;
    using Org.Sdmxsource.Sdmx.Api.Model.Data;
    using Org.Sdmxsource.Sdmx.Api.Model.Data.Query;
    using Org.Sdmxsource.Sdmx.Api.Model.Query;
    using Org.Sdmxsource.Sdmx.Api.Util;
    using Org.Sdmxsource.Sdmx.DataParser.Manager;
    using Org.Sdmxsource.Sdmx.SdmxObjects.Model.Data.Query;
    using Org.Sdmxsource.Sdmx.Structureparser.Manager.Parsing;
    using Org.Sdmxsource.Sdmx.StructureRetrieval.Manager;
    using Org.Sdmxsource.Util.Io;

    /// <summary>
    ///   An example implementation of <see cref="IRestDataQueryManager"/>
    /// </summary>
    public class DataQueryManagerImpl : IRestDataQueryManager
    {
        #region Fields

        /// <summary>
        ///     The data retriever
        /// </summary>
        private readonly ISdmxDataRetrievalWithWriter _dataRetriever;

        /// <summary>
        ///     The _data writer manager
        /// </summary>
        private readonly IDataWriterManager _dataWriterManager;

        /// <summary>
        ///     The retrieval manager
        /// </summary>
        private readonly ISdmxObjectRetrievalManager _retManager;

        #endregion

        #region Constructors and Destructors

        /// <summary>
        /// Initializes a new instance of the <see cref="DataQueryManagerImpl"/> class.
        /// </summary>
        /// <param name="dataWriterManager">
        /// The data writer manager.
        /// </param>
        public DataQueryManagerImpl(IDataWriterManager dataWriterManager)
        {
            IStructureParsingManager structureParsingManager = new StructureParsingManager();
            this._dataWriterManager = dataWriterManager;

            // structures required from the data request query parsing response writing
            IReadableDataLocation rdl = new FileReadableDataLocation(HttpContext.Current.Server.MapPath("~/App_Data/structures.xml"));
            this._retManager = new InMemoryRetrievalManager(rdl, structureParsingManager, null);
            this._dataRetriever = new SampleDataRetrieval();
        }

        #endregion

        #region Public Methods and Operators

        /// <summary>
        /// Execute the rest query, write the response out to the output stream based on the data format
        /// </summary>
        /// <param name="query">
        /// The data query
        /// </param>
        /// <param name="dataFormat">
        /// The data format
        /// </param>
        /// <param name="outPutStream">
        /// The output stream
        /// </param>
        public void ExecuteQuery(IRestDataQuery query, IDataFormat dataFormat, Stream outPutStream)
        {
            // Build a data query by parsing Rest query and using structural metadata.
            IDataQuery dataQuery = new DataQueryImpl(query, this._retManager);

            // create data writer engine given the request data format
            IDataWriterEngine dataWriter = this._dataWriterManager.GetDataWriterEngine(dataFormat, outPutStream);

            // get data from Data repository given the query and using the data writer engine.
            this._dataRetriever.GetData(dataQuery, dataWriter);
            outPutStream.Flush();
        }

        #endregion
    }
}