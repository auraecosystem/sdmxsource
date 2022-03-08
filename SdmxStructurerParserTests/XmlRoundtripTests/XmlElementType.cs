// -----------------------------------------------------------------------
// <copyright file="XmlElementType.cs" company="EUROSTAT">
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

    /// <summary>
    /// A class to create a type of linked list betwwen the element types of an xml schema.
    /// </summary>
    public class XmlElementType
    {
        public string Name { get; }

        public string Prefix { get; }

        public string SchemaName { get; }

        public XmlElementType NextType { get; private set; }

        public XmlElementType(string name, string schemaName)
        {
            if (string.IsNullOrEmpty(name))
            {
                throw new ArgumentException($"'{nameof(name)}' cannot be null or empty.", nameof(name));
            }

            if (string.IsNullOrEmpty(schemaName))
            {
                throw new ArgumentException($"'{nameof(schemaName)}' cannot be null or empty.", nameof(schemaName));
            }

            string[] complexName = name.Split(":");
            if (complexName.Length == 1)
            {
                Name = name;
            }
            else if (complexName.Length == 2)
            {
                Prefix = complexName[0];
                Name = complexName[1];
            }
            else
            {
                throw new ArgumentException($"Unknown format for element name: {name}");
            }

            SchemaName = schemaName;
        }

        public void AddNextType(XmlElementType type)
        {
            NextType = type;
        }

        public override bool Equals(object obj)
        {
            var testElement = (XmlElementType)obj;
            return
                Name.Equals(testElement.Name) &&
                Prefix == testElement.Prefix &&
                SchemaName.Equals(testElement.SchemaName);
        }

        public override int GetHashCode()
        {
            return HashCode.Combine(Name, Prefix, SchemaName);
        }
    }
}
