// -----------------------------------------------------------------------
// <copyright file="Writer.cs" company="EUROSTAT">
//   Date Created : 2013-01-29
//   Copyright (c) 2012, 2016 by the European Union. 
//     All rights reserved. This program and the accompanying materials are made
//    available under the terms of the GNU Lesser General Public License v 3.0
//    which accompanies this distribution, and is available at
//    http://www.gnu.org/licenses/lgpl.html
//     This file is part of SdmxParseBase.
//     SdmxParseBase is free software: you can redistribute it and/or modify
//     it under the terms of the GNU Lesser General Public License as published by
//     the Free Software Foundation, either version 3 of the License, or
//     (at your option) any later version.
//     SdmxParseBase is distributed in the hope that it will be useful,
//     but WITHOUT ANY WARRANTY; without even the implied warranty of
//     MERCHANTABILITY or FITNESS FOR A PARTICULAR PURPOSE.  See the
//     GNU Lesser General Public License for more details.
//     You should have received a copy of the GNU Lesser General Public License
//     along with SdmxParseBase.  If not, see <http://www.gnu.org/licenses/>.
//     Contributors:
//     Metadata Technology - initial API and implementation
// </copyright>
// -----------------------------------------------------------------------
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Xml;

using Estat.Sri.SdmxParseBase.Model;
using Estat.Sri.SdmxXmlConstants;

using Org.Sdmxsource.Sdmx.Api.Constants;
using Org.Sdmxsource.Sdmx.Api.Manager.Retrieval;
using Org.Sdmxsource.Sdmx.Api.Model.Header;
using Org.Sdmxsource.Sdmx.Api.Model.Mutable.Base;
using Org.Sdmxsource.Sdmx.Api.Model.Objects.Base;
using Org.Sdmxsource.Sdmx.Api.Model.Objects.Reference;
using Org.Sdmxsource.Sdmx.Util.Date;
using Org.Sdmxsource.Util;
using Org.Sdmxsource.Util.Attributes;

namespace Estat.Sri.SdmxParseBase.Engine
{
    /// <summary>
    ///     The base class for all SDMX-ML writers.
    /// </summary>
    public abstract class Writer : IoBase
    {
        /// <summary>
        ///     A value indicating if <see cref="_writer" /> was already started and therefore expected to close outside
        /// </summary>
        private bool _wrapped;

        /// <summary>
        ///     The internal field used to store the XmlTextWriter object that is used
        ///     by this class and classed based on Writer to perform the xml writing
        /// </summary>
        private readonly XmlWriter _writer;

        /// <summary>
        ///     The _header retrieval manager
        /// </summary>
        private IHeaderRetrievalManager _headerRetrievalManager;

        /// <summary>
        ///     Initializes a new instance of the <see cref="Writer" /> class.
        /// </summary>
        /// <param name="writer">
        ///     The writer.
        /// </param>
        /// <param name="namespaces">
        ///     The namespaces. If set the null then the default parameters
        /// </param>
        /// <param name="schema">
        ///     The SDMX version schema.
        /// </param>
        /// <exception cref="ArgumentNullException">
        ///     <paramref name="writer" /> is null
        ///     -or-
        ///     <paramref name="schema" /> is null
        /// </exception>
        protected Writer([ValidatedNotNull]XmlWriter writer, SdmxNamespaces namespaces, [ValidatedNotNull]SdmxSchema schema)
            : base(namespaces, schema)
        {
            if (writer == null)
            {
                throw new ArgumentNullException("writer");
            }

            if (schema == null)
            {
                throw new ArgumentNullException("schema");
            }

            _writer = writer;
            _wrapped = writer.WriteState != WriteState.Start;
        }

        /// <summary>
        ///     Initializes a new instance of the <see cref="Writer" /> class.
        /// </summary>
        /// <param name="writer">
        ///     The output <see cref="XmlWriter" />
        /// </param>
        /// <param name="targetSchema">
        ///     The target SDMX Schema version
        /// </param>
        /// <param name="namespaces">
        ///     The list of namespaces used by the message
        /// </param>
        protected Writer([ValidatedNotNull]XmlWriter writer, [ValidatedNotNull]SdmxSchema targetSchema, SdmxNamespaces namespaces)
            : this(writer, namespaces, targetSchema)
        {
        }

        /// <summary>
        ///     Gets or sets the header retrieval manager.
        /// </summary>
        /// <value>
        ///     The header retrieval manager.
        /// </value>
        public IHeaderRetrievalManager HeaderRetrievalManager
        {
            get
            {
                return _headerRetrievalManager;
            }

            set
            {
                _headerRetrievalManager = value;
            }
        }

        /// <summary>
        ///     Gets the default namespace
        /// </summary>
        protected abstract NamespacePrefixPair DefaultNS { get; }

        /// <summary>
        ///     Gets the default prefix that will be used by this message.
        /// </summary>
        protected string DefaultPrefix
        {
            get
            {
                return DefaultNS.Prefix;
            }
        }

        /// <summary>
        ///     Gets the name namespace.
        /// </summary>
        protected NamespacePrefixPair NameNamespace
        {
            get
            {
                return TargetSchema.EnumType == SdmxSchemaEnumType.VersionTwoPointOne
                           ? Namespaces.Common
                           : Namespaces.Message;
            }
        }

