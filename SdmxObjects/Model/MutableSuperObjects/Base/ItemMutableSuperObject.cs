/*******************************************************************************
 * Copyright (c) 2013 Metadata Technology Ltd.
 *  
 * All rights reserved. This program and the accompanying materials are made 
 * available under the terms of the GNU Lesser General Public License v 3.0 
 * which accompanies this distribution, and is available at
 * http://www.gnu.org/licenses/lgpl.html
 * 
 * This file is part of the SDMX Component Library.
 * 
 * The SDMX Component Library is free software: you can redistribute it and/or 
 * modify it under the terms of the GNU Lesser General Public License as
 * published by the Free Software Foundation, either version 3 of the License,
 * or (at your option) any later version.
 * 
 * The SDMX Component Library is distributed in the hope that it will be useful,
 * but WITHOUT ANY WARRANTY; without even the implied warranty of 
 * MERCHANTABILITY or FITNESS FOR A PARTICULAR PURPOSE.  See the GNU Lesser 
 * General Public License for more details.
 * 
 * You should have received a copy of the GNU Lesser General Public License 
 * along with The SDMX Component Library If not, see 
 * http://www.gnu.org/licenses/lgpl.
 * 
 * Contributors:
 * Metadata Technology - initial API and implementation
 ******************************************************************************/

using Org.Sdmxsource.Sdmx.Api.Model.MutableSuperObjects.Base;

namespace Org.SdmxSource.Sdmx.SdmxObjects.Model.MutableSuperObjects.Base
{
    /// <summary>
    /// </summary>
    /// <typeparam name="T"></typeparam>
    /// <typeparam name="TV">The type of the v.</typeparam>
    public abstract class ItemMutableSuperObject<T, TV> : NameableMutableSuperObject
        where T : IMaintainableMutableSuperObject
    {
        /// <summary>
        ///     Initializes a new instance of the <see cref="ItemMutableSuperObject{T, TV}" /> class.
        /// </summary>
        /// <param name="itemScheme">The item scheme.</param>
        /// <param name="item">The item.</param>
        public ItemMutableSuperObject(T itemScheme,
            Sdmxsource.Sdmx.Api.Model.SuperObjects.Base.IItemSuperObject<TV> item)
            : base(item)
        {
            ItemScheme = itemScheme;
        }

        /// <summary>
        ///     Initializes a new instance of the <see cref="ItemMutableSuperObject{T, TV}" /> class.
        /// </summary>
        public ItemMutableSuperObject()
        {
        }

        /// <summary>
        /// Gets or sets the item scheme.
        /// </summary>
        /// <value>
        /// The item scheme.
        /// </value>
        public T ItemScheme { get; set; }
    }
}