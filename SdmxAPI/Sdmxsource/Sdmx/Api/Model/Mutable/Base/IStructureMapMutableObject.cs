// --------------------------------------------------------------------------------------------------------------------
// <copyright file="IStructureMapMutableObject.cs" company="EUROSTAT">
//   TODO
// </copyright>
// <summary>
//   The StructureMapMutableObject interface.
// </summary>
// --------------------------------------------------------------------------------------------------------------------

namespace Org.Sdmxsource.Sdmx.Api.Model.Mutable.Base
{
    #region Using directives

    using System.Collections.Generic;

    using Org.Sdmxsource.Sdmx.Api.Model.Mutable.Mapping;

    #endregion

    /// <summary>
    ///     The StructureMapMutableObject interface.
    /// </summary>
    public interface IStructureMapMutableObject : ISchemeMapMutableObject
    {
        #region Public Properties

        /// <summary>
        ///     Gets the components.
        /// </summary>
        IList<IComponentMapMutableObject> Components { get; }

        /// <summary>
        ///     Gets or sets a value indicating whether extension.
        /// </summary>
        bool Extension { get; set; }

        #endregion

        #region Public Methods and Operators

        /// <summary>
        /// The add component.
        /// </summary>
        /// <param name="component">
        /// The component.
        /// </param>
        void AddComponent(IComponentMapMutableObject component);

        #endregion
    }
}