// -----------------------------------------------------------------------
// <copyright file="XObjectException.cs" company="EUROSTAT">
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
    using System.Text;

    public class LinqToXsdException : Exception
    {
        public LinqToXsdException(string errorMsg)
            : base(errorMsg)
        {
        }

        public LinqToXsdException()
        {
        }

        public LinqToXsdException(string propertyName, string reason)
            : base("Failed to set value on the property \"" + propertyName + "\". Possible reason: " + reason)
        {
        }

        protected static string ConvertIEnumToString(IEnumerable value)
        {
            StringBuilder strBuilder = new StringBuilder();
            foreach (object o in value)
            {
                if (strBuilder.Length != 0)
                {
                    strBuilder.Append(' ');
                }

                strBuilder.Append(
                    (o is IEnumerable && !(o is string)) ? ConvertIEnumToString(o as IEnumerable) : o.ToString());
            }

            strBuilder.Insert(0, '(');
            strBuilder.Append(')');

            return strBuilder.ToString();
        }

        protected static string CreateMessage(string facetName, string facetValue, string value)
        {
            return "The Given Value " + value + " Violates Restrictions: " + facetName + " = " + facetValue;
        }

        protected static string CreateMessage(string facetName, object facetValue, object value)
        {
            return CreateMessage(
                facetName, 
                (facetValue is IEnumerable && !(facetValue is string))
                    ? ConvertIEnumToString(facetValue as IEnumerable)
                    : facetValue.ToString(), 
                (value is IEnumerable && !(facetValue is string))
                    ? ConvertIEnumToString(value as IEnumerable)
                    : value.ToString());
        }
    }

    public class LinqToXsdFacetException : LinqToXsdException
    {
        public LinqToXsdFacetException(RestrictionFlags flags, object facetValue, object value)
            : base(CreateMessage(flags.ToString(), facetValue, value))
        {
        }
    }

    public class LinqToXsdFixedValueException : LinqToXsdException
    {
        public LinqToXsdFixedValueException(object value, object fixedValue)
            : base(CreateMessage("Checking Fixed Value Failed", fixedValue, value))
        {
        }
    }

    internal class UnionMemberTypeNotFoundException : LinqToXsdException
    {
        public UnionMemberTypeNotFoundException(object value, UnionSimpleTypeValidator typeDef)
            : base(
                CreateMessage(
                    "Union Type: No Matching Member Type Was Found. Valid Types ", 
                    GetMemberTypeCodes(typeDef), 
                    value))
        {
        }

        private static List<string> GetMemberTypeCodes(UnionSimpleTypeValidator typeDef)
        {
            List<string> codes = new List<string>();

            foreach (SimpleTypeValidator type in typeDef.MemberTypes)
            {
                codes.Add(type.DataType.TypeCode.ToString());
            }

            return codes;
        }
    }
}