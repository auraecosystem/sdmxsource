// --------------------------------------------------------------------------------------------------------------------
// <copyright file="IDimensionList.cs" company="EUROSTAT">
//   TODO
// </copyright>
// <summary>
//   Represents an SDMX Dimensions List
// </summary>
// --------------------------------------------------------------------------------------------------------------------

namespace Org.Sdmxsource.Sdmx.Api.Model.Objects.DataStructure
{
    #region Using directives

    using System.Collections.Generic;

    using Org.Sdmxsource.Sdmx.Api.Model.Objects.Base;

    #endregion

    /// <summary>
    ///     Represents an SDMX Dimensions List
    /// </summary>
    public interface IDimensionList : IIdentifiableObject
    {
        #region Public Properties

        /// <summary>
        ///     Gets the list of dimensions that this dimension list is holding.
        ///     <p />
        ///     The returned list will be a copy of the underlying list, and is expected to have at least one IDimension
        /// </summary>
        /// <value> </value>
        IList<IDimension> Dimensions { get; }

        #endregion
    }
}