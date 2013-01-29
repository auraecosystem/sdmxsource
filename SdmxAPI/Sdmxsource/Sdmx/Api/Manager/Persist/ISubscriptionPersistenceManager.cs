// --------------------------------------------------------------------------------------------------------------------
// <copyright file="ISubscriptionPersistenceManager.cs" company="EUROSTAT">
//   TODO
// </copyright>
// <summary>
//   Manages the persistence of subscription notifications
// </summary>
// --------------------------------------------------------------------------------------------------------------------

namespace Org.Sdmxsource.Sdmx.Api.Manager.Persist
{
    #region Using directives

    using System.Collections.Generic;

    using Org.Sdmxsource.Sdmx.Api.Model.Objects.Registry;

    #endregion

    /// <summary>
    ///     Manages the persistence of subscription notifications
    /// </summary>
    public interface ISubscriptionPersistenceManager
    {
        #region Public Methods and Operators

        /// <summary>
        /// Deletes a subscription message
        /// </summary>
        /// <param name="subscription"> The subscription collection. </param>
        void DeleteSubscriptions(ICollection<ISubscriptionObject> subscription);

        /// <summary>
        /// Saves a subscription message
        /// </summary>
        /// <param name="subscription">The subscription collection. </param>
        void SaveSubscriptions(ICollection<ISubscriptionObject> subscription);

        #endregion
    }
}