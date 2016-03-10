// -----------------------------------------------------------------------
// <copyright file="IDataQueryBuilder.cs" company="EUROSTAT">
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
namespace Org.Sdmxsource.Sdmx.Structureparser.Builder.Query
{
    using System.Collections.Generic;

    using Org.Sdmx.Resources.SdmxMl.Schemas.V10.query;
    using Org.Sdmx.Resources.SdmxMl.Schemas.V21.Query;
    using Org.Sdmxsource.Sdmx.Api.Manager.Retrieval;
    using Org.Sdmxsource.Sdmx.Api.Model.Data.Query;
    using Org.Sdmxsource.Sdmx.Api.Model.Data.Query.Complex;

    using DataWhereType = Org.Sdmx.Resources.SdmxMl.Schemas.V20.query.DataWhereType;

    /// <summary>
    ///     The DataQueryBuilder interface.
    /// </summary>
    public interface IDataQueryBuilder
    {
        /**
         * Builds a data query from a dataQueryType
         * @param dataQueryType - the XMLBean to build the domain object (DataQuery) from
         * @param structureRetrievalManager optional, if supplied the retrieval manager to use to retrieve the DSD, which is stored on the query,
         * if not supplied then the DSD will not be stored on the query
         * @return
         */
        IList<IComplexDataQuery> BuildComplexDataQuery(
            DataQueryType dataQueryType, 
            ISdmxObjectRetrievalManager beanRetrievalManager);

        /// <summary>
        ///     Builds a data query from a <c>dataWhereType</c>
        /// </summary>
        /// <param name="queryType">
        ///     - the IXML to build the domain object (DataQuery) from
        /// </param>
        /// <param name="structureRetrievalManager">
        ///     optional, if supplied the retrieval manager to use to retrieve the Dataflow and Provider defined by the
        ///     <paramref name="queryType" />
        /// </param>
        /// <returns>
        ///     a data query from a <c>dataWhereType</c>
        /// </returns>
        IList<IDataQuery> BuildDataQuery(QueryType queryType, ISdmxObjectRetrievalManager structureRetrievalManager);

        /// <summary>
        ///     Builds a data query from a <c>dataWhereType</c>
        /// </summary>
        /// <param name="queryType">
        ///     - the IXML to build the domain object (DataQuery) from
        /// </param>
        /// <param name="structureRetrievalManager">
        ///     optional, if supplied the retrieval manager to use to retrieve the Dataflow and Provider defined by the
        ///     <paramref name="queryType" />
        /// </param>
        /// <returns>
        ///     a data query from a <c>dataWhereType</c>
        /// </returns>
        IList<IDataQuery> BuildDataQuery(
            Org.Sdmx.Resources.SdmxMl.Schemas.V20.query.QueryType queryType, 
            ISdmxObjectRetrievalManager structureRetrievalManager);

        /// <summary>
        ///     Builds a data query from a <c>dataWhereType</c>
        /// </summary>
        /// <param name="dataWhereType">
        ///     - the IXML to build the domain object (DataQuery) from
        /// </param>
        /// <param name="structureRetrievalManager">
        ///     optional, if supplied the retrieval manager to use to retrieve the Dataflow and Provider defined by the
        ///     <paramref name="dataWhereType" />
        /// </param>
        /// <returns>
        ///     a data query from a <c>dataWhereType</c>
        /// </returns>
        IDataQuery BuildDataQuery(DataWhereType dataWhereType, ISdmxObjectRetrievalManager structureRetrievalManager);

        /// <summary>
        ///     Builds  a data query from a <c>dataWhereType</c>
        /// </summary>
        /// <param name="dataWhereType">
        ///     - the IXML to build the domain object (DataQuery) from
        /// </param>
        /// <param name="structureRetrievalManager">
        ///     optional, if supplied the retrieval manager to use to retrieve the Dataflow and Provider defined by the
        ///     <paramref name="dataWhereType" />
        /// </param>
        /// <returns>
        ///     a data query from a <c>dataWhereType</c>
        /// </returns>
        IDataQuery BuildDataQuery(
            Org.Sdmx.Resources.SdmxMl.Schemas.V10.query.DataWhereType dataWhereType, 
            ISdmxObjectRetrievalManager structureRetrievalManager);
    }
}