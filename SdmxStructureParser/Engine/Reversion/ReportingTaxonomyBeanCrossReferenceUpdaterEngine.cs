// -----------------------------------------------------------------------
// <copyright file="ReportingTaxonomyBeanCrossReferenceUpdaterEngine.cs" company="EUROSTAT">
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
namespace Org.Sdmxsource.Sdmx.Structureparser.Engine.Reversion
{
    using System.Collections.Generic;

    using Org.Sdmxsource.Sdmx.Api.Model.Mutable.CategoryScheme;
    using Org.Sdmxsource.Sdmx.Api.Model.Objects.CategoryScheme;
    using Org.Sdmxsource.Sdmx.Api.Model.Objects.Reference;

    /// <summary>
    ///     TODO: Update summary.
    /// </summary>
    public class ReportingTaxonomyBeanCrossReferenceUpdaterEngine : IReportingTaxonomyBeanCrossReferenceUpdaterEngine
    {
        /// <summary>
        ///     The update references.
        /// </summary>
        /// <param name="maintianable">
        ///     The maintianable.
        /// </param>
        /// <param name="updateReferences">
        ///     The update references.
        /// </param>
        /// <param name="newVersionNumber">
        ///     The new version number.
        /// </param>
        /// <returns>
        ///     The <see cref="IReportingTaxonomyObject" />.
        /// </returns>
        public IReportingTaxonomyObject UpdateReferences(
            IReportingTaxonomyObject maintianable, 
            IDictionary<IStructureReference, IStructureReference> updateReferences, 
            string newVersionNumber)
        {
            IReportingTaxonomyMutableObject reportingTaxonomy = maintianable.MutableInstance;
            reportingTaxonomy.Version = newVersionNumber;

            this.UpdateReportingCategories(reportingTaxonomy.Items, updateReferences);

            return reportingTaxonomy.ImmutableInstance;
        }

        /// <summary>
        ///     The update related structures.
        /// </summary>
        /// <param name="sRefList">
        ///     The s ref list.
        /// </param>
        /// <param name="updateReferences">
        ///     The update references.
        /// </param>
        /// <returns>
        ///     The <see cref="IList" />.
        /// </returns>
        private IList<IStructureReference> UpdateRelatedStructures(
            IList<IStructureReference> sRefList, 
            IDictionary<IStructureReference, IStructureReference> updateReferences)
        {
            IList<IStructureReference> newReferences = new List<IStructureReference>();
            if (sRefList != null)
            {
                foreach (IStructureReference currentSRef in sRefList)
                {
                    IStructureReference updatedRef = updateReferences[currentSRef];
                    if (updatedRef != null)
                    {
                        newReferences.Add(updatedRef);
                    }
                    else
                    {
                        newReferences.Add(currentSRef);
                    }
                }
            }

            return newReferences;
        }

        /// <summary>
        ///     The update reporting categories.
        /// </summary>
        /// <param name="reportingCategories">
        ///     The reporting categories.
        /// </param>
        /// <param name="updateReferences">
        ///     The update references.
        /// </param>
        private void UpdateReportingCategories(
            IList<IReportingCategoryMutableObject> reportingCategories, 
            IDictionary<IStructureReference, IStructureReference> updateReferences)
        {
            if (reportingCategories != null)
            {
                foreach (IReportingCategoryMutableObject reportingCategory in reportingCategories)
                {
                    this.UpdateReportingCategories(reportingCategory.Items, updateReferences);
                    reportingCategory.ProvisioningMetadata =
                        this.UpdateRelatedStructures(reportingCategory.ProvisioningMetadata, updateReferences);
                    reportingCategory.StructuralMetadata =
                        this.UpdateRelatedStructures(reportingCategory.StructuralMetadata, updateReferences);
                }
            }
        }
    }
}