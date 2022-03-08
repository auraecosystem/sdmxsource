// -----------------------------------------------------------------------
// <copyright file="XmlOptionalAttributesParser.cs" company="EUROSTAT">
//   Date Created : 2022-03-03
//   Copyright (c) 2012, 2016 by the European Union. 
//     All rights reserved. This program and the accompanying materials are made
//    available under the terms of the GNU Lesser General Public License v 3.0
//    which accompanies this distribution, and is available at
//    http://www.gnu.org/licenses/lgpl.html
//     This file is part of SdmxAPI.
//     SdmxAPI is free software: you can redistribute it and/or modify
//     it under the terms of the GNU Lesser General Public License as published by
//     the Free Software Foundation, either version 3 of the License, or
//     (at your option) any later version.
//     SdmxAPI is distributed in the hope that it will be useful,
//     but WITHOUT ANY WARRANTY; without even the implied warranty of
//     MERCHANTABILITY or FITNESS FOR A PARTICULAR PURPOSE.  See the
//     GNU Lesser General Public License for more details.
//     You should have received a copy of the GNU Lesser General Public License
//     along with SdmxAPI.  If not, see <http://www.gnu.org/licenses/>.
//     Contributors:
//     Metadata Technology - initial API and implementation
// </copyright>
// -----------------------------------------------------------------------

namespace SdmxStructureParserTests.XmlRoundtripTests
{
    using System;
    using System.Collections.Generic;
    using System.Collections.ObjectModel;
    using System.IO;
    using System.Linq;
    using System.Text;
    using System.Xml;

    /// <summary>
    /// Parses the xml schemas provided and creates a collection of optional attributes that are then publicly available. 
    /// </summary>
    public class XmlOptionalAttributesParser
    {
        /// <summary>
        /// The optional attributes retrieved from the provided xsd schema(s) (if any).
        /// </summary>
        private readonly IList<OptionalXmlAttribute> _optionalAttributes
            = new List<OptionalXmlAttribute>();

        private readonly IList<XmlElementType> _elementTypes
            = new List<XmlElementType>(); 

        public XmlOptionalAttributesParser(IDictionary<string, Stream> schemas)
        {
            if (schemas is null || !schemas.Any())
            {
                throw new ArgumentNullException(nameof(schemas));
            }

            var xmlReaderSettings = new XmlReaderSettings
            {
                IgnoreComments = true,
                IgnoreProcessingInstructions = true,
                IgnoreWhitespace = true
            };

            foreach (var schema in schemas)
            {
                string xsdFile = schema.Key;
                Stream xsdStream = schema.Value;
                xsdStream.Position = 0;
                ParseSingleOptionalXmlAttributes(xsdStream, xmlReaderSettings, xsdFile);
                xsdStream.Position = 0;
            }
        }

        /// <summary>
        /// Will add an <see cref="XmlElementType"/> to the collection, 
        /// provided it is not already there.
        /// </summary>
        /// <param name="name">The name of the element</param>
        /// <param name="schemaName">the name of the schema file</param>
        /// <returns>The <see cref="XmlElementType"/>found, or the <see cref="XmlElementType"/> created, or <c>default</c>.</returns>
        private XmlElementType AddElementType(string name, string schemaName)
        {
            if (string.IsNullOrEmpty(name))
            {
                return null;
            }

            if (string.IsNullOrEmpty(schemaName))
            {
                throw new ArgumentException($"'{nameof(schemaName)}' cannot be null or empty.", nameof(schemaName));
            }

            XmlElementType elementType = GetTypeByNameAndSchema(name, schemaName);
            if(elementType == default)
            {
                elementType = new XmlElementType(name, schemaName);
                _elementTypes.Add(elementType);
            }

            return elementType;
        }

        /// <summary>
        /// Searches for an <see cref="XmlElementType"/> with the given properties.
        /// </summary>
        /// <param name="name">The element name.</param>
        /// <param name="schema">The schema file name.</param>
        /// <returns>The <see cref="XmlElementType"/> if found, or <c>default</c>.</returns>
        private XmlElementType GetTypeByNameAndSchema(string name, string schema)
        {
            if (string.IsNullOrEmpty(name))
            {
                return default;
            }

            if (string.IsNullOrEmpty(schema))
            {
                throw new ArgumentException($"'{nameof(schema)}' cannot be null or empty.", nameof(schema));
            }

            XmlElementType elementType = new XmlElementType(name, schema);
            try
            {
                elementType = _elementTypes.SingleOrDefault(t => t.Equals(elementType));
            }
            catch (Exception)
            {
                throw;
            }
            if (elementType != default)
            {
                return elementType;
            }

            return default;
        }

