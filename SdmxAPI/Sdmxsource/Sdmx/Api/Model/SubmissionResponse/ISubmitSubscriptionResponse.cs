// --------------------------------------------------------------------------------------------------------------------
// <copyright file="ISubmitSubscriptionResponse.cs" company="EUROSTAT">
//   TODO
// </copyright>
// <summary>
//   The SubmitSubscriptionResponse interface.
// </summary>
// --------------------------------------------------------------------------------------------------------------------

namespace Org.Sdmxsource.Sdmx.Api.Model.SubmissionResponse
{
    /// <summary>
    ///     Response from a SDMX Registry for a Subscription submission
    /// </summary>
    public interface ISubmitSubscriptionResponse : ISubmitStructureResponse
    {
        #region Public Properties

        /// <summary>
        ///     Gets the id that the subscriber assigned to the subscription
        /// </summary>
        /// <value> </value>
        string SubscriberAssignedId { get; }

        #endregion
    }
}