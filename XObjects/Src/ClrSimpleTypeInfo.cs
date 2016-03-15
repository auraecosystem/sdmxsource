// -----------------------------------------------------------------------
// <copyright file="ClrSimpleTypeInfo.cs" company="EUROSTAT">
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
    using System.Collections.Generic;
    using System.Diagnostics;
    using System.Xml.Schema;

    // Special casing types with valid data type
    internal abstract class ClrSimpleTypeInfo : ClrTypeInfo
    {
        private XmlSchemaType innerType;

        private readonly XmlSchemaDatatypeVariety variety;

        internal ClrSimpleTypeInfo(XmlSchemaType innerType)
        {
            this.innerType = innerType;
            this.variety = innerType.Datatype.Variety;
        }

        public XmlSchemaDatatype Datatype
        {
            get
            {
                return innerType.Datatype;
            }
        }

        public XmlTypeCode TypeCode
        {
            get
            {
                return innerType.Datatype.TypeCode;
            }
        }

        public XmlSchemaDatatypeVariety Variety
        {
            get
            {
                return variety;
            }
        }

        internal XmlSchemaType InnerType
        {
            get
            {
                return innerType;
            }

            set
            {
                innerType = value;
            }
        }

        internal bool IsGlobal
        {
            get
            {
                XmlSchemaSimpleType st = innerType as XmlSchemaSimpleType;
                if (st != null)
                {
                    return !st.IsBuiltInSimpleType() && !st.QualifiedName.IsEmpty;
                }

                return false;
            }
        }

        internal CompiledFacets RestrictionFacets
        {
            get
            {
                return GetFacets(innerType);
            }
        }

        internal static ClrSimpleTypeInfo CreateSimpleTypeInfo(XmlSchemaType type)
        {
            ClrSimpleTypeInfo typeInfo = null;

            Debug.Assert(type.Datatype != null);
            switch (type.Datatype.Variety)
            {
                case XmlSchemaDatatypeVariety.Atomic:
                    typeInfo = new AtomicSimpleTypeInfo(type);
                    break;
                case XmlSchemaDatatypeVariety.List:
                    typeInfo = new ListSimpleTypeInfo(type);
                    break;
                case XmlSchemaDatatypeVariety.Union:
                    typeInfo = new UnionSimpleTypeInfo(type);
                    break;
                default:
                    break;
            }

            return typeInfo;
        }

        internal void UpdateClrTypeName(Dictionary<XmlSchemaObject, string> nameMappings, LinqToXsdSettings settings)
        {
            string identifier = null;
            string typeName = innerType.QualifiedName.Name;
            string clrNameSpace = settings.GetClrNamespace(innerType.QualifiedName.Namespace);
            if (nameMappings.TryGetValue(innerType, out identifier))
            {
                clrtypeName = identifier;
            }
            else
            {
                clrtypeName = typeName;
            }

            if (clrNameSpace != string.Empty)
            {
                clrtypeName = clrNameSpace + "." + clrtypeName;
            }
        }

        private static CompiledFacets GetFacets(XmlSchemaType type)
        {
            CompiledFacets compiledFacets = new CompiledFacets(type.Datatype);
            XmlSchemaSimpleType simpleType = type as XmlSchemaSimpleType;

            if (simpleType != null)
            {
                compiledFacets.compileFacets(simpleType);
            }

            return compiledFacets;
        }
    }

    internal class AtomicSimpleTypeInfo : ClrSimpleTypeInfo
    {
        internal AtomicSimpleTypeInfo(XmlSchemaType innerType)
            : base(innerType)
        {
        }
    }

    internal class ListSimpleTypeInfo : ClrSimpleTypeInfo
    {
        private ClrSimpleTypeInfo itemType;

        internal ListSimpleTypeInfo(XmlSchemaType innerType)
            : base(innerType)
        {
        }

        public ClrSimpleTypeInfo ItemType
        {
            get
            {
                if (itemType == null)
                {
                    XmlSchemaSimpleType st = InnerType as XmlSchemaSimpleType;
                    if (st == null)
                    {
                        XmlSchemaComplexType ct = InnerType as XmlSchemaComplexType;
                        st = ct.GetBaseSimpleType();
                    }

                    Debug.Assert(st.Datatype.Variety == XmlSchemaDatatypeVariety.List);
                    itemType = CreateSimpleTypeInfo(st.GetListItemType());
                }

                return itemType;
            }
        }
    }

    internal class UnionSimpleTypeInfo : ClrSimpleTypeInfo
    {
        private ClrSimpleTypeInfo[] memberTypes;

        internal UnionSimpleTypeInfo(XmlSchemaType innerType)
            : base(innerType)
        {
        }

        public ClrSimpleTypeInfo[] MemberTypes
        {
            get
            {
                if (memberTypes == null)
                {
                    XmlSchemaSimpleType st = InnerType as XmlSchemaSimpleType;
                    if (st == null)
                    {
                        XmlSchemaComplexType ct = InnerType as XmlSchemaComplexType;
                        st = ct.GetBaseSimpleType();
                    }

                    Debug.Assert(st.Datatype.Variety == XmlSchemaDatatypeVariety.Union);
                    XmlSchemaSimpleType[] innerMemberTypes = st.GetUnionMemberTypes();

                    memberTypes = new ClrSimpleTypeInfo[innerMemberTypes.Length];
                    for (int i = 0; i < innerMemberTypes.Length; i++)
                    {
                        memberTypes[i] = CreateSimpleTypeInfo(innerMemberTypes[i]);
                    }
                }

                return memberTypes;
            }
        }
    }
}