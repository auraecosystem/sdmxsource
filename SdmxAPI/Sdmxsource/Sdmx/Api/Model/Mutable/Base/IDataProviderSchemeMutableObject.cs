// --------------------------------------------------------------------------------------------------------------------
// <copyright file="IDataProviderSchemeMutableObject.cs" company="EUROSTAT">
//   TODO
// </copyright>
// <summary>
//   The DataProviderSchemeMutableObject interface.
// </summary>
// --------------------------------------------------------------------------------------------------------------------

namespace Org.Sdmxsource.Sdmx.Api.Model.Mutable.Base
{
    #region Using directives

    using Org.Sdmxsource.Sdmx.Api.Model.Objects.Base;

    #endregion

    /// <summary>
    ///     The DataProviderSchemeMutableObject interface.
    /// </summary>
    public interface IDataProviderSchemeMutableObject : IOrganisationSchemeMutableObject<IDataProviderScheme, IDataProviderMutableObject>
    {
        #region Public Properties

        /// <summary>
        ///     Gets the immutable instance.
        /// </summary>
        new IDataProviderScheme ImmutableInstance { get; }

        #endregion
    }
}