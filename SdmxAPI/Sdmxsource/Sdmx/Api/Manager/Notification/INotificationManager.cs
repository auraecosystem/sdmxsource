// -----------------------------------------------------------------------
// <copyright file="INotificationManager.cs" company="">
// TODO: Update copyright text.
// </copyright>
// -----------------------------------------------------------------------

namespace Org.Sdmxsource.Sdmx.Api.Manager.Notification
{
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using System.Text;

    using Org.Sdmxsource.Sdmx.Api.Model.Objects;

    /// <summary>
    /// Used to performed notifications of events for Subscriptions
    /// </summary>
    public interface INotificationManager
    {
        
        /// <summary>
        /// Sends notifications for each subscription that matches the structure - handles its own exceptions
        /// </summary>
        /// <param name="sdmxObjects">New Structures</param>
        void SendNotification(ISdmxObjects sdmxObjects);
    }
}
