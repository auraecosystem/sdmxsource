// -----------------------------------------------------------------------
// <copyright file="CompiledFacets.cs" company="EUROSTAT">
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
    using System.Xml;
    using System.Xml.Schema;

    using Xml.Schema.Linq.CodeGen;

    internal class CompiledFacets
    {
        private ArrayList enumerations;

        private RestrictionFlags flags;

        private int fractionDigits;

        private int length;

        private object maxExclusive;

        private object maxInclusive;

        private int maxLength;

        private object minExclusive;

        private object minInclusive;

        private int minLength;

        private ArrayList patterns;

        private int totalDigits;

        private XmlSchemaWhiteSpace whiteSpace;

        public CompiledFacets(XmlSchemaDatatype dt)
        {
            whiteSpace = dt.GetBuiltInWSFacet();
        }

        public ArrayList Enumeration
        {
            get
            {
                return enumerations;
            }
        }

        public RestrictionFlags Flags
        {
            get
            {
                return flags;
            }
        }

        public int FractionDigits
        {
            get
            {
                return fractionDigits;
            }
        }

        public int Length
        {
            get
            {
                return length;
            }
        }

        public object MaxExclusive
        {
            get
            {
                return maxExclusive;
            }
        }

        public object MaxInclusive
        {
            get
            {
                return maxInclusive;
            }
        }

        public int MaxLength
        {
            get
            {
                return maxLength;
            }
        }

        public object MinExclusive
        {
            get
            {
                return minExclusive;
            }
        }

        public object MinInclusive
        {
            get
            {
                return minInclusive;
            }
        }

        public int MinLength
        {
            get
            {
                return minLength;
            }
        }

        public ArrayList Patterns
        {
            get
            {
                return patterns;
            }
        }

        public int TotalDigits
        {
            get
            {
                return totalDigits;
            }
        }

        public XmlSchemaWhiteSpace WhiteSpace
        {
            get
            {
                return whiteSpace;
            }
        }

        public void compileFacets(XmlSchemaSimpleType simpleType)
        {
            XmlSchemaSimpleType type = simpleType;
            XmlSchemaSimpleType enumSimpleType = null; // simpletype that has most restricted enums.
            flags = 0;
            while (type != null && !string.Equals(type.QualifiedName.Namespace, Constants.XSD, StringComparison.Ordinal))
            {
                XmlSchemaSimpleTypeRestriction simpleTypeRestriction = type.Content as XmlSchemaSimpleTypeRestriction;
                if (simpleTypeRestriction != null)
                {
                    foreach (XmlSchemaFacet facet in simpleTypeRestriction.Facets)
                    {
                        if (facet is XmlSchemaMinLengthFacet)
                        {
                            if ((flags & RestrictionFlags.MinLength) == 0)
                            {
                                minLength = XmlConvert.ToInt32(facet.Value);
                                flags |= RestrictionFlags.MinLength;
                            }
                        }
                        else if (facet is XmlSchemaMaxLengthFacet)
                        {
                            if ((flags & RestrictionFlags.MaxLength) == 0)
                            {
                                maxLength = XmlConvert.ToInt32(facet.Value);
                                flags |= RestrictionFlags.MaxLength;
                            }
                        }
                        else if (facet is XmlSchemaLengthFacet)
                        {
                            if ((flags & RestrictionFlags.Length) == 0)
                            {
                                length = XmlConvert.ToInt32(facet.Value);
                                flags |= RestrictionFlags.Length;
                            }
                        }
                        else if (facet is XmlSchemaEnumerationFacet)
                        {
                            if (enumSimpleType == null)
                            {
                                enumerations = new ArrayList();
                                flags |= RestrictionFlags.Enumeration;
                                enumSimpleType = type;
                            }
                            else if (enumSimpleType != type)
                            {
                                continue;
                            }

                            enumerations.Add(type.BaseXmlSchemaType.Datatype.ParseValue(facet.Value, null, null));
                        }
                        else if (facet is XmlSchemaPatternFacet)
                        {
                            if (patterns == null)
                            {
                                patterns = new ArrayList();
                                flags |= RestrictionFlags.Pattern;
                            }

                            patterns.Add(facet.Value);
                        }
                        else if (facet is XmlSchemaMaxInclusiveFacet)
                        {
                            if ((flags & RestrictionFlags.MaxInclusive) == 0)
                            {
                                maxInclusive = type.BaseXmlSchemaType.Datatype.ParseValue(facet.Value, null, null);
                                flags |= RestrictionFlags.MaxInclusive;
                            }
                        }
                        else if (facet is XmlSchemaMaxExclusiveFacet)
                        {
                            if ((flags & RestrictionFlags.MaxExclusive) == 0)
                            {
                                maxExclusive = type.BaseXmlSchemaType.Datatype.ParseValue(facet.Value, null, null);
                                flags |= RestrictionFlags.MaxExclusive;
                            }
                        }
                        else if (facet is XmlSchemaMinExclusiveFacet)
                        {
                            if ((flags & RestrictionFlags.MinExclusive) == 0)
                            {
                                minExclusive = type.BaseXmlSchemaType.Datatype.ParseValue(facet.Value, null, null);
                                flags |= RestrictionFlags.MinExclusive;
                            }
                        }
                        else if (facet is XmlSchemaMinInclusiveFacet)
                        {
                            if ((flags & RestrictionFlags.MinInclusive) == 0)
                            {
                                minInclusive = type.BaseXmlSchemaType.Datatype.ParseValue(facet.Value, null, null);
                                flags |= RestrictionFlags.MinInclusive;
                            }
                        }
                        else if (facet is XmlSchemaFractionDigitsFacet)
                        {
                            if ((flags & RestrictionFlags.FractionDigits) == 0)
                            {
                                fractionDigits = XmlConvert.ToInt32(facet.Value);
                                flags |= RestrictionFlags.FractionDigits;
                            }
                        }
                        else if (facet is XmlSchemaTotalDigitsFacet)
                        {
                            if ((flags & RestrictionFlags.TotalDigits) == 0)
                            {
                                totalDigits = XmlConvert.ToInt32(facet.Value);
                                flags |= RestrictionFlags.TotalDigits;
                            }
                        }
                        else if (facet is XmlSchemaWhiteSpaceFacet)
                        {
                            if ((flags & RestrictionFlags.WhiteSpace) == 0)
                            {
                                if (facet.Value == "preserve")
                                {
                                    whiteSpace = XmlSchemaWhiteSpace.Preserve;
                                }
                                else if (facet.Value == "replace")
                                {
                                    whiteSpace = XmlSchemaWhiteSpace.Replace;
                                }
                                else if (facet.Value == "collapse")
                                {
                                    whiteSpace = XmlSchemaWhiteSpace.Collapse;
                                }

                                flags |= RestrictionFlags.WhiteSpace;
                            }
                        }
                        else
                        {
                        }
                    }
                }

                type = type.BaseXmlSchemaType as XmlSchemaSimpleType;
            }
        }
    }
}