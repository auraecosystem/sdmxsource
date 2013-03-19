// --------------------------------------------------------------------------------------------------------------------
// <copyright file="IContentConstraintMutableObject.cs" company="EUROSTAT">
//   TODO
// </copyright>
// <summary>
//   The ContentConstraintMutableObject interface.
// </summary>
// --------------------------------------------------------------------------------------------------------------------

namespace Org.Sdmxsource.Sdmx.Api.Model.Mutable.Registry
{
    #region Using directives

    using Org.Sdmxsource.Sdmx.Api.Model.Objects.Registry;

    #endregion

    /// <summary>
    ///     The ContentConstraintMutableObject interface.
    /// </summary>
    public interface IContentConstraintMutableObject : IConstraintMutableObject
    {
        #region Public Properties

        /// <summary>
        /// Gets or sets the metadata target region
        /// </summary>
        IMetadataTargetRegionMutableObject MetadataTargetRegion { get; set; }

        /// <summary>
        ///     Gets or sets the excluded cube region.
        /// </summary>
        ICubeRegionMutableObject ExcludedCubeRegion { get; set; }

        /// <summary>
        ///     Gets the immutable instance.
        /// </summary>
        new IContentConstraintObject ImmutableInstance { get; }

        /// <summary>
        ///     Gets or sets the included cube region.
        /// </summary>
        ICubeRegionMutableObject IncludedCubeRegion { get; set; }

        /// <summary>
        ///     Gets or sets a value indicating whether is defining actual data present.
        /// </summary>
        bool IsDefiningActualDataPresent { get; set; }

        /// <summary>
        ///     Gets or sets the reference period.
        /// </summary>
        IReferencePeriodMutableObject ReferencePeriod { get; set; }

        /// <summary>
        ///     Gets or sets the release calendar.
        /// </summary>
        IReleaseCalendarMutableObject ReleaseCalendar { get; set; }

        #endregion
    }
}