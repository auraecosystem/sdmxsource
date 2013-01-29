// --------------------------------------------------------------------------------------------------------------------
// <copyright file="RESTStructureQueryManager.cs" company="EUROSTAT">
//   TODO
// </copyright>
// <summary>
//   The REST Structure Query Manager is responsible for sending a REST query message to a REST Url
// </summary>
// --------------------------------------------------------------------------------------------------------------------

namespace Org.Sdmxsource.Sdmx.Api.Manager.Retrieval.Webservive
{
    #region Using directives

    using Org.Sdmxsource.Sdmx.Api.Model.Objects;
    using Org.Sdmxsource.Sdmx.Api.Model.Objects.Reference;

    #endregion

    /// <summary>
    ///     The REST Structure Query Manager is responsible for sending a REST query message to a REST Url
    /// </summary>
    public interface RESTStructureQueryManager
    {
        #region Public Methods and Operators

        /// <summary>
        /// Brokers a Structure Query to the REST Url returning the resulting SdmxBeans
        /// </summary>
        /// <param name="query">
        /// The query.
        /// </param>
        /// <param name="RESTUrl">
        /// The REST Url.
        /// </param>
        /// <returns>
        /// The <see cref="ISdmxObjects"/> .
        /// </returns>
        ISdmxObjects BrokerStructureQuery(IStructureQuery query, string RESTUrl);

        #endregion
    }
}