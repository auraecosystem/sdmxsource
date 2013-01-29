// --------------------------------------------------------------------------------------------------------------------
// <copyright file="IReportPeriodTarget.cs" company="EUROSTAT">
//   TODO
// </copyright>
// <summary>
//   The ReportPeriodTarget interface.
// </summary>
// --------------------------------------------------------------------------------------------------------------------

namespace Org.Sdmxsource.Sdmx.Api.Model.Objects.Metadatastructure
{
    #region Using directives

    using Org.Sdmxsource.Sdmx.Api.Constants;
    using Org.Sdmxsource.Sdmx.Api.Model.Base;
    using Org.Sdmxsource.Sdmx.Api.Model.Objects.Base;

    #endregion

    /// <summary>
    ///     The ReportPeriodTarget interface.
    /// </summary>
    public interface IReportPeriodTarget : IIdentifiableObject
    {
        #region Public Properties

        /// <summary>
        ///     Gets the end time of the report period target, null if undefined
        /// </summary>
        /// <value> </value>
        ISdmxDate EndTime { get; }

        /// <summary>
        ///     Gets the start time of the report period target, null if undefined
        /// </summary>
        /// <value> </value>
        ISdmxDate StartTime { get; }

        /// <summary>
        ///     Gets the text type of this report period target, defaults to TEXT_TYPE.OBSERVATIONAL_TIME_PERIOD
        /// </summary>
        /// <value> </value>
        TextType TextType { get; }

        #endregion
    }
}