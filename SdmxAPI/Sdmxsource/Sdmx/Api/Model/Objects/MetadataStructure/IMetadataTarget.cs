// --------------------------------------------------------------------------------------------------------------------
// <copyright file="IMetadataTarget.cs" company="EUROSTAT">
//   TODO
// </copyright>
// <summary>
//   The MetadataTarget interface.
// </summary>
// --------------------------------------------------------------------------------------------------------------------

namespace Org.Sdmxsource.Sdmx.Api.Model.Objects.Metadatastructure
{
    #region Using directives

    using System.Collections.Generic;

    using Org.Sdmxsource.Sdmx.Api.Model.Objects.Base;

    #endregion

    /// <summary>
    ///     The MetadataTarget interface.
    /// </summary>
    public interface IMetadataTarget : IIdentifiableObject
    {
        #region Public Properties

        /// <summary>
        ///     Gets the constraint content target.
        /// </summary>
        IConstraintContentTarget ConstraintContentTarget { get; }

        /// <summary>
        ///     Gets the data set target.
        /// </summary>
        IDataSetTarget DataSetTarget { get; }

        /// <summary>
        ///     Gets the identifiable target.
        /// </summary>
        IList<IIdentifiableTarget> IdentifiableTarget { get; }

        /// <summary>
        ///     Gets the key descriptor values target.
        /// </summary>
        IKeyDescriptorValuesTarget KeyDescriptorValuesTarget { get; }

        /// <summary>
        ///     Gets the report period target.
        /// </summary>
        IReportPeriodTarget ReportPeriodTarget { get; }

        #endregion
    }
}