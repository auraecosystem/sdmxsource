// --------------------------------------------------------------------------------------------------------------------
// <copyright file="IReportStructure.cs" company="EUROSTAT">
//   TODO
// </copyright>
// <summary>
//   The ReportStructure interface.
// </summary>
// --------------------------------------------------------------------------------------------------------------------

namespace Org.Sdmxsource.Sdmx.Api.Model.Objects.MetadataStructure
{
    #region Using directives

    using System.Collections.Generic;

    using Org.Sdmxsource.Sdmx.Api.Model.Objects.Base;

    #endregion

    /// <summary>
    ///     The ReportStructure interface.
    /// </summary>
    public interface IReportStructure : IIdentifiableObject
    {
        #region Public Properties

        /// <summary>
        ///     Gets the metadata attributes.
        /// </summary>
        IList<IMetadataAttributeObject> MetadataAttributes { get; }

        /// <summary>
        ///     Gets the target metadata list.
        /// </summary>
        IList<string> TargetMetadatas { get; }

        #endregion
    }
}