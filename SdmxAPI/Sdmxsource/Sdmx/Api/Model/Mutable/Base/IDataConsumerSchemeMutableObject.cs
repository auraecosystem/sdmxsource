// --------------------------------------------------------------------------------------------------------------------
// <copyright file="IDataConsumerSchemeMutableObject.cs" company="EUROSTAT">
//   TODO
// </copyright>
// <summary>
//   The DataConsumerSchemeMutableObject interface.
// </summary>
// --------------------------------------------------------------------------------------------------------------------

namespace Org.Sdmxsource.Sdmx.Api.Model.Mutable.Base
{
    #region Using directives

    using Org.Sdmxsource.Sdmx.Api.Model.Objects.Base;

    #endregion

    /// <summary>
    ///     The DataConsumerSchemeMutableObject interface.
    /// </summary>
    public interface IDataConsumerSchemeMutableObject : IOrganisationSchemeMutableObject<IDataConsumerScheme, IDataConsumerMutableObject>
    {
        #region Public Properties

        /// <summary>
        ///     Gets the immutable instance.
        /// </summary>
        new IDataConsumerScheme ImmutableInstance { get; }

        #endregion
    }
}