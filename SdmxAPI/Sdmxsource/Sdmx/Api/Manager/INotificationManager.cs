// --------------------------------------------------------------------------------------------------------------------
// <copyright file="INotificationManager.cs" company="EUROSTAT">
//   TODO
// </copyright>
// <summary>
//   Contains methods for sending notification messages
// </summary>
// --------------------------------------------------------------------------------------------------------------------

namespace Org.Sdmxsource.Sdmx.Api.Manager
{
    #region Using directives

    using System.Collections.Generic;

    using Org.Sdmxsource.Sdmx.Api.Constants;
    using Org.Sdmxsource.Sdmx.Api.Model.Objects.Base;
    using Org.Sdmxsource.Sdmx.Api.Model.Objects.Registry;

    #endregion

    /// <summary>
    ///     Contains methods for sending notification messages
    /// </summary>
    public interface INotificationManager
    {
        #region Public Methods and Operators

        /// <summary>
        /// Sends a notification for each subscription that matches the registration - runs in its own thread, handles its own exceptions
        /// </summary>
        /// <param name="registration">The registration object. </param>
        /// <param name="action"> The action. </param>
        void SendRegistrationNotification(IRegistrationObject registration, DatasetAction action);

        /// <summary>
        /// Sends a notification for each subscription that matches the structure - runs in its own thread, handles its own exceptions
        /// </summary>
        /// <param name="newStructures">The structure collection. </param>
        /// <param name="action"> The action. </param>
        void SendStructureNotification(ICollection<IMaintainableObject> newStructures, DatasetAction action);

        #endregion
    }
}