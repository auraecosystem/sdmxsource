// -----------------------------------------------------------------------
// <copyright file="IStructureQueryBuilder.cs" company="">
// TODO: Update copyright text.
// </copyright>
// -----------------------------------------------------------------------

namespace Org.Sdmxsource.Sdmx.Api.Builder
{
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using System.Text;

    using Org.Sdmxsource.Sdmx.Api.Model.Objects.Reference;

    /// <summary>
    /// Responsible for building a Structure Query that can be used to query services external to the 
    /// SdmxSource framework
    /// </summary>
    public interface IStructureQueryBuilder<T>
    {
        /// <summary>
        /// Builds a StructureQuery that matches the passed in format
        /// </summary>
        /// <param name="query"></param>
        /// <returns></returns>
        T BuildStructureQuery(IStructureQuery query);
    }
}
