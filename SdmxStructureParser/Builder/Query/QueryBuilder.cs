// --------------------------------------------------------------------------------------------------------------------
// <copyright file="QueryBuilder.cs" company="EUROSTAT">
//   TODO
// </copyright>
// <summary>
//   Builds query structure objects from SDMX query messages, this includes structure queries, registration queries and provision queries
// </summary>
// --------------------------------------------------------------------------------------------------------------------
namespace Org.Sdmxsource.Sdmx.Structureparser.Builder.Query
{
    using System.Collections.Generic;

    using Org.Sdmx.Resources.SdmxMl.Schemas.V10.message;
    using Org.Sdmx.Resources.SdmxMl.Schemas.V20.registry;
    using Org.Sdmxsource.Sdmx.Api.Model.Objects.Reference;

    /// <summary>
    ///     Builds query structure objects from SDMX query messages, this includes structure queries, registration queries and provision queries
    /// </summary>
    public class QueryBuilder : IQueryBuilder
    {
        #region Fields

        /// <summary>
        ///     The query bean builder v 1.
        /// </summary>
        private readonly QueryBuilderV1 _queryBuilderV1 = new QueryBuilderV1();

        /// <summary>
        ///     The query bean builder v 2.
        /// </summary>
        private readonly QueryBuilderV2 _queryBuilderV2 = new QueryBuilderV2();

        /// <summary>
        ///     The query bean builder v 21.
        /// </summary>
        private readonly QueryBuilderV21 _queryBuilderV21 = new QueryBuilderV21();

        #endregion

        /// <summary>
        /// Initializes a new instance of the <see cref="QueryBuilder"/> class.
        /// </summary>
        public QueryBuilder()
        {
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="QueryBuilder"/> class.
        /// </summary>
        /// <param name="queryBuilderV1">
        /// The query builder for SDMX v1.0. Use <c>null</c> to use the default.
        /// </param>
        /// <param name="queryBuilderV2">
        /// The query builder for SDMX v2.0. Use <c>null</c> to use the default.
        /// </param>
        /// <param name="queryBuilderV21">
        /// The query builder for SDMX v2.1. Use <c>null</c> to use the default.
        /// </param>
        public QueryBuilder(QueryBuilderV1 queryBuilderV1, QueryBuilderV2 queryBuilderV2, QueryBuilderV21 queryBuilderV21)
        {
            if (queryBuilderV1 != null)
            {
                this._queryBuilderV1 = queryBuilderV1;
            }

            if (queryBuilderV2 != null)
            {
                this._queryBuilderV2 = queryBuilderV2;
            }

            if (queryBuilderV21 != null)
            {
                this._queryBuilderV21 = queryBuilderV21;
            }
        }

        #region Public Methods and Operators

        /// <summary>
        /// Builds a list of structure references from a version 2.0 registry query structure request message
        /// </summary>
        /// <param name="queryStructureRequests">
        /// The Query Structure Request (SDMX Registry Interface v2.0)
        /// </param>
        /// <returns>
        /// list of structure references
        /// </returns>
        public virtual IList<IStructureReference> Build(QueryStructureRequestType queryStructureRequests)
        {
            return this._queryBuilderV2.Build(queryStructureRequests);
        }

        /// <summary>
        /// Builds a list of provision references from a version 2.0 registry query registration request message
        ///     If only dataProviderRef is supplied then this is used and the flow type is assumed to be a dataflow
        /// </summary>
        /// <param name="queryRegistrationRequestType">
        /// The query Registration Request Type.
        /// </param>
        /// <returns>
        /// provision references
        /// </returns>
        public virtual IStructureReference Build(QueryRegistrationRequestType queryRegistrationRequestType)
        {
            return this._queryBuilderV2.Build(queryRegistrationRequestType);
        }

        /// <summary>
        /// The build.
        /// </summary>
        /// <param name="queryRegistrationRequestType">
        /// The query registration request type.
        /// </param>
        /// <returns>
        /// The <see cref="IStructureReference"/>.
        /// </returns>
        public virtual IStructureReference Build(
            Org.Sdmx.Resources.SdmxMl.Schemas.V21.Registry.QueryRegistrationRequestType queryRegistrationRequestType)
        {
            return this._queryBuilderV21.Build(queryRegistrationRequestType);
        }

        /// <summary>
        /// Builds a list of provision references from a version 2.0 registry query provision request message
        /// </summary>
        /// <param name="queryProvisionRequestType">
        /// The query Provision Request Type.
        /// </param>
        /// <returns>
        /// provision references
        /// </returns>
        public virtual IStructureReference Build(QueryProvisioningRequestType queryProvisionRequestType)
        {
            return this._queryBuilderV2.Build(queryProvisionRequestType);
        }

        /// <summary>
        /// Builds a list of structure references from a version 1.0 query message
        /// </summary>
        /// <param name="queryMessage">
        /// The query message SDMX v1.0
        /// </param>
        /// <returns>
        /// list of structure references
        /// </returns>
        public virtual IList<IStructureReference> Build(QueryMessageType queryMessage)
        {
            return this._queryBuilderV1.Build(queryMessage);
        }

        /// <summary>
        /// Builds a list of structure references from a version 2.0 query message
        /// </summary>
        /// <param name="queryMessage">
        /// The query message SDMX v2.0
        /// </param>
        /// <returns>
        /// list of structure references
        /// </returns>
        public virtual IList<IStructureReference> Build(
            Org.Sdmx.Resources.SdmxMl.Schemas.V20.message.QueryMessageType queryMessage)
        {
            return this._queryBuilderV2.Build(queryMessage);
        }

        #endregion
    }
}