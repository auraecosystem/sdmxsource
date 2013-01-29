// --------------------------------------------------------------------------------------------------------------------
// <copyright file="IItemSchemeMapObject.cs" company="EUROSTAT">
//   TODO
// </copyright>
// <summary>
//   Represents an SDMX Item Scheme Map
// </summary>
// --------------------------------------------------------------------------------------------------------------------

namespace Org.Sdmxsource.Sdmx.Api.Model.Objects.Mapping
{
    #region Using directives

    using System.Collections.Generic;

    #endregion

    /// <summary>
    ///     Represents an SDMX Item Scheme Map
    /// </summary>
    public interface IItemSchemeMapObject : ISchemeMapObject
    {
        #region Public Properties

        /// <summary>
        ///     Gets the items.
        /// </summary>
        IList<IItemMap> Items { get; }

        #endregion
    }
}