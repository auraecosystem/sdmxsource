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
/**
 * 
 */

using System.Collections.Generic;
using Org.Sdmxsource.Sdmx.Api.Model.MutableSuperObjects.CategoryScheme;
using Org.Sdmxsource.Sdmx.Api.Model.SuperObjects.CategoryScheme;
using Org.SdmxSource.Sdmx.SdmxObjects.Model.MutableSuperObjects.Base;

namespace Org.SdmxSource.Sdmx.SdmxObjects.Model.MutableSuperObjects.CategoryScheme
{
    /// <summary>
    /// CategoryMutableSuperObject
    /// </summary>
    public class CategoryMutableSuperObject : ItemMutableSuperObject<ICategorySchemeMutableSuperObject, ICategorySchemeSuperObject>, ICategoryMutableSuperObject
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="CategoryMutableSuperObject"/> class.
        /// </summary>
        /// <param name="categopryScheme">The categopry scheme.</param>
        /// <param name="cat">The cat.</param>
        /// <param name="parent">The parent.</param>
        public CategoryMutableSuperObject(ICategorySchemeMutableSuperObject categopryScheme, ICategorySuperObject cat, ICategoryMutableSuperObject parent):base(categopryScheme,cat) {
            this.Parent = parent;
            if(cat.HasChildren()) {

                Children = new List<ICategoryMutableSuperObject>();
                foreach (var child in cat.Children)
                {
                    Children.Add(new CategoryMutableSuperObject(categopryScheme, child, this));
                }
            }
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="CategoryMutableSuperObject"/> class.
        /// </summary>
        public CategoryMutableSuperObject() {
        }

        public IList<ICategoryMutableSuperObject> Children { get; private set; }
        public ICategoryMutableSuperObject Parent { get; set; }
    }
}
