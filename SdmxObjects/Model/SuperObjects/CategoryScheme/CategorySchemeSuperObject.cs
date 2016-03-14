// -----------------------------------------------------------------------
// <copyright file="CategorySchemeSuperObject.cs" company="EUROSTAT">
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

    using Org.Sdmxsource.Sdmx.Api.Model.Objects.Base;
    using Org.Sdmxsource.Sdmx.Api.Model.Objects.CategoryScheme;
    using Org.Sdmxsource.Sdmx.Api.Model.SuperObjects.CategoryScheme;
    using Org.SdmxSource.Sdmx.SdmxObjects.Model.SuperObjects.Base;

    /// <summary>
    ///     CategorySchemeSuperObject class
    /// </summary>
    public class CategorySchemeSuperObject : MaintainableSuperObject, ICategorySchemeSuperObject
    {
        /// <summary>
        /// The built from
        /// </summary>
        private readonly ICategorySchemeObject builtFrom;

        /// <summary>
        ///     Initializes a new instance of the <see cref="CategorySchemeSuperObject" /> class.
        /// </summary>
        /// <param name="categoryScheme">The category scheme.</param>
        public CategorySchemeSuperObject(ICategorySchemeObject categoryScheme)
            : base(categoryScheme)
        {
            this.builtFrom = categoryScheme;
            Categories = new List<ICategorySuperObject>();
            if (categoryScheme.Items != null)
            {
                foreach (var categoryObject in categoryScheme.Items)
                {
                    var category = new CategorySuperObject(this, categoryObject, null);
                    Categories.Add(category);
                }
            }
        }

        /// <summary>
        /// Gets the built from.
        /// </summary>
        /// <value>
        /// The built from.
        /// </value>
        public ICategorySchemeObject BuiltFrom
        {
            get
            {
                return builtFrom;
            }
        }

        /// <summary>
        /// Gets a list of all the categories contained within this scheme
        /// </summary>
        /// <value>
        /// list of categories
        /// </value>
        public IList<ICategorySuperObject> Categories { get; private set; }

        /// <summary>
        /// Gets the composite objects that were used to build this object base.
        /// </summary>
        /// <value>
        /// The composite objects.
        /// </value>
        public ISet<IMaintainableObject> CompositeObjects
        {
            get
            {
                ISet<IMaintainableObject> returnSet = base.CompositeObjects;
                returnSet.Add(builtFrom);
                return returnSet;
            }
        }
    }
}