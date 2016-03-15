// -----------------------------------------------------------------------
// <copyright file="XObjectsSimpleType.cs" company="EUROSTAT">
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
    using System.Diagnostics;
    using System.Xml.Linq;
    using System.Xml.Schema;

    public partial class XTypedElement
    {
        protected void SetAttributeWithValidation(
            XName name, 
            object value, 
            string propertyName, 
            SimpleTypeValidator typeDef)
        {
            // Set value with validation
            object typedValue = null;
            SimpleTypeValidator matchingType = null;
            Exception e = typeDef.TryParseValue(
                value, 
                XTypedServices.NameTable, 
                new XNamespaceResolver(this.GetUntyped()), 
                out matchingType, 
                out typedValue);

            if (e == null)
            {
                SetAttribute(name, typedValue, typeDef.DataType);
            }
            else
            {
                throw new LinqToXsdException(propertyName, e.Message);
            }
        }

        protected void SetElementWithValidation(
            XName name, 
            object value, 
            string propertyName, 
            SimpleTypeValidator typeDef)
        {
            // Set value after validation
            object typedValue = null;
            SimpleTypeValidator matchingType = null;
            Exception e = typeDef.TryParseValue(
                value, 
                XTypedServices.NameTable, 
                new XNamespaceResolver(this.GetUntyped()), 
                out matchingType, 
                out typedValue);

            if (e == null)
            {
                SetElement(name, typedValue, typeDef.DataType);
            }
            else
            {
                throw new LinqToXsdException(propertyName, e.Message);
            }
        }

        protected void SetListAttribute(XName name, object value, XmlSchemaDatatype datatype)
        {
            SetAttribute(name, ListSimpleTypeValidator.ToString(value), datatype);
        }

        protected void SetListAttributeWithValidation(
            XName name, 
            object value, 
            string propertyName, 
            SimpleTypeValidator typeDef)
        {
            object typedValue;
            SimpleTypeValidator matchingType = null;
            Exception e = typeDef.TryParseValue(
                value, 
                XTypedServices.NameTable, 
                new XNamespaceResolver(this.Untyped), 
                out matchingType, 
                out typedValue);

            if (e != null)
            {
                throw new LinqToXsdException(propertyName, e.Message);
            }

            ListSimpleTypeValidator listDef = typeDef as ListSimpleTypeValidator;
            Debug.Assert(listDef != null);

            SetListAttribute(name, value, listDef.ItemType.DataType);
        }

        protected void SetListElement(XName name, object value, XmlSchemaDatatype datatype)
        {
            SetElement(name, ListSimpleTypeValidator.ToString(value), datatype);
        }

        protected void SetListElementWithValidation(
            XName name, 
            object value, 
            string propertyName, 
            SimpleTypeValidator typeDef)
        {
            object typedValue;
            SimpleTypeValidator matchingType = null;
            Exception e = typeDef.TryParseValue(
                value, 
                XTypedServices.NameTable, 
                new XNamespaceResolver(this.Untyped), 
                out matchingType, 
                out typedValue);

            if (e != null)
            {
                throw new LinqToXsdException(propertyName, e.Message);
            }

            ListSimpleTypeValidator listDef = typeDef as ListSimpleTypeValidator;
            Debug.Assert(listDef != null);

            SetListElement(name, typedValue, listDef.ItemType.DataType);
        }

        protected void SetListValue(object value, XmlSchemaDatatype datatype)
        {
            string strValue = ListSimpleTypeValidator.ToString(value);
            XElement element = this.GetUntyped();
            element.Value = strValue;
        }

        protected void SetListValueWithValidation(object value, string propertyName, SimpleTypeValidator typeDef)
        {
            // This is for list type, will be saved as space-separated strings
            ListSimpleTypeValidator listDef = typeDef as ListSimpleTypeValidator;
            Debug.Assert(listDef != null);

            object typedValue;
            SimpleTypeValidator matchingType = null;

            Exception e = typeDef.TryParseValue(
                value, 
                XTypedServices.NameTable, 
                new XNamespaceResolver(this.GetUntyped()), 
                out matchingType, 
                out typedValue);

            if (e == null)
            {
                SetListValue(value, matchingType.DataType);
            }
            else
            {
                throw new LinqToXsdException(propertyName, e.Message);
            }
        }

        protected void SetUnionAttribute(
            object value, 
            string propertyName, 
            XTypedElement container, 
            XName itemXName, 
            SimpleTypeValidator typeDef)
        {
            SetUnionCatchAll(value, propertyName, container, itemXName, typeDef, SchemaOrigin.Attribute);
        }

        protected void SetUnionElement(
            object value, 
            string propertyName, 
            XTypedElement container, 
            XName itemXName, 
            SimpleTypeValidator typeDef)
        {
            SetUnionCatchAll(value, propertyName, container, itemXName, typeDef, SchemaOrigin.Element);
        }

        protected void SetUnionValue(
            object value, 
            string propertyName, 
            XTypedElement container, 
            SimpleTypeValidator typeDef)
        {
            SetUnionCatchAll(value, propertyName, this, null, typeDef, SchemaOrigin.Text);
        }

        // Method for setting values of a simple typed root element
        protected void SetValueWithValidation(object value, string propertyName, SimpleTypeValidator simpleType)
        {
            // Set value after validation
            Debug.Assert(
                (value as XTypedElement) == null, 
                "Cannot set an XTypedElement value as type of simple typed root element");

            object typedValue = null;
            SimpleTypeValidator matchingType = null;
            Exception e = simpleType.TryParseValue(
                value, 
                XTypedServices.NameTable, 
                new XNamespaceResolver(this.GetUntyped()), 
                out matchingType, 
                out typedValue);

            if (e == null)
            {
                SetValue(typedValue, simpleType.DataType);
            }
            else
            {
                throw new LinqToXsdException(propertyName, e.Message);
            }
        }

        private void SetUnionCatchAll(
            object value, 
            string propertyName, 
            XTypedElement container, 
            XName itemXName, 
            SimpleTypeValidator typeDef, 
            SchemaOrigin origin)
        {
            UnionSimpleTypeValidator unionDef = typeDef as UnionSimpleTypeValidator;

            Debug.Assert(unionDef != null);

            SimpleTypeValidator matchingType = null;
            object typedValue;
            Exception e = unionDef.TryParseValue(
                value, 
                XTypedServices.NameTable, 
                new XNamespaceResolver(container.GetUntyped()), 
                out matchingType, 
                out typedValue);

            if (e != null)
            {
                throw new LinqToXsdException(propertyName, e.Message);
            }

            if (matchingType is ListSimpleTypeValidator)
            {
                ListSimpleTypeValidator listType = matchingType as ListSimpleTypeValidator;
                switch (origin)
                {
                    case SchemaOrigin.Element:
                        this.SetListElement(itemXName, value, listType.ItemType.DataType);
                        break;
                    case SchemaOrigin.Text:
                        this.SetListValue(value, listType.ItemType.DataType);
                        break;
                    case SchemaOrigin.Attribute:
                        this.SetListAttribute(itemXName, value, listType.ItemType.DataType);
                        break;
                    default:
                        break;
                }
            }
            else
            {
                switch (origin)
                {
                    case SchemaOrigin.Element:
                        this.SetElement(itemXName, value, matchingType.DataType);
                        break;
                    case SchemaOrigin.Text:
                        this.SetValue(value, matchingType.DataType);
                        break;
                    case SchemaOrigin.Attribute:
                        this.SetAttribute(itemXName, value, matchingType.DataType);
                        break;
                    default:
                        break;
                }
            }
        }
    }
}