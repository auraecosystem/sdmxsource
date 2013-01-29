// --------------------------------------------------------------------------------------------------------------------
// <copyright file="ICategorySchemeMapObject.cs" company="EUROSTAT">
//   TODO
// </copyright>
// <summary>
//   Represents an SDMX Category Scheme Map
// </summary>
// --------------------------------------------------------------------------------------------------------------------

namespace Org.Sdmxsource.Sdmx.Api.Model.Objects.Mapping
{
    #region Using directives

    using System.Collections.Generic;

    #endregion

    /// <summary>
    ///     Represents an SDMX Category Scheme Map
    /// </summary>
    public interface ICategorySchemeMapObject : ISchemeMapObject
    {
        #region Public Properties

        /// <summary>
        ///     Gets a copy of the list of child CategoryMapObjects.
        /// </summary>
        /// <value> </value>
        IList<ICategoryMap> CategoryMaps { get; }

        #endregion
    }
}