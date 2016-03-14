// -----------------------------------------------------------------------
// <copyright file="CategorySchemeMutableCore.cs" company="EUROSTAT">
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
namespace Org.Sdmxsource.Sdmx.SdmxObjects.Model.Mutable.CategoryScheme
{
    using System;

    using Org.Sdmxsource.Sdmx.Api.Constants;
    using Org.Sdmxsource.Sdmx.Api.Model.Mutable.CategoryScheme;
    using Org.Sdmxsource.Sdmx.Api.Model.Objects.CategoryScheme;
    using Org.Sdmxsource.Sdmx.SdmxObjects.Model.Mutable.Base;
    using Org.Sdmxsource.Sdmx.SdmxObjects.Model.Objects.CategoryScheme;

    /// <summary>
    ///     The category scheme mutable core.
    /// </summary>
    [Serializable]
    public class CategorySchemeMutableCore :
        ItemSchemeMutableCore<ICategoryMutableObject, ICategoryObject, ICategorySchemeObject>, 
        ICategorySchemeMutableObject
    {
        /// <summary>
        ///     Initializes a new instance of the <see cref="CategorySchemeMutableCore" /> class.
        /// </summary>
        public CategorySchemeMutableCore()
            : base(SdmxStructureType.GetFromEnum(SdmxStructureEnumType.CategoryScheme))
        {
        }

        /// <summary>
        ///     Initializes a new instance of the <see cref="CategorySchemeMutableCore" /> class.
        /// </summary>
        /// <param name="categorySchemeObject">
        ///     The categorySchemeObject.
        /// </param>
        public CategorySchemeMutableCore(ICategorySchemeObject categorySchemeObject)
            : base(categorySchemeObject)
        {
            // convert Category list to Mutable Category beans
            if (categorySchemeObject.Items != null)
            {
                foreach (ICategoryObject category in categorySchemeObject.Items)
                {
                    this.AddItem(new CategoryMutableCore(category));
                }
            }
        }

        /// <summary>
        ///     Gets the immutable instance.
        /// </summary>
        public override ICategorySchemeObject ImmutableInstance
        {
            get
            {
                return new CategorySchemeObjectCore(this);
            }
        }

        /// <summary>
        /// Creates an item and adds it to the scheme
        /// </summary>
        /// <param name="id">The id to set</param>
        /// <param name="name">The name to set in the 'en' lang</param>
        /// <returns>
        /// The created item
        /// </returns>
        public override ICategoryMutableObject CreateItem(string id, string name)
        {
            ICategoryMutableObject cat = new CategoryMutableCore();
            cat.Id = id;
            cat.AddName("en", name);
            AddItem(cat);
            return cat;
        }
    }
}