        /// <summary>
        ///     Gets the internal field used to store the XmlTextWriter object that is used
        ///     by this class and classed based on Writer to perform the xml writing
        /// </summary>
        protected XmlWriter SdmxMLWriter
        {
            get
            {
                return _writer;
            }
        }

        /// <summary>
        ///     Gets a value indicating whether the <see cref="_writer" /> was already started and therefore expected to close
        ///     outside
        /// </summary>
        protected bool Wrapped
        {
            get
            {
                return _wrapped;
            }
        }

        /// <summary>
        ///     Gets the reference from the specified <paramref name="dataStructureObject" />
        /// </summary>
        /// <param name="dataStructureObject">
        ///     The maintainable reference
        /// </param>
        /// <returns>
        ///     The <see cref="string" />.
        /// </returns>
        /// <exception cref="ArgumentNullException"><paramref name="dataStructureObject"/> is <see langword="null" />.</exception>
        protected static string GetRef(IMaintainableObject dataStructureObject)
        {
            if (dataStructureObject == null)
            {
                throw new ArgumentNullException("dataStructureObject");
            }

            // TODO this also used in StartDataSet 
            return string.Format(
                CultureInfo.InvariantCulture, 
                "{0}_{1}_{2}", 
                dataStructureObject.AgencyId, 
                dataStructureObject.Id, 
                dataStructureObject.Version)
                .Replace('.', '_')
                .Replace("@", "_at_")
                .Replace("$", "_dollar_sign_");
        }

        /// <summary>
        ///  Gets the reference from the specified <paramref name="dataStructureObject" />
        /// </summary>
        /// <param name="dataStructureObject"></param>
        /// <returns></returns>
        /// <exception cref="ArgumentNullException"></exception>
        protected static string GetRef(IStructureReference dataStructureObject)
        {
            if (dataStructureObject == null)
            {
                throw new ArgumentNullException("dataStructureObject");
            }

            // TODO this also used in StartDataSet 
            return string.Format(
                CultureInfo.InvariantCulture,
                "{0}_{1}_{2}",
                dataStructureObject.AgencyId,
                dataStructureObject.MaintainableId,
                dataStructureObject.Version)
                .Replace('.', '_')
                .Replace("@", "_at_")
                .Replace("$", "_dollar_sign_");
        }


        /// <summary>
        ///     Write the element if it's value is not empty or null
        /// </summary>
        /// <param name="namespacePrefix">
        ///     The namespace prefix pair
        /// </param>
        /// <param name="elementName">
        ///     The <see cref="ElementNameTable" /> element name
        /// </param>
        /// <param name="value">
        ///     The elements text
        /// </param>
        protected void TryToWriteElement(
            NamespacePrefixPair namespacePrefix, 
            ElementNameTable elementName, 
            DateTime? value)
        {
            if (value.HasValue)
            {
                WriteElement(namespacePrefix, elementName, DateUtil.FormatDate(value.Value));
            }
        }

        /// <summary>
        ///     Write the element if it's value is not empty or null
        /// </summary>
        /// <param name="namespacePrefix">
        ///     The namespace prefix pair
        /// </param>
        /// <param name="element">
        ///     The <see cref="ElementNameTable" /> element name
        /// </param>
        /// <param name="value">
        ///     The elements text
        /// </param>
        protected void TryToWriteElement(NamespacePrefixPair namespacePrefix, ElementNameTable element, string value)
        {
            TryToWriteElement(namespacePrefix, NameTableCache.GetElementName(element), value);
        }

        /// <summary>
        ///     Write the element if it's value is not empty or null
        /// </summary>
        /// <param name="namespacePrefix">
        ///     The namespace prefix pair
        /// </param>
        /// <param name="element">
        ///     The <see cref="ElementNameTable" /> element name
        /// </param>
        /// <param name="value">
        ///     The elements text
        /// </param>
        protected void TryToWriteElement(NamespacePrefixPair namespacePrefix, string element, string value)
        {
            if (!string.IsNullOrEmpty(value))
            {
                WriteElement(namespacePrefix, element, value);
            }
        }

        /// <summary>
        ///     Write the element if it's value is not empty or null
        /// </summary>
        /// <param name="prefix">
        ///     The namespace prefix
        /// </param>
        /// <param name="element">
        ///     The <see cref="ElementNameTable" /> element name
        /// </param>
        /// <param name="value">
        ///     The elements text
        /// </param>
        protected void TryToWriteElement(string prefix, ElementNameTable element, string value)
        {
            if (!string.IsNullOrEmpty(value))
            {
                WriteElement(prefix, element, value);
            }
        }

        /// <summary>
        ///     Write the element if it's value is not empty or null
        /// </summary>
        /// <param name="namespacePrefix">
        ///     The namespace prefix
        /// </param>
        /// <param name="element">
        ///     The <see cref="ElementNameTable" /> element name
        /// </param>
        /// <param name="value">
        ///     The elements text
        /// </param>
        protected void TryToWriteElement(NamespacePrefixPair namespacePrefix, ElementNameTable element, Uri value)
        {
            if (value != null)
            {
                WriteElement(namespacePrefix, element, value.ToString());
            }
        }

        /// <summary>
        ///     Write the element if it's value is not empty or null
        /// </summary>
        /// <param name="prefix">
        ///     The namespace prefix
        /// </param>
        /// <param name="element">
        ///     The <see cref="ElementNameTable" /> element name
        /// </param>
        /// <param name="value">
        ///     The elements text
        /// </param>
        protected void TryToWriteElement(string prefix, ElementNameTable element, Uri value)
        {
            if (value != null)
            {
                WriteElement(prefix, element, value.ToString());
            }
        }

