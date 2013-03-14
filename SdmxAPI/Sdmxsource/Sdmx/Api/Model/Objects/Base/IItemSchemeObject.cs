// --------------------------------------------------------------------------------------------------------------------
// <copyright file="IItemSchemeObject.cs" company="EUROSTAT">
//   TODO
// </copyright>
// <summary>
//   An ItemScheme contains a list of items
// </summary>
// --------------------------------------------------------------------------------------------------------------------

namespace Org.Sdmxsource.Sdmx.Api.Model.Objects.Base
{
    #region Using directives

    using System.Collections.Generic;

    #endregion

    /// <summary>
    /// An ItemScheme contains a list of items
    /// </summary>
    /// <typeparam name="T">
    /// The item type. Which is a <see cref="IItemObject"/> based class
    /// </typeparam>
    public interface IItemSchemeObject<out T> : IMaintainableObject
        where T : IItemObject
    {
        #region Public Properties

        /// <summary>
        ///     Gets the list of items contained within this scheme.
        ///     <p />
        ///     <b>NOTE</b>The list is a copy so modify the returned set will not
        ///     be reflected in the IItemSchemeObject instance
        /// </summary>
        //// TODO Use ReadOnlyCollection<T> to avoid copying the list.
        IEnumerable<T> Items { get; } 

        /// <summary>
        ///     Gets a value indicating whether this is a partial item scheme.
        ///     Gets a value indicating whether the is a partial item scheme.
        /// </summary>
        bool Partial { get; }

        #endregion
    }
}