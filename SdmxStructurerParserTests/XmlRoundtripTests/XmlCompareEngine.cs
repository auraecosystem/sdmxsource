// -----------------------------------------------------------------------
// <copyright file="XmlCompareEngine.cs" company="EUROSTAT">
//   Date Created : 2022-02-22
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
    using System.IO;
    using System.Linq;
    using System.Xml;
    using Org.XmlUnit.Builder;
    using Org.XmlUnit.Diff;
    using Org.XmlUnit.Input;
    using Org.XmlUnit.Validation;

    /// <summary>
    /// Can compare two xml files for equility.
    /// Can validate an xml file against xsd schema(s).
    /// </summary>
    public class XmlCompareEngine
    {
        private Validator _schemaValidator;

        private readonly INodeMatcher _nodeMatcher;

        /// <summary>
        /// The method to use for filtering out the attributes for comparison.
        /// Should return <c>false</c> for those attributes that should be excluded from comparison.
        /// </summary>
        private readonly Predicate<XmlAttribute> _attributeFilter;

        /// <summary>
        /// Each evaluator is a rule on how to evaluate certain differemces.
        /// </summary>
        private readonly IList<DifferenceEvaluator> _evaluators
            = new List<DifferenceEvaluator>();

        /// <summary>
        /// Builder class to build and configure an <see cref="XmlCompareEngine"/>.
        /// </summary>
        public class Builder
        {
            private Stream[] _xsdFiles;
            private Func<IEnumerable<OptionalXmlAttribute>> _getOptionalAttributesCache;
            private Action<IEnumerable<OptionalXmlAttribute>> _setOptionalAttributesCache;

            /// <summary>
            /// Start the built of a new engine.
            /// </summary>
            /// <returns></returns>
            public static Builder NewEngine()
            {
                return new Builder();
            }
            
            /// <summary>
            /// Add xsd schemas to use for the comparison and validation.
            /// </summary>
            /// <param name="xsdFiles">The xsd files</param>
            /// <returns></returns>
            public Builder WithSchemas(params Stream[] xsdFiles)
            {
                _xsdFiles = xsdFiles;
                return this;
            }

            /// <summary>
            /// Add a cache for optional attributes.
            /// This will prevent from parsing again the same xsd(s) for a given sdmx schema version.
            /// </summary>
            /// <param name="getOptionalAttributesCache">A method as delegate to retrieve the optional atributes.</param>
            /// <param name="setOptionalAttributesCache">An action as delegate to set the optional attributes.</param>
            /// <returns></returns>
            public Builder WithOptionalAttributesCache(
                Func<IEnumerable<OptionalXmlAttribute>> getOptionalAttributesCache,
                Action<IEnumerable<OptionalXmlAttribute>> setOptionalAttributesCache)
            {
                _getOptionalAttributesCache = getOptionalAttributesCache;
                _setOptionalAttributesCache = setOptionalAttributesCache;
                return this;
            }

            /// <summary>
            /// Creates the <see cref="XmlCompareEngine"/> instance.
            /// </summary>
            /// <returns></returns>
            public XmlCompareEngine Build()
            {
                return new XmlCompareEngine(_xsdFiles,
                    _getOptionalAttributesCache,
                    _setOptionalAttributesCache);
            }
        }

        private XmlCompareEngine(Stream[] xsdFiles,
            Func<IEnumerable<OptionalXmlAttribute>> getOptionalAttributesCache,
            Action<IEnumerable<OptionalXmlAttribute>> setOptionalAttributesCache)
        {
            bool hasSchemas = xsdFiles != null && xsdFiles.Length > 0;
            IEnumerable<OptionalXmlAttribute> optionalAttributes = null;

            // get the optional attributes
            if (getOptionalAttributesCache != null)
            {
                optionalAttributes = getOptionalAttributesCache.Invoke()?.ToList();
            }
            // if not any parse and set them
            if (optionalAttributes == null && hasSchemas)
            {
                optionalAttributes = ParseOptionalXmlAttributes(xsdFiles);
                if (setOptionalAttributesCache != null)
                {
                    setOptionalAttributesCache.Invoke(optionalAttributes);
                }
            }

            if (hasSchemas)
            {
                BuildSchemaValidator(xsdFiles);
            }

            // add standard evaluators
            _evaluators.Add(DifferenceEvaluators.Default);
            _evaluators.Add(SDMXDifferenceEvaluator.EvaluateTimestamps);

            // This will match nodes by Name and attributes instead of by order.
            // If this is not successful, will match by order.
            _nodeMatcher = new DefaultNodeMatcher(
                ElementSelectors.ConditionalBuilder()
                .When(e => e.Name.StartsWith("str:"))
                .ThenUse(ElementSelectors.ByNameAndAllAttributes)
                .Build(),
                ElementSelectors.Default);

            // create the filter to exclude optional attributes
            var filter = new OptionalAttributeFilter(optionalAttributes);
            if (optionalAttributes != null)
            {
                _attributeFilter = filter.ExcludeOptionalAttributes;
            }
            else
            {
                _attributeFilter = filter.NoFilter;
            }
        }

        /// <summary>
        /// Builds the validator that validates an xml against xsd(s) schema files.
        /// </summary>
        /// <param name="xsdSchemas">The xsd schema(s) the xml files are built on.</param>
        private void BuildSchemaValidator(params Stream[] xsdSchemas)
        {
            if (xsdSchemas == null || xsdSchemas.Length == 0)
            {
                throw new ArgumentException($"{nameof(xsdSchemas)} doesn't contain any schemas.");
            }

            _schemaValidator = Validator.ForLanguage(Languages.W3C_XML_SCHEMA_NS_URI);
            _schemaValidator.SchemaSources = new StreamSource [xsdSchemas.Length];
            for (int i = 0; i < xsdSchemas.Length; i++)
            {
                var xsdStream = xsdSchemas.ElementAt(i);
                xsdStream.Position = 0;
                var xsdSource = new StreamSource(xsdStream);
                _schemaValidator.SchemaSources.SetValue(xsdSource, i);
            }
        }

        /// <summary>
        /// Parses xsd file(s) to find optional attributes.
        /// </summary>
        /// <param name="xsdSchemas">The xsd file(s) to parse.</param>
        /// <returns>A collection of the optional attributes found.</returns>
        private IEnumerable<OptionalXmlAttribute> ParseOptionalXmlAttributes(params Stream[] xsdSchemas)
        {
            if (xsdSchemas == null || xsdSchemas.Length == 0)
            {
                throw new ArgumentException($"{nameof(xsdSchemas)} doesn't contain any schemas.");
            }

            var optionalAttributes = new List<OptionalXmlAttribute>();

            var xmlReaderSettings = new XmlReaderSettings
            {
                IgnoreComments = true,
                IgnoreProcessingInstructions = true,
                IgnoreWhitespace = true
            };

            for (int i = 0; i < xsdSchemas.Length; i++)
            {
                var xsdStream = xsdSchemas.ElementAt(i);
                optionalAttributes.AddRange(ParseSingleOptionalXmlAttributes(xsdStream, xmlReaderSettings));
            }

            return optionalAttributes;
        }

        /// <summary>
        /// Parses a single xsd file for optional attributes.
        /// </summary>
        /// <param name="xsdFile">the xsd file to parse.</param>
        /// <param name="xmlReaderSettings">the xml reader settings.</param>
        /// <returns></returns>
        private IEnumerable<OptionalXmlAttribute> ParseSingleOptionalXmlAttributes(Stream xsdFile, XmlReaderSettings xmlReaderSettings)
        {
            var reader = XmlReader.Create(xsdFile, xmlReaderSettings);
            string elementName = string.Empty, attributeName = string.Empty, defaultValue = string.Empty;
            bool isOptional = false, isImplicit = false;

            while (reader.Read())
            {
                switch (reader.NodeType)
                {
                    case XmlNodeType.Element:
                        if (reader.LocalName.Equals("complexType", StringComparison.OrdinalIgnoreCase))
                        {
                            elementName = reader.GetAttribute("name");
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
                            yield return new OptionalXmlAttribute()
                            {
                                Name = attributeName,
                                ParentElement = elementName,
                                DefaultValue = defaultValue,
                                Implicit = isImplicit
                            };
                        }
                        break;
                }
            }
        }

        /// <summary>
        /// Tests two xml files for equality.
        /// </summary>
        /// <param name="controlXMLfilepath">The file to test against.</param>
        /// <param name="testXMLfilepath">The file to test.</param>
        /// <returns><c>true</c> if files found equal, <c>false</c> otherwise.</returns>
        public bool AreEqual(string controlXMLfilepath, string testXMLfilepath)
        {
            var xmlDiff = DiffBuilder.Compare(Input.FromFile(controlXMLfilepath)).WithTest(Input.FromFile(testXMLfilepath))
                .WithDifferenceEvaluator(DifferenceEvaluators.Chain(_evaluators.ToArray()))
                .WithAttributeFilter(_attributeFilter)
                .WithComparisonController(ComparisonControllers.StopWhenDifferent)
                .WithNodeMatcher(_nodeMatcher)
                .CheckForSimilar()
                .Build();

            return !xmlDiff.HasDifferences();
        }

        /// <summary>
        /// Compares an xml file for validity against the provided xsd schema(s).
        /// </summary>
        /// <param name="xmlFile">The xml file to test for validity.</param>
        /// <returns><c>true</c> if valid, <c>false</c> otherwise.</returns>
        public bool IsValid(string xmlFile)
        {
            if (_schemaValidator.SchemaSources.Length == 0)
            {
                throw new InvalidOperationException("Cannot perform xml file validation. No xsd schema(s) provided.");
            }

            ValidationResult result = _schemaValidator.ValidateInstance(new StreamSource(xmlFile));
            return result.Valid;
        }
    }
}
