// --------------------------------------------------------------------------------------------------------------------
// <copyright file="IAgencySchemeMutableObject.cs" company="EUROSTAT">
//   TODO
// </copyright>
// <summary>
//   The AgencySchemeMutableObject interface.
// </summary>
// --------------------------------------------------------------------------------------------------------------------

namespace Org.Sdmxsource.Sdmx.Api.Model.Mutable.Base
{
    #region Using directives

    using Org.Sdmxsource.Sdmx.Api.Model.Objects.Base;

    #endregion

    /// <summary>
    ///     The AgencySchemeMutableObject interface.
    /// </summary>
    public interface IAgencySchemeMutableObject : IOrganisationSchemeMutableObject<IAgency, IAgencyScheme, IAgencyMutableObject>
    {
        #region Public Properties

        /// <summary>
        ///     Gets the immutable instance.
        /// </summary>
        new IAgencyScheme ImmutableInstance { get; }

        #endregion
    }
}