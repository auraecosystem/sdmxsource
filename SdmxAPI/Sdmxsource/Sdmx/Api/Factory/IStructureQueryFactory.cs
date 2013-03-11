// -----------------------------------------------------------------------
// <copyright file="IStructureQueryFactory.cs" company="">
// TODO: Update copyright text.
// </copyright>
// -----------------------------------------------------------------------

namespace Org.Sdmxsource.Sdmx.Api.Factory
{
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using System.Text;

    using Org.Sdmxsource.Sdmx.Api.Builder;
    using Org.Sdmxsource.Sdmx.Api.Model.Query;

    /// <summary>
    /// A structure query factory is a factory which is responsible fore creating a builder that can build
    /// a StructureQuery message in the format defined by the StructureQueryFormat 
    /// </summary>
    public interface IStructureQueryFactory
    {
     /// <summary>
        /// Returns a StructureQueryBuilder only if this factory understands the StructureQueryFormat.  If the format is unknown, null will be returned
     /// </summary>
     /// <typeparam name="T">generic type parameter</typeparam>
     /// <param name="format">Format</param>
        /// <returns>StructureQueryBuilder is this factory knows how to build this query format, or null if it doesn't</returns>
        IStructureQueryBuilder<T> GetStructureQueryBuilder<T>(IStructureQueryFormat<T> format);
    }
}
