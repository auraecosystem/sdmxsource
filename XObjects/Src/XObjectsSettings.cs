// -----------------------------------------------------------------------
// <copyright file="XObjectsSettings.cs" company="EUROSTAT">
//   Date Created : 2016-03-15
//   Copyright (c) 2012, 2016 by the European Union. 
//     All rights reserved. This program and the accompanying materials are made
//    available under the terms of the GNU Lesser General Public License v 3.0
//    which accompanies this distribution, and is available at
//    http://www.gnu.org/licenses/lgpl.html
//     This file is part of XObjects.
//     XObjects is free software: you can redistribute it and/or modify
//     it under the terms of the GNU Lesser General Public License as published by
//     the Free Software Foundation, either version 3 of the License, or
//     (at your option) any later version.
//     XObjects is distributed in the hope that it will be useful,
//     but WITHOUT ANY WARRANTY; without even the implied warranty of
//     MERCHANTABILITY or FITNESS FOR A PARTICULAR PURPOSE.  See the
//     GNU Lesser General Public License for more details.
//     You should have received a copy of the GNU Lesser General Public License
//     along with XObjects.  If not, see <http://www.gnu.org/licenses/>.
//     Contributors:
//     Metadata Technology - initial API and implementation
// </copyright>
// -----------------------------------------------------------------------
namespace Xml.Schema.Linq
{
    using System;
    using System.Collections.Generic;
    using System.Xml.Linq;

    using Xml.Schema.Linq.CodeGen;

    public class LinqToXsdSettings
    {
        public readonly bool NameMangler2;

        internal XElement trafo;

        private bool enableServiceReference;

        private readonly Dictionary<string, string> namespaceMapping;

        private bool verifyRequired;

        public LinqToXsdSettings(bool nameMangler2)
        {
            this.NameMangler2 = nameMangler2;
            namespaceMapping = new Dictionary<string, string>();
        }

        public bool EnableServiceReference
        {
            get
            {
                return enableServiceReference;
            }

            set
            {
                enableServiceReference = value;
            }
        }

        public bool VerifyRequired
        {
            get
            {
                return verifyRequired;
            }
        }

        public string GetClrNamespace(string xmlNamespace)
        {
            string clrNamespace = string.Empty;
            if (xmlNamespace == null)
            {
                return clrNamespace;
            }

            if (namespaceMapping.TryGetValue(xmlNamespace, out clrNamespace))
            {
                return clrNamespace;
            }

            clrNamespace = NameGenerator.MakeValidCLRNamespace(xmlNamespace, this.NameMangler2);
            namespaceMapping.Add(xmlNamespace, clrNamespace);
            return clrNamespace;
        }

        public void Load(string configFile)
        {
            if (configFile == null || configFile.Length == 0)
            {
                throw new ArgumentException("Argument configFile should be non-null and non-empty.");
            }

            XDocument configDoc = XDocument.Load(configFile);
            XElement rootElement = configDoc.Root;
            GenerateNamespaceMapping(rootElement.Element(XName.Get("Namespaces", Constants.TypedXLinqNs)));
            trafo = rootElement.Element(XName.Get("Transformation", Constants.FxtNs));
            XElement validationSettings = rootElement.Element(XName.Get("Validation", Constants.TypedXLinqNs));
            if (validationSettings != null)
            {
                verifyRequired = (string)validationSettings.Element(XName.Get("VerifyRequired", Constants.TypedXLinqNs))
                                 == "true"
                                     ? true
                                     : false;
            }
        }

        private void GenerateNamespaceMapping(XElement namespaces)
        {
            if (namespaces == null)
            {
                return;
            }

            foreach (XElement ns in namespaces.Elements(XName.Get("Namespace", Constants.TypedXLinqNs)))
            {
                namespaceMapping.Add((string)ns.Attribute(XName.Get("Schema")), (string)ns.Attribute(XName.Get("Clr")));
            }
        }
    }
}