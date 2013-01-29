// --------------------------------------------------------------------------------------------------------------------
// <copyright file="TextFormat.cs" company="EUROSTAT">
//   TODO
// </copyright>
// <summary>
//   Contains the SDMX Text Formats
// </summary>
// --------------------------------------------------------------------------------------------------------------------

namespace Org.Sdmxsource.Sdmx.Api.Constants
{
    /// <summary>
    ///     Contains the SDMX Text Formats
    /// </summary>
    public enum TextFormat
    {
        /// <summary>
        ///     Null value; Can be used to check if the value is not set;
        /// </summary>
        Null = 0, 

        /// <summary>
        ///     The text type.
        /// </summary>
        TextType, 

        /// <summary>
        ///     The is sequence.
        /// </summary>
        IsSequence, 

        /// <summary>
        ///     The min length.
        /// </summary>
        MinLength, 

        /// <summary>
        ///     The max length.
        /// </summary>
        MaxLength, 

        /// <summary>
        ///     The start value.
        /// </summary>
        StartValue, 

        /// <summary>
        ///     The end value.
        /// </summary>
        EndValue, 

        /// <summary>
        ///     The interval.
        /// </summary>
        Interval, 

        /// <summary>
        ///     The time interval.
        /// </summary>
        TimeInterval, 

        /// <summary>
        ///     The decimals.
        /// </summary>
        Decimals, 

        /// <summary>
        ///     The pattern.
        /// </summary>
        Pattern
    }
}