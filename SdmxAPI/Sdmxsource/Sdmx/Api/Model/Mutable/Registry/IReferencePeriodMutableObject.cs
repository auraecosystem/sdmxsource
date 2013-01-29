// --------------------------------------------------------------------------------------------------------------------
// <copyright file="IReferencePeriodMutableObject.cs" company="EUROSTAT">
//   TODO
// </copyright>
// <summary>
//   The ReferencePeriodMutableObject interface.
// </summary>
// --------------------------------------------------------------------------------------------------------------------

namespace Org.Sdmxsource.Sdmx.Api.Model.Mutable.Registry
{
    #region Using directives

    using System;

    using Org.Sdmxsource.Sdmx.Api.Model.Mutable.Base;

    #endregion

    /// <summary>
    ///     The ReferencePeriodMutableObject interface.
    /// </summary>
    public interface IReferencePeriodMutableObject : IMutableObject
    {
        #region Public Properties

        /// <summary>
        ///     Gets or sets the end time.
        /// </summary>
        DateTime? EndTime { get; set; }

        /// <summary>
        ///     Gets or sets the start time.
        /// </summary>
        DateTime? StartTime { get; set; }

        #endregion
    }
}