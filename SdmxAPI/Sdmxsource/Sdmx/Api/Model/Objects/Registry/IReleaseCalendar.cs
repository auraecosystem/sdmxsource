// --------------------------------------------------------------------------------------------------------------------
// <copyright file="IReleaseCalendar.cs" company="EUROSTAT">
//   TODO
// </copyright>
// <summary>
//   The ReleaseCalendar interface.
// </summary>
// --------------------------------------------------------------------------------------------------------------------

namespace Org.Sdmxsource.Sdmx.Api.Model.Objects.Registry
{
    #region Using directives

    using Org.Sdmxsource.Sdmx.Api.Model.Mutable.Registry;
    using Org.Sdmxsource.Sdmx.Api.Model.Objects.Base;

    #endregion

    /// <summary>
    ///     The ReleaseCalendar interface.
    /// </summary>
    public interface IReleaseCalendar : ISdmxStructure
    {
        #region Public Properties

        /// <summary>
        ///     Gets the offset.
        /// </summary>
        string Offset { get; }

        /// <summary>
        ///     Gets the periodicity.
        /// </summary>
        string Periodicity { get; }

        /// <summary>
        ///     Gets the tolerance.
        /// </summary>
        string Tolerance { get; }

        #endregion

        #region Public Methods and Operators

        /// <summary>
        ///     The create mutable object.
        /// </summary>
        /// <returns>
        ///     The <see cref="IReleaseCalendarMutableObject" /> .
        /// </returns>
        IReleaseCalendarMutableObject CreateMutableObject();

        #endregion
    }
}