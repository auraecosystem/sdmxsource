// -----------------------------------------------------------------------
// <copyright file="ElementNameExtension.cs" company="EUROSTAT">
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
    using System.Xml;

    /// <summary>
    ///     The element name extension.
    /// </summary>
    public static class ElementNameExtension
    {
        /// <summary>
        ///     Get a string representation of the <paramref name="element" />
        /// </summary>
        /// <param name="element">
        ///     The element.
        /// </param>
        /// <returns>
        ///     The string representation of the <paramref name="element" />
        /// </returns>
        public static string FastToString(this ElementNameTable element)
        {
            return NameTableCache.GetElementName(element);
        }

        /// <summary>
        ///     Get a string representation of the <paramref name="attribute" />
        /// </summary>
        /// <param name="attribute">
        ///     The attribute.
        /// </param>
        /// <returns>
        ///     The string representation of the <paramref name="attribute" />
        /// </returns>
        public static string FastToString(this AttributeNameTable attribute)
        {
            return NameTableCache.GetAttributeName(attribute);
        }

        /// <summary>
        ///     Gets the attribute.
        /// </summary>
        /// <param name="reader">
        ///     The reader.
        /// </param>
        /// <param name="attribute">
        ///     The attribute.
        /// </param>
        /// <returns>
        ///     The attribute value if it exists; otherwise null.
        /// </returns>
        public static string GetAttribute(this XmlReader reader, AttributeNameTable attribute)
        {
            return reader.GetAttribute(attribute.FastToString());
        }

        /// <summary>
        ///     Determines whether the <paramref name="localName" /> is the specified <paramref name="element" />
        /// </summary>
        /// <param name="element">The element.</param>
        /// <param name="localName">The element local name as an object.</param>
        /// <returns>
        ///     <c>true</c> if the <paramref name="localName" /> is the specified <paramref name="element" />; otherwise
        ///     false.
        /// </returns>
        public static bool Is(this ElementNameTable element, object localName)
        {
            return NameTableCache.IsElement(localName, element);
        }
    }
}