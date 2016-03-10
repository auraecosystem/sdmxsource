// -----------------------------------------------------------------------
// <copyright file="RestDataQueryManager.cs" company="EUROSTAT">
//   Date Created : 2016-03-10
//   Copyright (c) 2009, 2016 by the European Commission, represented by Eurostat.   All rights reserved.
// Licensed under the EUPL, Version 1.1 or – as soon they
// will be approved by the European Commission - subsequent
// versions of the EUPL (the "Licence");
// You may not use this work except in compliance with the
// Licence.
// You may obtain a copy of the Licence at:
// https://joinup.ec.europa.eu/software/page/eupl 
// Unless required by applicable law or agreed to in
// writing, software distributed under the Licence is
// distributed on an "AS IS" basis,
// WITHOUT WARRANTIES OR CONDITIONS OF ANY KIND, either
// express or implied.
// See the Licence for the specific language governing
// permissions and limitations under the Licence.
// </copyright>
// -----------------------------------------------------------------------
namespace Org.Sdmxsource.Sdmx.DataParser.Rest
{
    using System.IO;

    using Org.Sdmxsource.Sdmx.Api.Engine;
    using Org.Sdmxsource.Sdmx.Api.Manager.Retrieval;
    using Org.Sdmxsource.Sdmx.Api.Manager.Retrieval.Data;
    using Org.Sdmxsource.Sdmx.Api.Manager.Retrieval.Rest;
    using Org.Sdmxsource.Sdmx.Api.Model.Data;
    using Org.Sdmxsource.Sdmx.Api.Model.Data.Query;
    using Org.Sdmxsource.Sdmx.Api.Model.Query;
    using Org.Sdmxsource.Sdmx.DataParser.Manager;
    using Org.Sdmxsource.Sdmx.SdmxObjects.Model.Data.Query;

    /// <summary>
    ///     This class obtains a DataWriterEngine for a DataFormat, builds a DataQuery from a RESTDataQuery
    ///     and passes this information on to a SdmxDataRetrievalWithWriter to fulfill the query
    /// </summary>
    public class RestDataQueryManager : IRestDataQueryManager
    {
        /// <summary>
        ///     The _data retrieval with writer
        /// </summary>
        private readonly ISdmxDataRetrievalWithWriter _dataRetrievalWithWriter;

        /// <summary>
        ///     The _data writer manager
        /// </summary>
        private readonly IDataWriterManager _dataWriterManager;

        /// <summary>
        ///     The _object retrieval manager
        /// </summary>
        private readonly ISdmxObjectRetrievalManager _objectRetrievalManager;

        /// <summary>
        ///     Initializes a new instance of the <see cref="RestDataQueryManager" /> class.
        /// </summary>
        /// <param name="dataRetrievalWithWriter">The data retrieval with writer.</param>
        /// <param name="dataWriterManager">The data writer manager.</param>
        /// <param name="objectRetrievalManager">The object retrieval manager.</param>
        public RestDataQueryManager(
            ISdmxDataRetrievalWithWriter dataRetrievalWithWriter, 
            IDataWriterManager dataWriterManager, 
            ISdmxObjectRetrievalManager objectRetrievalManager)
        {
            this._dataRetrievalWithWriter = dataRetrievalWithWriter;
            this._dataWriterManager = dataWriterManager;
            this._objectRetrievalManager = objectRetrievalManager;
        }

        /// <summary>
        ///     Execute the rest query, write the response out to the output stream based on the data format
        /// </summary>
        /// <param name="dataQuery">
        ///     The data query
        /// </param>
        /// <param name="dataFormat">
        ///     The data format
        /// </param>
        /// <param name="outPutStream">
        ///     The output stream
        /// </param>
        public void ExecuteQuery(IRestDataQuery dataQuery, IDataFormat dataFormat, Stream outPutStream)
        {
            IDataQuery query = new DataQueryImpl(dataQuery, this._objectRetrievalManager);
            using (
                IDataWriterEngine dataWriterEngine = this._dataWriterManager.GetDataWriterEngine(
                    dataFormat, 
                    outPutStream))
            {
                this._dataRetrievalWithWriter.GetData(query, dataWriterEngine);
            }
        }
    }
}