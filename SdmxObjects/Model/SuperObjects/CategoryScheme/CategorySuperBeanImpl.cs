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
using Org.Sdmxsource.Sdmx.Api.Model.Objects.CategoryScheme;
using Org.Sdmxsource.Sdmx.Api.Model.SuperObjects.CategoryScheme;
using Org.Sdmxsource.Util;
using Org.SdmxSource.Sdmx.SdmxObjects.Model.SuperObjects.Base;

namespace Org.SdmxSource.Sdmx.SdmxObjects.Model.SuperObjects.CategoryScheme
{
    /// <summary>
    /// 
    /// </summary>
    public class CategorySuperBeanImpl : ItemSuperBeanImpl<ICategorySchemeSuperObject>, ICategorySuperObject
    {
        private static long serialVersionUID = 1L;

        /// <summary>
        /// Initializes a new instance of the <see cref="CategorySuperBeanImpl"/> class.
        /// </summary>
        /// <param name="catScheme">The cat scheme.</param>
        /// <param name="category">The category.</param>
        /// <param name="parent">The parent.</param>
        public CategorySuperBeanImpl(ICategorySchemeSuperObject catScheme,
            ICategoryObject category,
            ICategorySuperObject parent) : base(category, catScheme)
        {
            Children = new List<ICategorySuperObject>();
            Parent = parent;

            if (ObjectUtil.ValidCollection(category.Items))
            {
                foreach (var categoryObject in category.Items)
                {
                    var child = new CategorySuperBeanImpl(catScheme, categoryObject, this);
                    Children.Add(child);
                }
            }
        }

        public IList<ICategorySuperObject> Children { get; private set; }
        public ICategorySuperObject Parent { get; private set; }

        public bool HasChildren()
        {
            return Children != null && Children.Count > 0;
        }

        public bool HasParent()
        {
            return Parent != null;
        }
    }
}