        /// <summary>
        /// Parses a single xsd file for optional attributes.
        /// </summary>
        /// <param name="xsdFile">the xsd file to parse.</param>
        /// <param name="xmlReaderSettings">the xml reader settings.</param>
        /// <param name="schemaName">The name of the xsd file.</param>
        private void ParseSingleOptionalXmlAttributes(Stream xsdFile, XmlReaderSettings xmlReaderSettings, string schemaName)
        {
            var reader = XmlReader.Create(xsdFile, xmlReaderSettings);
            string complexTypeName = string.Empty, attributeName = string.Empty, defaultValue = string.Empty;
            bool isOptional = false, isImplicit = false;

            while (reader.Read())
            {
                switch (reader.NodeType)
                {
                    case XmlNodeType.Element:
                        if (reader.LocalName.Equals("element", StringComparison.OrdinalIgnoreCase))
                        {
                            string name = reader.GetAttribute("name");
                            string type = reader.GetAttribute("type");
                            var elementType = AddElementType(name, schemaName);
                            var typeType = AddElementType(type, schemaName);
                            if (elementType != null && typeType != null)
                            {
                                elementType.AddNextType(typeType);
                            }
                        }
                        else if (reader.LocalName.Equals("complexType", StringComparison.OrdinalIgnoreCase))
                        {
                            complexTypeName = reader.GetAttribute("name");
                            AddElementType(complexTypeName, schemaName);
                        }
                        else if (reader.LocalName.Equals("extension", StringComparison.OrdinalIgnoreCase))
                        {
                            string baseTypeName = reader.GetAttribute("base");
                            var baseType = AddElementType(baseTypeName, schemaName);
                            var extensionType = AddElementType(complexTypeName, schemaName);
                            extensionType.AddNextType(baseType);
                        }
                        else if (reader.LocalName.Equals("attribute", StringComparison.OrdinalIgnoreCase))
                        {
                            attributeName = reader.GetAttribute("name");
                            if (attributeName == null)
                            {
                                continue;
                            }
                            defaultValue = reader.GetAttribute("default");
                            string useValue = reader.GetAttribute("use");
                            if (useValue == null)
                            {
                                isImplicit = true;
                            }
                            else
                            {
                                isOptional = useValue.Equals("optional", StringComparison.OrdinalIgnoreCase);
                            }
                        }
                        if (isOptional || isImplicit)
                        {
                            isOptional = false;
                            isImplicit = false;
                            var ownerElement = GetTypeByNameAndSchema(complexTypeName, schemaName);
                            if (ownerElement == default)
                            {
                                continue;
                            }
                            _optionalAttributes.Add(new OptionalXmlAttribute(
                                attributeName,
                                defaultValue,
                                ownerElement,
                                isImplicit));
                        }
                        break;
                }
            }
        }

        /// <summary>
        /// Retrieve the optional attributes for a given element type.
        /// </summary>
        /// <param name="typeName">The element type name to get the optional attributes for.</param>
        /// <returns>The collection of optional attributes, or an empty list if not any.</returns>
        public IEnumerable<OptionalXmlAttribute> GetOptionalAttributesForType(string typeName)
        {
            var results = new List<OptionalXmlAttribute>();

            var elementTypes = _elementTypes.Where(t => t.Name.Equals(typeName));
            foreach (XmlElementType elementType in elementTypes)
            {
                var current = elementType;
                while (current != null)
                {
                    results.AddRange(_optionalAttributes.Where(a => a.OwnerElementType.Name.Equals(current.Name)));
                    current = current.NextType;
                }
            }

            return results;
        }

        /// <summary>
        /// Retrieves all optional attributes found.
        /// </summary>
        /// <returns></returns>
        public IEnumerable<OptionalXmlAttribute> GetAllOptionalAttributes()
        {
            return new ReadOnlyCollection<OptionalXmlAttribute>(_optionalAttributes);
        }
    }
}
