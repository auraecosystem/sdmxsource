// -----------------------------------------------------------------------
// <copyright file="ISdmxMutableSubscriptionPersistenceManager.cs" company="EUROSTAT">
//   Date Created : 2016-03-10
//   Copyright (c) 2009, 2016 by the European Commission, represented by Eurostat.   All rights reserved.
// Licensed under the EUPL, Version 1.1 or – as soon they
// will be approved by the European Commission - subsequent
// versions of the EUPL (the "Licence");
// You may not use this work except in compliance with the
// Licence.
// You may obtain a copy of the Licence at:
// https://joinup.ec.europa.eu/software/page/eupl 
// Unless required by applicable law or agreed to in
// writing, software distributed under the Licence is
// distributed on an "AS IS" basis,
// WITHOUT WARRANTIES OR CONDITIONS OF ANY KIND, either
// express or implied.
// See the Licence for the specific language governing
// permissions and limitations under the Licence.
// </copyright>
// -----------------------------------------------------------------------
namespace Org.Sdmxsource.Sdmx.Api.Manager.Persist.Mutable
{
    #region Using directives

    using Org.Sdmxsource.Sdmx.Api.Model.Mutable.Registry;

    #endregion

    /// <summary>
    ///     Saves and deletes subscriptions
    /// </summary>
    public interface ISdmxMutableSubscriptionPersistenceManager
    {
        /// <summary>
        ///     Deletes the subscription
        /// </summary>
        /// <param name="subscriptionMutableObject">
        ///     The SubscriptionMutableObject
        /// </param>
        void DeleteSubscription(ISubscriptionMutableObject subscriptionMutableObject);

        /// <summary>
        ///     Stores the subscription and returns a copy of the stored instance, in mutable form
        /// </summary>
        /// <param name="subscriptionMutableObject">
        ///     The SubscriptionMutableObject
        /// </param>
        /// <returns>
        ///     The <see cref="ISubscriptionMutableObject" /> .
        /// </returns>
        ISubscriptionMutableObject SaveSubscription(ISubscriptionMutableObject subscriptionMutableObject);
    }
}