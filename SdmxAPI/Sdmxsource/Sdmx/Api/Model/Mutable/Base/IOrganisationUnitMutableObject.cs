// --------------------------------------------------------------------------------------------------------------------
// <copyright file="IOrganisationUnitMutableObject.cs" company="EUROSTAT">
//   TODO
// </copyright>
// <summary>
//   The OrganisationUnitMutableObject interface.
// </summary>
// --------------------------------------------------------------------------------------------------------------------

namespace Org.Sdmxsource.Sdmx.Api.Model.Mutable.Base
{
    /// <summary>
    ///     The OrganisationUnitMutableObject interface.
    /// </summary>
    public interface IOrganisationUnitMutableObject : IOrganisationMutableObject
    {
        /// <summary>
        /// Gets the id of the parent organisation unit, or null if there is none
        /// </summary>
        string ParentUnit { get; }
    }
}