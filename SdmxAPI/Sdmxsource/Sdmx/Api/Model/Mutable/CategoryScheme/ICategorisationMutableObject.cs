// --------------------------------------------------------------------------------------------------------------------
// <copyright file="ICategorisationMutableObject.cs" company="EUROSTAT">
//   TODO
// </copyright>
// <summary>
//   The CategorisationMutableObject interface.
// </summary>
// --------------------------------------------------------------------------------------------------------------------

namespace Org.Sdmxsource.Sdmx.Api.Model.Mutable.CategoryScheme
{
    #region Using directives

    using Org.Sdmxsource.Sdmx.Api.Model.Mutable.Base;
    using Org.Sdmxsource.Sdmx.Api.Model.Objects.Categoryscheme;
    using Org.Sdmxsource.Sdmx.Api.Model.Objects.Reference;

    #endregion

    /// <summary>
    ///     The CategorisationMutableObject interface.
    /// </summary>
    public interface ICategorisationMutableObject : IMaintainableMutableObject
    {
        #region Public Properties

        /// <summary>
        ///     Gets or sets the reference to the category that this giving the semmantic
        /// </summary>
        IStructureReference CategoryReference { get; set; }

        /// <summary>
        ///     Gets a representation of itself in a @object which can not be modified, modifications to the mutable @object
        ///     are not reflected in the returned instance of the IMaintainableObject.
        /// </summary>
        /// <value> </value>
        new ICategorisationObject ImmutableInstance { get; }

        /// <summary>
        ///     Gets or sets the reference to the structure that this is categorising
        /// </summary>
        IStructureReference StructureReference { get; set; }

        #endregion
    }
}