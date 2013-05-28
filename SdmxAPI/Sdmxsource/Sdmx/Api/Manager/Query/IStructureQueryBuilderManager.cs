// -----------------------------------------------------------------------
// <copyright file="IStructureQueryBuilderManager.cs" company="">
// TODO: Update copyright text.
// </copyright>
// -----------------------------------------------------------------------

namespace Org.Sdmxsource.Sdmx.Api.Manager.Query
{
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using System.Text;

    using Org.Sdmxsource.Sdmx.Api.Model.Objects.Reference;
    using Org.Sdmxsource.Sdmx.Api.Model.Query;

    /// <summary>
    /// TODO: Update summary.
    /// </summary>
    public interface IStructureQueryBuilderManager
    {
        /// <summary>
        /// Builds a structure query in the requested format
        /// </summary>
        /// <param name="structureQuery">The query to build a representation of</param>
        /// <param name="structureQueryFormat">The required format</param>
        /// <typeparam name="T">Generic type parameter.</typeparam>
        /// <returns>Representation of query in the desired format.</returns>
        T BuildStructureQuery<T>(IRestStructureQuery structureQuery, IStructureQueryFormat<T> structureQueryFormat);
    }
}
