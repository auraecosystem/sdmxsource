// --------------------------------------------------------------------------------------------------------------------
// <copyright file="AttributeAssignmentStatus.cs" company="EUROSTAT">
//   TODO
// </copyright>
// <summary>
//   Contains the attribute assignment options of Optional and Mandatory
// </summary>
// --------------------------------------------------------------------------------------------------------------------

namespace Org.Sdmxsource.Sdmx.Api.Constants
{
    /// <summary>
    ///     Contains the attribute assignment options of Optional and Mandatory
    /// </summary>
    public enum AttributeAssignmentStatus
    {
        /// <summary>
        ///     Null value; Can be used to check if the value is not set;
        /// </summary>
        Null = 0, 

        /// <summary>
        ///     The mandatory.
        /// </summary>
        Mandatory, 

        /// <summary>
        ///     The conditional.
        /// </summary>
        Conditional
    }
}