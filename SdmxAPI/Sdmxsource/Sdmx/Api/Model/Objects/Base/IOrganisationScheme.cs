// --------------------------------------------------------------------------------------------------------------------
// <copyright file="IOrganisationScheme.cs" company="EUROSTAT">
//   TODO
// </copyright>
// <summary>
//   Represents a SDMX OrganisationScheme
// </summary>
// --------------------------------------------------------------------------------------------------------------------

namespace Org.Sdmxsource.Sdmx.Api.Model.Objects.Base
{
    /// <summary>
    /// Represents a SDMX OrganisationScheme
    /// </summary>
    /// <typeparam name="T">
    /// Type of IOrganisation. 
    /// </typeparam>
    public interface IOrganisationScheme<T> : IItemSchemeObject<T>
        where T : IOrganisation
    {
    }
}