        /// <summary>
        ///     Write the element with it's <c>xs:boolean</c> value if it is true
        /// </summary>
        /// <param name="prefix">
        ///     The namespace prefix
        /// </param>
        /// <param name="element">
        ///     The <see cref="ElementNameTable" /> element name
        /// </param>
        /// <param name="value">
        ///     The elements text
        /// </param>
        protected void TryToWriteElement(NamespacePrefixPair prefix, ElementNameTable element, bool value)
        {
            if (value)
            {
                WriteElement(prefix, element, true);
            }
        }

        /// <summary>
        ///     Write the attribute if it's value is not empty or null
        /// </summary>
        /// <param name="attribute">
        ///     The attribute name
        /// </param>
        /// <param name="value">
        ///     The attribute value
        /// </param>
        protected void TryWriteAttribute(string attribute, string value)
        {
            if (!string.IsNullOrEmpty(value))
            {
                WriteAttributeString(attribute, value);
            }
        }

        /// <summary>
        ///     Write the attribute if it's value is not  null
        /// </summary>
        /// <param name="attribute">
        ///     The attribute name
        /// </param>
        /// <param name="value">
        ///     The attribute value
        /// </param>
        protected void TryWriteAttribute(string attribute, Uri value)
        {
            if (value != null && value.ToString().Length > 0)
            {
                _writer.WriteAttributeString(attribute, value.ToString());
            }
        }

        /// <summary>
        ///     Write the attribute if it's value is larger than <see cref="DateTime.MinValue" />
        /// </summary>
        /// <param name="attribute">
        ///     The attribute name
        /// </param>
        /// <param name="value">
        ///     The attribute value
        /// </param>
        protected void TryWriteAttribute(string attribute, DateTime value)
        {
            if (value > DateTime.MinValue)
            {
                _writer.WriteAttributeString(attribute, value.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture));
            }
        }

        /// <summary>
        ///     Write the attribute and it's value
        /// </summary>
        /// <param name="attribute">
        ///     The attribute name
        /// </param>
        /// <param name="value">
        ///     The attribute value
        /// </param>
        protected void TryWriteAttribute(string attribute, bool value)
        {
            if (value)
            {
                WriteAttribute(attribute, true);
            }
        }

        /// <summary>
        ///     Write the attribute and it's value
        /// </summary>
        /// <param name="attribute">
        ///     The attribute name
        /// </param>
        /// <param name="value">
        ///     The attribute value
        /// </param>
        protected void TryWriteAttribute(string attribute, TertiaryBoolEnumType value)
        {
            switch (value)
            {
                case TertiaryBoolEnumType.False:
                case TertiaryBoolEnumType.True:
                    WriteAttribute(attribute, TertiaryBool.GetFromEnum(value).IsTrue);
                    break;
            }
        }

        /// <summary>
        ///     Write the attribute and it's value
        /// </summary>
        /// <param name="attribute">
        ///     The attribute name
        /// </param>
        /// <param name="value">
        ///     The attribute value
        /// </param>
        protected void TryWriteAttribute(string attribute, int value)
        {
            _writer.WriteAttributeString(attribute, XmlConvert.ToString(value));
        }

        /// <summary>
        ///     Write the attribute and it's value
        /// </summary>
        /// <param name="attribute">
        ///     The attribute name
        /// </param>
        /// <param name="value">
        ///     The attribute value
        /// </param>
        protected void TryWriteAttribute(string attribute, long value)
        {
            _writer.WriteAttributeString(attribute, XmlConvert.ToString(value));
        }

        /// <summary>
        ///     Write the attribute and it's value
        /// </summary>
        /// <param name="attribute">
        ///     The attribute name
        /// </param>
        /// <param name="value">
        ///     The attribute value
        /// </param>
        protected void TryWriteAttribute(string attribute, double value)
        {
            _writer.WriteAttributeString(attribute, XmlConvert.ToString(value));
        }

        /// <summary>
        ///     Write the attribute and it's value
        /// </summary>
        /// <param name="attribute">
        ///     The attribute name
        /// </param>
        /// <param name="value">
        ///     The attribute value
        /// </param>
        protected void TryWriteAttribute(string attribute, decimal value)
        {
            _writer.WriteAttributeString(attribute, XmlConvert.ToString(value));
        }

        /// <summary>
        ///     Write the attribute if it's value is not empty or null
        /// </summary>
        /// <param name="attribute">
        ///     The attribute name
        /// </param>
        /// <param name="value">
        ///     The attribute value
        /// </param>
        protected void TryWriteAttribute(AttributeNameTable attribute, string value)
        {
            TryWriteAttribute(NameTableCache.GetAttributeName(attribute), value);
        }

        /// <summary>
        ///     Write the attribute if it's value is not  null
        /// </summary>
        /// <param name="attribute">
        ///     The attribute name
        /// </param>
        /// <param name="value">
        ///     The attribute value
        /// </param>
        protected void TryWriteAttribute(AttributeNameTable attribute, Uri value)
        {
            TryWriteAttribute(NameTableCache.GetAttributeName(attribute), value);
        }

