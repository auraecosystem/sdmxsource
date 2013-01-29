// --------------------------------------------------------------------------------------------------------------------
// <copyright file="ICategoryMapMutableObject.cs" company="EUROSTAT">
//   TODO
// </copyright>
// <summary>
//   The CategoryMapMutableObject interface.
// </summary>
// --------------------------------------------------------------------------------------------------------------------

namespace Org.Sdmxsource.Sdmx.Api.Model.Mutable.Mapping
{
    #region Using directives

    using System.Collections.Generic;

    using Org.Sdmxsource.Sdmx.Api.Model.Mutable.Base;

    #endregion

    /// <summary>
    ///     The CategoryMapMutableObject interface.
    /// </summary>
    public interface ICategoryMapMutableObject : IMutableObject
    {
        #region Public Properties

        /// <summary>
        ///     Gets or sets the alias.
        /// </summary>
        string Alias { get; set; }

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