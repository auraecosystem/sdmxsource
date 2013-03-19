// --------------------------------------------------------------------------------------------------------------------
// <copyright file="IParty.cs" company="EUROSTAT">
//   TODO
// </copyright>
// <summary>
//   A party represents a individual or group and can have additional contact information
// </summary>
// --------------------------------------------------------------------------------------------------------------------

namespace Org.Sdmxsource.Sdmx.Api.Model.Header
{
    #region Using directives

    using System.Collections.Generic;

    using Org.Sdmxsource.Sdmx.Api.Model.Objects.Base;

    #endregion

    /// <summary>
    ///     A party represents a individual or group and can have additional contact information
    /// </summary>
    public interface IParty
    {
        #region Public Properties

        /// <summary>
        ///     Gets the contacts.
        /// </summary>
        IList<IContact> Contacts { get; }

        /// <summary>
        ///     Gets the id.
        /// </summary>
        string Id { get; }

        /// <summary>
        ///     Gets the name.
        /// </summary>
        IList<ITextTypeWrapper> Name { get; }

        /// <summary>
        ///     Gets the time zone.
        /// </summary>
        string TimeZone { get; }

        #endregion
    }
}