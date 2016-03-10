// -----------------------------------------------------------------------
// <copyright file="IItemSchemeMutableObject.cs" company="EUROSTAT">
//   Date Created : 2016-03-10
//   Copyright (c) 2009, 2016 by the European Commission, represented by Eurostat.   All rights reserved.
// Licensed under the EUPL, Version 1.1 or – as soon they
// will be approved by the European Commission - subsequent
// versions of the EUPL (the "Licence");
// You may not use this work except in compliance with the
// Licence.
// You may obtain a copy of the Licence at:
// https://joinup.ec.europa.eu/software/page/eupl 
// Unless required by applicable law or agreed to in
// writing, software distributed under the Licence is
// distributed on an "AS IS" basis,
// WITHOUT WARRANTIES OR CONDITIONS OF ANY KIND, either
// express or implied.
// See the Licence for the specific language governing
// permissions and limitations under the Licence.
// </copyright>
// -----------------------------------------------------------------------
namespace Org.Sdmxsource.Sdmx.Api.Model.Mutable.Base
{
    #region Using directives

    using System.Collections.Generic;

    #endregion

    /// <summary>
    ///     The ItemSchemeMutableObject interface.
    /// </summary>
    /// <typeparam name="T">
    ///     Generic type parameter.
    /// </typeparam>
    public interface IItemSchemeMutableObject<T> : IMaintainableMutableObject
        where T : IItemMutableObject
    {
        /// <summary>
        ///     Gets or sets a value indicating whether it is partial.
        /// </summary>
        bool IsPartial { get; set; }

        /// <summary>
        ///     Gets the list of items, this can be null.
        /// </summary>
        IList<T> Items { get; }

        /// <summary>
        ///     Adds the item to the list of items, creates a list if it does not already exist.
        /// </summary>
        /// <param name="item">The item.</param>
        void AddItem(T item);

        /// <summary>
        ///     Creates an item and adds it to the scheme
        /// </summary>
        /// <param name="id">The id to set</param>
        /// <param name="name">The name to set in the 'en' lang</param>
        /// <returns>The created item</returns>
        T CreateItem(string id, string name);

        /// <summary>
        ///     Removes the item with the given id, if it exists.
        /// </summary>
        /// <param name="id">The unique identifier.</param>
        /// <returns>true if the item was successfully removed, false otherwise</returns>
        bool RemoveItem(string id);
    }
}