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
/**
 * @author Matt Nelson
 *
 */

using System.Collections.Generic;
using Org.Sdmxsource.Sdmx.Api.Model.Objects.Base;
using Org.Sdmxsource.Sdmx.Api.Model.Objects.CategoryScheme;
using Org.Sdmxsource.Sdmx.Api.Model.SuperObjects.CategoryScheme;
using Org.SdmxSource.Sdmx.SdmxObjects.Model.SuperObjects.Base;

namespace Org.SdmxSource.Sdmx.SdmxObjects.Model.SuperObjects.CategoryScheme
{
    /// <summary>
    /// CategorySchemeSuperObject
    /// </summary>
    public class CategorySchemeSuperObject: MaintainableSuperObject,ICategorySchemeSuperObject {

        private readonly ICategorySchemeObject builtFrom;

        /// <summary>
        /// Initializes a new instance of the <see cref="CategorySchemeSuperObject"/> class.
        /// </summary>
        /// <param name="categoryScheme">The category scheme.</param>
        public CategorySchemeSuperObject(ICategorySchemeObject categoryScheme) :base(categoryScheme) {
            this.builtFrom = categoryScheme;
            Categories = new List<ICategorySuperObject>();
            if(categoryScheme.Items != null) {
                foreach (var categoryObject in categoryScheme.Items)
                {
                    var category = new CategorySuperObject(this, categoryObject, null); 
                    Categories.Add(category);
                }
            }
        }
	
        public ISet<IMaintainableObject> CompositeObjects {
            get
            {
                ISet<IMaintainableObject> returnSet = base.CompositeObjects;
                returnSet.Add(builtFrom);
                return returnSet;
            }
        }

        public ICategorySchemeObject BuiltFrom { get { return builtFrom; } }
        public IList<ICategorySuperObject> Categories { get; private set; }
    }
}
