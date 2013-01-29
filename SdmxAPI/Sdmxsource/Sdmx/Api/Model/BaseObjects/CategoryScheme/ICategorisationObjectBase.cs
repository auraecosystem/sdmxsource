// --------------------------------------------------------------------------------------------------------------------
// <copyright file="ICategorisationObjectBase.cs" company="EUROSTAT">
//   TODO
// </copyright>
// <summary>
//   The CategorisationObjectBase interface.
// </summary>
// --------------------------------------------------------------------------------------------------------------------

namespace Org.Sdmxsource.Sdmx.Api.Model.BaseObjects.CategoryScheme
{
    #region Using directives

    using Org.Sdmxsource.Sdmx.Api.Model.BaseObjects.Base;
    using Org.Sdmxsource.Sdmx.Api.Model.Objects.Base;
    using Org.Sdmxsource.Sdmx.Api.Model.Objects.CategoryScheme;

    #endregion

    /// <summary>
    ///     The CategorisationObjectBase interface.
    /// </summary>
    public interface ICategorisationObjectBase : IMaintainableObjectBase
    {
        #region Public Properties

        /// <summary>
        ///     Gets the built from.
        /// </summary>
        new ICategorisationObject BuiltFrom { get; }

        /// <summary>
        ///     Gets the category that is categorising the structure - this can not be null
        /// </summary>
        /// <value> </value>
        ICategoryObject Category { get; }

        /// <summary>
        ///     Gets a the structure that this is categorising - this can not be null
        /// </summary>
        /// <value> </value>
        IIdentifiableObject Structure { get; }

        #endregion
    }
}