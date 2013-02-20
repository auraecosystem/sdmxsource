// --------------------------------------------------------------------------------------------------------------------
// <copyright file="IOrganisation.cs" company="EUROSTAT">
//   TODO
// </copyright>
// <summary>
//   Represents an SDMX organisation such as an Agency, DataProvider or DataConsumer
// </summary>
// --------------------------------------------------------------------------------------------------------------------

namespace Org.Sdmxsource.Sdmx.Api.Model.Objects.Base
{
    using System.Collections.Generic;

    /// <summary>
    ///     Represents an SDMX organisation such as an Agency, DataProvider or DataConsumer
    /// </summary>
    public interface IOrganisation : IItemObject
    {
        /// <summary>
        /// Gets a list of contacts for the organisation
        /// </summary>
        IList<IContact> Contacts { get; }
    }
}