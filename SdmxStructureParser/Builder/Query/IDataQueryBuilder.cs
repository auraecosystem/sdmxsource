// --------------------------------------------------------------------------------------------------------------------
// <copyright file="IDataQueryBuilder.cs" company="EUROSTAT">
//   TODO
// </copyright>
// <summary>
//   The DataQueryBuilder interface.
// </summary>
// --------------------------------------------------------------------------------------------------------------------
namespace Org.Sdmxsource.Sdmx.Structureparser.Builder.Query
{
    using System.Collections.Generic;

    using Org.Sdmx.Resources.SdmxMl.Schemas.V10.query;
    using Org.Sdmxsource.Sdmx.Api.Manager.Retrieval;
    using Org.Sdmxsource.Sdmx.Api.Model.Data.Query;
    using Org.Sdmxsource.Sdmx.SdmxObjects.Model.Objects.Reference;

    using DataWhereType = Org.Sdmx.Resources.SdmxMl.Schemas.V20.query.DataWhereType;

    /// <summary>
    ///     The DataQueryBuilder interface.
    /// </summary>
    public interface IDataQueryBuilder
    {
        #region Public Methods and Operators

        /// <summary>
        /// Builds a data query from a REST GET
        /// </summary>
        /// <param name="dataQueryCore">
        /// The REST data query
        /// </param>
        /// <param name="retrievalManager">
        /// optional, if supplied the retrieval manager to use to retrieve the Dataflow and Provider defined by the REST String
        /// </param>
        /// <returns>
        /// a data query from a REST GET
        /// </returns>
        IDataQuery BuildDataQuery(RESTDataQueryCore dataQueryCore, ISdmxObjectRetrievalManager retrievalManager);

        /// <summary>
        /// Builds a data query from a <c>dataWhereType</c>
        /// </summary>
        /// <param name="queryType">
        /// - the IXML to build the domain object (DataQuery) from
        /// </param>
        /// <param name="structureRetrievalManager">
        /// optional, if supplied the retrieval manager to use to retrieve the Dataflow and Provider defined by the
        ///     <paramref name="queryType"/>
        /// </param>
        /// <returns>
        /// a data query from a <c>dataWhereType</c>
        /// </returns>
        IList<IDataQuery> BuildDataQuery(QueryType queryType, ISdmxObjectRetrievalManager structureRetrievalManager);

        /// <summary>
        /// Builds a data query from a <c>dataWhereType</c>
        /// </summary>
        /// <param name="queryType">
        /// - the IXML to build the domain object (DataQuery) from
        /// </param>
        /// <param name="structureRetrievalManager">
        /// optional, if supplied the retrieval manager to use to retrieve the Dataflow and Provider defined by the
        ///     <paramref name="queryType"/>
        /// </param>
        /// <returns>
        /// a data query from a <c>dataWhereType</c>
        /// </returns>
        IList<IDataQuery> BuildDataQuery(
            Org.Sdmx.Resources.SdmxMl.Schemas.V20.query.QueryType queryType, 
            ISdmxObjectRetrievalManager structureRetrievalManager);

        /// <summary>
        /// Builds a data query from a <c>dataWhereType</c>
        /// </summary>
        /// <param name="dataWhereType">
        /// - the IXML to build the domain object (DataQuery) from
        /// </param>
        /// <param name="structureRetrievalManager">
        /// optional, if supplied the retrieval manager to use to retrieve the Dataflow and Provider defined by the
        ///     <paramref name="dataWhereType"/>
        /// </param>
        /// <returns>
        /// a data query from a <c>dataWhereType</c>
        /// </returns>
        IDataQuery BuildDataQuery(DataWhereType dataWhereType, ISdmxObjectRetrievalManager structureRetrievalManager);

        /// <summary>
        /// Builds  a data query from a <c>dataWhereType</c>
        /// </summary>
        /// <param name="dataWhereType">
        /// - the IXML to build the domain object (DataQuery) from
        /// </param>
        /// <param name="structureRetrievalManager">
        /// optional, if supplied the retrieval manager to use to retrieve the Dataflow and Provider defined by the
        ///     <paramref name="dataWhereType"/>
        /// </param>
        /// <returns>
        /// a data query from a <c>dataWhereType</c>
        /// </returns>
        IDataQuery BuildDataQuery(
            Org.Sdmx.Resources.SdmxMl.Schemas.V10.query.DataWhereType dataWhereType, 
            ISdmxObjectRetrievalManager structureRetrievalManager);

        #endregion
    }
}