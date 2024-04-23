// -----------------------------------------------------------------------
// <copyright file="IEnumeratedListObject.cs" company="EUROSTAT">
//   Date Created : 2024-04-23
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

namespace Org.Sdmxsource.Sdmx.Api.Model.Objects.Base
{
    using System.Collections.Generic;

    /// <summary> 
    /// Represents an enumerated list of enumeration items, where a Codelist is an example of a list where the list items are Identifiable (they have a URN) 
    /// and a ValueList is an example of an enumeration where the list items are not Identifiable (they do not have a URN as the Id of the item can be anything) 
    /// </summary> 
    public interface IEnumeratedListObject<T> : IMaintainableObject where T : IEnumeratedItemObject
    {

        /// <summary> 
        /// </summary>
        /// <returns>
        /// an immutable list of items, or an empty list if none exist 
        /// </returns> 
        IList<T> Items { get; }

        /// <summary> 
        /// </summary>
        /// <returns>
        /// true if this is a partial list 
        /// </returns> 
        bool IsPartial { get; }

        /// <summary> 
        /// </summary>
        /// <param name=" id"> 
        /// </param>
        /// <returns>
        /// the item by id, or null if it does not exist 
        /// </returns> 
        T GetItemById(string id);

        /// <summary> 
        /// </summary>
        /// <param name=" id"> id of an idtem for which to return the child items for 
        /// </param>
        /// <returns>
        /// the child items for the enumeration or an empty list if there are none 
        /// </returns> 
        IList<T> GetChildren(string id);

        /// <summary> 
        /// Creates a partial list by either removing all or keeping only the set of items passed in, sets the is partial flag to true 
        /// </summary>
        /// <param name=" items"> set of item ids 
        /// </param>
        /// <param name=" keep"> if true then the set of items which match the passed in ids will be kept, otherwise the set will be used as the set to remove 
        /// </param>
        /// <returns>
        /// the modified IValueListObject 
        /// </returns> 
        IEnumeratedListObject<T> FilterItems(ICollection<string> items, bool keep);

        /// <summary> 
        /// Returns the value of the shortest length code in the codelist, or -1 if this codelist contains no codes. 
        /// </summary>
        /// <returns>
        /// A positive integer or -1 
        /// </returns> 
        int CodeMinLength { get; }

        /// <summary> 
        /// Returns the value of the longest length code in the codelist, or -1 if this codelist contains no codes. 
        /// </summary>
        /// <returns>
        /// A positive integer or -1 
        /// </returns> 
        int CodeMaxLength { get; }

    }

}