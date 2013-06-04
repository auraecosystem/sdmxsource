// --------------------------------------------------------------------------------------------------------------------
// <copyright file="ComplexMaintainableQueryDetail.cs" company="EUROSTAT">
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
//   Detail of complex maintainable query; possible options are:
//   <ul>
//    <li>full - Return everything</li>
//    <li>stub - Return the stub</li>
//    <li>completestub - Return the complete stub</li>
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
    ///     Detail of complex maintainable query; possible options are:
    ///    <ul>
    ///     <li>full - Return everything</li>
    ///     <li>stub - Return the stub</li>
    ///     <li>completestub - Return the complete stub</li>
    ///    </ul>
    /// </summary>
    public enum ComplexMaintainableQueryDetailEnumType
    {
        /// <summary>
        ///     Null value; Can be used to check if the value is not set;
        /// </summary>
        Null = 0,

        /// <summary>
        ///     Return everything
        /// </summary>
        Full,

        /// <summary>
        ///     The stub
        /// </summary>
        Stub,

        /// <summary>
        ///     The complete stub
        /// </summary>
        CompleteStub
    }

    /// <summary>
    /// The complex maintainable query detail
    /// </summary>
    public class ComplexMaintainableQueryDetail : BaseConstantType<ComplexMaintainableQueryDetailEnumType>
    {

        #region Static Fields

        /// <summary>
        ///     The _instances.
        /// </summary>
        private static readonly Dictionary<ComplexMaintainableQueryDetailEnumType, ComplexMaintainableQueryDetail> Instances =
            new Dictionary<ComplexMaintainableQueryDetailEnumType, ComplexMaintainableQueryDetail>
                {
                    {
                        ComplexMaintainableQueryDetailEnumType.Full, 
                        new ComplexMaintainableQueryDetail(
                        ComplexMaintainableQueryDetailEnumType.Full, 
                        "full")
                    }, 
                    {
                        ComplexMaintainableQueryDetailEnumType.Stub, 
                        new ComplexMaintainableQueryDetail(
                        ComplexMaintainableQueryDetailEnumType.Stub, 
                        "stub")
                    }, 
                    {
                        ComplexMaintainableQueryDetailEnumType.CompleteStub, 
                        new ComplexMaintainableQueryDetail(
                        ComplexMaintainableQueryDetailEnumType.CompleteStub, "completestub")
                    }
                };

        #endregion

        #region Fields

        /// <summary>
        ///     The _value.
        /// </summary>
        private readonly string _value;

        #endregion

        #region Constructors and Destructors

        /// <summary>
        /// Initializes a new instance of the <see cref="ComplexMaintainableQueryDetail"/> class.
        /// </summary>
        /// <param name="enumType">
        /// The enum type
        /// </param>
        /// <param name="value">
        /// The value
        /// </param>
        private ComplexMaintainableQueryDetail(ComplexMaintainableQueryDetailEnumType enumType, string value)
            : base(enumType)
        {
            this._value = value;
        }

        #endregion

        #region Public Properties

        /// <summary>
        ///     Gets the instances of <see cref="ComplexMaintainableQueryDetail" />
        /// </summary>
        public static IEnumerable<ComplexMaintainableQueryDetail> Values
        {
            get
            {
                return Instances.Values;
            }
        }

        /// <summary>
        ///     Gets the value.
        /// </summary>
        public string Value
        {
            get
            {
                return this._value;
            }
        }

        #endregion

        #region Public Methods and Operators

        /// <summary>
        /// Gets the instance of <see cref="ComplexMaintainableQueryDetail"/> mapped to <paramref name="enumType"/>
        /// </summary>
        /// <param name="enumType">
        /// The <c>enum</c> type
        /// </param>
        /// <returns>
        /// the instance of <see cref="ComplexMaintainableQueryDetail"/> mapped to <paramref name="enumType"/>
        /// </returns>
        public static ComplexMaintainableQueryDetail GetFromEnum(ComplexMaintainableQueryDetailEnumType enumType)
        {
            ComplexMaintainableQueryDetail output;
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
        /// The <see cref="ComplexMaintainableQueryDetail"/> .
        /// </returns>
        /// <exception cref="SdmxSemmanticException">
        /// Throws Validation Exception
        /// </exception>
        public static ComplexMaintainableQueryDetail ParseString(string str)
        {
            foreach (ComplexMaintainableQueryDetail currentQueryDetail in Values) 
            {
                if (currentQueryDetail.Value.Equals(str, StringComparison.OrdinalIgnoreCase))
                {
				    return currentQueryDetail;
			    }
		    }

            var sb = new StringBuilder();
            string concat = string.Empty;

            foreach (ComplexMaintainableQueryDetail currentQueryDetail in Values) 
            {
			    sb.Append(concat + currentQueryDetail.Value);
			    concat = ", ";
		    }

		    throw new SdmxSemmanticException("Unknown Parameter "+ str + " allowed parameters: " + sb.ToString());

        }

        #endregion

    }
}
