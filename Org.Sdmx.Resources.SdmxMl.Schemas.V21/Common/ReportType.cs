// -----------------------------------------------------------------------
// <copyright file="ReportType.cs" company="EUROSTAT">
//   Date Created : 2016-03-15
//   Copyright (c) 2012, 2016 by the European Union. 
//     All rights reserved. This program and the accompanying materials are made
//    available under the terms of the GNU Lesser General Public License v 3.0
//    which accompanies this distribution, and is available at
//    http://www.gnu.org/licenses/lgpl.html
//     This file is part of Org.Sdmx.Resources.SdmxMl.Schemas.V21.
//     Org.Sdmx.Resources.SdmxMl.Schemas.V21 is free software: you can redistribute it and/or modify
//     it under the terms of the GNU Lesser General Public License as published by
//     the Free Software Foundation, either version 3 of the License, or
//     (at your option) any later version.
//     Org.Sdmx.Resources.SdmxMl.Schemas.V21 is distributed in the hope that it will be useful,
//     but WITHOUT ANY WARRANTY; without even the implied warranty of
//     MERCHANTABILITY or FITNESS FOR A PARTICULAR PURPOSE.  See the
//     GNU Lesser General Public License for more details.
//     You should have received a copy of the GNU Lesser General Public License
//     along with Org.Sdmx.Resources.SdmxMl.Schemas.V21.  If not, see <http://www.gnu.org/licenses/>.
//     Contributors:
//     Metadata Technology - initial API and implementation
// </copyright>
// -----------------------------------------------------------------------
namespace Org.Sdmx.Resources.SdmxMl.Schemas.V21.Common
{
    using System.Xml.Linq;
    using System.Xml.Schema;

    using Xml.Schema.Linq;

    /// <summary>
    ///     TODO: Update summary.
    /// </summary>
    public partial class MetadataTargetRegionType
    {
        /// <summary>
        ///     Gets or sets the metadata target.
        /// </summary>
        /// <value>
        ///     The metadata target.
        /// </value>
        public string MetadataTarget
        {
            get
            {
                XElement x =
                    this.GetElement(
                        XName.Get("metadataTarget", "http://www.sdmx.org/resources/sdmxml/schemas/v2_1/common"));
                return XTypedServices.ParseValue<string>(
                    x, 
                    XmlSchemaType.GetBuiltInSimpleType(XmlTypeCode.String).Datatype);
            }

            set
            {
                this.SetElementWithValidation(
                    XName.Get("metadataTarget", "http://www.sdmx.org/resources/sdmxml/schemas/v2_1/common"), 
                    value, 
                    "metadataTarget", 
                    IDType.TypeDefinition);
            }
        }

        /// <summary>
        ///     Gets or sets the report.
        /// </summary>
        /// <value>
        ///     The report.
        /// </value>
        public string Report
        {
            get
            {
                XElement x =
                    this.GetElement(XName.Get("report", "http://www.sdmx.org/resources/sdmxml/schemas/v2_1/common"));
                return XTypedServices.ParseValue<string>(
                    x, 
                    XmlSchemaType.GetBuiltInSimpleType(XmlTypeCode.String).Datatype);
            }

            set
            {
                this.SetElementWithValidation(
                    XName.Get("report", "http://www.sdmx.org/resources/sdmxml/schemas/v2_1/common"), 
                    value, 
                    "report", 
                    IDType.TypeDefinition);
            }
        }
    }
}