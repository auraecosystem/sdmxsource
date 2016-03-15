// -----------------------------------------------------------------------
// <copyright file="NameMangler.cs" company="EUROSTAT">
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
namespace Xml.Schema.Linq.CodeGen
{
    using System;
    using System.Collections;
    using System.Collections.Generic;
    using System.Diagnostics;
    using System.Globalization;
    using System.Threading;
    using System.Xml;
    using System.Xml.Schema;
    using System.Xml.Serialization;

    internal static class NameGenerator
    {
        private static readonly Hashtable keywords;

        private static int uniqueIdCounter;

        static NameGenerator()
        {
            keywords = new Hashtable();
            string[] keywordlist =
                {
                    "abstract", "event", "new", "struct", "as", "explicit", "null", "switch", "base", 
                    "extern", "object", "this", "bool", "false", "operator", "throw", "break", 
                    "finally", "out", "true", "byte", "fixed", "override", "try", "case", "float", 
                    "params", "typeof", "catch", "for", "private", "uint", "char", "foreach", 
                    "protected", "ulong", "checked", "goto", "public", "unchecked", "class", "if", 
                    "readonly", "unsafe", "const", "implicit", "ref", "ushort", "continue", "in", 
                    "return", "using", "decimal", "int", "sbyte", "virtual", "default", "interface", 
                    "sealed", "volatile", "delegate", "internal", "short", "void", "do", "is", "sizeof", 
                    "while", "double", "lock", "stackalloc", "else", "long", "static", "enum", 
                    "namespace", "string", "var"
                };

            foreach (var k in keywordlist)
            {
                keywords.Add(k.ToUpper(CultureInfo.InvariantCulture), k);
            }
        }

        public static string ChangeClrName(string clrName, NameOptions options)
        {
            switch (options)
            {
                case NameOptions.MakeCollection:
                    if (clrName[0] == '@')
                    {
                        clrName = clrName.Remove(0, 1);
                    }

                    return clrName + "Collection";

                case NameOptions.MakeList:
                    return clrName + "List";

                case NameOptions.MakePlural:
                    return clrName + "s";

                case NameOptions.MakeField:
                    return clrName + "Field";

                case NameOptions.MakeLocal:
                    return clrName + "LocalType";

                case NameOptions.MakeUnion:
                    return clrName + "UnionValue";

                case NameOptions.MakeFixedValueField:
                    return clrName + "FixedValue";

                case NameOptions.MakeParam:
                    return clrName + "Param";

                case NameOptions.MakeDefaultValueField:
                    return clrName + "DefaultValue";
            }

            return clrName;
        }

        public static string GetServicesClassName()
        {
            return Constants.LinqToXsdTypeManager;
        }

        public static int GetUniqueID()
        {
            Interlocked.Increment(ref uniqueIdCounter);
            return uniqueIdCounter;
        }

        public static bool isKeyword(string identifier)
        {
            return keywords.ContainsKey(identifier.ToUpper(CultureInfo.InvariantCulture));
        }

        public static string MakeValidCLRNamespace(string xsdNamespace, bool nameMangler2)
        {
            if (xsdNamespace == null || xsdNamespace == string.Empty)
            {
                return string.Empty;
            }

            xsdNamespace = xsdNamespace.Replace("http://", string.Empty);
            if (xsdNamespace == string.Empty)
            {
                return string.Empty;
            }

            if (nameMangler2)
            {
                xsdNamespace = xsdNamespace.Replace('.', '_').Replace('-', '_');
            }

            string[] pieces = xsdNamespace.Split('/', '.', ':', '-');
            string clrNS = MakeValidIdentifier(pieces[0], nameMangler2);
            for (int i = 1; i < pieces.Length; i++)
            {
                if (pieces[i] != string.Empty)
                {
                    clrNS += "." + MakeValidIdentifier(pieces[i], nameMangler2);
                }
            }

            return clrNS;
        }

