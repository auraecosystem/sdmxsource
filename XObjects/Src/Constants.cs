// -----------------------------------------------------------------------
// <copyright file="Constants.cs" company="EUROSTAT">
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
    internal static class Constants
    {
        public const string Any = "Any";

        public const string AtomicSimpleTypeValidator = "Xml.Schema.Linq.AtomicSimpleTypeValidator";

        public const string BuildElementDictionary = "BuildElementDictionary";

        // XElement Method Calls
        public const string BuildTypeDictionary = "BuildTypeDictionary";

        public const string BuildWrapperDictionary = "BuildWrapperDictionary";

        public const string ChoiceContentModelEntity = "ChoiceContentModelEntity";

        public const string CInnerTypePropertyName = "Content";

        // Variable names in properties and constructors
        public const string ContentModelMember = "contentModel";

        public const string ContentModelType = "ContentModelEntity";

        public const string Datatype = "Datatype";

        public const int DecimalMaxPower = 29;

        public const string Default = "Default";

        public const string ElementDictionaryField = "elementDictionary";

        public const string EmptyDictionaryField = "EmptyDictionary";

        public const string EmptyTypeMappingDictionary = "EmptyTypeMappingDictionary";

        public const string EqualityCheck = "Equals";

        public const string FSMClass = "FSM";

        // Contants used in FSM
        public const string FSMMember = "validationStates";

        public const string FxtNs = "http://www.microsoft.com/FXT";

        // XTypedElement Method calls
        public const string GetBuiltInSimpleType = "GetBuiltInSimpleType";

        // Code Gen Helper Method calls
        public const string GetContentModel = "GetContentModel";

        public const string GetFSM = "GetValidationStates";

        public const string GetRootType = "GetRootType";

        public const string GlobalElementDictionary = "GlobalElementDictionary";

        // Field, Property names
        public const string GlobalTypeDictionary = "GlobalTypeDictionary";

        // Interfaces
        public const string ILinqToXsdTypeManager = "ILinqToXsdTypeManager";

        public const string InitFSM = "InitFSM";

        public const string Initialize = "Initialize";

        public const string InnerTypeParamName = "content";

        public const string Int = "System.Int32";

        public const string IXMetaData = "IXMetaData";

        public const string IXmlSerializable = "IXmlSerializable";

        public const string LinqToXsdException = "LinqToXsdException";

        public const string LinqToXsdTypeManager = "LinqToXsdTypeManager";

        public const string ListSimpleTypeValidator = "Xml.Schema.Linq.ListSimpleTypeValidator";

        public const string LocalAttributeConflictSuffix = "";

        public const string LocalElementConflictSuffix = "";

        public const string LocalElementDictionaryField = "localElementDictionary";

        public const string LocalElementsDictionary = "LocalElementsDictionary";

        public const string LocalTypeSuffix = "LocalType";

        public const string NamedContentModelEntity = "NamedContentModelEntity";

        public const string Origin = "SchemaOrigin";

        public const string ParseListValue = "ParseListValue";

        public const string ParseUnionValue = "ParseUnionValue";

        public const string ParseValue = "ParseValue";

        public const string RestrictionFacets = "Xml.Schema.Linq.RestrictionFacets";

        public const string RestrictionFlags = "Xml.Schema.Linq.RestrictionFlags";

        public const string RootContentTypeMapping = "RootContentTypeMapping";

        public const string SchemaName = "SchemaName";

        public const string SequenceContentModelEntity = "SequenceContentModelEntity";

        public const string SetInnerType = "SetInnerType";

        public const string SetList = "SetList";

        public const string SetSubstitutionMember = "SetSubstitutionMember";

        public const string SimpleTypeDefInnerType = "TypeDefinition";

        public const string SimpleTypeValidator = "Xml.Schema.Linq.SimpleTypeValidator";

        public const string SingleTrans = "SingleTransition";

        public const string SInnerTypePropertyName = "TypedValue";

        public const string SubstitutedContentModelEntity = "SubstitutedContentModelEntity";

        public const string ToSubstitutedXTypedElement = "ToSubstitutedXTypedElement";

        public const string ToXTypedElement = "ToXTypedElement";

        public const string TransitionsVar = "transitions";

        public const string TypeDictionaryField = "typeDictionary";

        public const string TypedXLinqNs = "http://www.microsoft.com/xml/schema/linq";

        public const string TypeManager = "TypeManager";

        public const string TypeManagerInstance = "Instance";

        public const string TypeManagerSingletonField = "typeManagerSingleton";

        public const string TypeOrigin = "TypeOrigin";

        // Prefixes/Suffixes for name handling
        public const string TypeSuffix = "Type";

        public const string UnionSimpleTypeValidator = "Xml.Schema.Linq.UnionSimpleTypeValidator";

        public const string Untyped = "Untyped";

        public const string WildCard = "WildCard";

        public const string WrapperDictionaryField = "wrapperDictionary";

        // Custom Attribute names
        public const string XElement = "XElement";

        public const string XmlSchemaType = "XmlSchemaType";

        public const string XmlSchemaWhiteSpace = "XmlSchemaWhiteSpace";

        public const string XmlTypeCode = "XmlTypeCode";

        public const string XNameType = "XName";

        public const string XSD = "http://www.w3.org/2001/XMLSchema";

        public const string XSimpleList = "XSimpleList";

        // Classes / struct
        public const string XTypedElement = "XTypedElement";

        public const string XTypedList = "XTypedList";

        public const string XTypedServices = "XTypedServices";

        public const string XTypedSubstitutedList = "XTypedSubstitutedList";
    }
}