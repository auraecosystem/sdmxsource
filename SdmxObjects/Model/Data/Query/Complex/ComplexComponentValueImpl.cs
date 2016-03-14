// -----------------------------------------------------------------------
// <copyright file="ComplexComponentValueImpl.cs" company="EUROSTAT">
//   Date Created : 2016-03-10
//   Copyright (c) 2009, 2016 by the European Commission, represented by Eurostat.   All rights reserved.
// Licensed under the EUPL, Version 1.1 or – as soon they
// will be approved by the European Commission - subsequent
// versions of the EUPL (the "Licence");
// You may not use this work except in compliance with the
// Licence.
// You may obtain a copy of the Licence at:
// https://joinup.ec.europa.eu/software/page/eupl 
// Unless required by applicable law or agreed to in
// writing, software distributed under the Licence is
// distributed on an "AS IS" basis,
// WITHOUT WARRANTIES OR CONDITIONS OF ANY KIND, either
// express or implied.
// See the Licence for the specific language governing
// permissions and limitations under the Licence.
// </copyright>
// -----------------------------------------------------------------------
namespace Org.Sdmxsource.Sdmx.SdmxObjects.Model.Data.Query.Complex
{
    using System.Text;

    using Org.Sdmxsource.Sdmx.Api.Constants;
    using Org.Sdmxsource.Sdmx.Api.Exception;
    using Org.Sdmxsource.Sdmx.Api.Model.Data.Query.Complex;

    /// <summary>
    /// The complex component value class
    /// </summary>
    /// <seealso cref="Org.Sdmxsource.Sdmx.Api.Model.Data.Query.Complex.IComplexComponentValue" />
    public class ComplexComponentValueImpl : IComplexComponentValue
    {
        /// <summary>
        /// The _ordered operator
        /// </summary>
        private readonly OrderedOperator _orderedOperator;

        /// <summary>
        /// The _text operator
        /// </summary>
        private readonly TextSearch _textOperator;

        /// <summary>
        /// The _value
        /// </summary>
        private readonly string _value;

        /// <summary>
        /// Initializes a new instance of the <see cref="ComplexComponentValueImpl"/> class.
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
        /// Initializes a new instance of the <see cref="ComplexComponentValueImpl"/> class.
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
            if (componentType.Equals(SdmxStructureEnumType.TimeDimension)
                && orderedOperator.Equals(OrderedOperatorEnumType.NotEqual))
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
        /// Gets the operator to apply.
        /// </summary>
        public OrderedOperator OrderedOperator
        {
            get
            {
                return this._orderedOperator;
            }
        }

        /// <summary>
        /// Gets the operator to apply. Does not concern a dimension or time value
        /// </summary>
        public TextSearch TextSearchOperator
        {
            get
            {
                return this._textOperator;
            }
        }

        /// <summary>
        /// Gets the value of the dimension or attribute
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