        public static string MakeValidIdentifier(string identifierName, bool nameMangler2)
        {
            if (nameMangler2)
            {
                if (char.IsDigit(identifierName[0]))
                {
                    identifierName = "_" + identifierName;
                }

                identifierName = identifierName.Replace('.', '_').Replace('-', '_');
            }
            else
            {
                identifierName = CodeIdentifier.MakeValid(identifierName);
            }

            if (isKeyword(identifierName))
            {
                return "@" + identifierName;
            }

            return identifierName;
        }
    }

    internal class SymbolEntry
    {
        public string clrNamespace;

        public string identifierName; // clr-name

        public string symbolName; // schema-name

        public string xsdNamespace;

        public override bool Equals(object obj)
        {
            SymbolEntry se = obj as SymbolEntry;
            if (se != null)
            {
                return (xsdNamespace == se.xsdNamespace)
                       && identifierName.Equals(se.identifierName, StringComparison.OrdinalIgnoreCase);
            }

            return false;
        }

        public override int GetHashCode()
        {
            return identifierName.ToUpper(CultureInfo.InvariantCulture).GetHashCode();
        }

        public bool isNameFixed()
        {
            return symbolName != identifierName;
        }
    }

    internal class GlobalSymbolTable
    {
        internal int nFixedNames;

        internal Dictionary<XmlSchemaObject, string> schemaNameToIdentifiers;

        internal Dictionary<SymbolEntry, SymbolEntry> symbols;

        private readonly LinqToXsdSettings configSettings;

        public GlobalSymbolTable(LinqToXsdSettings settings)
        {
            configSettings = settings;
            symbols = new Dictionary<SymbolEntry, SymbolEntry>();
            schemaNameToIdentifiers = new Dictionary<XmlSchemaObject, string>();
        }

        public SymbolEntry AddElement(XmlSchemaElement element)
        {
            return AddSymbol(element.QualifiedName, element, string.Empty);
        }

        public SymbolEntry AddType(XmlQualifiedName name, XmlSchemaType type)
        {
            return AddSymbol(name, type, Constants.TypeSuffix);
        }

        protected SymbolEntry AddSymbol(XmlQualifiedName qname, XmlSchemaObject schemaObject, string suffix)
        {
            var symbol = new SymbolEntry();
            symbol.xsdNamespace = qname.Namespace;
            symbol.clrNamespace = configSettings.GetClrNamespace(qname.Namespace);
            symbol.symbolName = qname.Name;
            var identifierName = NameGenerator.MakeValidIdentifier(symbol.symbolName, this.configSettings.NameMangler2);
            symbol.identifierName = identifierName;
            int id = 0;
            if (symbols.ContainsKey(symbol))
            {
                identifierName = identifierName + suffix;
                symbol.identifierName = identifierName;
                while (symbols.ContainsKey(symbol))
                {
                    id++;
                    symbol.identifierName = identifierName + id.ToString(CultureInfo.InvariantCulture.NumberFormat);
                }
            }

            if (symbol.isNameFixed())
            {
                nFixedNames++;
            }

            symbols.Add(symbol, symbol);

            // Type vs typeName
            schemaNameToIdentifiers.Add(schemaObject, symbol.identifierName);
            return symbol;
        }
    }

    internal class AnonymousType
    {
        public string identifier;

        public XmlSchemaElement parentElement;

        public ClrTypeReference typeRefence;

        public XmlSchemaComplexType wrappingType;
    }

    internal class LocalSymbolTable
    {
        private readonly LinqToXsdSettings ConfigSettings;

        private List<AnonymousType> anonymousTypes;

        private Hashtable qNameToSymbol;

        private Hashtable symbolToQName;

        public LocalSymbolTable(LinqToXsdSettings configSettings)
        {
            this.ConfigSettings = configSettings;
        }

        public void AddAnonymousType(
            string identifier, 
            XmlSchemaElement parentElement, 
            ClrTypeReference parentElementTypeRef)
        {
            AnonymousType at = new AnonymousType();
            at.identifier = identifier;
            at.typeRefence = parentElementTypeRef;
            at.parentElement = parentElement;
            anonymousTypes.Add(at);
        }

