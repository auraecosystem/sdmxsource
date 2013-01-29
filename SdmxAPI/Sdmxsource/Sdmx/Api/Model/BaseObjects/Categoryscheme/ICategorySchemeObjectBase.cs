// --------------------------------------------------------------------------------------------------------------------
// <copyright file="ICategorySchemeObjectBase.cs" company="EUROSTAT">
//   TODO
// </copyright>
// <summary>
//   A CategoryScheme is a container for categories.  Typically a category would be a statistical subject matter domain.
// </summary>
// --------------------------------------------------------------------------------------------------------------------

namespace Org.Sdmxsource.Sdmx.Api.Model.BaseObjects.Categoryscheme
{
    #region Using directives

    using System.Collections.Generic;

    using Org.Sdmxsource.Sdmx.Api.Model.BaseObjects.Base;
    using Org.Sdmxsource.Sdmx.Api.Model.Objects.Categoryscheme;

    #endregion

    /// <summary>
    ///     A CategoryScheme is a container for categories.  Typically a category would be a statistical subject matter domain.
    /// </summary>
    public interface ICategorySchemeObjectBase : IMaintainableObjectBase
    {
        #region Public Properties

        /// <summary>
        ///     Gets the built from.
        /// </summary>
        new ICategorySchemeObject BuiltFrom { get; }

        /// <summary>
        ///     Gets a list of all the categories contained within this scheme
        /// </summary>
        /// <value> list of categories </value>
        IList<ICategoryObjectBase> Categories { get; }

        #endregion
    }
}