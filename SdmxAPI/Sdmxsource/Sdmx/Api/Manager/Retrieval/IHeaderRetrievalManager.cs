// --------------------------------------------------------------------------------------------------------------------
// <copyright file="IHeaderRetrievalManager.cs" company="EUROSTAT">
//   TODO
// </copyright>
// <summary>
//   Implementations of this interface are responsible for supplying details that can be used to construct a header
// </summary>
// --------------------------------------------------------------------------------------------------------------------

namespace Org.Sdmxsource.Sdmx.Api.Manager.Retrieval
{
    #region Using directives

    using Org.Sdmxsource.Sdmx.Api.Model.Header;

    #endregion

    /// <summary>
    ///     Implementations of this interface are responsible for supplying details that can be used to construct a header
    /// </summary>
    public interface IHeaderRetrievalManager
    {
        #region Public Properties

        /// <summary>
        ///     Gets a header object
        /// </summary>
        /// <value> </value>
        IHeader Header { get; }

        #endregion
    }
}