/*
 * Created by SharpDevelop.
 * User: sli
 * Date: 18/4/2013
 * Time: 6:56 μμ
 * 
 * To change this template use Tools | Options | Coding | Edit Standard Headers.
 */

namespace SdmxWebService
{
    using System;
    using System.Collections.Generic;
    using System.Web;

    using Org.Sdmxsource.Sdmx.Api.Constants;
    using Org.Sdmxsource.Sdmx.Api.Factory;
    using Org.Sdmxsource.Sdmx.Api.Manager.Retrieval.Rest;
    using Org.Sdmxsource.Sdmx.Api.Model.Data;
    using Org.Sdmxsource.Sdmx.Api.Model.Query;
    using Org.Sdmxsource.Sdmx.DataParser.Factory;
    using Org.Sdmxsource.Sdmx.DataParser.Manager;
    using Org.Sdmxsource.Sdmx.SdmxObjects.Model.Data;
    using Org.Sdmxsource.Sdmx.SdmxObjects.Model.Objects.Reference;

    using DataType = Org.Sdmxsource.Sdmx.Api.Constants.DataType;

    public class RestService : IHttpHandler {
        private readonly IDataWriterManager _dataWriterManager;
        /// <summary>
        /// The map that contains the known HTTP Accept header values and the corresponding <see cref="IDataFormat"/>
        /// </summary>
        private readonly IDictionary<string, IDataFormat>  _acceptTodataFormats;

        // data formats
        private readonly SdmxDataFormatCore _genericV21Format = new SdmxDataFormatCore(DataType.GetFromEnum(DataEnumType.Generic21));
        private readonly SdmxDataFormatCore _structureSpecificFormat =  new SdmxDataFormatCore(DataType.GetFromEnum(DataEnumType.Compact21));

        public RestService() {
            // 1. Change the IDataWriterFactory to add new formats.
            // e.g. IDataWriterFactory dataWriterFactory = new NewDataWriterFactory(new DataWriterFactory());
            IDataWriterFactory dataWriterFactory = new DataWriterFactory();
            this._dataWriterManager = new DataWriterManager(dataWriterFactory);

            // a map between the HTTP Accept header value and the IDataFormat
            this._acceptTodataFormats = new Dictionary<string, IDataFormat>(StringComparer.Ordinal) {
                                                { "application/vnd.sdmx.genericdata+xml", this._genericV21Format },
                                                { "application/xml", this._genericV21Format },
                                                { "application/vnd.sdmx.structurespecificdata+xml", this._structureSpecificFormat },
                                                /* 2. add new formats here */ };
        }

        public void ProcessRequest(HttpContext context) {
            HttpRequest request = context.Request;
            HttpResponse response = context.Response;

            string absUrl = request.Url.PathAndQuery;

            if (absUrl.StartsWith("/RestService.ashx/data")) {
                string restUrl = absUrl.Substring(absUrl.IndexOf("/data", StringComparison.Ordinal));

                IRestDataQuery query = new RESTDataQueryCore(restUrl);

                // get the first known Accept Header value and IDataFormat from the request
                KeyValuePair<string, IDataFormat> dataFormat = GetDataFormat(request);

                // for simplicity use the first known accept header
                response.ContentType = dataFormat.Key;

                IRestDataQueryManager queryManager = new DataQueryManagerImpl(this._dataWriterManager);
                queryManager.ExecuteQuery(query, dataFormat.Value, response.OutputStream);
                
            } else {
                response.StatusCode = 501; // not implemented
            }
            response.End();
        }

        public bool IsReusable { get { return true; } }

        private KeyValuePair<string, IDataFormat> GetDataFormat(HttpRequest request) {
            string [] accept = request.AcceptTypes;
            if (accept != null) {
                for (int i = 0; i < accept.Length; i++) {
                    var acceptHeader = accept [i];
                    IDataFormat format;
                    if (this._acceptTodataFormats.TryGetValue(acceptHeader, out format)) {
                        return new KeyValuePair<string, IDataFormat>(acceptHeader, format);
                    }
                }
            }

            return new KeyValuePair<string, IDataFormat>("application/vnd.sdmx.genericdata+xml", this._genericV21Format);
        }
    }
}