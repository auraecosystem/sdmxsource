// -----------------------------------------------------------------------
// <copyright file="ComplexComponentValueImpl.cs" company="EUROSTAT">
//   Date Created : 2016-03-15
//   Copyright (c) 2012, 2016 by the European Union. 
//     All rights reserved. This program and the accompanying materials are made
//    available under the terms of the GNU Lesser General Public License v 3.0
//    which accompanies this distribution, and is available at
//    http://www.gnu.org/licenses/lgpl.html
//     This file is part of SdmxObjects.
//     SdmxObjects is free software: you can redistribute it and/or modify
//     it under the terms of the GNU Lesser General Public License as published by
//     the Free Software Foundation, either version 3 of the License, or
//     (at your option) any later version.
//     SdmxObjects is distributed in the hope that it will be useful,
//     but WITHOUT ANY WARRANTY; without even the implied warranty of
//     MERCHANTABILITY or FITNESS FOR A PARTICULAR PURPOSE.  See the
//     GNU Lesser General Public License for more details.
//     You should have received a copy of the GNU Lesser General Public License
//     along with SdmxObjects.  If not, see <http://www.gnu.org/licenses/>.
//     Contributors:
//     Metadata Technology - initial API and implementation
// </copyright>
// -----------------------------------------------------------------------
namespace Org.Sdmxsource.Sdmx.SdmxObjects.Model.Data.Query.Complex
{
    using System.Text;

    using Org.Sdmxsource.Sdmx.Api.Constants;
    using Org.Sdmxsource.Sdmx.Api.Exception;
    using Org.Sdmxsource.Sdmx.Api.Model.Data.Query.Complex;

    /// <summary>
    ///     The complex component value class
    /// </summary>
    /// <seealso cref="Org.Sdmxsource.Sdmx.Api.Model.Data.Query.Complex.IComplexComponentValue" />
    public class ComplexComponentValueImpl : IComplexComponentValue
    {
        /// <summary>
        ///     The _ordered operator
        /// </summary>
        private readonly OrderedOperator _orderedOperator;

        /// <summary>
        ///     The _text operator
        /// </summary>
        private readonly TextSearch _textOperator;

        /// <summary>
        ///     The _value
        /// </summary>
        private readonly string _value;

        /// <summary>
        ///     Initializes a new instance of the <see cref="ComplexComponentValueImpl" /> class.
        /// </summary>
        /// <param name="value">The value.</param>
        /// <param name="textOperator">The text operator.</param>
        /// <param name="componentType">Type of the component.</param>
        /// <exception cref="SdmxSemmanticException">The query selection illegal operator exception</exception>
        public ComplexComponentValueImpl(string value, TextSearch textOperator, SdmxStructureEnumType componentType)
        {
            if (componentType.Equals(SdmxStructureEnumType.Dimension)
                || componentType.Equals(SdmxStructureEnumType.TimeDimension))
            {
                throw new SdmxSemmanticException(ExceptionCode.QuerySelectionIllegalOperator);
            }

            this._value = value;
            if (textOperator != null)
            {
                this._textOperator = textOperator;
            }
            else
            {
                this._textOperator = TextSearch.GetFromEnum(TextSearchEnumType.Equal);
            }
        }

        /// <summary>
        ///     Initializes a new instance of the <see cref="ComplexComponentValueImpl" /> class.
        /// </summary>
        /// <param name="value">The value.</param>
        /// <param name="orderedOperator">The ordered operator.</param>
        /// <param name="componentType">Type of the component.</param>
        /// <exception cref="SdmxSemmanticException">The query selection illegal operator exception</exception>
        public ComplexComponentValueImpl(
            string value, 
            OrderedOperator orderedOperator, 
            SdmxStructureEnumType componentType)
        {
            if (orderedOperator == null)
            {
                orderedOperator = OrderedOperator.GetFromEnum(OrderedOperatorEnumType.Equal);
            }

            if (componentType == SdmxStructureEnumType.TimeDimension
                && orderedOperator == OrderedOperatorEnumType.NotEqual)
            {
                throw new SdmxSemmanticException(ExceptionCode.QuerySelectionIllegalOperator);
            }

            this._value = value;
            if (orderedOperator != null)
            {
                this._orderedOperator = orderedOperator;
            }
            else
            {
                this._orderedOperator = OrderedOperator.GetFromEnum(OrderedOperatorEnumType.Equal);
            }
        }

        /// <summary>
        ///     Gets the operator to apply.
        /// </summary>
        public OrderedOperator OrderedOperator
        {
            get
            {
                return this._orderedOperator;
            }
        }

        /// <summary>
        ///     Gets the operator to apply. Does not concern a dimension or time value
        /// </summary>
        public TextSearch TextSearchOperator
        {
            get
            {
                return this._textOperator;
            }
        }

        /// <summary>
        ///     Gets the value of the dimension or attribute
        /// </summary>
        public string Value
        {
            get
            {
                return this._value;
            }
        }

        /// <summary>
        ///     Determines whether the specified <see cref="T:System.Object" /> is equal to the current
        ///     <see cref="T:System.Object" />.
        /// </summary>
        /// <returns>
        ///     true if the specified <see cref="T:System.Object" /> is equal to the current <see cref="T:System.Object" />;
        ///     otherwise, false.
        /// </returns>
        /// <param name="obj">The object to compare with the current object. </param>
        /// <filterpriority>2</filterpriority>
        public override bool Equals(object obj)
        {
            var value = obj as IComplexComponentValue;
            return value != null && string.Equals(value.Value, this._value)
                   && Equals(value.OrderedOperator, this._orderedOperator)
                   && Equals(value.TextSearchOperator, this._textOperator);
        }

        /// <summary>
        ///     Serves as a hash function for a particular type.
        /// </summary>
        /// <returns>
        ///     A hash code for the current <see cref="T:System.Object" />.
        /// </returns>
        /// <filterpriority>2</filterpriority>
        public override int GetHashCode()
        {
            return this.ToString().GetHashCode();
        }

        /// <summary>
        ///     Returns a string that represents the current object.
        /// </summary>
        /// <returns>
        ///     A string that represents the current object.
        /// </returns>
        /// <filterpriority>2</filterpriority>
        public override string ToString()
        {
            StringBuilder sb = new StringBuilder();
            sb.Append("Operator");
            sb.Append(" : ");
            if (this._textOperator != null)
            {
                sb.Append(this._textOperator);
            }

            if (this._orderedOperator != null)
            {
                sb.Append(this._orderedOperator);
            }

            sb.Append("applied upon ");
            sb.Append(this._value);
            return sb.ToString();
        }
    }
}