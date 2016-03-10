// -----------------------------------------------------------------------
// <copyright file="CategoryMutableCore.cs" company="EUROSTAT">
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
    using System.Collections.Generic;

    using Org.Sdmxsource.Sdmx.Api.Constants;
    using Org.Sdmxsource.Sdmx.Api.Model.Mutable.CategoryScheme;
    using Org.Sdmxsource.Sdmx.Api.Model.Objects.CategoryScheme;
    using Org.Sdmxsource.Sdmx.SdmxObjects.Model.Mutable.Base;

    /// <summary>
    ///     The category mutable core.
    /// </summary>
    [Serializable]
    public sealed class CategoryMutableCore : ItemMutableCore, ICategoryMutableObject
    {
        /// <summary>
        ///     The _categories.
        /// </summary>
        private readonly IList<ICategoryMutableObject> _categories;

        /// <summary>
        ///     Initializes a new instance of the <see cref="CategoryMutableCore" /> class.
        /// </summary>
        public CategoryMutableCore()
            : base(SdmxStructureType.GetFromEnum(SdmxStructureEnumType.Category))
        {
            this._categories = new List<ICategoryMutableObject>();
        }

        /// <summary>
        ///     Initializes a new instance of the <see cref="CategoryMutableCore" /> class.
        /// </summary>
        /// <param name="objTarget">
        ///     The obj target.
        /// </param>
        public CategoryMutableCore(ICategoryObject objTarget)
            : base(objTarget)
        {
            this._categories = new List<ICategoryMutableObject>();

            // make into mutable category beans
            if (objTarget.Items != null)
            {
                this._categories = new List<ICategoryMutableObject>();

                foreach (ICategoryObject category in objTarget.Items)
                {
                    this.AddItem(new CategoryMutableCore(category));
                }
            }
        }

        /// <summary>
        ///     Gets the items.
        /// </summary>
        public IList<ICategoryMutableObject> Items
        {
            get
            {
                return this._categories;
            }
        }

        /// <summary>
        ///     The add item.
        /// </summary>
        /// <param name="item">
        ///     The item.
        /// </param>
        public void AddItem(ICategoryMutableObject item)
        {
            this._categories.Add(item);
        }
    }
}