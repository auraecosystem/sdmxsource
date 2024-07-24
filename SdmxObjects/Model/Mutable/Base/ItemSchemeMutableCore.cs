// -----------------------------------------------------------------------
// <copyright file="ItemSchemeMutableCore.cs" company="EUROSTAT">
//   Date Created : 2013-01-29
//   Copyright (c) 2012, 2016 by the European Union. 
//     All rights reserved. This program and the accompanying materials are made
//    available under the terms of the GNU Lesser General Public License v 3.0
//    which accompanies this distribution, and is available at
//    http://www.gnu.org/licenses/lgpl.html
//     This file is part of SdmxObjects.
//     SdmxObjects is free software: you can redistribute it and/or modify
//     it under the terms of the GNU Lesser General Public License as published by
//     the Free Software Foundation, either version 3 of the License, or
//     (at your option) any later version.
//     SdmxObjects is distributed in the hope that it will be useful,
//     but WITHOUT ANY WARRANTY; without even the implied warranty of
//     MERCHANTABILITY or FITNESS FOR A PARTICULAR PURPOSE.  See the
//     GNU Lesser General Public License for more details.
//     You should have received a copy of the GNU Lesser General Public License
//     along with SdmxObjects.  If not, see <http://www.gnu.org/licenses/>.
//     Contributors:
//     Metadata Technology - initial API and implementation
// </copyright>
// -----------------------------------------------------------------------
namespace Org.Sdmxsource.Sdmx.SdmxObjects.Model.Mutable.Base
{
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using Org.Sdmxsource.Sdmx.Api.Constants;
    using Org.Sdmxsource.Sdmx.Api.Model.Mutable.Base;
    using Org.Sdmxsource.Sdmx.Api.Model.Objects.Base;

    /// <summary>
    ///     The item scheme mutable core.
    /// </summary>
    /// <typeparam name="TItemMutable">
    ///     Generic type parameter type of: IItemMutableObject
    /// </typeparam>
    /// <typeparam name="TItem">
    ///     Generic type parameter type of: IItemObject
    /// </typeparam>
    /// <typeparam name="TScheme">
    ///     Generic type parameter type of: IItemSchemeObject
    /// </typeparam>
    [Serializable]
    public abstract class ItemSchemeMutableCore<TItemMutable, TItem, TScheme> : MaintainableMutableCore<TScheme>, 
                                                                                IItemSchemeMutableObject<TItemMutable>
        where TItemMutable : IItemMutableObject where TItem : IItemObject where TScheme : IItemSchemeObject<TItem>
    {
        /// <summary>
        ///     The _is partial.
        /// </summary>
        private bool _isPartial;

        /// <summary>
        /// Validity Type
        /// </summary>
        private ValidityType _validityType = ValidityType.STANDARD;
        /// <summary>
        ///     The _items.
        /// </summary>
        private IList<TItemMutable> _items;

        /// <summary>
        ///     Initializes a new instance of the <see cref="ItemSchemeMutableCore{TItemMutable,TItem,TScheme}" /> class.
        /// </summary>
        /// <param name="objTarget">
        ///     The agencySchemeMutable target.
        /// </param>
        protected ItemSchemeMutableCore(IItemSchemeObject<TItem> objTarget)
            : base(objTarget)
        {
            this._items = new List<TItemMutable>();
            this._isPartial = objTarget.Partial;
        }

        /// <summary>
        ///     Initializes a new instance of the <see cref="ItemSchemeMutableCore{TItemMutable,TItem,TScheme}" /> class.
        /// </summary>
        /// <param name="structureType">
        ///     The structure type.
        /// </param>
        protected ItemSchemeMutableCore(SdmxStructureType structureType)
            : base(structureType)
        {
            this._items = new List<TItemMutable>();
        }

        /// <summary>
        ///     Gets or sets a value indicating whether partial.
        /// </summary>
        public bool IsPartial
        {
            get
            {
                return this._isPartial;
            }

            set
            {
                this._isPartial = value;
            }
        }

        /// <summary>
        /// <inheritdoc/>
        /// </summary>
        public ValidityType ValidityType { get => _validityType; set => _validityType = value; }

        /// <summary>
        ///     Gets the items.
        /// </summary>
        public virtual IEnumerable<TItemMutable> Items
        {
            get
            {
                return this._items;
            }
        }

        /// <summary>
        ///     The add item.
        /// </summary>
        /// <param name="item">
        ///     The item.
        /// </param>
        public void AddItem(TItemMutable item)
        {
            if (this._items == null)
            {
                this._items = new List<TItemMutable>();
            }

            this._items.Add(item);
        }

        /// <summary>
        /// Add ItemMutable 
        /// </summary>
        /// <param name="item"></param>
        public void AddItem(IItemMutableObject item)
        {
            if (this._items == null)
            {
                this._items = new List<TItemMutable>();
            }

            this._items.Add((TItemMutable)item);
        }

        public void ClearItems()
        {
            if (this._items != null)
            {
                this._items.Clear();
            }
        }

        /// <summary>
        ///     Creates an item and adds it to the scheme
        /// </summary>
        /// <param name="id">The id to set</param>
        /// <param name="name">The name to set in the 'en' lang</param>
        /// <returns>
        ///     The created item
        /// </returns>
        public abstract TItemMutable CreateItem(string id, string name);

        /// <inheritdoc/>
        public TItemMutable GetItemById(string id)
        {
            if (Items == null)
            {
                return default;
            }

            return Items.FirstOrDefault(i => string.Equals(i.Id, id, StringComparison.Ordinal));
        }

        /// <summary>
        ///     Removes the item with the given id, if it exists.
        /// </summary>
        /// <param name="id">The unique identifier.</param>
        /// <returns>
        ///     true if the item was successfully removed, false otherwise
        /// </returns>
        public virtual bool RemoveItem(string id)
        {
            if (this._items != null && id != null)
            {
                TItemMutable item = default(TItemMutable);
                foreach (TItemMutable currentItem in this._items)
                {
                    if (currentItem.Id.Equals(id))
                    {
                        item = currentItem;
                        break;
                    }
                }

                if (!EqualityComparer<TItemMutable>.Default.Equals(item, default(TItemMutable)))
                {
                    return this._items.Remove(item);
                }
            }

            return false;
        }

        /// <summary>
        ///     The set items.
        /// </summary>
        /// <param name="list">The list.</param>
        public virtual void SetItems(IList<TItemMutable> list)
        {
            this._items = list;
        }
    }
}