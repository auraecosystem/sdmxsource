// --------------------------------------------------------------------------------------------------------------------
// <copyright file="IMetadataReport.cs" company="EUROSTAT">
//   TODO
// </copyright>
// <summary>
//   The MetadataReport interface.
// </summary>
// --------------------------------------------------------------------------------------------------------------------

namespace Org.Sdmxsource.Sdmx.Api.Model.Metadata
{
    #region Using directives

    using System.Collections.Generic;

    using Org.Sdmxsource.Sdmx.Api.Model.Objects.Base;

    #endregion

    /// <summary>
    ///     The MetadataReport interface.
    /// </summary>
    public interface IMetadataReport : ISdmxObject
    {
        #region Public Properties

        /// <summary>
        ///     Gets the id.
        /// </summary>
        string Id { get; }

        /// <summary>
        ///     Gets the reported attributes.
        /// </summary>
        IList<IReportedAttributeObject> ReportedAttributes { get; }

        /// <summary>
        ///     Gets the target.
        /// </summary>
        ITarget Target { get; }

        #endregion
    }
}