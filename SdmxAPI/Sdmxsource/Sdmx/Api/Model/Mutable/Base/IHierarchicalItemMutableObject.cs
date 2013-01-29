// --------------------------------------------------------------------------------------------------------------------
// <copyright file="IHierarchicalItemMutableObject.cs" company="EUROSTAT">
//   TODO
// </copyright>
// <summary>
//   The HierarchicalItemMutableObject interface.
// </summary>
// --------------------------------------------------------------------------------------------------------------------

namespace Org.Sdmxsource.Sdmx.Api.Model.Mutable.Base
{
    #region Using directives

    using System.Collections.Generic;

    #endregion

    /// <summary>
    /// The HierarchicalItemMutableObject interface.
    /// </summary>
    /// <typeparam name="T">
    /// Type of IItemMutableObject.
    /// </typeparam>
    public interface IHierarchicalItemMutableObject<T> : IItemMutableObject
        where T : IItemMutableObject
    {
        #region Public Properties

        /// <summary>
        ///     Gets any child items, if non exist then an empty list is returned
        /// </summary>
        IList<T> Items { get; }

        #endregion

        #region Public Methods and Operators

        /// <summary>
        /// Adds an item
        /// </summary>
        /// <param name="item">
        /// The item 
        /// </param>
        void AddItem(T item);

        #endregion
    }
}