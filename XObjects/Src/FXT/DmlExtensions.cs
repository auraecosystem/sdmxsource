// -----------------------------------------------------------------------
// <copyright file="DmlExtensions.cs" company="EUROSTAT">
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
namespace Xml.Fxt
{
    using System.Xml.Schema;

    public static class XmlSchemaDmlExtensions
    {
        public static void Add(this XmlSchema that, XmlSchemaType ty)
        {
            that.Items.Add(ty);
        }

        public static void Add(this XmlSchema that, XmlSchemaElement el)
        {
            that.Items.Add(el);
        }

        public static void Add(this XmlSchema that, XmlSchemaAttribute at)
        {
            that.Items.Add(at);
        }

        public static void RemoveThis(this XmlSchemaType that)
        {
            ((XmlSchema)that.Parent).Items.Remove(that);
        }

        public static void ReplaceThisWith(this XmlSchemaElement that, XmlSchemaElement with)
        {
            var gr = that.Parent as XmlSchemaGroupBase;
            int idx = gr.Items.IndexOf(that);
            gr.Items.Insert(idx, with);
            gr.Items.Remove(that);
        }

        public static void ReplaceThisWith(this XmlSchemaAttribute that, XmlSchemaAttribute with)
        {
            var gr = that.Parent as XmlSchemaComplexType;
            int idx = gr.Attributes.IndexOf(that);
            gr.Attributes.Insert(idx, with);
            gr.Attributes.Remove(that);
        }
    }
}