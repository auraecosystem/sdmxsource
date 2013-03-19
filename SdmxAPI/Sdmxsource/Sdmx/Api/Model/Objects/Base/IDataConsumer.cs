// --------------------------------------------------------------------------------------------------------------------
// <copyright file="IDataConsumer.cs" company="EUROSTAT">
//   TODO
// </copyright>
// <summary>
//   Represents an SDMX DataConsumer
// </summary>
// --------------------------------------------------------------------------------------------------------------------

namespace Org.Sdmxsource.Sdmx.Api.Model.Objects.Base
{
    /// <summary>
    ///     Represents an SDMX DataConsumer
    /// </summary>
    public interface IDataConsumer : IOrganisation
    {
        /// <summary>
        /// Gets the Maintainable Parent
        /// </summary>
        new IDataConsumerScheme MaintainableParent { get; }
    }
}