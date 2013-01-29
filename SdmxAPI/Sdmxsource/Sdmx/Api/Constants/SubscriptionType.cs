// --------------------------------------------------------------------------------------------------------------------
// <copyright file="SubscriptionType.cs" company="EUROSTAT">
//   TODO
// </copyright>
// <summary>
//   The subscription type.
// </summary>
// --------------------------------------------------------------------------------------------------------------------

namespace Org.Sdmxsource.Sdmx.Api.Constants
{
    /// <summary>
    ///     The subscription type.
    /// </summary>
    public enum SubscriptionType
    {
        /// <summary>
        ///     The data registration.
        /// </summary>
        DataRegistration, 

        /// <summary>
        ///     The metadata registration.
        /// </summary>
        MetadataRegistration, 

        /// <summary>
        ///     The structure.
        /// </summary>
        Structure
    }

    /// <summary>
    ///     The subscription Object constants.
    /// </summary>
    public static class SubscriptionBeanConstants
    {
        #region Constants

        /// <summary>
        ///     The wildcard.
        /// </summary>
        public const string Wildcard = "%";

        #endregion
    }
}