// -----------------------------------------------------------------------
// <copyright file="CategorySuperObject.cs" company="EUROSTAT">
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
namespace Org.SdmxSource.Sdmx.SdmxObjects.Model.SuperObjects.CategoryScheme
{
    using System.Collections.Generic;

    using Org.Sdmxsource.Sdmx.Api.Model.Objects.CategoryScheme;
    using Org.Sdmxsource.Sdmx.Api.Model.SuperObjects.CategoryScheme;
    using Org.Sdmxsource.Util;
    using Org.SdmxSource.Sdmx.SdmxObjects.Model.SuperObjects.Base;

    /// <summary>
    /// CategorySuperObject class
    /// </summary>
    public class CategorySuperObject : ItemSuperObject<ICategorySchemeSuperObject>, ICategorySuperObject
    {
        /// <summary>
        ///     Initializes a new instance of the <see cref="CategorySuperObject" /> class.
        /// </summary>
        /// <param name="catScheme">The cat scheme.</param>
        /// <param name="category">The category.</param>
        /// <param name="parent">The parent.</param>
        public CategorySuperObject(
            ICategorySchemeSuperObject catScheme, 
            ICategoryObject category, 
            ICategorySuperObject parent)
            : base(category, catScheme)
        {
            Children = new List<ICategorySuperObject>();
            Parent = parent;

            if (ObjectUtil.ValidCollection(category.Items))
            {
                foreach (var categoryObject in category.Items)
                {
                    var child = new CategorySuperObject(catScheme, categoryObject, this);
                    Children.Add(child);
                }
            }
        }

        /// <summary>
        /// Gets the children.
        /// </summary>
        /// <value>
        /// The children.
        /// </value>
        public IList<ICategorySuperObject> Children { get; private set; }

        /// <summary>
        /// Gets the parent.
        /// </summary>
        /// <value>
        /// The parent.
        /// </value>
        public ICategorySuperObject Parent { get; private set; }

        /// <summary>
        /// Determines whether this instance has children.
        /// </summary>
        /// <returns>True if it has children</returns>
        public bool HasChildren()
        {
            return Children != null && Children.Count > 0;
        }

        /// <summary>
        /// Determines whether this instance has parent.
        /// </summary>
        /// <returns>true if it has parents</returns>
        public bool HasParent()
        {
            return Parent != null;
        }
    }
}