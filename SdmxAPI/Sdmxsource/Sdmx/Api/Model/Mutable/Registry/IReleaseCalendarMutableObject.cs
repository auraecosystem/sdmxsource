// --------------------------------------------------------------------------------------------------------------------
// <copyright file="IReleaseCalendarMutableObject.cs" company="EUROSTAT">
//   TODO
// </copyright>
// <summary>
//   The ReleaseCalendarMutableObject interface.
// </summary>
// --------------------------------------------------------------------------------------------------------------------

namespace Org.Sdmxsource.Sdmx.Api.Model.Mutable.Registry
{
    #region Using directives

    using Org.Sdmxsource.Sdmx.Api.Model.Mutable.Base;

    #endregion

    /// <summary>
    ///     The ReleaseCalendarMutableObject interface.
    /// </summary>
    public interface IReleaseCalendarMutableObject : IMutableObject
    {
        #region Public Properties

        /// <summary>
        ///     Gets or sets the offset.
        /// </summary>
        string Offset { get; set; }

        /// <summary>
        ///     Gets or sets the periodicity.
        /// </summary>
        string Periodicity { get; set; }

        /// <summary>
        ///     Gets or sets the tolerance.
        /// </summary>
        string Tolerance { get; set; }

        #endregion
    }
}