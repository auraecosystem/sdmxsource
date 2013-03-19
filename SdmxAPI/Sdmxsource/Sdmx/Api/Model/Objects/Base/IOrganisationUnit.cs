// --------------------------------------------------------------------------------------------------------------------
// <copyright file="IOrganisationUnit.cs" company="EUROSTAT">
//   TODO
// </copyright>
// <summary>
//   Represents an SDMX OrganisationUnit
// </summary>
// --------------------------------------------------------------------------------------------------------------------

namespace Org.Sdmxsource.Sdmx.Api.Model.Objects.Base
{
    /// <summary>
    ///     Represents an SDMX OrganisationUnit
    /// </summary>
    public interface IOrganisationUnit : IOrganisation
    {
        /// <summary>
        /// Gets the parent organisation unit
        /// </summary>
        string ParentUnit { get; }

        /// <summary>
        /// Gets true if getParentUnit returns a not null object
        /// </summary>
        bool HasParentUnit { get; }
    }
}