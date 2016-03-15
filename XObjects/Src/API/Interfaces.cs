// -----------------------------------------------------------------------
// <copyright file="Interfaces.cs" company="EUROSTAT">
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
    using System.Diagnostics;
    using System.Threading;
    using System.Xml;
    using System.Xml.Linq;
    using System.Xml.Schema;

    public interface ILinqToXsdTypeManager
    {
        Dictionary<XName, Type> GlobalElementDictionary { get; }

        Dictionary<XName, Type> GlobalTypeDictionary { get; }

        Dictionary<Type, Type> RootContentTypeMapping { get; }

        XmlSchemaSet Schemas { get; set; }
    }

    public interface IXMetaData
    {
        XTypedElement Content { get; }

        Dictionary<XName, Type> LocalElementsDictionary { get; }

        XName SchemaName { get; }

        ILinqToXsdTypeManager TypeManager { get; }

        SchemaOrigin TypeOrigin { get; }

        ContentModelEntity GetContentModel();

        FSM GetValidationStates();
    }

    public interface IXTyped
    {
        IEnumerable<T> Ancestors<T>() where T : XTypedElement;

        IEnumerable<T> Descendants<T>() where T : XTypedElement, new();

        IEnumerable<T> SelfAndAncestors<T>() where T : XTypedElement;

        IEnumerable<T> SelfAndDescendants<T>() where T : XTypedElement, new();
    }

    public class XNamespaceResolver : IXmlNamespaceResolver
    {
        private XElement element;

        public XNamespaceResolver(XElement element)
        {
            this.element = element;
        }

        public IDictionary<string, string> GetNamespacesInScope(XmlNamespaceScope scope)
        {
            switch (scope)
            {
                case XmlNamespaceScope.All:
                    return GetNamespaceDecls(null, false);

                case XmlNamespaceScope.Local:
                    return GetNamespaceDecls(element.Parent, false);

                case XmlNamespaceScope.ExcludeXml:
                    return GetNamespaceDecls(null, true);
            }

            return null;
        }

        public string LookupNamespace(string prefix)
        {
            Debug.Assert(prefix != null);
            if (prefix.Length == 0)
            {
                return element.GetDefaultNamespace().NamespaceName;
            }

            return element.GetNamespaceOfPrefix(prefix).NamespaceName;
        }

        public string LookupPrefix(string namespaceName)
        {
            Debug.Assert(namespaceName != null);
            return element.GetPrefixOfNamespace(namespaceName);
        }

        private Dictionary<string, string> GetNamespaceDecls(XElement outOfScope, bool excludeXml)
        {
            Dictionary<string, string> namespaceDecls = new Dictionary<string, string>();
            do
            {
                IEnumerable<XAttribute> attributes = element.Attributes();
                foreach (XAttribute att in attributes)
                {
                    if (att.IsNamespaceDeclaration)
                    {
                        string prefix = att.Name.LocalName;
                        if (prefix == "xmlns")
                        {
                            prefix = string.Empty;
                        }

                        if (!namespaceDecls.ContainsKey(prefix))
                        {
                            namespaceDecls.Add(prefix, att.Value);
                        }
                    }
                }

                element = element.Parent;
            }
            while (element != outOfScope);

            if (!excludeXml)
            {
                if (!namespaceDecls.ContainsKey("xml"))
                {
                    namespaceDecls.Add("xml", XNamespace.Xml.NamespaceName);
                }
            }

            return namespaceDecls;
        }
    }

    internal class TypeManager : ILinqToXsdTypeManager
    {
        internal static TypeManager Default = new TypeManager();

        private static XmlSchemaSet defaultSchemaSet;

        Dictionary<XName, Type> ILinqToXsdTypeManager.GlobalElementDictionary
        {
            get
            {
                return XTypedServices.EmptyDictionary;
            }
        }

        Dictionary<XName, Type> ILinqToXsdTypeManager.GlobalTypeDictionary
        {
            get
            {
                return XTypedServices.EmptyDictionary;
            }
        }

        Dictionary<Type, Type> ILinqToXsdTypeManager.RootContentTypeMapping
        {
            get
            {
                return XTypedServices.EmptyTypeMappingDictionary;
            }
        }

        XmlSchemaSet ILinqToXsdTypeManager.Schemas
        {
            get
            {
                if (defaultSchemaSet == null)
                {
                    XmlSchemaSet tempSet = new XmlSchemaSet();
                    Interlocked.CompareExchange(ref defaultSchemaSet, tempSet, null);
                }

                return defaultSchemaSet;
            }

            set
            {
                defaultSchemaSet = value; // This operation should be atomic    
            }
        }
    }
}