// --------------------------------------------------------------------------------------------------------------------
// <copyright file="ICategorisationObject.cs" company="EUROSTAT">
//   TODO
// </copyright>
// <summary>
//   Represents an SDMX Categorisation
// </summary>
// --------------------------------------------------------------------------------------------------------------------

namespace Org.Sdmxsource.Sdmx.Api.Model.Objects.Categoryscheme
{
    #region Using directives

    using System;

    using Org.Sdmxsource.Sdmx.Api.Model.Mutable.Categoryscheme;
    using Org.Sdmxsource.Sdmx.Api.Model.Objects.Base;
    using Org.Sdmxsource.Sdmx.Api.Model.Objects.Reference;

    #endregion

    /// <summary>
    ///     Represents an SDMX Categorisation
    /// </summary>
    public interface ICategorisationObject : IMaintainableObject
    {
        #region Public Properties

        /// <summary>
        ///     Gets a reference to the category that is categorising the structure - this can not be null
        /// </summary>
        /// <value> </value>
        ICrossReference CategoryReference { get; }

        /// <summary>
        ///     Gets a representation of itself in a @object which can be modified, modifications to the mutable @object
        ///     are not reflected in the instance of the IMaintainableObject.
        /// </summary>
        /// <value> </value>
        ICategorisationMutableObject MutableInstance { get; }

        /// <summary>
        ///     Gets a reference to the structure that this is categorising - this can not be null
        /// </summary>
        /// <value> </value>
        ICrossReference StructureReference { get; }

        #endregion

        #region Public Methods and Operators

        /// <summary>
        /// Gets a stub reference of itself.
        ///     <p/>
        ///     A stub @object only contains Maintainable and Identifiable Attributes, not the composite Objects that are
        ///     contained within the Maintainable
        /// </summary>
        /// <param name="actualLocation">
        /// the URL indicating where the full structure can be returned from
        /// </param>
        /// <param name="isServiceUrl">
        /// if true this Url will be present on the serviceURL attribute, otherwise it will be treated as a structureURL attribute
        /// </param>
        /// <returns>
        /// The <see cref="ICategorisationObject"/> .
        /// </returns>
        ICategorisationObject GetStub(Uri actualLocation, bool isServiceUrl);

        #endregion
    }
}