        /// <summary>
        ///     Write the attribute if it's value is not  null
        /// </summary>
        /// <param name="attribute">
        ///     The attribute name
        /// </param>
        /// <param name="value">
        ///     The attribute value
        /// </param>
        protected void TryWriteAttribute(AttributeNameTable attribute, TertiaryBoolEnumType value)
        {
            TryWriteAttribute(NameTableCache.GetAttributeName(attribute), value);
        }

        /// <summary>
        ///     Write the attribute if it's value is not  null
        /// </summary>
        /// <param name="attribute">
        ///     The attribute name
        /// </param>
        /// <param name="value">
        ///     The attribute value
        /// </param>
        protected void TryWriteAttribute(AttributeNameTable attribute, TertiaryBool value)
        {
            if (value != null)
            {
                TryWriteAttribute(NameTableCache.GetAttributeName(attribute), value.EnumType);
            }
        }

        /// <summary>
        ///     Write the attribute if it's value is larger than <see cref="DateTime.MinValue" />
        /// </summary>
        /// <param name="attribute">
        ///     The attribute name
        /// </param>
        /// <param name="value">
        ///     The attribute value
        /// </param>
        protected void TryWriteAttribute(AttributeNameTable attribute, DateTime value)
        {
            TryWriteAttribute(NameTableCache.GetAttributeName(attribute), value);
        }

        /// <summary>
        ///     Write the attribute and it's value
        /// </summary>
        /// <param name="attribute">
        ///     The attribute name
        /// </param>
        /// <param name="value">
        ///     The attribute value
        /// </param>
        protected void TryWriteAttribute(AttributeNameTable attribute, bool value)
        {
            TryWriteAttribute(NameTableCache.GetAttributeName(attribute), value);
        }

        /// <summary>
        ///     Write the attribute and it's value
        /// </summary>
        /// <param name="attribute">
        ///     The attribute name
        /// </param>
        /// <param name="value">
        ///     The attribute value
        /// </param>
        protected void TryWriteAttribute(AttributeNameTable attribute, int value)
        {
            TryWriteAttribute(NameTableCache.GetAttributeName(attribute), value);
        }

        /// <summary>
        ///     Write the attribute and it's value
        /// </summary>
        /// <param name="attribute">
        ///     The attribute name
        /// </param>
        /// <param name="value">
        ///     The attribute value
        /// </param>
        protected void TryWriteAttribute(AttributeNameTable attribute, long value)
        {
            TryWriteAttribute(NameTableCache.GetAttributeName(attribute), value);
        }

        /// <summary>
        ///     Write the attribute and it's value
        /// </summary>
        /// <param name="attribute">
        ///     The attribute name
        /// </param>
        /// <param name="value">
        ///     The attribute value
        /// </param>
        protected void TryWriteAttribute(AttributeNameTable attribute, double value)
        {
            TryWriteAttribute(NameTableCache.GetAttributeName(attribute), value);
        }

        /// <summary>
        ///     Write the attribute and it's value
        /// </summary>
        /// <param name="attribute">
        ///     The attribute name
        /// </param>
        /// <param name="value">
        ///     The attribute value
        /// </param>
        protected void TryWriteAttribute(AttributeNameTable attribute, decimal value)
        {
            TryWriteAttribute(NameTableCache.GetAttributeName(attribute), value);
        }

        /// <summary>
        ///     Write the attribute if it's value is larger than <see cref="DateTime.MinValue" />
        /// </summary>
        /// <param name="attribute">
        ///     The attribute name
        /// </param>
        /// <param name="value">
        ///     The attribute value
        /// </param>
        protected void TryWriteAttribute(AttributeNameTable attribute, DateTime? value)
        {
            if (value.HasValue)
            {
                TryWriteAttribute(attribute, value.Value);
            }
        }

        /// <summary>
        ///     Write the attribute and it's value
        /// </summary>
        /// <param name="attribute">
        ///     The attribute name
        /// </param>
        /// <param name="value">
        ///     The attribute value
        /// </param>
        protected void TryWriteAttribute(AttributeNameTable attribute, bool? value)
        {
            if (value.HasValue)
            {
                TryWriteAttribute(attribute, value.Value);
            }
        }

        /// <summary>
        ///     Write the attribute and it's value
        /// </summary>
        /// <param name="attribute">
        ///     The attribute name
        /// </param>
        /// <param name="value">
        ///     The attribute value
        /// </param>
        protected void TryWriteAttribute(AttributeNameTable attribute, int? value)
        {
            if (value.HasValue)
            {
                TryWriteAttribute(attribute, value.Value);
            }
        }

        /// <summary>
        ///     Write the attribute and it's value
        /// </summary>
        /// <param name="attribute">
        ///     The attribute name
        /// </param>
        /// <param name="value">
        ///     The attribute value
        /// </param>
        protected void TryWriteAttribute(AttributeNameTable attribute, long? value)
        {
            if (value.HasValue)
            {
                TryWriteAttribute(attribute, value.Value);
            }
        }

        /// <summary>
        ///     Write the attribute and it's value
        /// </summary>
        /// <param name="attribute">
        ///     The attribute name
        /// </param>
        /// <param name="value">
        ///     The attribute value
        /// </param>
        protected void TryWriteAttribute(AttributeNameTable attribute, double? value)
        {
            if (value.HasValue)
            {
                TryWriteAttribute(attribute, value.Value);
            }
        }

