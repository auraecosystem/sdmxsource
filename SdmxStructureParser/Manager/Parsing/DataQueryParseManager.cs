// --------------------------------------------------------------------------------------------------------------------
// <copyright file="DataQueryParseManager.cs" company="EUROSTAT">
//   TODO
// </copyright>
// <summary>
//   The data query parse manager implementation
// </summary>
// --------------------------------------------------------------------------------------------------------------------
namespace Org.Sdmxsource.Sdmx.Structureparser.Manager.Parsing
{
    using System;
    using System.Collections.Generic;
    using System.Text.RegularExpressions;

    using log4net;

    using Org.Sdmx.Resources.SdmxMl.Schemas.V10;
    using Org.Sdmx.Resources.SdmxMl.Schemas.V10.message;
    using Org.Sdmxsource.Sdmx.Api.Constants;
    using Org.Sdmxsource.Sdmx.Api.Exception;
    using Org.Sdmxsource.Sdmx.Api.Manager.Retrieval;
    using Org.Sdmxsource.Sdmx.Api.Model.Data.Query;
    using Org.Sdmxsource.Sdmx.Api.Util;
    using Org.Sdmxsource.Sdmx.SdmxObjects.Model.Data.Query;
    using Org.Sdmxsource.Sdmx.SdmxObjects.Model.Objects.Reference;
    using Org.Sdmxsource.Sdmx.Structureparser.Builder.Query;
    using Org.Sdmxsource.Util.Io;
    using Org.Sdmxsource.Util.Log;

    using QueryMessageType = Org.Sdmx.Resources.SdmxMl.Schemas.V10.message.QueryMessageType;

    /// <summary>
    ///     The data query parse manager implementation
    /// </summary>
    public class DataQueryParseManager : BaseParsingManager, IDataQueryParseManager
    {
        #region Fields

        /// <summary>
        ///     The _log.
        /// </summary>
        private readonly ILog _log = LogManager.GetLogger(typeof(DataQueryParseManager));

        /// <summary>
        ///     Data query builder
        /// </summary>
        private IDataQueryBuilder _dataQueryBuilder = new DataQueryBuilder();

        #endregion

        #region Constructors and Destructors

        /// <summary>
        /// Initializes a new instance of the <see cref="DataQueryParseManager"/> class.
        /// </summary>
        /// <param name="sdmxSchema">
        /// The sdmx schema.
        /// </param>
        public DataQueryParseManager(SdmxSchemaEnumType sdmxSchema)
            : base(sdmxSchema)
        {
        }

        /// <summary>
        /// Gets or sets the Data query builder. Null values are ignored.
        /// </summary>
        public IDataQueryBuilder DataQueryBuilder
        {
            get
            {
                return this._dataQueryBuilder;
            }

            set
            {
                if (value != null)
                {
                    this._dataQueryBuilder = value;
                }
            }
        }

        #endregion

        #region Public Methods and Operators

        /// <summary>
        /// Builds a <see cref="IDataQuery"/> list from a message that contains one or more data queries
        /// </summary>
        /// <param name="dataQueryLocation">
        /// The data location
        /// </param>
        /// <param name="beanRetrievalManager">
        /// optional, if given will retrieve the key family bean the query is for
        /// </param>
        /// <returns>
        /// a <see cref="IDataQuery"/> list
        /// </returns>
        public IList<IDataQuery> BuildDataQuery(
            IReadableDataLocation dataQueryLocation, ISdmxObjectRetrievalManager beanRetrievalManager)
        {
            this._log.Debug("DataParseManagerImpl.buildDataQuery");
            using (ISdmxXmlStream xmlStream = new SdmxXmlStream(dataQueryLocation))
            {
                LoggingUtil.Debug(this._log, "Schema Version Determined to be : " + xmlStream.SdmxVersion);
                return this.BuildDataQuery(xmlStream, beanRetrievalManager);
            }
        }

        /// <summary>
        /// Builds a <see cref="IDataQuery"/> list from a message that contains one or more data queries
        /// </summary>
        /// <param name="dataQueryLocation">
        /// The data location
        /// </param>
        /// <param name="beanRetrievalManager">
        /// optional, if given will retrieve the key family bean the query is for
        /// </param>
        /// <returns>
        /// a <see cref="IDataQuery"/> list
        /// </returns>
        public IList<IDataQuery> BuildDataQuery(
            ISdmxXmlStream dataQueryLocation, ISdmxObjectRetrievalManager beanRetrievalManager)
        {
            if (!dataQueryLocation.HasReader)
            {
                throw new ArgumentException("ISdmxXmlStream doesnt have a Reader", "dataQueryLocation");
            }

            this._log.Debug("DataParseManagerImpl.buildDataQuery");

            switch (dataQueryLocation.SdmxVersion)
            {
                case SdmxSchemaEnumType.VersionOne:
                    QueryMessage queryV1 = MessageFactory.Load<QueryMessage, QueryMessageType>(dataQueryLocation.Reader);
                    return this._dataQueryBuilder.BuildDataQuery(queryV1.Query, beanRetrievalManager);
                case SdmxSchemaEnumType.VersionTwo:
                    Org.Sdmx.Resources.SdmxMl.Schemas.V20.message.QueryMessage queryV2 =
                        Org.Sdmx.Resources.SdmxMl.Schemas.V20.message.QueryMessage.Load(dataQueryLocation.Reader);
                    return this._dataQueryBuilder.BuildDataQuery(queryV2.Query, beanRetrievalManager);
                default:
                    throw new UnsupportedException(
                        ExceptionCode.Unsupported, "buildDataQuery in version " + dataQueryLocation.SdmxVersion);
            }
        }


        /// <summary>
        /// Parse the specified <paramref name="query"/>.
        /// </summary>
        /// <param name="query">
        /// The REST data query.
        /// </param>
        /// <param name="beanRetrievalManager">
        /// The <c>SDMX</c> object retrieval manager.
        /// </param>
        /// <returns>
        /// The <see cref="IDataQuery"/> from <paramref name="query"/>.
        /// </returns>
        public virtual IDataQuery ParseRestQuery(string query, ISdmxObjectRetrievalManager beanRetrievalManager)
        {
            // NOTE fixed MT bug Data -> data
            if (!query.StartsWith("data/"))
            {
                throw new ValidationException("Expecting REST Query for Data to start with 'Data/'");
            }

            string[] split = Regex.Split(query, "\\?");

            string queryPrefix = split[0];

            IDictionary<string, string> queryParameters = new Dictionary<string, string>(StringComparer.Ordinal);
            if (split.Length > 1)
            {
                string[] queryPostFix = Regex.Split(split[1], "=");
                if (queryPostFix.Length % 2 != 0)
                {
                    throw new ValidationException("Missing equals '=' in query parameters '" + split[1] + "'");
                }

                for (int i = 0; i < queryPostFix.Length; i = i + 2)
                {
                    queryParameters.Add(queryPostFix[i], queryPostFix[i + 1]);
                }
            }

            var dataQuery = new RESTDataQueryCore(queryPrefix.Split('/'), queryParameters);
           // return this._dataQueryBuilder.BuildDataQuery(dataQuery, beanRetrievalManager);
            return new DataQueryImpl(dataQuery, beanRetrievalManager);
        }

        #endregion
    }
}