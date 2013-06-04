// --------------------------------------------------------------------------------------------------------------------
// <copyright file="ComplexStructureQueryDetail.cs" company="EUROSTAT">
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
//   Detail of complex structure query; possible options are:
//   <ul>
//    <li>full - Return everything</li>
//    <li>stub - Return the stub</li>
//    <li>completestub - Return the complete stub</li>
//    <li>matcheditems - Return the matched items</li>
//    <li>cascadedmatcheditems - Return the cascaded matched items</li>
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
    ///     Detail of complex structure query; possible options are:
    ///     <ul>
    ///      <li>full - Return everything</li>
    ///      <li>stub - Return the stub</li>
    ///      <li>completestub - Return the complete stub</li>
    ///      <li>matcheditems - Return the matched items</li>
    ///      <li>cascadedmatcheditems - Return the cascaded matched items</li>
    ///     </ul>
    /// </summary>
    public enum ComplexStructureQueryDetailEnumType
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
        CompleteStub,

        /// <summary>
        ///     The matched items
        /// </summary>
        MatchedItems,

        /// <summary>
        ///     The cascaded matched items
        /// </summary>
        CascadedMatchedItems
    }

    /// <summary>
    /// The complex structure query detail
    /// </summary>
    public class ComplexStructureQueryDetail : BaseConstantType<ComplexStructureQueryDetailEnumType>
    {

        #region Static Fields

        /// <summary>
        ///     The _instances.
        /// </summary>
        private static readonly Dictionary<ComplexStructureQueryDetailEnumType, ComplexStructureQueryDetail> Instances =
            new Dictionary<ComplexStructureQueryDetailEnumType, ComplexStructureQueryDetail>
                {
                    {
                        ComplexStructureQueryDetailEnumType.Full, 
                        new ComplexStructureQueryDetail(
                        ComplexStructureQueryDetailEnumType.Full, 
                        "full")
                    }, 
                    {
                        ComplexStructureQueryDetailEnumType.Stub, 
                        new ComplexStructureQueryDetail(
                        ComplexStructureQueryDetailEnumType.Stub, 
                        "stub")
                    }, 
                    {
                        ComplexStructureQueryDetailEnumType.CompleteStub, 
                        new ComplexStructureQueryDetail(
                        ComplexStructureQueryDetailEnumType.CompleteStub, "completestub")
                    }, 
                    {
                        ComplexStructureQueryDetailEnumType.MatchedItems, 
                        new ComplexStructureQueryDetail(
                        ComplexStructureQueryDetailEnumType.MatchedItems, "matcheditems")
                    }, 
                    {
                        ComplexStructureQueryDetailEnumType.CascadedMatchedItems, 
                        new ComplexStructureQueryDetail(
                        ComplexStructureQueryDetailEnumType.CascadedMatchedItems, "cascadedmatcheditems")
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
        /// Initializes a new instance of the <see cref="ComplexStructureQueryDetail"/> class.
        /// </summary>
        /// <param name="enumType">
        /// The enum type
        /// </param>
        /// <param name="value">
        /// The value
        /// </param>
        private ComplexStructureQueryDetail(ComplexStructureQueryDetailEnumType enumType, string value)
            : base(enumType)
        {
            this._value = value;
        }

        #endregion

        #region Public Properties

        /// <summary>
        ///     Gets the instances of <see cref="ComplexStructureQueryDetail" />
        /// </summary>
        public static IEnumerable<ComplexStructureQueryDetail> Values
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
        /// Gets the instance of <see cref="ComplexStructureQueryDetail"/> mapped to <paramref name="enumType"/>
        /// </summary>
        /// <param name="enumType">
        /// The <c>enum</c> type
        /// </param>
        /// <returns>
        /// the instance of <see cref="ComplexStructureQueryDetail"/> mapped to <paramref name="enumType"/>
        /// </returns>
        public static ComplexStructureQueryDetail GetFromEnum(ComplexStructureQueryDetailEnumType enumType)
        {
            ComplexStructureQueryDetail output;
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
        /// The <see cref="ComplexStructureQueryDetail"/> .
        /// </returns>
        /// <exception cref="SdmxSemmanticException">
        /// Throws Validation Exception
        /// </exception>
        public static ComplexStructureQueryDetail ParseString(string str)
        {
            foreach (ComplexStructureQueryDetail currentQueryDetail in Values) 
            {
                if (currentQueryDetail.Value.Equals(str, StringComparison.OrdinalIgnoreCase))
                {
				    return currentQueryDetail;
			    }
		    }

            var sb = new StringBuilder();
            string concat = string.Empty;

            foreach (ComplexStructureQueryDetail currentQueryDetail in Values) 
            {
			    sb.Append(concat + currentQueryDetail.Value);
			    concat = ", ";
		    }

		    throw new SdmxSemmanticException("Unknown Parameter "+ str + " allowed parameters: " + sb.ToString());

        }

        #endregion

    }
}
