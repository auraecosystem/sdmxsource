// --------------------------------------------------------------------------------------------------------------------
// <copyright file="ICategoryMap.cs" company="EUROSTAT">
//   TODO
// </copyright>
// <summary>
//   Represents an SDMX Category Map
// </summary>
// --------------------------------------------------------------------------------------------------------------------

namespace Org.Sdmxsource.Sdmx.Api.Model.Objects.Mapping
{
    #region Using directives

    using System.Collections.Generic;

    using Org.Sdmxsource.Sdmx.Api.Model.Objects.Base;

    #endregion

    /// <summary>
    ///     Represents an SDMX Category Map
    /// </summary>
    public interface ICategoryMap : ISdmxStructure
    {
        #region Public Properties

        /// <summary>
        ///     Gets the alias.
        /// </summary>
        string Alias { get; }

        /// <summary>
        ///     Gets the source id.
        /// </summary>
        IList<string> SourceId { get; }

        /// <summary>
        ///     Gets the target id.
        /// </summary>
        IList<string> TargetId { get; }

        #endregion
    }
}