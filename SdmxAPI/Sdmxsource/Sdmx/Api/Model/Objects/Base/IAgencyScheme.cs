// --------------------------------------------------------------------------------------------------------------------
// <copyright file="IAgencyScheme.cs" company="EUROSTAT">
//   TODO
// </copyright>
// <summary>
//   Represents an SDMX AgencyScheme
// </summary>
// --------------------------------------------------------------------------------------------------------------------

namespace Org.Sdmxsource.Sdmx.Api.Model.Objects.Base
{
    #region Using directives

    using Org.Sdmxsource.Sdmx.Api.Model.Mutable.Base;

    #endregion

    /// <summary>
    ///     Represents an SDMX AgencyScheme
    /// </summary>
    public interface IAgencyScheme : IOrganisationScheme<IAgency>
    {
        #region Public Properties

        /// <summary>
        ///     Gets a value indicating whether the the agency Id of the scheme is that same as IAgencyScheme.DEFAULT_SCHEME
        /// </summary>
        bool DefaultScheme { get; }

        /// <summary>
        ///     Gets a representation of itself in a @object which can be modified, modifications to the mutable @object
        ///     are not reflected in the instance of the IMaintainableObject.
        /// </summary>
        /// <value> </value>
        IAgencySchemeMutableObject MutableInstance { get; }

        #endregion
    }
}