        public string AddAttribute(XmlSchemaAttribute attribute)
        {
            string identifierName = NameGenerator.MakeValidIdentifier(
                attribute.QualifiedName.Name, 
                this.ConfigSettings.NameMangler2);
            identifierName = getSymbol(identifierName, Constants.LocalAttributeConflictSuffix);
            symbolToQName.Add(identifierName.ToUpper(CultureInfo.InvariantCulture), attribute.QualifiedName);
            return identifierName;
        }

        public void AddComplexRestrictedContentType(XmlSchemaComplexType wrappingType, ClrTypeReference wrappingTypeRef)
        {
            string identifier = NameGenerator.MakeValidIdentifier(wrappingType.Name, this.ConfigSettings.NameMangler2);
            AnonymousType at = new AnonymousType();
            at.identifier = identifier;
            at.typeRefence = wrappingTypeRef;
            at.wrappingType = wrappingType;
            anonymousTypes.Add(at);
        }

        public string AddLocalElement(XmlSchemaElement element)
        {
            string identifierName = (string)qNameToSymbol[element.QualifiedName];
            if (identifierName != null)
            {
                return identifierName;
            }

            identifierName = NameGenerator.MakeValidIdentifier(
                element.QualifiedName.Name, 
                this.ConfigSettings.NameMangler2);
            identifierName = getSymbol(identifierName, Constants.LocalElementConflictSuffix);
            symbolToQName.Add(identifierName.ToUpper(CultureInfo.InvariantCulture), element.QualifiedName);
            qNameToSymbol.Add(element.QualifiedName, identifierName);
            return identifierName;
        }

        public string AddMember(string identifierName)
        {
            // not making valid. Assuming this has already been done. 
            string outputSymbol = null;
            outputSymbol = getSymbol(identifierName, string.Empty);
            symbolToQName.Add(outputSymbol.ToUpper(CultureInfo.InvariantCulture), identifierName);

            return outputSymbol;
        }

        public List<AnonymousType> GetAnonymousTypes()
        {
            foreach (AnonymousType at in anonymousTypes)
            {
                ClrTypeReference typeReference = at.typeRefence;
                string typeIdentifier = getSymbol(at.identifier, Constants.LocalTypeSuffix);
                symbolToQName.Add(typeIdentifier.ToUpper(CultureInfo.InvariantCulture), XmlQualifiedName.Empty);
                typeReference.Name = typeIdentifier;
                at.identifier = typeIdentifier;
            }

            return anonymousTypes;
        }

        public void Init(XmlSchemaElement element)
        {
            Init(element.QualifiedName.Name);
        }

        public void Init(XmlSchemaType type)
        {
            Init(type.QualifiedName.Name);
        }

        public void Init(string className)
        {
            if (anonymousTypes == null)
            {
                symbolToQName = new Hashtable();
                qNameToSymbol = new Hashtable();
                anonymousTypes = new List<AnonymousType>();
            }
            else
            {
                Reset();
            }

            symbolToQName.Add(className.ToUpper(CultureInfo.InvariantCulture), XmlQualifiedName.Empty);
        }

        public void RegisterMember(string identifierName)
        {
            string outputSymbol = null;
            outputSymbol = AddMember(identifierName);

            // We shouldn't be getting collisions for 
            // identifiers that are hard-coded into classes
            Debug.Assert(outputSymbol == identifierName);
        }

        public void Reset()
        {
            symbolToQName.Clear();
            qNameToSymbol.Clear();
            if (anonymousTypes.Count > 0)
            {
                anonymousTypes = new List<AnonymousType>();
            }
        }

        private string getSymbol(string identifierName, string suffix)
        {
            int id = 0;
            string symbol = identifierName;
            string symbolU = symbol.ToUpper(CultureInfo.InvariantCulture);
            if (symbolToQName[symbolU] == null)
            {
                return symbol;
            }

            symbol = symbol + suffix;
            symbolU = symbol.ToUpper(CultureInfo.InvariantCulture);
            string temp = symbolU;

            while (symbolToQName[symbolU] != null)
            {
                id++;
                symbolU = temp + id.ToString(CultureInfo.InvariantCulture.NumberFormat);
            }

            if (id > 0)
            {
                symbol = symbol + id.ToString(CultureInfo.InvariantCulture.NumberFormat);
            }

            return symbol;
        }
    }
}