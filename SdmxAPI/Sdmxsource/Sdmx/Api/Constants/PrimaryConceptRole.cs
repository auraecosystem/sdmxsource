// --------------------------------------------------------------------------------------------------------------------
// <copyright file="PrimaryConceptRole.cs" company="EUROSTAT">
//   TODO
// </copyright>
// <summary>
//   The primary concept role.
// </summary>
// --------------------------------------------------------------------------------------------------------------------

namespace Org.Sdmxsource.Sdmx.Api.Constants
{
    /// <summary>
    ///     The primary concept role.
    /// </summary>
    public enum PrimaryConceptRole
    {
        /// <summary>
        ///     Null value; Can be used to check if the value is not set;
        /// </summary>
        Null = 0, 

        /// <summary>
        ///     The dimension.
        /// </summary>
        Dimension, 

        /// <summary>
        ///     The frequency dimension.
        /// </summary>
        FrequencyDimension, 

        /// <summary>
        ///     The time dimension.
        /// </summary>
        TimeDimension, 

        /// <summary>
        ///     The obs attribute.
        /// </summary>
        ObsAttribute, 

        /// <summary>
        ///     The series attribute.
        /// </summary>
        SeriesAttribute, 

        /// <summary>
        ///     The primary measure.
        /// </summary>
        PrimaryMeasure
    }
}