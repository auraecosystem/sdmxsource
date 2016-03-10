// -----------------------------------------------------------------------
// <copyright file="SubscriptionObjectsBuilder.cs" company="EUROSTAT">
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
namespace Org.Sdmxsource.Sdmx.Structureparser.Builder.SubscriptionObjects
{
    using System.Collections.Generic;

    using Org.Sdmx.Resources.SdmxMl.Schemas.V21.Registry;
    using Org.Sdmxsource.Sdmx.Api.Model.Objects.Registry;
    using Org.Sdmxsource.Sdmx.SdmxObjects.Model.Objects.Registry;

    /// <summary>
    ///     This builds Subscription Notifications from base SDMX Subscription types.
    /// </summary>
    public class SubscriptionObjectsBuilder : ISubscriptionObjectsBuilder
    {
        /// <summary>
        ///     builds Subscription Notifications from base SDMX Subscription types.
        /// </summary>
        /// <param name="buildFrom">
        ///     The build from.
        /// </param>
        /// <returns>
        ///     Subscription Notifications from base SDMX Subscription types
        /// </returns>
        public virtual IList<ISubscriptionObject> Build(SubmitSubscriptionsRequestType buildFrom)
        {
            IList<ISubscriptionObject> returnList = new List<ISubscriptionObject>();

            /* foreach */
            foreach (SubscriptionRequestType subscription in buildFrom.SubscriptionRequest)
            {
                returnList.Add(new SubscriptionObjectCore(subscription.Subscription));
            }

            return returnList;
        }
    }
}