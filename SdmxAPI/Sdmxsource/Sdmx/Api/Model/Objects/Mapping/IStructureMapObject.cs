// --------------------------------------------------------------------------------------------------------------------
// <copyright file="IStructureMapObject.cs" company="EUROSTAT">
//   TODO
// </copyright>
// <summary>
//   Represents an SDMX Structure Map
// </summary>
// --------------------------------------------------------------------------------------------------------------------

namespace Org.Sdmxsource.Sdmx.Api.Model.Objects.Mapping
{
    #region Using directives

    using System.Collections.Generic;

    #endregion

    /// <summary>
    ///     Represents an SDMX Structure Map
    /// </summary>
    public interface IStructureMapObject : ISchemeMapObject
    {
        #region Public Properties

        /// <summary>
        ///     Gets the components.
        /// </summary>
        IList<IComponentMapObject> Components { get; }

        /// <summary>
        ///     Gets a value indicating whether extension.
        /// </summary>
        bool Extension { get; }

        #endregion
    }
}