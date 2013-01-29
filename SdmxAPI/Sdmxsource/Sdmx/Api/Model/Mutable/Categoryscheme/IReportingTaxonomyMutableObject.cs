// --------------------------------------------------------------------------------------------------------------------
// <copyright file="IReportingTaxonomyMutableObject.cs" company="EUROSTAT">
//   TODO
// </copyright>
// <summary>
//   The ReportingTaxonomyMutableObject interface.
// </summary>
// --------------------------------------------------------------------------------------------------------------------

namespace Org.Sdmxsource.Sdmx.Api.Model.Mutable.Categoryscheme
{
    #region Using directives

    using Org.Sdmxsource.Sdmx.Api.Model.Mutable.Base;
    using Org.Sdmxsource.Sdmx.Api.Model.Objects.Categoryscheme;

    #endregion

    /// <summary>
    ///     The ReportingTaxonomyMutableObject interface.
    /// </summary>
    public interface IReportingTaxonomyMutableObject : IItemSchemeMutableObject<IReportingCategoryMutableObject>
    {
        #region Public Properties

        /// <summary>
        ///     Gets a representation of itself in a Object which can not be modified, modifications to the mutable Object
        ///     are not reflected in the returned instance of the IMaintainableObject.
        /// </summary>
        /// <value> </value>
        new IReportingTaxonomyObject ImmutableInstance { get; }

        #endregion
    }
}