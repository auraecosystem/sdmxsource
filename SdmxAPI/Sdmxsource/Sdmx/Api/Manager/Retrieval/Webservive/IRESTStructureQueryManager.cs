// --------------------------------------------------------------------------------------------------------------------
// <copyright file="IRESTStructureQueryManager.cs" company="EUROSTAT">
//   TODO
// </copyright>
// <summary>
//   The REST Structure Query Manager is responsible for sending a REST query message to a REST Uri
// </summary>
// --------------------------------------------------------------------------------------------------------------------

namespace Org.Sdmxsource.Sdmx.Api.Manager.Retrieval.Webservive
{
    #region Using directives

    using System;

    using Org.Sdmxsource.Sdmx.Api.Model.Objects;
    using Org.Sdmxsource.Sdmx.Api.Model.Objects.Reference;

    #endregion

    /// <summary>
    ///     The REST Structure Query Manager is responsible for sending a REST query message to a REST Uri
    /// </summary>
    public interface IRestStructureQueryManager
    {
        #region Public Methods and Operators

        /// <summary>
        /// Brokers a Structure Query to the REST Uri returning the resulting SdmxObjects
        /// </summary>
        /// <param name="query">
        /// The query.
        /// </param>
        /// <param name="restUrl">
        /// The REST Uri.
        /// </param>
        /// <returns>
        /// The <see cref="ISdmxObjects"/> .
        /// </returns>
        ISdmxObjects BrokerStructureQuery(IStructureQuery query, Uri restUrl);

        #endregion
    }
}