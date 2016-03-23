// -----------------------------------------------------------------------
// <copyright file="CategorySchemeMutableSuperObject.cs" company="EUROSTAT">
//   Date Created : 2016-03-15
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
namespace Org.SdmxSource.Sdmx.SdmxObjects.Model.MutableSuperObjects.CategoryScheme
{
    using System.Collections.Generic;

    using Org.Sdmxsource.Sdmx.Api.Model.MutableSuperObjects.CategoryScheme;
    using Org.Sdmxsource.Sdmx.Api.Model.SuperObjects.CategoryScheme;
    using Org.SdmxSource.Sdmx.SdmxObjects.Model.MutableSuperObjects.Base;

    /// <summary>
    ///     CategorySchemeMutableSuperObject class
    /// </summary>
    public class CategorySchemeMutableSuperObject : MaintainableMutableSuperObject, ICategorySchemeMutableSuperObject
    {
        /// <summary>
        ///     Initializes a new instance of the <see cref="CategorySchemeMutableSuperObject" /> class.
        /// </summary>
        /// <param name="categoryScheme">The category scheme.</param>
        public CategorySchemeMutableSuperObject(ICategorySchemeSuperObject categoryScheme)
            : base(categoryScheme)
        {
            this.Categories = new List<ICategoryMutableSuperObject>();

            if (categoryScheme.Categories != null)
            {
                foreach (var categoryMutableSuperObject in categoryScheme.Categories)
                {
                    this.Categories.Add(new CategoryMutableSuperObject(this, categoryMutableSuperObject, null));
                }
            }
        }

        /// <summary>
        ///     Initializes a new instance of the <see cref="CategorySchemeMutableSuperObject" /> class.
        /// </summary>
        public CategorySchemeMutableSuperObject()
        {
            this.Categories = new List<ICategoryMutableSuperObject>();
        }

        /// <summary>
        ///     Gets the categories.
        /// </summary>
        public IList<ICategoryMutableSuperObject> Categories { get; private set; }
    }
}