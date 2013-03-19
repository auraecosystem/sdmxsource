// -----------------------------------------------------------------------
// <copyright file="IDataQueryBuilderManager.cs" company="">
// TODO: Update copyright text.
// </copyright>
// -----------------------------------------------------------------------

namespace Org.Sdmxsource.Sdmx.Api.Manager.Query
{
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using System.Text;

    using Org.Sdmxsource.Sdmx.Api.Model.Data.Query;
    using Org.Sdmxsource.Sdmx.Api.Model.Query;

    /// <summary>
    /// Builds a DataQuery in the required format 
    /// </summary>
    public interface IDataQueryBuilderManager
    {
        /// <summary>
        /// Builds a data query in the requested format
        /// </summary>
        /// <param name="dataQuery">the query to build a representation of</param>
        /// <param name="dataQueryFormat">the required format</param>
        /// <typeparam name="T">Generic type parameter</typeparam>
        /// <returns>representation of query in the desired format.</returns>
        T BuildDataQuery<T>(IDataQuery dataQuery, IDataQueryFormat<T> dataQueryFormat); 
    }
}