        /// <summary>
        ///     Write the attribute and it's value
        /// </summary>
        /// <param name="attribute">
        ///     The attribute name
        /// </param>
        /// <param name="value">
        ///     The attribute value
        /// </param>
        protected void TryWriteAttribute(AttributeNameTable attribute, decimal? value)
        {
            if (value.HasValue)
            {
                TryWriteAttribute(attribute, value.Value);
            }
        }

        /// <summary>
        ///     Write annotations
        /// </summary>
        /// <param name="element">
        ///     The root annotations element name
        /// </param>
        /// <param name="annotations">
        ///     The list of annotations to write
        /// </param>
        protected void WriteAnnotations(ElementNameTable element, ICollection<IAnnotation> annotations)
        {
            if (annotations != null && annotations.Count > 0)
            {
                if (IsHigherThanTwoPoinZero)
                {
                    WriteStartElement(Namespaces.Common, ElementNameTable.Annotations);
                }
                else
                {
                    WriteStartElement(DefaultNS, element);
                }

                foreach (IAnnotation annotation in annotations)
                {
                    WriteStartElement(Namespaces.Common, ElementNameTable.Annotation);
                    if (IsHigherThanTwoPoinZero && !string.IsNullOrEmpty(annotation.Id))
                    {
                        WriteAttributeString("id", annotation.Id);
                    }

                    TryToWriteElement(Namespaces.Common, ElementNameTable.AnnotationTitle, annotation.Title);
                    TryToWriteElement(Namespaces.Common, ElementNameTable.AnnotationType, annotation.Type);
                    TryToWriteElement(Namespaces.Common, ElementNameTable.AnnotationURL, annotation.Uri);
                    if (ObjectUtil.ValidCollection(annotation.Text))
                    {
                        foreach (ITextTypeWrapper text in annotation.Text)
                        {
                            WriteTextType(Namespaces.Common, text, ElementNameTable.AnnotationText);
                        }
                    }

                    _writer.WriteEndElement();
                }

                _writer.WriteEndElement();
            }
        }

        /// <summary>
        ///     Write annotations
        /// </summary>
        /// <param name="element">
        ///     The root annotations element name
        /// </param>
        /// <param name="annotations">
        ///     The list of annotations to write
        /// </param>
        protected void WriteAnnotations(ElementNameTable element, ICollection<IAnnotationMutableObject> annotations)
        {
            if (annotations != null && annotations.Count > 0)
            {
                if (IsHigherThanTwoPoinZero)
                {
                    WriteStartElement(Namespaces.Common, ElementNameTable.Annotations);
                }
                else
                {
                    WriteStartElement(DefaultNS, element);
                }

                foreach (var annotation in annotations)
                {
                    WriteStartElement(Namespaces.Common, ElementNameTable.Annotation);
                    if (IsHigherThanTwoPoinZero && !string.IsNullOrEmpty(annotation.Id))
                    {
                        WriteAttributeString("id", annotation.Id);
                    }

                    TryToWriteElement(Namespaces.Common, ElementNameTable.AnnotationTitle, annotation.Title);
                    TryToWriteElement(Namespaces.Common, ElementNameTable.AnnotationType, annotation.Type);
                    TryToWriteElement(Namespaces.Common, ElementNameTable.AnnotationURL, annotation.Uri);
                    if (ObjectUtil.ValidCollection(annotation.Text))
                    {
                        foreach (var text in annotation.Text)
                        {
                            WriteTextType(Namespaces.Common, text, ElementNameTable.AnnotationText);
                        }
                    }

                    _writer.WriteEndElement();
                }

                _writer.WriteEndElement();
            }
        }

        /// <summary>
        ///     Write the attribute and it's value
        /// </summary>
        /// <param name="attribute">
        ///     The attribute name
        /// </param>
        /// <param name="value">
        ///     The attribute value
        /// </param>
        protected void WriteAttribute(string attribute, bool value)
        {
            _writer.WriteAttributeString(attribute, XmlConvert.ToString(value));
        }

        /// <summary>
        ///     Write the attribute and it's value
        /// </summary>
        /// <param name="attribute">
        ///     The attribute name
        /// </param>
        /// <param name="value">
        ///     The attribute value
        /// </param>
        protected void WriteAttribute(AttributeNameTable attribute, bool value)
        {
            WriteAttribute(NameTableCache.GetAttributeName(attribute), value);
        }

        /// <summary>
        ///     Write an attribute with the specified name and value
        /// </summary>
        /// <param name="name">
        ///     Attribute name
        /// </param>
        /// <param name="value">
        ///     Attribute value
        /// </param>
        protected void WriteAttributeString(string name, string value)
        {
            _writer.WriteAttributeString(name, value.RemoveInvalidXmlChars());
        }

        /// <summary>
        ///     Write an attribute with the specified name and value
        /// </summary>
        /// <param name="name">
        ///     Attribute name
        /// </param>
        /// <param name="value">
        ///     Attribute value
        /// </param>
        protected void WriteAttributeString(AttributeNameTable name, string value)
        {
            WriteAttributeString(NameTableCache.GetAttributeName(name), value);
        }

