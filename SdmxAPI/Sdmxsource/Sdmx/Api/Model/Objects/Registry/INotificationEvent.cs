// -----------------------------------------------------------------------
// <copyright file="INotificationEvent.cs" company="EUROSTAT">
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
namespace Org.Sdmxsource.Sdmx.Api.Model.Objects.Registry
{
    #region Using directives

    using System;

    using Org.Sdmxsource.Sdmx.Api.Constants;

    #endregion

    /// <summary>
    ///     Defines a notification event sent out from a registry.  The notification contains reference to the
    ///     attachmentConstraint that
    ///     caused the notification to occur.  In the case of an identifiable the attachmentConstraint urn is provided, from
    ///     which the attachmentConstraint
    ///     can be queries.  In the case of a Registration, which has no URN the registration itself is sent inside the
    ///     NotificationEvent.
    /// </summary>
    public interface INotificationEvent
    {
        /// <summary>
        ///     Gets the action on the attachmentConstraint that this event was triggered from
        /// </summary>
        /// <value> </value>
        DatasetAction Action { get; }

        /// <summary>
        ///     Gets the time that the event was created
        /// </summary>
        /// <value> </value>
        DateTime? EventTime { get; }

        /// <summary>
        ///     Gets the structures contained in this subscription
        /// </summary>
        /// <value> </value>
        ISdmxObjects Objects { get; }

        /// <summary>
        ///     Gets the urn of the attachmentConstraint that caused the notification event to be created (no applicable for
        ///     registrations)
        /// </summary>
        /// <value> </value>
        Uri ObjectUrn { get; }

        /// <summary>
        ///     Gets the Registration that triggered this event.  This can be null if it was not a registration that triggered the
        ///     event.
        /// </summary>
        /// <value> </value>
        IRegistrationObject Registration { get; }

        /// <summary>
        ///     Gets the urn of the subscription that this notification event was triggered from
        /// </summary>
        /// <value> </value>
        Uri SubscriptionUrn { get; }
    }
}