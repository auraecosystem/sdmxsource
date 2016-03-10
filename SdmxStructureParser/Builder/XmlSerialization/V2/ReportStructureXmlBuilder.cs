// -----------------------------------------------------------------------
// <copyright file="ReportStructureXmlBuilder.cs" company="EUROSTAT">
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
namespace Org.Sdmxsource.Sdmx.Structureparser.Builder.XmlSerialization.V2
{
    using System.Collections.Generic;

    using Org.Sdmx.Resources.SdmxMl.Schemas.V20.Common;
    using Org.Sdmx.Resources.SdmxMl.Schemas.V20.Structure;
    using Org.Sdmxsource.Sdmx.Api.Builder;
    using Org.Sdmxsource.Sdmx.Api.Model.Objects.MetadataStructure;
    using Org.Sdmxsource.Util;

    /// <summary>
    ///     The report structure xml bean builder.
    /// </summary>
    public class ReportStructureXmlBuilder : AbstractBuilder, IBuilder<ReportStructureType, IReportStructure>
    {
        /// <summary>
        ///     The metadata attribute XML bean builder.
        /// </summary>
        private readonly MetadataAttributeXmlBuilder _metadataAttributeXmlBuilder;

        /// <summary>
        ///     Initializes a new instance of the <see cref="ReportStructureXmlBuilder" /> class.
        /// </summary>
        public ReportStructureXmlBuilder()
            : this(null)
        {
        }

        /// <summary>
        ///     Initializes a new instance of the <see cref="ReportStructureXmlBuilder" /> class.
        /// </summary>
        /// <param name="metadataAttributeXmlBuilder">The metadata attribute XML builder.</param>
        public ReportStructureXmlBuilder(MetadataAttributeXmlBuilder metadataAttributeXmlBuilder)
        {
            this._metadataAttributeXmlBuilder = metadataAttributeXmlBuilder ?? new MetadataAttributeXmlBuilder();
        }

        /// <summary>
        ///     Build <see cref="ReportStructureType" /> from <paramref name="buildFrom" />.
        /// </summary>
        /// <param name="buildFrom">
        ///     The build from.
        /// </param>
        /// <returns>
        ///     The <see cref="ReportStructureType" /> from <paramref name="buildFrom" /> .
        /// </returns>
        public virtual ReportStructureType Build(IReportStructure buildFrom)
        {
            var builtObj = new ReportStructureType();
            string value = buildFrom.Id;
            if (!string.IsNullOrWhiteSpace(value))
            {
                builtObj.id = buildFrom.Id;
            }

            if (buildFrom.Uri != null)
            {
                builtObj.uri = buildFrom.Uri;
            }

            if (ObjectUtil.ValidString(buildFrom.Urn))
            {
                builtObj.urn = buildFrom.Urn;
            }

            if (buildFrom.TargetMetadatas != null && buildFrom.TargetMetadatas.Count > 0)
            {
                builtObj.target = buildFrom.TargetMetadatas[0];
            }

            var text = new TextType();
            builtObj.Name.Add(text);
            this.SetDefaultText(text);

            IList<IMetadataAttributeObject> metadataAttributes = buildFrom.MetadataAttributes;
            if (ObjectUtil.ValidCollection(metadataAttributes))
            {
                /* foreach */
                foreach (IMetadataAttributeObject currentMa in metadataAttributes)
                {
                    builtObj.MetadataAttribute.Add(this._metadataAttributeXmlBuilder.Build(currentMa));
                }
            }

            // needs to be last in .NET
            if (this.HasAnnotations(buildFrom))
            {
                builtObj.Annotations = this.GetAnnotationsType(buildFrom);
            }

            return builtObj;
        }
    }
}