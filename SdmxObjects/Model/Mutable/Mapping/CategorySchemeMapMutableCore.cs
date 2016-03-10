// -----------------------------------------------------------------------
// <copyright file="CategorySchemeMapMutableCore.cs" company="EUROSTAT">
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
namespace Org.Sdmxsource.Sdmx.SdmxObjects.Model.Mutable.Mapping
{
    using System;
    using System.Collections.Generic;
    using System.Collections.ObjectModel;

    using Org.Sdmxsource.Sdmx.Api.Constants;
    using Org.Sdmxsource.Sdmx.Api.Model.Mutable.Mapping;
    using Org.Sdmxsource.Sdmx.Api.Model.Objects.Mapping;

    /// <summary>
    ///     The category scheme map mutable core.
    /// </summary>
    [Serializable]
    public class CategorySchemeMapMutableCore : SchemeMapMutableCore, ICategorySchemeMapMutableObject
    {
        /// <summary>
        ///     The category maps.
        /// </summary>
        private readonly IList<ICategoryMapMutableObject> categoryMaps;

        /// <summary>
        ///     Initializes a new instance of the <see cref="CategorySchemeMapMutableCore" /> class.
        /// </summary>
        public CategorySchemeMapMutableCore()
            : base(SdmxStructureType.GetFromEnum(SdmxStructureEnumType.CategorySchemeMap))
        {
            this.categoryMaps = new List<ICategoryMapMutableObject>();
        }

        /// <summary>
        ///     Initializes a new instance of the <see cref="CategorySchemeMapMutableCore" /> class.
        /// </summary>
        /// <param name="objTarget">
        ///     The obj target.
        /// </param>
        public CategorySchemeMapMutableCore(ICategorySchemeMapObject objTarget)
            : base(objTarget)
        {
            this.categoryMaps = new List<ICategoryMapMutableObject>();

            // change CategoryMap list objectList to mutable CategoryMap objectList
            foreach (ICategoryMap map in objTarget.CategoryMaps)
            {
                this.AddCategoryMap(new CategoryMapMutableCore(map));
            }
        }

        /// <summary>
        ///     Gets the category maps.
        /// </summary>
        public virtual IList<ICategoryMapMutableObject> CategoryMaps
        {
            get
            {
                return new ReadOnlyCollection<ICategoryMapMutableObject>(this.categoryMaps);
            }
        }

        /// <summary>
        ///     The add category map.
        /// </summary>
        /// <param name="categoryMap">
        ///     The category map.
        /// </param>
        public void AddCategoryMap(ICategoryMapMutableObject categoryMap)
        {
            this.categoryMaps.Add(categoryMap);
        }
    }
}