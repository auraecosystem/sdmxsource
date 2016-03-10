// -----------------------------------------------------------------------
// <copyright file="QueryStructureResponseWriterV2.cs" company="EUROSTAT">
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
namespace Estat.Sri.SdmxStructureMutableParser.Engine.V2
{
    using System;
    using System.Xml;

    using Estat.Sri.SdmxParseBase.Model;
    using Estat.Sri.SdmxStructureMutableParser.Model;
    using Estat.Sri.SdmxXmlConstants;

    /// <summary>
    ///     The query structure response writer v 2.
    /// </summary>
    internal class QueryStructureResponseWriterV2 : RegistryInterfaceWriterBaseV2, IRegistryInterfaceWriter
    {
        /// <summary>
        ///     Initializes a new instance of the <see cref="QueryStructureResponseWriterV2" /> class.
        /// </summary>
        /// <param name="writer">
        ///     The writer.
        /// </param>
        /// <param name="namespaces">
        ///     The namespaces.
        /// </param>
        public QueryStructureResponseWriterV2(XmlWriter writer, SdmxNamespaces namespaces)
            : base(writer, namespaces)
        {
        }

        /// <summary>
        ///     Write the specified <paramref name="registry" />
        /// </summary>
        /// <param name="registry">
        ///     The <see cref="IRegistryInfo" /> object
        /// </param>
        public void Write(IRegistryInfo registry)
        {
            if (registry == null)
            {
                throw new ArgumentNullException("registry");
            }

            if (registry.QueryStructureResponse != null)
            {
                this.WriteQueryStructureResponse(registry.QueryStructureResponse);
            }
        }

        /// <summary>
        ///     Write QueryStructureResponse
        /// </summary>
        /// <param name="response">
        ///     The QueryStructureResponseBean to write
        /// </param>
        private void WriteQueryStructureResponse(IQueryStructureResponseInfo response)
        {
            this.WriteStartElement(ElementNameTable.QueryStructureResponse);

            this.WriteStatusMessage(response.StatusMessage);

            var structureWriter = new StructureWriterV2(this.SdmxMLWriter);
            structureWriter.SetTopElementsNS(this.Namespaces.Registry);
            structureWriter.WriteStructure(response.Structure, null);

            this.WriteEndElement(); // </QueryStructureResponse>
        }
    }
}