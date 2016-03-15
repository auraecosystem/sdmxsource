// -----------------------------------------------------------------------
// <copyright file="Enums.cs" company="EUROSTAT">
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

    public enum SchemaOrigin
    {
        None, 

        Element, 

        Attribute, 

        Fragment, 

        Text
    }

    public enum ContentModelType
    {
        None, 

        Sequence, 

        Choice, 

        All
    }

    public enum ContainerType
    {
        Attribute, 

        Element
    }

    public enum XmlSchemaWhiteSpace
    {
        Preserve, 

        Replace, 

        Collapse
    }

    [Flags]
    public enum RestrictionFlags
    {
        Length = 0x0001, 

        MinLength = 0x0002, 

        MaxLength = 0x0004, 

        Pattern = 0x0008, 

        Enumeration = 0x0010, 

        WhiteSpace = 0x0020, 

        MaxInclusive = 0x0040, 

        MaxExclusive = 0x0080, 

        MinInclusive = 0x0100, 

        MinExclusive = 0x0200, 

        TotalDigits = 0x0400, 

        FractionDigits = 0x0800
    }

    internal enum EditAction
    {
        None, 

        AddBefore, 

        AddAfter, 

        Append, 

        Update
    }
}

namespace Xml.Schema.Linq.CodeGen
{
    using System;

    public enum ParticleType
    {
        Empty, 

        Sequence, 

        Choice, 

        All, 

        Element, 

        Any, 

        GroupRef // Pre-compiled
    }

    internal enum Occurs
    {
        One = 1, 

        ZeroOrOne = 2, 

        ZeroOrMore = 3, 

        OneOrMore = 4
    }

    internal enum NameOptions
    {
        None, 

        MakeCollection, 

        MakeList, 

        MakePlural, 

        MakeField, 

        MakeParam, 

        MakeLocal, 

        MakeUnion, 

        MakeDefaultValueField, 

        MakeFixedValueField
    }

    internal enum ContentType
    {
        WildCardProperty, 

        Property, 

        Grouping
    }

    [Flags]
    internal enum GroupingFlags
    {
        None = 0x0000, 

        Nested = 0x0001, 

        Repeating = 0x0002, 

        HasChildGroups = 0x0004, 

        HasRepeatingGroups = 0x0008, 

        HasRecurrentElements = 0x0010, 

        Optional = 0x0020
    }

    [Flags]
    internal enum ClrTypeRefFlags
    {
        None = 0x00, 

        IsValueType = 0x01, 

        IsLocalType = 0x02, 

        IsSimpleType = 0x04, 

        IsAnyType = 0x08, 

        IsElementRef = 0x10, 

        IsUnion = 0x20, 

        IsSchemaList = 0x40, 

        Validate = 0x80
    }

    [Flags]
    internal enum ClrTypeFlags
    {
        None = 0x00, 

        IsAbstract = 0x01, 

        IsSealed = 0x02, 

        IsRoot = 0x04, 

        IsNested = 0x08, 

        InlineBaseType = 0x10, 

        IsSubstitutionHead = 0x20, 

        HasFixedValue = 0x40, 

        HasDefaultValue = 0x80, 

        HasElementWildCard = 0x100
    }

    [Flags]
    internal enum PropertyFlags
    {
        None = 0x00, 

        FromBaseType = 0x01, 

        IsDuplicate = 0x02, 

        HasFixedValue = 0x04, 

        HasDefaultValue = 0x08, 

        IsNew = 0x10, 

        IsList = 0x20, 

        IsNullable = 0x40, // For nullability of valueTypes

        VerifyRequired = 0x80
    }
}