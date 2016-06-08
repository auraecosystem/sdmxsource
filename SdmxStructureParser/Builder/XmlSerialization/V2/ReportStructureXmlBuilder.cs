// -----------------------------------------------------------------------
// <copyright file="ReportStructureXmlBuilder.cs" company="EUROSTAT">
//   Date Created : 2013-01-29
//   Copyright (c) 2012, 2016 by the European Union. 
//     All rights reserved. This program and the accompanying materials are made
//    available under the terms of the GNU Lesser General Public License v 3.0
//    which accompanies this distribution, and is available at
//    http://www.gnu.org/licenses/lgpl.html
//     This file is part of SdmxStructureParser.
//     SdmxStructureParser is free software: you can redistribute it and/or modify
//     it under the terms of the GNU Lesser General Public License as published by
//     the Free Software Foundation, either version 3 of the License, or
//     (at your option) any later version.
//     SdmxStructureParser is distributed in the hope that it will be useful,
//     but WITHOUT ANY WARRANTY; without even the implied warranty of
//     MERCHANTABILITY or FITNESS FOR A PARTICULAR PURPOSE.  See the
//     GNU Lesser General Public License for more details.
//     You should have received a copy of the GNU Lesser General Public License
//     along with SdmxStructureParser.  If not, see <http://www.gnu.org/licenses/>.
//     Contributors:
//     Metadata Technology - initial API and implementation
// </copyright>
// -----------------------------------------------------------------------
namespace Org.Sdmxsource.Sdmx.Structureparser.Builder.XmlSerialization.V2
{
    using System;
    using System.Collections.Generic;

    using Org.Sdmx.Resources.SdmxMl.Schemas.V20.Common;
    using Org.Sdmx.Resources.SdmxMl.Schemas.V20.Structure;
    using Org.Sdmxsource.Sdmx.Api.Builder;
    using Org.Sdmxsource.Sdmx.Api.Model.Objects.MetadataStructure;
    using Org.Sdmxsource.Sdmx.Structureparser.Factory;
    using Org.Sdmxsource.Util;

    /// <summary>
    ///     The report structure xml bean builder.
    /// </summary>
    public class ReportStructureXmlBuilder : AbstractBuilder, IBuilder<ReportStructureType, IReportStructure>
    {
        /// <summary>
        ///     The metadata attribute XML bean builder.
        /// </summary>
        private readonly IBuilder<MetadataAttributeType, IMetadataAttributeObject> _metadataAttributeXmlBuilder;

        /// <summary>
        ///     Initializes a new instance of the <see cref="ReportStructureXmlBuilder" /> class.
        /// </summary>
        public ReportStructureXmlBuilder()
            : this((IBuilder<MetadataAttributeType, IMetadataAttributeObject>)null)
        {
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="ReportStructureXmlBuilder"/> class.
        /// </summary>
        /// <param name="builderFactory">The builder factory.</param>
        /// <exception cref="System.ArgumentNullException">The <paramref name="builderFactory" /> is null.</exception>
        /// <remarks>Used by <see cref="XmlBuilderFactoryV2"/></remarks>
        public ReportStructureXmlBuilder(IBuilderFactory builderFactory)
        {
            if (builderFactory == null)
            {
                throw new ArgumentNullException("builderFactory");
            }

            this._metadataAttributeXmlBuilder = builderFactory.GetBuilder<MetadataAttributeType, IMetadataAttributeObject>();
        }

        /// <summary>
        ///     Initializes a new instance of the <see cref="ReportStructureXmlBuilder" /> class.
        /// </summary>
        /// <param name="metadataAttributeXmlBuilder">The metadata attribute XML builder.</param>
        public ReportStructureXmlBuilder(IBuilder<MetadataAttributeType, IMetadataAttributeObject> metadataAttributeXmlBuilder)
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
        /// <exception cref="ArgumentNullException"><paramref name="buildFrom"/> is <see langword="null" />.</exception>
        public virtual ReportStructureType Build(IReportStructure buildFrom)
        {
            if (buildFrom == null)
            {
                throw new ArgumentNullException("buildFrom");
            }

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