        /// <summary>
        ///     Write an attribute with the specified name and value
        /// </summary>
        /// <param name="namespacePrefixPair">
        ///     The XML prefix
        /// </param>
        /// <param name="name">
        ///     Attribute name
        /// </param>
        /// <param name="value">
        ///     Attribute value
        /// </param>
        /// <exception cref="ArgumentNullException"><paramref name="namespacePrefixPair"/> is <see langword="null" />.</exception>
        protected void WriteAttributeString(NamespacePrefixPair namespacePrefixPair, string name, string value)
        {
            if (namespacePrefixPair == null)
            {
                throw new ArgumentNullException("namespacePrefixPair");
            }

            if (name == null)
            {
                throw new ArgumentNullException("name");
            }

            _writer.WriteAttributeString(namespacePrefixPair.Prefix, name, namespacePrefixPair.NS, value.RemoveInvalidXmlChars());
        }

        /// <summary>
        ///     Write an attribute with the specified name and value
        /// </summary>
        /// <param name="namespacePrefixPair">
        ///     The XML prefix
        /// </param>
        /// <param name="name">
        ///     Attribute name
        /// </param>
        /// <param name="value">
        ///     Attribute value
        /// </param>
        protected void WriteAttributeString(
            NamespacePrefixPair namespacePrefixPair, 
            AttributeNameTable name, 
            string value)
        {
            WriteAttributeString(namespacePrefixPair, NameTableCache.GetAttributeName(name), value);
        }

        /// <summary>
        ///     Write an attribute with the specified name and value
        /// </summary>
        /// <param name="prefix">
        ///     The XML prefix
        /// </param>
        /// <param name="name">
        ///     Attribute name
        /// </param>
        /// <param name="value">
        ///     Attribute value
        /// </param>
        protected void WriteAttributeString(string prefix, string name, string value)
        {
            _writer.WriteAttributeString(prefix, name, null, value.RemoveInvalidXmlChars());
        }

        /// <summary>
        ///     Write the element
        /// </summary>
        /// <param name="prefix">
        ///     The namespace prefix
        /// </param>
        /// <param name="element">
        ///     The <see cref="ElementNameTable" /> element name
        /// </param>
        /// <param name="value">
        ///     The elements text
        /// </param>
        protected void WriteElement(string prefix, ElementNameTable element, string value)
        {
            _writer.WriteElementString(prefix, NameTableCache.GetElementName(element), null, value);
        }

        /// <summary>
        ///     Write the element with it's <c>xs:boolean</c> value
        /// </summary>
        /// <param name="namespacePrefix">
        ///     The namespace prefix
        /// </param>
        /// <param name="element">
        ///     The element name
        /// </param>
        /// <param name="value">
        ///     The elements text
        /// </param>
        protected void WriteElement(NamespacePrefixPair namespacePrefix, ElementNameTable element, bool value)
        {
            WriteElement(namespacePrefix, NameTableCache.GetElementName(element), value);
        }

        /// <summary>
        ///     Write the element with it's <c>xs:boolean</c> value
        /// </summary>
        /// <param name="namespacePrefix">
        ///     The namespace prefix
        /// </param>
        /// <param name="element">
        ///     The element name
        /// </param>
        /// <param name="value">
        ///     The elements text
        /// </param>
        protected void WriteElement(NamespacePrefixPair namespacePrefix, ElementNameTable element, int value)
        {
            WriteElement(namespacePrefix, NameTableCache.GetElementName(element), value);
        }

        /// <summary>
        ///     Write the element with it's <c>xs:boolean</c> value
        /// </summary>
        /// <param name="namespacePrefix">
        ///     The namespace prefix
        /// </param>
        /// <param name="element">
        ///     The element name
        /// </param>
        /// <param name="value">
        ///     The elements text
        /// </param>
        /// <exception cref="ArgumentNullException"><paramref name="namespacePrefix"/> is <see langword="null" />.</exception>
        protected void WriteElement(NamespacePrefixPair namespacePrefix, string element, bool value)
        {
            if (namespacePrefix == null)
            {
                throw new ArgumentNullException("namespacePrefix");
            }

            _writer.WriteElementString(
                namespacePrefix.Prefix, 
                element, 
                namespacePrefix.NS, 
                XmlConvert.ToString(value));
        }

        /// <summary>
        ///     Write the element with it's <c>xs:boolean</c> value
        /// </summary>
        /// <param name="namespacePrefix">
        ///     The namespace prefix
        /// </param>
        /// <param name="element">
        ///     The element name
        /// </param>
        /// <param name="value">
        ///     The elements text
        /// </param>
        /// <exception cref="ArgumentNullException"><paramref name="namespacePrefix"/> is <see langword="null" />.</exception>
        protected void WriteElement(NamespacePrefixPair namespacePrefix, string element, int value)
        {
            if (namespacePrefix == null)
            {
                throw new ArgumentNullException("namespacePrefix");
            }

            _writer.WriteElementString(
                namespacePrefix.Prefix, 
                element, 
                namespacePrefix.NS, 
                XmlConvert.ToString(value));
        }

        /// <summary>
        ///     Write the element
        /// </summary>
        /// <param name="namespacePrefix">
        ///     The namespace prefix
        /// </param>
        /// <param name="element">
        ///     The element name
        /// </param>
        /// <param name="value">
        ///     The elements text
        /// </param>
        /// <exception cref="ArgumentNullException"><paramref name="namespacePrefix"/> is <see langword="null" />.</exception>
        protected void WriteElement(NamespacePrefixPair namespacePrefix, string element, string value)
        {
            if (namespacePrefix == null)
            {
                throw new ArgumentNullException("namespacePrefix");
            }

            _writer.WriteElementString(namespacePrefix.Prefix, element, namespacePrefix.NS, value);
        }

