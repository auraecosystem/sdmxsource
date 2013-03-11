// --------------------------------------------------------------------------------------------------------------------
// <copyright file="IConstraintMutableObject.cs" company="EUROSTAT">
//   TODO
// </copyright>
// <summary>
//   The ConstraintMutableObject interface.
// </summary>
// --------------------------------------------------------------------------------------------------------------------

namespace Org.Sdmxsource.Sdmx.Api.Model.Mutable.Registry
{
    #region Using directives

    using Org.Sdmxsource.Sdmx.Api.Model.Mutable.Base;

    #endregion

    /// <summary>
    ///     The ConstraintMutableObject interface.
    /// </summary>
    public interface IConstraintMutableObject : IMaintainableMutableObject
    {
        #region Public Properties

        /// <summary>
        ///     Gets or sets the constraint attachment.
        /// </summary>
        IConstraintAttachmentMutableObject ConstraintAttachment { get; set; }

        /// <summary>
        ///     Gets or sets the excluded series keys.
        /// </summary>
        IConstraintDataKeySetMutableObject ExcludedSeriesKeys { get; set; }

        /// <summary>
        ///     Gets or sets the included series keys.
        /// </summary>
        IConstraintDataKeySetMutableObject IncludedSeriesKeys { get; set; }

        /// <summary>
        /// Gets or sets the metadata keys that this constraint defines at ones that either have data, or are allowed to have data (depending on IsDefiningActualDataPresent value)
        /// </summary>
        IConstraintDataKeySetMutableObject IncludedMetadataKeys { get; set; }

        /// <summary>
        /// Gets or sets the metadata keys that this constraint defines at ones that either do not have data, or are not allowed to have data (depending on IsDefiningActualDataPresent value)
        /// </summary>
        IConstraintDataKeySetMutableObject ExcludedMetadataKeys { get; set; }

        #endregion
    }
}