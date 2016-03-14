// -----------------------------------------------------------------------
// <copyright file="DataQueryBuilderManager.cs" company="EUROSTAT">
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
namespace Org.Sdmxsource.Sdmx.SdmxQueryBuilder.Manager
{
    #region Using Directives

    using Org.Sdmxsource.Sdmx.Api.Factory;
    using Org.Sdmxsource.Sdmx.Api.Manager.Query;
    using Org.Sdmxsource.Sdmx.Api.Model.Data.Query;
    using Org.Sdmxsource.Sdmx.Api.Model.Format;
    using Org.Sdmxsource.Sdmx.SdmxQueryBuilder.Factory;
    using Org.Sdmxsource.Util;

    #endregion

    /// <summary>
    /// DataQueryBuilderManager class
    /// </summary>
    public class DataQueryBuilderManager : IDataQueryBuilderManager
    {
        /// <summary>
        /// The _data data query factory
        /// </summary>
        private readonly IDataQueryFactory[] _dataDataQueryFactory;

        /// <summary>
        /// Initializes a new instance of the <see cref="DataQueryBuilderManager"/> class.
        /// </summary>
        /// <param name="dataQueryFactory">The data query factory</param>
        public DataQueryBuilderManager(params IDataQueryFactory[] dataQueryFactory)
        {
            this._dataDataQueryFactory = ObjectUtil.ValidArray(dataQueryFactory)
                                             ? dataQueryFactory
                                             : new IDataQueryFactory[] { new DataQueryFactory() };
        }

        /// <summary>
        ///     Builds a data query in the requested format
        /// </summary>
        /// <typeparam name="T">
        ///     Generic type parameter.
        /// </typeparam>
        /// <param name="dataQuery">
        ///     The query to build a representation of
        /// </param>
        /// <param name="dataQueryFormat">
        ///     The required format
        /// </param>
        /// <returns>
        ///     Representation of query in the desired format.
        /// </returns>
        public T BuildDataQuery<T>(IDataQuery dataQuery, IDataQueryFormat<T> dataQueryFormat)
        {
            foreach (var dataQueryFactory in this._dataDataQueryFactory)
            {
                var builder = dataQueryFactory.GetDataQueryBuilder(dataQueryFormat);
                if (builder != null)
                {
                    return builder.BuildDataQuery(dataQuery);
                }
            }

            return default(T);
        }
    }
}