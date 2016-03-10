// -----------------------------------------------------------------------
// <copyright file="ISdmxSubscriptionRetrievalManager.cs" company="EUROSTAT">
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
namespace Org.Sdmxsource.Sdmx.Api.Manager.Retrieval
{
    #region Using directives

    using System.Collections.Generic;

    using Org.Sdmxsource.Sdmx.Api.Constants;
    using Org.Sdmxsource.Sdmx.Api.Exception;
    using Org.Sdmxsource.Sdmx.Api.Model.Objects.Base;
    using Org.Sdmxsource.Sdmx.Api.Model.Objects.Reference;
    using Org.Sdmxsource.Sdmx.Api.Model.Objects.Registry;

    #endregion

    /// <summary>
    ///     Manages the retrieval of subscriptions
    /// </summary>
    public interface ISdmxSubscriptionRetrievalManager
    {
        /// <summary>
        ///     Gets all the subscription count in the system..
        /// </summary>
        /// <value>
        ///     The subscription count.
        /// </value>
        int SubscriptionCount { get; }

        /// <summary>
        ///     Gets a set of all the subscriptions which are owned by the a given organisation.
        ///     <p />
        ///     Gets an empty set if no subscriptions are found
        /// </summary>
        /// <param name="organisation">
        ///     The organisation.
        /// </param>
        /// <returns>
        ///     The <see cref="ISet{ISubscriptionObject}" /> .
        /// </returns>
        ISet<ISubscriptionObject> GetSubscriptions(IOrganisation organisation);

        /// <summary>
        ///     Gets a set of all the subscriptions for a given organisation (Data Consumer, Data Provider or Agency)
        /// </summary>
        /// <param name="organisationReference">
        ///     this will be validated that the reference is to a data consumer, and it a full reference (contains all reference
        ///     parameters)
        /// </param>
        /// <returns>
        ///     The <see cref="ISet{ISubscriptionObject}" /> .
        /// </returns>
        /// <exception cref="CrossReferenceException">
        ///     if the IStructureReference does not reference a valid Organisation
        /// </exception>
        ISet<ISubscriptionObject> GetSubscriptions(IStructureReference organisationReference);

        /// <summary>
        ///     Gets a set of subscriptions of the given type for the trigger identifiable
        /// </summary>
        /// <param name="identifiableObject">The identifiable that triggers this event </param>
        /// <param name="subscriptionType">This defines the type of subscriptions to return </param>
        /// <returns>The subscription object</returns>
        ISet<ISubscriptionObject> GetSubscriptionsForEvent(
            IIdentifiableObject identifiableObject, 
            SubscriptionType subscriptionType);
    }
}