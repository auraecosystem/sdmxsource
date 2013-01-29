// --------------------------------------------------------------------------------------------------------------------
// <copyright file="IReportingCategoryObject.cs" company="EUROSTAT">
//   TODO
// </copyright>
// <summary>
//   A Reporting Category is used to group structures (dataflows or metadataflows) into useful sub-packages.
// </summary>
// --------------------------------------------------------------------------------------------------------------------

namespace Org.Sdmxsource.Sdmx.Api.Model.Objects.CategoryScheme
{
    #region Using directives

    using System.Collections.Generic;

    using Org.Sdmxsource.Sdmx.Api.Model.Objects.Base;
    using Org.Sdmxsource.Sdmx.Api.Model.Objects.Reference;

    #endregion

    /// <summary>
    ///     A Reporting Category is used to group structures (dataflows or metadataflows) into useful sub-packages.
    /// </summary>
    public interface IReportingCategoryObject : IHierarchicalItemObject<IReportingCategoryObject>
    {
        #region Public Properties

        /// <summary>
        ///     Gets the provisioning metadata.
        /// </summary>
        IList<ICrossReference> ProvisioningMetadata { get; }

        /// <summary>
        ///     Gets the structural metadata.
        /// </summary>
        IList<ICrossReference> StructuralMetadata { get; }

        #endregion
    }
}