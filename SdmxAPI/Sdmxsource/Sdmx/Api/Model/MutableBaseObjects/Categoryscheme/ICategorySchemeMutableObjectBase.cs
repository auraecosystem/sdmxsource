// --------------------------------------------------------------------------------------------------------------------
// <copyright file="ICategorySchemeMutableObjectBase.cs" company="EUROSTAT">
//   TODO
// </copyright>
// <summary>
//   The CategorySchemeMutableObjectBase interface.
// </summary>
// --------------------------------------------------------------------------------------------------------------------

namespace Org.Sdmxsource.Sdmx.Api.Model.MutableBaseObjects.Categoryscheme
{
    #region Using directives

    using System.Collections.Generic;

    using Org.Sdmxsource.Sdmx.Api.Model.MutableBaseObjects.Base;

    #endregion

    /// <summary>
    ///     The CategorySchemeMutableObjectBase interface.
    /// </summary>
    public interface ICategorySchemeMutableObjectBase : IMaintainableMutableObjectBase
    {
        #region Public Properties

        /// <summary>
        ///     Gets the categories.
        /// </summary>
        IList<ICategoryMutableObjectBase> Categories { get; }

        #endregion
    }
}