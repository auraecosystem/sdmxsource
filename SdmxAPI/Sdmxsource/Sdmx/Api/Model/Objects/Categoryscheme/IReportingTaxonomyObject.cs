// --------------------------------------------------------------------------------------------------------------------
// <copyright file="IReportingTaxonomyObject.cs" company="EUROSTAT">
//   TODO
// </copyright>
// <summary>
//   Represents an SDMX Reporting Taxonomy
// </summary>
// --------------------------------------------------------------------------------------------------------------------

namespace Org.Sdmxsource.Sdmx.Api.Model.Objects.Categoryscheme
{
    #region Using directives

    using System;

    using Org.Sdmxsource.Sdmx.Api.Model.Mutable.Categoryscheme;
    using Org.Sdmxsource.Sdmx.Api.Model.Objects.Base;

    #endregion

    /// <summary>
    ///     Represents an SDMX Reporting Taxonomy
    /// </summary>
    public interface IReportingTaxonomyObject : IItemSchemeObject<IReportingCategoryObject>
    {
        #region Public Properties

        /// <summary>
        ///     Gets a representation of itself in a @object which can be modified, modifications to the mutable @object
        ///     are not reflected in the instance of the IMaintainableObject.
        /// </summary>
        /// <value> </value>
        IReportingTaxonomyMutableObject MutableInstance { get; }

        #endregion

        #region Public Methods and Operators

        /// <summary>
        /// Gets a stub reference of itself.
        ///     <p/>
        ///     A stub @object only contains Maintainable and Identifiable Attributes, not the composite Objects that are
        ///     contained within the Maintainable
        /// </summary>
        /// <returns>
        /// The <see cref="IReportingTaxonomyObject"/> .
        /// </returns>
        /// <param name="actualLocation">
        /// the Url indicating where the full structure can be returned from
        /// </param>
        /// <param name="isServiceUrl">
        /// if true this Url will be present on the serviceURL attribute, otherwise it will be treated as a structureURL attribute
        /// </param>
        IReportingTaxonomyObject GetStub(Uri actualLocation, bool isServiceUrl);

        #endregion
    }
}