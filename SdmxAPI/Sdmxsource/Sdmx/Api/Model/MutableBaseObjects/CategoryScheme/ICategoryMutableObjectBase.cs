// --------------------------------------------------------------------------------------------------------------------
// <copyright file="ICategoryMutableObjectBase.cs" company="EUROSTAT">
//   TODO
// </copyright>
// <summary>
//   The CategoryMutableObjectBase interface.
// </summary>
// --------------------------------------------------------------------------------------------------------------------

namespace Org.Sdmxsource.Sdmx.Api.Model.MutableBaseObjects.Categoryscheme
{
    #region Using directives

    using System.Collections.Generic;

    using Org.Sdmxsource.Sdmx.Api.Model.MutableBaseObjects.Base;

    #endregion

    /// <summary>
    ///     The CategoryMutableObjectBase interface.
    /// </summary>
    public interface ICategoryMutableObjectBase : IIdentifiableMutableObjectBase
    {
        #region Public Properties

        /// <summary>
        ///     Gets the children.
        /// </summary>
        IList<ICategoryMutableObjectBase> Children { get; }

        /// <summary>
        ///     Gets or sets the parent.
        /// </summary>
        ICategoryMutableObjectBase Parent { get; set; }

        #endregion
    }
}