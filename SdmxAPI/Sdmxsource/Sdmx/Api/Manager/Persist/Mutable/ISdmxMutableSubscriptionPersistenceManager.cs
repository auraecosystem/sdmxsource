// --------------------------------------------------------------------------------------------------------------------
// <copyright file="ISdmxMutableSubscriptionPersistenceManager.cs" company="EUROSTAT">
//   TODO
// </copyright>
// <summary>
//   The SdmxMutableSubscriptionPersistenceManager interface.
// </summary>
// --------------------------------------------------------------------------------------------------------------------

namespace Org.Sdmxsource.Sdmx.Api.Manager.Persist.Mutable
{
    #region Using directives

    using Org.Sdmxsource.Sdmx.Api.Model.Mutable.Registry;

    #endregion

    /// <summary>
    ///     The SdmxMutableSubscriptionPersistenceManager interface.
    /// </summary>
    public interface ISdmxMutableSubscriptionPersistenceManager
    {
        #region Public Methods and Operators

        /// <summary>
        /// Deletes the subscription
        /// </summary>
        /// <param name="subscriptionMutableObject">The SubscriptionMutableObject
        /// </param>
        void DeleteSubscription(ISubscriptionMutableObject subscriptionMutableObject);

        /// <summary>
        /// Stores the subscription and returns a copy of the stored instance, in mutable form
        /// </summary>
        /// <param name="subscriptionMutableObject">The SubscriptionMutableObject
        /// </param>
        /// <returns>
        /// The <see cref="ISubscriptionMutableObject"/> .
        /// </returns>
        ISubscriptionMutableObject SaveSubscription(ISubscriptionMutableObject subscriptionMutableObject);

        #endregion
    }
}