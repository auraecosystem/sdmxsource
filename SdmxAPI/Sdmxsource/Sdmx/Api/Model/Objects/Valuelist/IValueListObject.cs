// -----------------------------------------------------------------------
// <copyright file="IValueListObject.cs" company="EUROSTAT">
//   Date Created : 2024-04-23
//   Copyright (c) 2012, 2016 by the European Union. 
//     All rights reserved. This program and the accompanying materials are made
//    available under the terms of the GNU Lesser General Public License v 3.0
//    which accompanies this distribution, and is available at
//    http://www.gnu.org/licenses/lgpl.html
//     This file is part of SdmxAPI.
//     SdmxAPI is free software: you can redistribute it and/or modify
//     it under the terms of the GNU Lesser General Public License as published by
//     the Free Software Foundation, either version 3 of the License, or
//     (at your option) any later version.
//     SdmxAPI is distributed in the hope that it will be useful,
//     but WITHOUT ANY WARRANTY; without even the implied warranty of
//     MERCHANTABILITY or FITNESS FOR A PARTICULAR PURPOSE.  See the
//     GNU Lesser General Public License for more details.
//     You should have received a copy of the GNU Lesser General Public License
//     along with SdmxAPI.  If not, see <http://www.gnu.org/licenses/>.
//     Contributors:
//     Metadata Technology - initial API and implementation
// </copyright>
// -----------------------------------------------------------------------

namespace Org.Sdmxsource.Sdmx.Api.Model.Objects.Valuelist
{
    using System.Collections.Generic;
    using Org.Sdmxsource.Sdmx.Api.Model.Mutable.Valuelist;
    using Org.Sdmxsource.Sdmx.Api.Model.Objects.Base;

    /// <summary> 
    /// This is simliar to the SDMX Codelist, but each item in an item list does not have to have a SDMX Compliant Identifier 
    /// </summary> 
    public interface IValueListObject : IEnumeratedListObject<IValueItemObject>
    {

        /// <summary> 
        /// </summary>
        /// <returns>
        /// an immutable list of items, or an empty list if none exist 
        /// </returns> 
        IList<IValueItemObject> Items { get; }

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
        IValueItemObject GetItemById(string id);

        /// <summary> 
        /// override from IMaintainableObject 
        /// </summary> 
        IValueListMutableObject MutableInstance { get; }      
    }

}