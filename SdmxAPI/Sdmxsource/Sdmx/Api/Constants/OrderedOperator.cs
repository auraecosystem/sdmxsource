// --------------------------------------------------------------------------------------------------------------------
// <copyright file="OrderedOperator.cs" company="EUROSTAT">
// Copyright (c) 2012 Metadata Technology Ltd.
// All rights reserved. This program and the accompanying materials
// are made available under the terms of the GNU Public License v3.0
// which accompanies this distribution, and is available at
// http://www.gnu.org/licenses/gpl.html
// 
// This file is part of the SDMX Component Library.
// 
// The SDMX Component Library is free software: you can redistribute it and/or modify
// it under the terms of the GNU General Public License as published by
// the Free Software Foundation, either version 3 of the License, or
// (at your option) any later version.
// 
// The SDMX Component Library is distributed in the hope that it will be useful,
// but WITHOUT ANY WARRANTY; without even the implied warranty of
// MERCHANTABILITY or FITNESS FOR A PARTICULAR PURPOSE.  See the
// GNU General Public License for more details.
// 
// You should have received a copy of the GNU General Public License
// along with The SDMX Component Library If not, see <http://www.gnu.org/licenses/>.
// 
// Contributors:
//     Metadata Technology - initial API and implementation
// </copyright>
// <summary>
//   For a 2.1 REST data query, this enum contains a list of the parameters.
//   <p />
//   Ordered operator; possible options are:
//   <ul>
//    <li>greaterthanorequal - The greater than or equal</li>
//    <li>lessthanorequal - The less than or equal</li>
//    <li>greaterthan - The greater than</li>
//    <li>lessthan - The less than</li>
//    <li>equal - The equal</li>
//    <li>notequal - The not equal</li>
//   </ul>
// </summary>
// --------------------------------------------------------------------------------------------------------------------
namespace Org.Sdmxsource.Sdmx.Api.Constants
{
    #region Using directives

    using System;
    using System.Collections.Generic;
    using System.Text;

    using Org.Sdmxsource.Sdmx.Api.Exception;

    #endregion


    /// <summary>
    ///     For a 2.1 REST data query, this enum contains a list of the parameters.
    ///     <p />
    ///     Ordered operator; possible options are:
    ///     <ul>
    ///      <li>greaterthanorequal - The greater than or equal</li>
    ///      <li>lessthanorequal - The less than or equal</li>
    ///      <li>greaterthan - The greater than</li>
    ///      <li>lessthan - The less than</li>
    ///      <li>equal - The equal</li>
    ///      <li>notequal - The not equal</li>
    ///     </ul>
    /// </summary>
    public enum OrderedOperatorEnumType
    {
        /// <summary>
        ///     Null value; Can be used to check if the value is not set;
        /// </summary>
        Null = 0,

        /// <summary>
        ///     The greater than or equal
        /// </summary>
        GreaterThanOrEqual,

        /// <summary>
        ///     The less than or equal
        /// </summary>
        LessThanOrEqual,

        /// <summary>
        ///     The greater than
        /// </summary>
        GreaterThan,

        /// <summary>
        ///     The less than
        /// </summary>
        LessThan,

        /// <summary>
        ///     The equal
        /// </summary>
        Equal,

        /// <summary>
        ///     The not equal
        /// </summary>
        NotEqual
    }

    /// <summary>
    /// The ordered operator
    /// </summary>
    public class OrderedOperator : BaseConstantType<OrderedOperatorEnumType>
    {

        #region Static Fields

        /// <summary>
        ///     The _instances.
        /// </summary>
        private static readonly Dictionary<OrderedOperatorEnumType, OrderedOperator> Instances =
            new Dictionary<OrderedOperatorEnumType, OrderedOperator>
                {
                    {
                        OrderedOperatorEnumType.GreaterThanOrEqual, 
                        new OrderedOperator(
                        OrderedOperatorEnumType.GreaterThanOrEqual, 
                        "greaterthanorequal")
                    }, 
                    {
                        OrderedOperatorEnumType.LessThanOrEqual, 
                        new OrderedOperator(
                        OrderedOperatorEnumType.LessThanOrEqual, 
                        "lessthanorequal")
                    }, 
                    {
                        OrderedOperatorEnumType.GreaterThan, 
                        new OrderedOperator(
                        OrderedOperatorEnumType.GreaterThan, 
                        "greaterthan")
                    }, 
                    {
                        OrderedOperatorEnumType.LessThan, 
                        new OrderedOperator(
                        OrderedOperatorEnumType.LessThan, 
                        "lessthan")
                    }, 
                    {
                        OrderedOperatorEnumType.Equal, 
                        new OrderedOperator(
                        OrderedOperatorEnumType.Equal, 
                        "equal")
                    }, 
                    {
                        OrderedOperatorEnumType.NotEqual, 
                        new OrderedOperator(
                        OrderedOperatorEnumType.NotEqual, 
                        "notequal")
                    }
                };

        #endregion

        #region Fields

        /// <summary>
        ///     The _ordOperator.
        /// </summary>
        private readonly string _ordOperator;

        #endregion

        #region Constructors and Destructors

        /// <summary>
        /// Initializes a new instance of the <see cref="OrderedOperator"/> class.
        /// </summary>
        /// <param name="enumType">
        /// The enum type
        /// </param>
        /// <param name="ordOperator">
        /// The ordOperator
        /// </param>
        private OrderedOperator(OrderedOperatorEnumType enumType, string ordOperator)
            : base(enumType)
        {
            this._ordOperator = ordOperator;
        }

        #endregion

        #region Public Properties

        /// <summary>
        ///     Gets the instances of <see cref="OrderedOperator" />
        /// </summary>
        public static IEnumerable<OrderedOperator> Values
        {
            get
            {
                return Instances.Values;
            }
        }

        /// <summary>
        ///     Gets the ordOperator.
        /// </summary>
        public string OrdOperator
        {
            get
            {
                return this._ordOperator;
            }
        }

        #endregion

        #region Public Methods and Operators

        /// <summary>
        /// Gets the instance of <see cref="OrderedOperator"/> mapped to <paramref name="enumType"/>
        /// </summary>
        /// <param name="enumType">
        /// The <c>enum</c> type
        /// </param>
        /// <returns>
        /// the instance of <see cref="OrderedOperator"/> mapped to <paramref name="enumType"/>
        /// </returns>
        public static OrderedOperator GetFromEnum(OrderedOperatorEnumType enumType)
        {
            OrderedOperator output;
            if (Instances.TryGetValue(enumType, out output))
            {
                return output;
            }

            return null;
        }

        /// <summary>
        /// The parse string.
        /// </summary>
        /// <param name="str">
        /// The str.
        /// </param>
        /// <returns>
        /// The <see cref="OrderedOperator"/> .
        /// </returns>
        /// <exception cref="SdmxSemmanticException">
        /// Throws Validation Exception
        /// </exception>
        public static OrderedOperator ParseString(string str)
        {
            foreach (OrderedOperator currentQueryDetail in Values)
            {
                if (currentQueryDetail.OrdOperator.Equals(str, StringComparison.OrdinalIgnoreCase))
                {
                    return currentQueryDetail;
                }
            }

            var sb = new StringBuilder();
            string concat = string.Empty;

            foreach (OrderedOperator currentQueryDetail in Values)
            {
                sb.Append(concat + currentQueryDetail.OrdOperator);
                concat = ", ";
            }

            throw new SdmxSemmanticException("Unknown Parameter " + str + " allowed parameters: " + sb.ToString());

        }

        #endregion

    }
}
