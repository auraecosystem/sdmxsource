// --------------------------------------------------------------------------------------------------------------------
// <copyright file="IDataConsumerScheme.cs" company="EUROSTAT">
//   TODO
// </copyright>
// <summary>
//   Represents an SDMX Data Consumer Scheme
// </summary>
// --------------------------------------------------------------------------------------------------------------------

namespace Org.Sdmxsource.Sdmx.Api.Model.Objects.Base
{
    #region Using directives

    using Org.Sdmxsource.Sdmx.Api.Model.Mutable.Base;

    #endregion

    /// <summary>
    ///     Represents an SDMX Data Consumer Scheme
    /// </summary>
    public interface IDataConsumerScheme : IOrganisationScheme<IDataConsumerSchemeMutableObject>
    {
        #region Public Properties

        /// <summary>
        ///     Gets a representation of itself in a @object which can be modified, modifications to the mutable @object
        ///     are not reflected in the instance of the IMaintainableObject.
        /// </summary>
        /// <value> </value>
        new IDataConsumerSchemeMutableObject MutableInstance { get; }

        #endregion
    }
}