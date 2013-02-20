// --------------------------------------------------------------------------------------------------------------------
// <copyright file="IAgency.cs" company="EUROSTAT">
//   TODO
// </copyright>
// <summary>
//   Represents an SDMX Agency
// </summary>
// --------------------------------------------------------------------------------------------------------------------

namespace Org.Sdmxsource.Sdmx.Api.Model.Objects.Base
{
    /// <summary>
    ///     Represents an SDMX Agency
    /// </summary>
    public interface IAgency : IOrganisation
    {
        #region Public Properties

        /// <summary>
        ///     Gets the id of the agency scheme concatenated with the id of the agency, for all agencies that are not in the default scheme.
        ///     If an Agency is in the default scheme, this method will just return the agencies' id.
        /// </summary>
        /// <value> </value>
        string FullId { get; }

        /// <summary>
        /// Gets the Maintainable Parent
        /// </summary>
        IAgencyScheme GetMaintainableParent { get; }

        #endregion
    }
}