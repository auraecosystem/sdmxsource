// --------------------------------------------------------------------------------------------------------------------
// <copyright file="IMetadataReportBase.cs" company="EUROSTAT">
//   TODO
// </copyright>
// <summary>
//   The MetadataReportBase interface.
// </summary>
// --------------------------------------------------------------------------------------------------------------------

namespace Org.Sdmxsource.Sdmx.Api.Model.BaseObjects.Metadata
{
    #region Using directives

    using System.Collections.Generic;

    using Org.Sdmxsource.Sdmx.Api.Model.BaseObjects.Base;
    using Org.Sdmxsource.Sdmx.Api.Model.Metadata;

    #endregion

    /// <summary>
    ///     The MetadataReportBase interface.
    /// </summary>
    public interface IMetadataReportBase : IObjectBase
    {
        #region Public Properties

        /// <summary>
        ///     Gets the IMetadataReport that was used to build this base object - verride from parent
        /// </summary>
        new IMetadataReport BuiltFrom { get; }

        /// <summary>
        ///     Gets the id.
        /// </summary>
        string Id { get; }

        /// <summary>
        ///     Gets the reported attributes.
        /// </summary>
        IList<IReportedAttributeBase> ReportedAttributes { get; }

        /// <summary>
        ///     Gets the target.
        /// </summary>
        ITargetBase Target { get; }

        #endregion
    }
}