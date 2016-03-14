// -----------------------------------------------------------------------
// <copyright file="ReportingTaxonomyMutableCore.cs" company="EUROSTAT">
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
    ///     The reporting taxonomy mutable core.
    /// </summary>
    [Serializable]
    public class ReportingTaxonomyMutableCore :
        ItemSchemeMutableCore<IReportingCategoryMutableObject, IReportingCategoryObject, IReportingTaxonomyObject>, 
        IReportingTaxonomyMutableObject
    {
        /// <summary>
        ///     Initializes a new instance of the <see cref="ReportingTaxonomyMutableCore" /> class.
        /// </summary>
        public ReportingTaxonomyMutableCore()
            : base(SdmxStructureType.GetFromEnum(SdmxStructureEnumType.ReportingTaxonomy))
        {
        }

        /// <summary>
        ///     Initializes a new instance of the <see cref="ReportingTaxonomyMutableCore" /> class.
        /// </summary>
        /// <param name="reportingTaxonomy">
        ///     The reportingTaxonomy.
        /// </param>
        public ReportingTaxonomyMutableCore(IReportingTaxonomyObject reportingTaxonomy)
            : base(reportingTaxonomy)
        {
            // make into a Category mutable list
            if (reportingTaxonomy.Items != null)
            {
                foreach (IReportingCategoryObject categoryObject in reportingTaxonomy.Items)
                {
                    this.AddReportingCategory(new ReportingCategoryMutableCore(categoryObject));
                }
            }
        }

        /// <summary>
        ///     Gets the immutable instance.
        /// </summary>
        public override IReportingTaxonomyObject ImmutableInstance
        {
            get
            {
                return new ReportingTaxonomyObjectCore(this);
            }
        }

        /// <summary>
        ///     The add reporting category.
        /// </summary>
        /// <param name="category">
        ///     The category.
        /// </param>
        public void AddReportingCategory(IReportingCategoryMutableObject category)
        {
            this.AddItem(category);
        }

        /// <summary>
        /// Creates an item and adds it to the scheme
        /// </summary>
        /// <param name="id">The id to set</param>
        /// <param name="name">The name to set in the 'en' lang</param>
        /// <returns>
        /// The created item
        /// </returns>
        public override IReportingCategoryMutableObject CreateItem(string id, string name)
        {
            IReportingCategoryMutableObject mutableObject = new ReportingCategoryMutableCore();
            mutableObject.Id = id;
            mutableObject.AddName("en", name);
            AddItem(mutableObject);
            return mutableObject;
        }
    }
}