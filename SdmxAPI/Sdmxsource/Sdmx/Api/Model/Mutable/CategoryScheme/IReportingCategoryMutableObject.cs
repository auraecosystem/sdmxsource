// --------------------------------------------------------------------------------------------------------------------
// <copyright file="IReportingCategoryMutableObject.cs" company="EUROSTAT">
//   TODO
// </copyright>
// <summary>
//   The ReportingCategoryMutableObject interface.
// </summary>
// --------------------------------------------------------------------------------------------------------------------

namespace Org.Sdmxsource.Sdmx.Api.Model.Mutable.CategoryScheme
{
    #region Using directives

    using System.Collections.Generic;

    using Org.Sdmxsource.Sdmx.Api.Model.Mutable.Base;
    using Org.Sdmxsource.Sdmx.Api.Model.Objects.Reference;

    #endregion

    /// <summary>
    ///     The ReportingCategoryMutableObject interface.
    /// </summary>
    public interface IReportingCategoryMutableObject : IHierarchicalItemMutableObject<IReportingCategoryMutableObject>
    {
        #region Public Properties

        /// <summary>
        ///     Gets or sets the provisioning metadata.
        /// </summary>
        IList<IStructureReference> ProvisioningMetadata { get; set; }

        /// <summary>
        ///     Gets or sets the structural metadata.
        /// </summary>
        IList<IStructureReference> StructuralMetadata { get; set; }

        #endregion
    }
}