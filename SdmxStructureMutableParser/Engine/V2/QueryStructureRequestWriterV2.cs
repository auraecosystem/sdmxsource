// -----------------------------------------------------------------------
// <copyright file="QueryStructureRequestWriterV2.cs" company="EUROSTAT">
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
    ///     The query structure request reader v 2.
    /// </summary>
    internal class QueryStructureRequestWriterV2 : RegistryInterfaceWriterBaseV2, IRegistryInterfaceWriter
    {
        /// <summary>
        ///     Initializes a new instance of the <see cref="QueryStructureRequestWriterV2" /> class.
        /// </summary>
        /// <param name="writer">
        ///     The writer.
        /// </param>
        /// <param name="namespaces">
        ///     The namespaces.
        /// </param>
        public QueryStructureRequestWriterV2(XmlWriter writer, SdmxNamespaces namespaces)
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

            if (registry.QueryStructureRequest != null)
            {
                this.WriteQueryStructureRequest(registry.QueryStructureRequest);
            }
        }

        /// <summary>
        ///     Write query structure request
        /// </summary>
        /// <param name="request">
        ///     THe <see cref="IQueryStructureRequestInfo" /> to write
        /// </param>
        private void WriteQueryStructureRequest(IQueryStructureRequestInfo request)
        {
            this.WriteStartElement(ElementNameTable.QueryStructureRequest);
            this.WriteAttribute(AttributeNameTable.resolveReferences, request.ResolveReferences);
            if (!request.ReturnDetails)
            {
                // defaults to true. It is an extension to SDMX.
                this.TryWriteAttribute(AttributeNameTable.returnDetails, request.ReturnDetails);
            }

            foreach (IReferenceInfo refBean in request.References)
            {
                this.WriteRef(refBean);
            }

            this.WriteEndElement(); // </QueryStructureRequest>
        }
    }
}