// -----------------------------------------------------------------------
// <copyright file="XmlConstants.cs" company="EUROSTAT">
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
namespace Estat.Sri.SdmxXmlConstants
{
    /// <summary>
    ///     This class contains XML Standard constants
    /// </summary>
    public static class XmlConstants
    {
        /// <summary>
        ///     The lang attribute
        /// </summary>
        /// <remarks>Designed for identifying the human language used in the scope of the element to which it's attached.</remarks>
        public const string LangAttribute = "lang";

        /// <summary>
        ///     XML Not A Number constant
        /// </summary>
        public const string NaN = "NaN";

        /// <summary>
        ///     The XML Schema schemaLocation
        /// </summary>
        public const string SchemaLocation = "schemaLocation";

        /// <summary>
        ///     The W3.org Schema XSD 1.0 namespace: http://www.w3.org/2001/XMLSchema-instance
        /// </summary>
        public const string XmlNamespace = "http://www.w3.org/XML/1998/namespace";

        /// <summary>
        ///     The attribute for setting XML namespaces
        /// </summary>
        public const string Xmlns = "xmlns";

        /// <summary>
        ///     The xml prefix
        /// </summary>
        /// <remarks>Namespace http://www.w3.org/XML/1998/namespace is bound by definition to the prefix xml:</remarks>
        public const string XmlPrefix = "xml";

        /// <summary>
        ///     The W3.org Schema XSD 1.0 namespace: http://www.w3.org/2001/XMLSchema-instance
        /// </summary>
        public const string XmlSchemaNS = "http://www.w3.org/2001/XMLSchema-instance";

        /// <summary>
        ///     The W3.org Schema XSD 1.0 prefix: <c>xsi</c>
        /// </summary>
        public const string XmlSchemaPrefix = "xsi";
    }
}