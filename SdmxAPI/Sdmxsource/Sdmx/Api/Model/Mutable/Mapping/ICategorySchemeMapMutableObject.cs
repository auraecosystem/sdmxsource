// --------------------------------------------------------------------------------------------------------------------
// <copyright file="ICategorySchemeMapMutableObject.cs" company="EUROSTAT">
//   TODO
// </copyright>
// <summary>
//   The CategorySchemeMapMutableObject interface.
// </summary>
// --------------------------------------------------------------------------------------------------------------------

namespace Org.Sdmxsource.Sdmx.Api.Model.Mutable.Mapping
{
    #region Using directives

    using System.Collections.Generic;

    using Org.Sdmxsource.Sdmx.Api.Model.Mutable.Base;

    #endregion

    /// <summary>
    ///     The CategorySchemeMapMutableObject interface.
    /// </summary>
    public interface ICategorySchemeMapMutableObject : ISchemeMapMutableObject
    {
        #region Public Properties

        /// <summary>
        ///     Gets the category maps.
        /// </summary>
        IList<ICategoryMapMutableObject> CategoryMaps { get; }

        #endregion

        #region Public Methods and Operators

        /// <summary>
        /// The add category map.
        /// </summary>
        /// <param name="categoryMap">
        /// The category map.
        /// </param>
        void AddCategoryMap(ICategoryMapMutableObject categoryMap);

        #endregion
    }
}