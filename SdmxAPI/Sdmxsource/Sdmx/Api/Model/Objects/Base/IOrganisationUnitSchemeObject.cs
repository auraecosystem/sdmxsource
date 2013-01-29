// --------------------------------------------------------------------------------------------------------------------
// <copyright file="IOrganisationUnitSchemeObject.cs" company="EUROSTAT">
//   TODO
// </copyright>
// <summary>
//   Represents an SDMX OrganisationUnitScheme
// </summary>
// --------------------------------------------------------------------------------------------------------------------

namespace Org.Sdmxsource.Sdmx.Api.Model.Objects.Base
{
    #region Using directives

    using Org.Sdmxsource.Sdmx.Api.Model.Mutable.Base;

    #endregion

    /// <summary>
    ///     Represents an SDMX OrganisationUnitScheme
    /// </summary>
    public interface IOrganisationUnitSchemeObject : IItemSchemeObject<IOrganisationUnit>
    {
        #region Public Properties

        /// <summary>
        ///     Gets an mutable representation of itself
        /// </summary>
        new IOrganisationUnitSchemeMutableObject MutableInstance { get; }

        #endregion
    }
}