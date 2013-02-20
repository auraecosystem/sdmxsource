// --------------------------------------------------------------------------------------------------------------------
// <copyright file="IDataProvider.cs" company="EUROSTAT">
//   TODO
// </copyright>
// <summary>
//   Represents an SDMX Data Provider
// </summary>
// --------------------------------------------------------------------------------------------------------------------

namespace Org.Sdmxsource.Sdmx.Api.Model.Objects.Base
{
    /// <summary>
    ///     Represents an SDMX Data Provider
    /// </summary>
    public interface IDataProvider : IOrganisation, IConstrainableObject
    {
        /// <summary>
        /// 
        /// </summary>
        new IDataProviderScheme MaintainableParent { get; }
    }
}