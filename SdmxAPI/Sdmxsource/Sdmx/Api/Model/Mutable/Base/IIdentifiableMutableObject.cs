// --------------------------------------------------------------------------------------------------------------------
// <copyright file="IIdentifiableMutableObject.cs" company="EUROSTAT">
//   TODO
// </copyright>
// <summary>
//   The IdentifiableMutableObject interface.
// </summary>
// --------------------------------------------------------------------------------------------------------------------

namespace Org.Sdmxsource.Sdmx.Api.Model.Mutable.Base
{
    using System;

    /// <summary>
    ///     The IdentifiableMutableObject interface.
    /// </summary>
    public interface IIdentifiableMutableObject : IAnnotableMutableObject
    {
        #region Public Properties

        /// <summary>
        ///     Gets or sets the id.
        /// </summary>
        string Id { get; set; }

        /// <summary>
        ///     Gets or sets the uri.
        /// </summary>
        Uri Uri { get; set; }

        /// <summary>
        ///     Gets the urn.
        /// </summary>
        Uri Urn { get; }

        #endregion
    }
}