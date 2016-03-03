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
    /// CategorySchemeMutableSuperObject
    /// </summary>
    public class CategorySchemeMutableSuperObject: MaintainableMutableSuperObject,ICategorySchemeMutableSuperObject {

        /// <summary>
        /// Initializes a new instance of the <see cref="CategorySchemeMutableSuperObject"/> class.
        /// </summary>
        /// <param name="categoryScheme">The category scheme.</param>
        public CategorySchemeMutableSuperObject(ICategorySchemeSuperObject categoryScheme) :base(categoryScheme) {

            Categories = new List<ICategoryMutableSuperObject>();

            if(categoryScheme.Categories != null) {
                foreach (var categoryMutableSuperObject in categoryScheme.Categories)
                {
                    Categories.Add(new CategoryMutableSuperObject(this, categoryMutableSuperObject, null));
                }
            }
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="CategorySchemeMutableSuperObject"/> class.
        /// </summary>
        public CategorySchemeMutableSuperObject() {
        }

        public IList<ICategoryMutableSuperObject> Categories { get; private set; }
    }
}
