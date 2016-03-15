// -----------------------------------------------------------------------
// <copyright file="SimpleTypeValidator.cs" company="EUROSTAT">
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
    using System.Collections;
    using System.Collections.Generic;
    using System.Diagnostics;
    using System.Text;
    using System.Text.RegularExpressions;
    using System.Xml;
    using System.Xml.Schema;

    public class RestrictionFacets
    {
        internal ArrayList Enumeration;

        internal RestrictionFlags Flags = 0;

        internal int FractionDigits;

        internal int Length;

        internal object MaxExclusive;

        internal object MaxInclusive;

        internal int MaxLength;

        internal object MinExclusive;

        internal object MinInclusive;

        internal int MinLength;

        internal ArrayList Patterns;

        internal int TotalDigits;

        internal XmlSchemaWhiteSpace WhiteSpace;

        private readonly bool hasLexicalFacets;

        private readonly bool hasValueFacets;

        public RestrictionFacets(
            RestrictionFlags flags, 
            object[] enumeration, 
            int fractionDigits, 
            int length, 
            object maxExclusive, 
            object maxInclusive, 
            int maxLength, 
            object minExclusive, 
            object minInclusive, 
            int minLength, 
            string[] patterns, 
            int totalDigits, 
            XmlSchemaWhiteSpace whiteSpace)
        {
            hasValueFacets = false;
            hasLexicalFacets = false;
            if ((flags & RestrictionFlags.Enumeration) != 0)
            {
                this.Enumeration = new ArrayList();
                foreach (object o in enumeration)
                {
                    this.Enumeration.Add(o);
                }

                hasValueFacets = true;
            }

            if ((flags & RestrictionFlags.FractionDigits) != 0)
            {
                this.FractionDigits = fractionDigits;
                hasValueFacets = true;
            }

            if ((flags & RestrictionFlags.Length) != 0)
            {
                this.Length = length;
                hasValueFacets = true;
            }

            if ((flags & RestrictionFlags.MaxExclusive) != 0)
            {
                this.MaxExclusive = maxExclusive;
                hasValueFacets = true;
            }

            if ((flags & RestrictionFlags.MaxInclusive) != 0)
            {
                this.MaxInclusive = maxInclusive;
                hasValueFacets = true;
            }

            if ((flags & RestrictionFlags.MaxLength) != 0)
            {
                this.MaxLength = maxLength;
                hasValueFacets = true;
            }

            if ((flags & RestrictionFlags.MinExclusive) != 0)
            {
                this.MinExclusive = minExclusive;
                hasValueFacets = true;
            }

            if ((flags & RestrictionFlags.MinInclusive) != 0)
            {
                this.MinInclusive = minInclusive;
                hasValueFacets = true;
            }

            if ((flags & RestrictionFlags.MinLength) != 0)
            {
                this.MinLength = minLength;
                hasValueFacets = true;
            }

            if ((flags & RestrictionFlags.Pattern) != 0)
            {
                CompilePatterns(patterns);
                hasLexicalFacets = true;
            }

            if ((flags & RestrictionFlags.TotalDigits) != 0)
            {
                this.TotalDigits = totalDigits;
                hasValueFacets = true;
            }

            if ((flags & RestrictionFlags.WhiteSpace) != 0)
            {
                hasLexicalFacets = true;
                this.WhiteSpace = whiteSpace;
            }

            this.Flags = flags;
        }

        public bool HasLexicalFacets
        {
            get
            {
                return hasLexicalFacets;
            }
        }

        public bool HasValueFacets
        {
            get
            {
                return hasValueFacets;
            }
        }

        internal void CompilePatterns(string[] patternStrs)
        {
            if (Patterns == null)
            {
                Patterns = new ArrayList();
            }
            else
            {
                Patterns.Clear();
            }

            foreach (string str in patternStrs)
            {
                Patterns.Add(new Regex(str));
            }
        }
    }

    public class SimpleTypeValidator
    {
        internal FacetsChecker facetsChecker;

        private readonly XmlSchemaDatatype dataType;

        private readonly RestrictionFacets restrictionFacets;

        private readonly XmlSchemaDatatypeVariety variety;

        internal SimpleTypeValidator(
            XmlSchemaDatatypeVariety variety, 
            XmlSchemaSimpleType type, 
            FacetsChecker facetsChecker, 
            RestrictionFacets facets)
        {
            this.restrictionFacets = facets;
            this.facetsChecker = facetsChecker;
            this.dataType = type.Datatype;
            this.variety = variety;
        }

        internal XmlSchemaDatatype DataType
        {
            get
            {
                return dataType;
            }
        }

        internal RestrictionFacets RestrictionFacets
        {
            get
            {
                return restrictionFacets;
            }
        }

        internal XmlSchemaDatatypeVariety Variety
        {
            get
            {
                return variety;
            }
        }

        internal virtual Exception TryParseString(
            object value, 
            NameTable nameTable, 
            XNamespaceResolver resolver, 
            out string parsedString)
        {
            throw new InvalidOperationException();
        }

        internal virtual Exception TryParseValue(
            object value, 
            NameTable nameTable, 
            XNamespaceResolver resolver, 
            out SimpleTypeValidator matchingType, 
            out object typedValue)
        {
            throw new InvalidOperationException();
        }
    }

    public class AtomicSimpleTypeValidator : SimpleTypeValidator
    {
        public AtomicSimpleTypeValidator(XmlSchemaSimpleType type, RestrictionFacets facets)
            : base(XmlSchemaDatatypeVariety.Atomic, type, FacetsChecker.GetFacetsChecker(type.Datatype.TypeCode), facets
                )
        {
        }

        internal override Exception TryParseString(
            object value, 
            NameTable nameTable, 
            XNamespaceResolver resolver, 
            out string parsedString)
        {
            parsedString = value as string;
            if (parsedString == null)
            {
                try
                {
                    parsedString = (string)DataType.ChangeType(value, XTypedServices.typeOfString);
                }
                catch (Exception e)
                {
                    return e;
                }
            }

            return null;
        }

        internal override Exception TryParseValue(
            object value, 
            NameTable nameTable, 
            XNamespaceResolver resolver, 
            out SimpleTypeValidator matchingType, 
            out object typedValue)
        {
            Exception e = TryMatchAtomicType(value, nameTable, resolver);
            matchingType = null;
            typedValue = null;
            if (e != null)
            {
                return e;
            }

            try
            {
                if (RestrictionFacets != null && RestrictionFacets.HasLexicalFacets)
                {
                    string parsedString = null;
                    e = TryParseString(value, nameTable, resolver, out parsedString);
                    if (e == null)
                    {
                        e = facetsChecker.CheckLexicalFacets(ref parsedString, value, nameTable, resolver, this);
                    }
                }

                if (e == null)
                {
                    e = facetsChecker.CheckValueFacets(value, this);
                }

                if (e == null)
                {
                    matchingType = this;

                    // Do not cast the dates to DateTime object. They must be as they appear in the XML
                    if (this.DataType.ValueType == typeof(DateTime))
                    {
                        typedValue = value;
                    }
                    else
                    {
                        typedValue = DataType.ChangeType(value, this.DataType.ValueType);
                    }
                }

                return e;
            }
            catch (Exception ee)
            {
                return ee;
            }
        }

        private Exception TryMatchAtomicType(object value, NameTable nameTable, XNamespaceResolver resolver)
        {
            XmlSchemaDatatype datatype = DataType;
            XmlTypeCode typeCode = datatype.TypeCode;
            Exception exception = null;
            try
            {
                datatype.ChangeType(value, DataType.ValueType, resolver);
            }
            catch (Exception e)
            {
                exception = e;
            }

            return exception;
        }
    }

    public class ListSimpleTypeValidator : SimpleTypeValidator
    {
        private readonly SimpleTypeValidator itemType;

        public ListSimpleTypeValidator(XmlSchemaSimpleType type, RestrictionFacets facets, SimpleTypeValidator itemType)
            : base(XmlSchemaDatatypeVariety.List, type, FacetsChecker.ListFacetsChecker, facets)
        {
            this.itemType = itemType;
        }

        internal SimpleTypeValidator ItemType
        {
            get
            {
                return itemType;
            }
        }

        // Two helper functions for the two-way conversions between list and string
        internal static Exception ToList(object value, ref IList list)
        {
            Exception e = null;
            if (value is IList)
            {
                list = (IList)value;
            }
            else if (value is string)
            {
                string strValue = value as string;
                string[] items = strValue.Split(' ');
                list = new List<object>(items);
            }
            else
            {
                e = new InvalidCastException();
            }

            return e;
        }

        internal static string ToString(object value)
        {
            Debug.Assert(value is IEnumerable);
            IEnumerable list = (IEnumerable)value;
            StringBuilder bldr = new StringBuilder();

            foreach (object o in list)
            {
                // Separate values by single space character
                if (bldr.Length != 0)
                {
                    bldr.Append(' ');
                }

                bldr.Append(o);
            }

            return bldr.ToString();
        }

        internal override Exception TryParseString(
            object value, 
            NameTable nameTable, 
            XNamespaceResolver resolver, 
            out string parsedString)
        {
            parsedString = value as string;

            if (parsedString != null)
            {
                return null;
            }

            IEnumerable list = value as IEnumerable;
            if (list == null)
            {
                return new InvalidCastException();
            }

            StringBuilder bldr = new StringBuilder();
            foreach (object o in list)
            {
                // Separate values by single space character
                if (bldr.Length != 0)
                {
                    bldr.Append(' ');
                }

                // Append string value of next item in the list
                string s = null;
                Exception ie = itemType.TryParseString(o, nameTable, resolver, out s);
                if (ie == null)
                {
                    bldr.Append(s);
                }
                else
                {
                    return ie;
                }
            }

            parsedString = bldr.ToString();

            return null;
        }

        internal override Exception TryParseValue(
            object value, 
            NameTable nameTable, 
            XNamespaceResolver resolver, 
            out SimpleTypeValidator matchingType, 
            out object typedValue)
        {
            // Only accepts string and IEnumerable
            Exception e = null;
            typedValue = null;
            matchingType = null;

            if (RestrictionFacets != null && RestrictionFacets.HasLexicalFacets)
            {
                string parsedString = null;
                e = TryParseString(value, nameTable, resolver, out parsedString);
                if (e == null)
                {
                    e = facetsChecker.CheckLexicalFacets(ref parsedString, value, nameTable, resolver, this);
                }
            }

            if (e == null)
            {
                e = facetsChecker.CheckValueFacets(value, this);
            }

            if (e != null)
            {
                return e;
            }

            // Check item type level
            IList listItems = null;
            e = ToList(value, ref listItems);
            if (e != null)
            {
                return e;
            }

            foreach (object listItem in listItems)
            {
                object typedItemValue = null;
                SimpleTypeValidator itemMatchingType = null;
                e = itemType.TryParseValue(listItem, nameTable, resolver, out itemMatchingType, out typedItemValue);
                if (e != null)
                {
                    return e;
                }
            }

            // Passed all the restriction checks
            typedValue = listItems;
            matchingType = this;
            return null;
        }
    }

    public class UnionSimpleTypeValidator : SimpleTypeValidator
    {
        private readonly SimpleTypeValidator[] memberTypes;

        public UnionSimpleTypeValidator(
            XmlSchemaSimpleType type, 
            RestrictionFacets facets, 
            SimpleTypeValidator[] memberTypes)
            : base(XmlSchemaDatatypeVariety.Union, type, FacetsChecker.UnionFacetsChecker, facets)
        {
            this.memberTypes = memberTypes;
        }

        internal SimpleTypeValidator[] MemberTypes
        {
            get
            {
                return memberTypes;
            }
        }

        internal override Exception TryParseValue(
            object value, 
            NameTable nameTable, 
            XNamespaceResolver resolver, 
            out SimpleTypeValidator matchingType, 
            out object typedValue)
        {
            typedValue = null;
            matchingType = null;
            if (value == null)
            {
                return new ArgumentNullException("Argument value should not be null.");
            }

            object typedMemberValue = null;
            foreach (SimpleTypeValidator memberType in memberTypes)
            {
                if (memberType.TryParseValue(value, nameTable, resolver, out matchingType, out typedMemberValue) == null)
                {
                    break;
                }
            }

            if (typedMemberValue == null)
            {
                return new UnionMemberTypeNotFoundException(value, this);
            }

            Exception e = null;
            if (this.RestrictionFacets != null && this.RestrictionFacets.HasLexicalFacets)
            {
                string parsedString = null;
                e = matchingType.TryParseString(value, nameTable, resolver, out parsedString);
                if (e == null)
                {
                    e = this.facetsChecker.CheckLexicalFacets(ref parsedString, value, nameTable, resolver, this);
                }
            }

            if (e == null)
            {
                e = this.facetsChecker.CheckValueFacets(typedMemberValue, this);
            }

            if (e != null)
            {
                return e;
            }

            typedValue = typedMemberValue;
            return null;
        }
    }
}