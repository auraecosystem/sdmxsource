// -----------------------------------------------------------------------
// <copyright file="CategorySchemeMutableSuperObject.cs" company="EUROSTAT">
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
            Categories = new List<ICategoryMutableSuperObject>();

            if (categoryScheme.Categories != null)
            {
                foreach (var categoryMutableSuperObject in categoryScheme.Categories)
                {
                    Categories.Add(new CategoryMutableSuperObject(this, categoryMutableSuperObject, null));
                }
            }
        }

        /// <summary>
        ///     Initializes a new instance of the <see cref="CategorySchemeMutableSuperObject" /> class.
        /// </summary>
        public CategorySchemeMutableSuperObject()
        {
        }

        /// <summary>
        /// Gets the categories.
        /// </summary>
        public IList<ICategoryMutableSuperObject> Categories { get; private set; }
    }
}