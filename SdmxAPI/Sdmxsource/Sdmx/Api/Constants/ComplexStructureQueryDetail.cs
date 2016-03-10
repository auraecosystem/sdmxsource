// -----------------------------------------------------------------------
// <copyright file="ComplexStructureQueryDetail.cs" company="EUROSTAT">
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
namespace Org.Sdmxsource.Sdmx.Api.Constants
{
    #region Using directives

    using System;
    using System.Collections.Generic;
    using System.Text;

    using Org.Sdmxsource.Sdmx.Api.Exception;

    #endregion

    /// <summary>
    ///     For a 2.1 REST data query, this enumeration contains a list of the parameters.
    ///     <p />
    ///     Detail of complex structure query; possible options are:
    ///     <ul>
    ///         <li>full - Return everything</li>
    ///         <li>stub - Return the stub</li>
    ///         <li>complete stub - Return the complete stub</li>
    ///         <li>matched items - Return the matched items</li>
    ///         <li>cascaded matched items - Return the cascaded matched items</li>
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
    ///     The complex structure query detail
    /// </summary>
    public class ComplexStructureQueryDetail : BaseConstantType<ComplexStructureQueryDetailEnumType>
    {
        /// <summary>
        ///     The _instances.
        /// </summary>
        private static readonly Dictionary<ComplexStructureQueryDetailEnumType, ComplexStructureQueryDetail> Instances =
            new Dictionary<ComplexStructureQueryDetailEnumType, ComplexStructureQueryDetail>
                {
                    {
                        ComplexStructureQueryDetailEnumType
                        .Full, 
                        new ComplexStructureQueryDetail(
                        ComplexStructureQueryDetailEnumType
                        .Full, 
                        "full")
                    }, 
                    {
                        ComplexStructureQueryDetailEnumType
                        .Stub, 
                        new ComplexStructureQueryDetail(
                        ComplexStructureQueryDetailEnumType
                        .Stub, 
                        "stub")
                    }, 
                    {
                        ComplexStructureQueryDetailEnumType
                        .CompleteStub, 
                        new ComplexStructureQueryDetail(
                        ComplexStructureQueryDetailEnumType
                        .CompleteStub, 
                        "completestub")
                    }, 
                    {
                        ComplexStructureQueryDetailEnumType
                        .MatchedItems, 
                        new ComplexStructureQueryDetail(
                        ComplexStructureQueryDetailEnumType
                        .MatchedItems, 
                        "matcheditems")
                    }, 
                    {
                        ComplexStructureQueryDetailEnumType
                        .CascadedMatchedItems, 
                        new ComplexStructureQueryDetail(
                        ComplexStructureQueryDetailEnumType
                        .CascadedMatchedItems, 
                        "cascadedmatcheditems")
                    }
                };

        /// <summary>
        ///     The _value.
        /// </summary>
        private readonly string _value;

        /// <summary>
        ///     Initializes a new instance of the <see cref="ComplexStructureQueryDetail" /> class.
        /// </summary>
        /// <param name="enumType">
        ///     The enumeration type
        /// </param>
        /// <param name="value">
        ///     The value
        /// </param>
        private ComplexStructureQueryDetail(ComplexStructureQueryDetailEnumType enumType, string value)
            : base(enumType)
        {
            this._value = value;
        }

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

        /// <summary>
        ///     Gets the instance of <see cref="ComplexStructureQueryDetail" /> mapped to <paramref name="enumType" />
        /// </summary>
        /// <param name="enumType">
        ///     The <c>enum</c> type
        /// </param>
        /// <returns>
        ///     the instance of <see cref="ComplexStructureQueryDetail" /> mapped to <paramref name="enumType" />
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
        ///     Parses the string.
        /// </summary>
        /// <param name="value">The string Value.</param>
        /// <returns>
        ///     The <see cref="ComplexStructureQueryDetail" /> .
        /// </returns>
        /// <exception cref="SdmxSemmanticException">Throws Validation Exception</exception>
        public static ComplexStructureQueryDetail ParseString(string value)
        {
            foreach (ComplexStructureQueryDetail currentQueryDetail in Values)
            {
                if (currentQueryDetail.Value.Equals(value, StringComparison.OrdinalIgnoreCase))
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

            throw new SdmxSemmanticException("Unknown Parameter " + value + " allowed parameters: " + sb);
        }
    }
}