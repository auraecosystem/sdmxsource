// --------------------------------------------------------------------------------------------------------------------
// <copyright file="IQueryBuilder.cs" company="EUROSTAT">
//   TODO
// </copyright>
// <summary>
//   Builds Query reference objects from SDMX query messages.
//   The SDMX queries can be structure queries, registration queries or provision queries
// </summary>
// --------------------------------------------------------------------------------------------------------------------
namespace Org.Sdmxsource.Sdmx.Structureparser.Builder.Query
{
    using System.Collections.Generic;

    using Org.Sdmx.Resources.SdmxMl.Schemas.V10.message;
    using Org.Sdmx.Resources.SdmxMl.Schemas.V20.registry;
    using Org.Sdmxsource.Sdmx.Api.Model.Objects.Reference;

    /// <summary>
    ///     Builds Query reference objects from SDMX query messages.
    ///     The SDMX queries can be structure queries, registration queries or provision queries
    /// </summary>
    public interface IQueryBuilder
    {
        #region Public Methods and Operators

        /// <summary>
        /// Builds a list of structure references from a version 2.0 registry query structure request message
        /// </summary>
        /// <param name="queryStructureRequests">
        /// The Structure query
        /// </param>
        /// <returns>
        /// list of structure references
        /// </returns>
        IList<IStructureReference> Build(QueryStructureRequestType queryStructureRequests);

        /// <summary>
        /// Builds a list of provision references from a version 2.0 registry query registration request message
        /// </summary>
        /// <param name="queryRegistrationRequestType">
        /// The query Registration Request Type.
        /// </param>
        /// <returns>
        /// provision references
        /// </returns>
        IStructureReference Build(QueryRegistrationRequestType queryRegistrationRequestType);

        /// <summary>
        /// Builds a list of provision references from a version 2.1 registry query registration request message
        /// </summary>
        /// <param name="queryRegistrationRequestType">
        /// Query registration request type
        /// </param>
        /// <returns>
        /// provision references
        /// </returns>
        IStructureReference Build(
            Org.Sdmx.Resources.SdmxMl.Schemas.V21.Registry.QueryRegistrationRequestType queryRegistrationRequestType);

        /// <summary>
        /// Builds a list of provision references from a version 2.0 registry query provision request message
        /// </summary>
        /// <param name="queryProvisionRequestType">
        /// The query for provision
        /// </param>
        /// <returns>
        /// provision references
        /// </returns>
        IStructureReference Build(QueryProvisioningRequestType queryProvisionRequestType);

        /// <summary>
        /// Builds a list of structure references from a version 1.0 query message
        /// </summary>
        /// <param name="queryMessage">
        /// The query message
        /// </param>
        /// <returns>
        /// list of structure references
        /// </returns>
        IList<IStructureReference> Build(QueryMessageType queryMessage);

        /// <summary>
        /// Builds a list of structure references from a version 2.0 query message
        /// </summary>
        /// <param name="queryMessage">
        /// The query message
        /// </param>
        /// <returns>
        /// list of structure references
        /// </returns>
        IList<IStructureReference> Build(Org.Sdmx.Resources.SdmxMl.Schemas.V20.message.QueryMessageType queryMessage);

        #endregion
    }
}