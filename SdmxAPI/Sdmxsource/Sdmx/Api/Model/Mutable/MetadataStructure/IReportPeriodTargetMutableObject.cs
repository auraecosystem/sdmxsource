// --------------------------------------------------------------------------------------------------------------------
// <copyright file="IReportPeriodTargetMutableObject.cs" company="EUROSTAT">
//   TODO
// </copyright>
// <summary>
//   The ReportPeriodTargetMutableObject interface.
// </summary>
// --------------------------------------------------------------------------------------------------------------------

namespace Org.Sdmxsource.Sdmx.Api.Model.Mutable.Metadatastructure
{
    #region Using directives

    using System;

    using Org.Sdmxsource.Sdmx.Api.Constants;
    using Org.Sdmxsource.Sdmx.Api.Model.Mutable.Base;

    #endregion

    /// <summary>
    ///     The ReportPeriodTargetMutableObject interface.
    /// </summary>
    public interface IReportPeriodTargetMutableObject : IIdentifiableMutableObject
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

        /// <summary>
        ///     Gets or sets the text type.
        /// </summary>
        TextType TextType { get; set; }

        #endregion
    }
}