// -----------------------------------------------------------------------
// <copyright file="IDataQueryParseManager.cs" company="EUROSTAT">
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
namespace Org.Sdmxsource.Sdmx.Structureparser.Manager.Parsing
{
    using System.Collections.Generic;

    using Org.Sdmxsource.Sdmx.Api.Manager.Retrieval;
    using Org.Sdmxsource.Sdmx.Api.Model.Data.Query;
    using Org.Sdmxsource.Sdmx.Api.Model.Data.Query.Complex;
    using Org.Sdmxsource.Sdmx.Api.Util;

    /// <summary>
    ///     The DataQueryParseManager interface.
    /// </summary>
    /// <example>
    ///     A sample implementation in C# of <see cref="IDataQueryParseManager" />
    ///     <code source="..\ReUsingExamples\DataQuery\ReUsingDataQueryParsingManager.cs" lang="cs" />
    /// </example>
    public interface IDataQueryParseManager
    {
        /**
	     * Builds Complex Data Queries for 2.1 data query messages
	     * @param dataLocation
	     * @param beanRetrievalManager, if given will retrieve the data structure bean the query is for
	     * @return
	     */
        IList<IComplexDataQuery> BuildComplexDataQuery(
            IReadableDataLocation dataLocation, 
            ISdmxObjectRetrievalManager beanRetrievalManager);

        /// <summary>
        ///     Builds a <see cref="IDataQuery" /> list from a message that contains one or more data queries
        /// </summary>
        /// <param name="dataLocation">
        ///     The data location
        /// </param>
        /// <param name="beanRetrievalManager">
        ///     optional, if given will retrieve the key family bean the query is for
        /// </param>
        /// <returns>
        ///     a <see cref="IDataQuery" /> list
        /// </returns>
        IList<IDataQuery> BuildDataQuery(
            IReadableDataLocation dataLocation, 
            ISdmxObjectRetrievalManager beanRetrievalManager);

        /// <summary>
        ///     Parse the specified <paramref name="query" />.
        /// </summary>
        /// <param name="query">
        ///     The REST data query.
        /// </param>
        /// <param name="beanRetrievalManager">
        ///     The <c>SDMX</c> object retrieval manager.
        /// </param>
        /// <returns>
        ///     The <see cref="IDataQuery" /> from <paramref name="query" />.
        /// </returns>
        IDataQuery ParseRestQuery(string query, ISdmxObjectRetrievalManager beanRetrievalManager);
    }
}