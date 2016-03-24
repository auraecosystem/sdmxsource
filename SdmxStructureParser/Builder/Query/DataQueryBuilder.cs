// -----------------------------------------------------------------------
// <copyright file="DataQueryBuilder.cs" company="EUROSTAT">
//   Date Created : 2016-03-15
//   Copyright (c) 2012, 2016 by the European Union. 
//     All rights reserved. This program and the accompanying materials are made
//    available under the terms of the GNU Lesser General Public License v 3.0
//    which accompanies this distribution, and is available at
//    http://www.gnu.org/licenses/lgpl.html
//     This file is part of SdmxStructureParser.
//     SdmxStructureParser is free software: you can redistribute it and/or modify
//     it under the terms of the GNU Lesser General Public License as published by
//     the Free Software Foundation, either version 3 of the License, or
//     (at your option) any later version.
//     SdmxStructureParser is distributed in the hope that it will be useful,
//     but WITHOUT ANY WARRANTY; without even the implied warranty of
//     MERCHANTABILITY or FITNESS FOR A PARTICULAR PURPOSE.  See the
//     GNU Lesser General Public License for more details.
//     You should have received a copy of the GNU Lesser General Public License
//     along with SdmxStructureParser.  If not, see <http://www.gnu.org/licenses/>.
//     Contributors:
//     Metadata Technology - initial API and implementation
// </copyright>
// -----------------------------------------------------------------------
namespace Org.Sdmxsource.Sdmx.Structureparser.Builder.Query
{
    using System.Collections.Generic;

    using Org.Sdmx.Resources.SdmxMl.Schemas.V10.query;
    using Org.Sdmx.Resources.SdmxMl.Schemas.V21.Query;
    using Org.Sdmxsource.Sdmx.Api.Exception;
    using Org.Sdmxsource.Sdmx.Api.Manager.Retrieval;
    using Org.Sdmxsource.Sdmx.Api.Model.Data.Query;
    using Org.Sdmxsource.Sdmx.Api.Model.Data.Query.Complex;

    /// <summary>
    ///     The data query builder implementation
    /// </summary>
    public class DataQueryBuilder : IDataQueryBuilder
    {
        /// <summary>
        ///     The data query builder v 2.
        /// </summary>
        private readonly DataQueryBuilderV2 _dataQueryBuilderV2 = new DataQueryBuilderV2();

        /// <summary>
        /// The _data query builder V21
        /// </summary>
        private readonly DataQueryBuilderV21 _dataQueryBuilderV21 = new DataQueryBuilderV21();

        /// <summary>
        /// Builds the complex data query.
        /// </summary>
        /// <param name="dataQueryType">Type of the data query.</param>
        /// <param name="structureRetrievalManager">The structure retrieval manager.</param>
        /// <returns>The <see cref="IList{IComplexDataQuery}"/></returns>
        /// <exception cref="SdmxSemmanticException">Throws Validation Exception</exception>
        public virtual IList<IComplexDataQuery> BuildComplexDataQuery(
            DataQueryType dataQueryType, 
            ISdmxObjectRetrievalManager structureRetrievalManager)
        {
            return this._dataQueryBuilderV21.BuildComplexDataQuery(dataQueryType, structureRetrievalManager);
        }

        /// <summary>
        ///     Builds  a data query from a <c>dataWhereType</c>. Not implemented
        /// </summary>
        /// <param name="dataWhereType">
        ///     - the IXML to build the domain object (DataQuery) from
        /// </param>
        /// <param name="structureRetrievalManager">
        ///     optional, if supplied the retrieval manager to use to retrieve the Dataflow and Provider defined by the
        ///     <paramref name="dataWhereType" />
        /// </param>
        /// <exception cref="SdmxNotImplementedException">
        ///     DataQueryBuilder.buildDataQuery (Version 1.0 SDMX)
        /// </exception>
        /// <returns>
        ///     a data query from a <c>dataWhereType</c>
        /// </returns>
        public virtual IDataQuery BuildDataQuery(
            DataWhereType dataWhereType, 
            ISdmxObjectRetrievalManager structureRetrievalManager)
        {
            throw new SdmxNotImplementedException("DataQueryBuilder.buildDataQuery (Version 1.0 SDMX)");

            //// FUNC Support 1.0 data query
            ////throw new UnsupportedException(
            ////    ExceptionCode.Unsupported, "DataQueryBuilder.buildDataQuery (Version 1.0 SDMX)");
        }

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
        /// <exception cref="SdmxNotImplementedException">DataQueryBuilder.buildDataQuery (Version 1.0 SDMX)</exception>
        public virtual IList<IDataQuery> BuildDataQuery(
            QueryType queryType, 
            ISdmxObjectRetrievalManager structureRetrievalManager)
        {
            throw new SdmxNotImplementedException("DataQueryBuilder.buildDataQuery (Version 1.0 SDMX)");

            ////throw new UnsupportedException(
            ////    ExceptionCode.Unsupported, "DataQueryBuilder.buildDataQuery (Version 1.0 SDMX)");
        }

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
        public virtual IDataQuery BuildDataQuery(
            Org.Sdmx.Resources.SdmxMl.Schemas.V20.query.DataWhereType dataWhereType, 
            ISdmxObjectRetrievalManager structureRetrievalManager)
        {
            return this._dataQueryBuilderV2.BuildDataQuery(dataWhereType, structureRetrievalManager);
        }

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
        public virtual IList<IDataQuery> BuildDataQuery(
            Org.Sdmx.Resources.SdmxMl.Schemas.V20.query.QueryType queryType, 
            ISdmxObjectRetrievalManager structureRetrievalManager)
        {
            return this._dataQueryBuilderV2.BuildDataQuery(queryType, structureRetrievalManager);
        }
    }
}