        /// <summary>
        ///     Write the element
        /// </summary>
        /// <param name="namespacePrefix">
        ///     The namespace prefix
        /// </param>
        /// <param name="element">
        ///     The element name
        /// </param>
        /// <param name="value">
        ///     The elements text
        /// </param>
        /// <exception cref="ArgumentNullException"><paramref name="namespacePrefix"/> is <see langword="null" />.</exception>
        protected void WriteElement(NamespacePrefixPair namespacePrefix, ElementNameTable element, string value)
        {
            if (namespacePrefix == null)
            {
                throw new ArgumentNullException("namespacePrefix");
            }

            _writer.WriteElementString(
                namespacePrefix.Prefix, 
                NameTableCache.GetElementName(element), 
                namespacePrefix.NS, 
                value);
        }

        /// <summary>
        /// Try writing the XML prolog, only if the <see cref="XmlWriter.WriteState"/> is <see cref="WriteState.Start"/>
        /// </summary>
        protected void TryWriteStartDocument()
        {
            if (_wrapped || _writer.WriteState != WriteState.Start)
            {
                _wrapped = true;
                return;
            }

            // It is wrapped e.g. in a SOAP envelope
            _writer.WriteStartDocument();
            _wrapped = false;
        }

        /// <summary>
        ///     Write end document and flush
        /// </summary>
        protected void WriteEndDocument()
        {
            if (_wrapped)
            {
                return;
            }

            _writer.WriteEndDocument();
            _writer.Flush();
        }

        /// <summary>
        ///     Close one element
        /// </summary>
        protected void WriteEndElement()
        {
            _writer.WriteEndElement();
        }

        /// <summary>
        ///     Write header using the <see cref="HeaderWriter" />
        /// </summary>
        /// <param name="header">
        ///     The <see cref="IHeader" /> to write
        /// </param>
        protected void WriteMessageHeader(IHeader header)
        {
            new HeaderWriter(_writer, Namespaces, TargetSchema, HeaderRetrievalManager).WriteHeader(
                header);
        }

        /// <summary>
        ///     This method is used to write the root xml tag and message  tag
        ///     with their corresponding attributes
        /// </summary>
        /// <param name="message">
        ///     The message to write
        /// </param>
        protected void WriteMessageTag(ElementNameTable message)
        {
            TryWriteStartDocument();

            WriteStartElement(Namespaces.Message, message);
            var namespaces = new[]
                                 {
                                     DefaultNS, Namespaces.Message, Namespaces.Common, 
                                     Namespaces.Compact, Namespaces.Cross, Namespaces.Generic, 
                                     Namespaces.Query, Namespaces.Structure, Namespaces.Utility, 
                                     Namespaces.Registry
                                 };

            var namespacesWrote = new HashSet<NamespacePrefixPair>();
            for (int i = 0; i < namespaces.Length; i++)
            {
                NamespacePrefixPair nameSpace = namespaces[i];
                if (nameSpace != null && !string.IsNullOrWhiteSpace(nameSpace.NS)
                    && !namespacesWrote.Contains(nameSpace))
                {
                    WriteNamespaceDecl(nameSpace);
                    namespacesWrote.Add(nameSpace);
                }
            }

            _writer.WriteAttributeString(
                XmlConstants.XmlSchemaPrefix, 
                XmlConstants.SchemaLocation, 
                XmlConstants.XmlSchemaNS, 
                Namespaces.SchemaLocation);
        }

        /// <summary>
        ///     Write the specified <paramref name="ns" /> declaration
        /// </summary>
        /// <param name="ns">
        ///     The namespace with prefix
        /// </param>
        /// <exception cref="ArgumentNullException"><paramref name="ns"/> is <see langword="null" />.</exception>
        protected void WriteNamespaceDecl(NamespacePrefixPair ns)
        {
            if (ns == null)
            {
                throw new ArgumentNullException("ns");
            }

            WriteAttributeString(XmlConstants.Xmlns, ns.Prefix, ns.NS);
        }

        /// <summary>
        ///     Write a Start Element to the given XmlTextWriter using the given prefix and the <see cref="ElementNameTable" />
        ///     name
        /// </summary>
        /// <param name="ns">
        ///     The namespace and prefix
        /// </param>
        /// <param name="element">
        ///     The <see cref="ElementNameTable" /> element name
        /// </param>
        protected void WriteStartElement(NamespacePrefixPair ns, ElementNameTable element)
        {
            WriteStartElement(ns, NameTableCache.GetElementName(element));
        }

        /// <summary>
        ///     Write a Start Element to the given XmlTextWriter using the given prefix and the <see cref="ElementNameTable" />
        ///     name
        /// </summary>
        /// <param name="ns">
        ///     The namespace and prefix
        /// </param>
        /// <param name="element">
        ///     The <see cref="ElementNameTable" /> element name
        /// </param>
        /// <exception cref="ArgumentNullException"><paramref name="ns"/> is <see langword="null" />.</exception>
        protected void WriteStartElement(NamespacePrefixPair ns, string element)
        {
            if (ns == null)
            {
                throw new ArgumentNullException("ns");
            }

            _writer.WriteStartElement(ns.Prefix, element, ns.NS);
        }

