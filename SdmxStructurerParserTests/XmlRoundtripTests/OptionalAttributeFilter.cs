// -----------------------------------------------------------------------
// <copyright file="OptionalAttributeFilter.cs" company="EUROSTAT">
//   Date Created : 2022-02-27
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
    using System.Linq;
    using System.Text;
    using System.Xml;

    /// <summary>
    /// This class is used to determine the comparison outcom between two xml files, 
    /// for the xml attributes that are declared optional in the xsd schema.
    /// An optional attribute may not exist in an xml and exist with the default value in another. 
    /// In this case the two xml files should be considered identical.
    /// </summary>
    public class OptionalAttributeFilter
    {
        private readonly IEnumerable<OptionalXmlAttribute> _optionalAttributes;

        /// <summary>
        /// Initializes a new instance of the class <see cref="OptionalAttributeFilter"/>
        /// </summary>
        /// <param name="optionalAttributes">The optional attributes.</param>
        public OptionalAttributeFilter(IEnumerable<OptionalXmlAttribute> optionalAttributes)
        {
            _optionalAttributes = optionalAttributes;
        }


        /// <summary>
        /// If no <see cref="OptionalXmlAttribute"/>s provided, no filtering should be applied.
        /// </summary>
        /// <param name="attribute"></param>
        /// <returns></returns>
        public bool NoFilter(XmlAttribute attribute)
        {
            return true;
        }

        /// <summary>
        /// Desides if an <see cref="XmlAttribute"/> will be evaluated during comparison or not. 
        /// </summary>
        /// <param name="attribute">The attribute to filter.</param>
        /// <returns><c>true</c> if attribute will be evaluated, <c>false</c> if attribute will not.</returns>
        public bool ExcludeOptionalAttributes(XmlAttribute attribute)
        {
            if (attribute is null)
            {
                throw new ArgumentNullException(nameof(attribute));
            }
            if (_optionalAttributes is null)
            {
                throw new ArgumentNullException("No list of optional attributes is provided.");
            }

            if (_optionalAttributes.Any(p => IsMatch(attribute, p)))
            {
                return false;
            }

            return true;
        }

        /// <summary>
        /// Determines if an <see cref="XmlAttribute"/> matches an <see cref="OptionalXmlAttribute"/>.
        /// </summary>
        /// <param name="xmlAttribute">The <see cref="XmlAttribute"/> to test match.</param>
        /// <param name="optionalAttribute">The <see cref="OptionalXmlAttribute"/> to match against.</param>
        /// <returns><c>true</c> if is a match, <c>false</c> otherwise.</returns>
        private bool IsMatch(XmlAttribute xmlAttribute, OptionalXmlAttribute optionalAttribute)
        {
            if (xmlAttribute.LocalName != optionalAttribute.Name)
            {
                return false;
            }

            if (xmlAttribute.Value != null && optionalAttribute.DefaultValue != null && 
                !xmlAttribute.Value.Equals(optionalAttribute.DefaultValue))
            {
                return false;
            }

            return true;
        }
    }
}
