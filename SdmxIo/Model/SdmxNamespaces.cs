// -----------------------------------------------------------------------
// <copyright file="SdmxNamespaces.cs" company="EUROSTAT">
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
namespace Estat.Sri.SdmxParseBase.Model
{
    /// <summary>
    ///     The set of namespaces used to generate the xml SDMX messages
    /// </summary>
    public class SdmxNamespaces
    {
        /// <summary>
        ///     Gets or sets the URL of the common namespace
        /// </summary>
        public NamespacePrefixPair Common { get; set; }

        /// <summary>
        ///     Gets or sets the URL of the compact namespace
        /// </summary>
        public NamespacePrefixPair Compact { get; set; }

        /// <summary>
        ///     Gets or sets the URL of the cross namespace
        /// </summary>
        public NamespacePrefixPair Cross { get; set; }

        /// <summary>
        ///     Gets or sets the URL of the structure specific dataset namespace. Note this depends on the <c>DSD</c> and applies
        ///     to all SDMX versions.
        /// </summary>
        public NamespacePrefixPair DataSetStructureSpecific { get; set; }

        /// <summary>
        ///     Gets or sets URI of the footer namespace.
        /// </summary>
        public NamespacePrefixPair Footer { get; set; }

        /// <summary>
        ///     Gets or sets the URL of the generic namespace
        /// </summary>
        public NamespacePrefixPair Generic { get; set; }

        /// <summary>
        ///     Gets or sets the URL of the message namespace
        /// </summary>
        public NamespacePrefixPair Message { get; set; }

        /// <summary>
        ///     Gets or sets the URL of the query namespace
        /// </summary>
        public NamespacePrefixPair Query { get; set; }

        /// <summary>
        ///     Gets or sets the  URL of the registry message
        /// </summary>
        public NamespacePrefixPair Registry { get; set; }

        /// <summary>
        ///     Gets or sets the schema location
        /// </summary>
        public string SchemaLocation { get; set; }

        /// <summary>
        ///     Gets or sets the URL of the structure namespace
        /// </summary>
        public NamespacePrefixPair Structure { get; set; }

        /// <summary>
        ///     Gets or sets the URL of the structure specific dataset namespace. Note this about
        ///     <c>http://www.sdmx.org/resources/sdmxml/schemas/v2_1/data/structurespecific</c>
        /// </summary>
        public NamespacePrefixPair StructureSpecific21 { get; set; }

        /// <summary>
        ///     Gets or sets a value indicating whether the ESTAT URN format should be used.
        /// </summary>
        public bool UseEstatUrn { get; set; }

        /// <summary>
        ///     Gets or sets the URL of the utility namespace
        /// </summary>
        public NamespacePrefixPair Utility { get; set; }

        /// <summary>
        ///     Gets or sets the URI of the XML namespace
        /// </summary>
        public NamespacePrefixPair Xml { get; set; }

        /// <summary>
        ///     Gets or sets the URL of the XSI namespace
        /// </summary>
        public NamespacePrefixPair Xsi { get; set; }
    }
}