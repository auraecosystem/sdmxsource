// --------------------------------------------------------------------------------------------------------------------
// <copyright file="IDataProviderScheme.cs" company="EUROSTAT">
//   TODO
// </copyright>
// <summary>
//   Represents an SDMX Data Proivder Scheme
// </summary>
// --------------------------------------------------------------------------------------------------------------------

namespace Org.Sdmxsource.Sdmx.Api.Model.Objects.Base
{
    #region Using directives

    using Org.Sdmxsource.Sdmx.Api.Model.Mutable.Base;

    #endregion

    /// <summary>
    ///     Represents an SDMX Data Provider Scheme
    /// </summary>
    public interface IDataProviderScheme : IOrganisationScheme<IDataProviderSchemeMutableObject>
    {
        #region Public Properties

        /// <summary>
        ///     Gets a representation of itself in a @object which can be modified, modifications to the mutable @object
        ///     are not reflected in the instance of the IMaintainableObject.
        /// </summary>
        /// <value> </value>
        new IDataProviderSchemeMutableObject MutableInstance { get; }

        #endregion
    }
}