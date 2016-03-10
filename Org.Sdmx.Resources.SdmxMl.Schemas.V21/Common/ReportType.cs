// -----------------------------------------------------------------------
// <copyright file="ReportType.cs" company="EUROSTAT">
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
        /// Gets or sets the metadata target.
        /// </summary>
        /// <value>
        /// The metadata target.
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
        /// Gets or sets the report.
        /// </summary>
        /// <value>
        /// The report.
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