        /// <summary>
        ///     Write a Start Element to the given XmlTextWriter using the given prefix and the <see cref="ElementNameTable" />
        ///     name
        /// </summary>
        /// <param name="prefix">
        ///     The namespace prefix
        /// </param>
        /// <param name="element">
        ///     The <see cref="ElementNameTable" /> element name
        /// </param>
        protected void WriteStartElement(string prefix, ElementNameTable element)
        {
            _writer.WriteStartElement(prefix, NameTableCache.GetElementName(element), null);
        }

        /// <summary>
        ///     Write a Start Element to the given XmlTextWriter using the given prefix and the <see cref="ElementNameTable" />
        ///     name
        /// </summary>
        /// <param name="element">
        ///     The <see cref="ElementNameTable" /> element name
        /// </param>
        protected void WriteStartElement(ElementNameTable element)
        {
            _writer.WriteStartElement(NameTableCache.GetElementName(element));
        }

        /// <summary>
        ///     This is an internal method that is used to write a <see cref="ITextTypeWrapper" />
        ///     The method create a XML element named by the name parameter.
        ///     It will only write the XML element if the <see cref="ITextTypeWrapper.Value" /> is not null or empty
        /// </summary>
        /// <param name="namespacePrefix">The namespace prefix that should be used</param>
        /// <param name="textObject">The text object.</param>
        /// <param name="name">The name.</param>
        protected void WriteTextType(
            NamespacePrefixPair namespacePrefix, 
            IList<ITextTypeWrapper> textObject, 
            ElementNameTable name)
        {
            if (textObject != null && textObject.Count > 0)
            {
                WriteTextType(namespacePrefix, textObject[0], name);
            }
        }

        /// <summary>
        ///     This is an internal method that is used to write a <see cref="ITextTypeWrapper" />
        ///     The method create a xml element named by the name parameter.
        ///     It will only write the xml element if the <see cref="ITextTypeWrapper.Value" /> is not null or empty
        /// </summary>
        /// <param name="namespacePrefix">
        ///     The namespace prefix that should be used
        /// </param>
        /// <param name="textObject">
        ///     The <see cref="ITextTypeWrapper" /> object containing the data to be written
        /// </param>
        /// <param name="name">
        ///     The name of the xml element
        /// </param>
        /// <exception cref="ArgumentNullException"><paramref name="textObject"/> is <see langword="null" />.</exception>
        protected void WriteTextType(
            NamespacePrefixPair namespacePrefix, 
            ITextTypeWrapper textObject, 
            ElementNameTable name)
        {
            if (textObject == null)
            {
                throw new ArgumentNullException("textObject");
            }

            string value = textObject.Value;
            string locale = textObject.Locale;
            WriteTextType(namespacePrefix, name, value, locale);
        }

        /// <summary>
        ///     This is an internal method that is used to write a <see cref="ITextTypeWrapper" />
        ///     The method create a xml element named by the name parameter.
        ///     It will only write the xml element if the <see cref="ITextTypeWrapper.Value" /> is not null or empty
        /// </summary>
        /// <param name="namespacePrefix">
        ///     The namespace prefix that should be used
        /// </param>
        /// <param name="textObject">
        ///     The <see cref="ITextTypeWrapper" /> object containing the data to be written
        /// </param>
        /// <param name="name">
        ///     The name of the xml element
        /// </param>
        /// <exception cref="ArgumentNullException"><paramref name="textObject"/> is <see langword="null" />.</exception>
        protected void WriteTextType(
            NamespacePrefixPair namespacePrefix, 
            ITextTypeWrapperMutableObject textObject, 
            ElementNameTable name)
        {
            if (textObject == null)
            {
                throw new ArgumentNullException("textObject");
            }

            string value = textObject.Value;
            string locale = textObject.Locale;
            WriteTextType(namespacePrefix, name, value, locale);
        }

        /// <summary>
        ///     This is an internal method that is used to write the <paramref name="value" /> for the specified
        ///     <paramref name="locale" />
        ///     The method create a XML element named by the name parameter.
        ///     It will only write the XML element if the text inside <paramref name="value" /> is not null or empty
        /// </summary>
        /// <param name="namespacePrefix">
        ///     The namespace prefix
        /// </param>
        /// <param name="name">
        ///     The name of the XML element
        /// </param>
        /// <param name="value">
        ///     The text value.
        /// </param>
        /// <param name="locale">
        ///     The locale.
        /// </param>
        /// <exception cref="ArgumentNullException"><paramref name="namespacePrefix"/> is <see langword="null" />.</exception>
        protected void WriteTextType(
            NamespacePrefixPair namespacePrefix, 
            ElementNameTable name, 
            string value, 
            string locale)
        {
            if (namespacePrefix == null)
            {
                throw new ArgumentNullException("namespacePrefix");
            }

            if (!string.IsNullOrEmpty(value))
            {
                _writer.WriteStartElement(
                    namespacePrefix.Prefix, 
                    NameTableCache.GetElementName(name), 
                    namespacePrefix.NS);
                if (!string.IsNullOrEmpty(locale))
                {
                    _writer.WriteAttributeString(XmlConstants.XmlPrefix, XmlConstants.LangAttribute, null, locale);
                }

                _writer.WriteString(value);
                _writer.WriteEndElement();
            }
        }
    }
}
