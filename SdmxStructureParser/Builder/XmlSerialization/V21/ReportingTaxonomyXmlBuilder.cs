// -----------------------------------------------------------------------
// <copyright file="ReportingTaxonomyXmlBuilder.cs" company="EUROSTAT">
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
namespace Org.Sdmxsource.Sdmx.Structureparser.Builder.XmlSerialization.V21
{
    using Org.Sdmx.Resources.SdmxMl.Schemas.V21.Structure;
    using Org.Sdmxsource.Sdmx.Api.Builder;
    using Org.Sdmxsource.Sdmx.Api.Model.Objects.CategoryScheme;
    using Org.Sdmxsource.Sdmx.Structureparser.Builder.XmlSerialization.V21.Assemblers;

    /// <summary>
    ///     The reporting taxonomy xml bean builder.
    /// </summary>
    public class ReportingTaxonomyXmlBuilder : ItemSchemeAssembler, 
                                               IBuilder<ReportingTaxonomyType, IReportingTaxonomyObject>
    {
        /// <summary>
        ///     The reporting category bean assembler bean.
        /// </summary>
        private readonly ReportingCategoryAssembler _reportingCategoryAssemblerBean = new ReportingCategoryAssembler();

        /// <summary>
        ///     Build a <see cref="ReportingTaxonomyType" /> from <paramref name="buildFrom" /> and return it
        /// </summary>
        /// <param name="buildFrom">
        ///     The <see cref="IReportingTaxonomyObject" />
        /// </param>
        /// <returns>
        ///     The <see cref="ReportingTaxonomyType" />.
        /// </returns>
        public virtual ReportingTaxonomyType Build(IReportingTaxonomyObject buildFrom)
        {
            // Create outgoing build
            var builtObj = new ReportingTaxonomyType();

            // Populate it from inherited super
            this.AssembleItemScheme(builtObj, buildFrom);

            // Populate it using this class's specifics
            foreach (IReportingCategoryObject eachReportingCategoryBean in buildFrom.Items)
            {
                var newReportingCategory = new ReportingCategory();
                builtObj.Item.Add(newReportingCategory);
                this._reportingCategoryAssemblerBean.Assemble(newReportingCategory.Content, eachReportingCategoryBean);
            }

            return builtObj;
        }
    }
}