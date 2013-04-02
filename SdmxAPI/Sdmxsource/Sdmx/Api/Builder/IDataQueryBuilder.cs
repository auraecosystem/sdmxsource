// -----------------------------------------------------------------------
// <copyright file="IDataQueryBuilder.cs" company="">
// TODO: Update copyright text.
// </copyright>
// -----------------------------------------------------------------------

namespace Org.Sdmxsource.Sdmx.Api.Builder
{
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using System.Text;

    using Org.Sdmxsource.Sdmx.Api.Model.Data.Query;

    /// <summary>
    /// Responsible for building a Data Query that can be used to query services external to the SdmxSource framework
    /// </summary>
    public interface IDataQueryBuilder<out T>
    {
        /// <summary>
        /// Builds a DataQuery that matches the passed in format
        /// </summary>
        /// <param name="query">The query</param>
        /// <returns></returns>
        T BuildDataQuery(IDataQuery query);
    }
}
