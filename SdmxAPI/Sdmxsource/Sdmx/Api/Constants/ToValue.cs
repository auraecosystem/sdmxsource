// --------------------------------------------------------------------------------------------------------------------
// <copyright file="ToValue.cs" company="EUROSTAT">
//   TODO
// </copyright>
// <summary>
//   The to value.
// </summary>
// --------------------------------------------------------------------------------------------------------------------

namespace Org.Sdmxsource.Sdmx.Api.Constants
{
    /// <summary>
    ///     The to value.
    /// </summary>
    public enum ToValue
    {
        /// <summary>
        ///     Null value; Can be used to check if the value is not set;
        /// </summary>
        Null = 0, 

        /// <summary>
        ///     The value.
        /// </summary>
        Value, 

        /// <summary>
        ///     The name.
        /// </summary>
        Name, 

        /// <summary>
        ///     The description.
        /// </summary>
        Description
    }
}