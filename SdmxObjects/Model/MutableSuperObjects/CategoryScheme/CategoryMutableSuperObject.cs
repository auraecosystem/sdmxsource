// -----------------------------------------------------------------------
// <copyright file="CategoryMutableSuperObject.cs" company="EUROSTAT">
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
namespace Org.SdmxSource.Sdmx.SdmxObjects.Model.MutableSuperObjects.CategoryScheme
{
    using System.Collections.Generic;

    using Org.Sdmxsource.Sdmx.Api.Model.MutableSuperObjects.CategoryScheme;
    using Org.Sdmxsource.Sdmx.Api.Model.SuperObjects.CategoryScheme;
    using Org.SdmxSource.Sdmx.SdmxObjects.Model.MutableSuperObjects.Base;

    /// <summary>
    ///     CategoryMutableSuperObject class
    /// </summary>
    public class CategoryMutableSuperObject :
        ItemMutableSuperObject<ICategorySchemeMutableSuperObject, ICategorySchemeSuperObject>, 
        ICategoryMutableSuperObject
    {
        /// <summary>
        ///     Initializes a new instance of the <see cref="CategoryMutableSuperObject" /> class.
        /// </summary>
        /// <param name="categopryScheme">The categopry scheme.</param>
        /// <param name="cat">The cat.</param>
        /// <param name="parent">The parent.</param>
        public CategoryMutableSuperObject(
            ICategorySchemeMutableSuperObject categopryScheme, 
            ICategorySuperObject cat, 
            ICategoryMutableSuperObject parent)
            : base(categopryScheme, cat)
        {
            this.Parent = parent;
            if (cat.HasChildren())
            {
                Children = new List<ICategoryMutableSuperObject>();
                foreach (var child in cat.Children)
                {
                    Children.Add(new CategoryMutableSuperObject(categopryScheme, child, this));
                }
            }
        }

        /// <summary>
        ///     Initializes a new instance of the <see cref="CategoryMutableSuperObject" /> class.
        /// </summary>
        public CategoryMutableSuperObject()
        {
        }

        /// <summary>
        /// Gets the children.
        /// </summary>
        public IList<ICategoryMutableSuperObject> Children { get; private set; }

        /// <summary>
        /// Gets or sets the parent.
        /// </summary>
        public ICategoryMutableSuperObject Parent { get; set; }
    }
}