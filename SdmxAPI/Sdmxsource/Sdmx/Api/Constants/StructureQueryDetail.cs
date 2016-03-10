// -----------------------------------------------------------------------
// <copyright file="StructureQueryDetail.cs" company="EUROSTAT">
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
    ///     For a 2.1 REST structure query, this represents the detail parameter
    /// </summary>
    public enum StructureQueryDetailEnumType
    {
        /// <summary>
        ///     Null value; Can be used to check if the value is not set;
        /// </summary>
        Null = 0, 

        /// <summary>
        ///     The full.
        /// </summary>
        Full, 

        /// <summary>
        ///     The all stubs.
        /// </summary>
        AllStubs, 

        /// <summary>
        ///     The referenced stubs.
        /// </summary>
        ReferencedStubs

        // TODODODODODODOD ********
    }

    /// <summary>
    ///     The query message type.
    /// </summary>
    public class StructureQueryDetail : BaseConstantType<StructureQueryDetailEnumType>
    {
        /// <summary>
        ///     The _instances.
        /// </summary>
        private static readonly Dictionary<StructureQueryDetailEnumType, StructureQueryDetail> _instances =
            new Dictionary<StructureQueryDetailEnumType, StructureQueryDetail>
                {
                    {
                        StructureQueryDetailEnumType.Null, 
                        new StructureQueryDetail(
                        StructureQueryDetailEnumType.Null, 
                        "null")
                    }, 
                    {
                        StructureQueryDetailEnumType.Full, 
                        new StructureQueryDetail(
                        StructureQueryDetailEnumType.Full, 
                        "full")
                    }, 
                    {
                        StructureQueryDetailEnumType
                        .AllStubs, 
                        new StructureQueryDetail(
                        StructureQueryDetailEnumType
                        .AllStubs, 
                        "allstubs")
                    }, 
                    {
                        StructureQueryDetailEnumType
                        .ReferencedStubs, 
                        new StructureQueryDetail(
                        StructureQueryDetailEnumType
                        .ReferencedStubs, 
                        "referencedstubs")
                    }
                };

        /// <summary>
        ///     The _value.
        /// </summary>
        private readonly string _value;

        /// <summary>
        ///     Initializes a new instance of the <see cref="StructureQueryDetail" /> class.
        /// </summary>
        /// <param name="enumType">
        ///     The structure reference type.
        /// </param>
        /// <param name="name">
        ///     The name.
        /// </param>
        private StructureQueryDetail(StructureQueryDetailEnumType enumType, string name)
            : base(enumType)
        {
            this._value = name;
        }

        /// <summary>
        ///     Gets all instances for this type
        /// </summary>
        public static IEnumerable<StructureQueryDetail> Values
        {
            get
            {
                return _instances.Values;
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
        ///     Gets the instance of <see cref="StructureQueryDetail" /> mapped to <paramref name="enumType" />
        /// </summary>
        /// <param name="enumType">
        ///     The <c>enum</c> type
        /// </param>
        /// <returns>
        ///     the instance of <see cref="StructureQueryDetail" /> mapped to <paramref name="enumType" />
        /// </returns>
        public static StructureQueryDetail GetFromEnum(StructureQueryDetailEnumType enumType)
        {
            StructureQueryDetail output;
            if (_instances.TryGetValue(enumType, out output))
            {
                return output;
            }

            return null;
        }

        /// <summary>
        ///     Gets The enumeration type equivalent of the input string (ignores case):
        ///     <ul>
        ///         <li>none - Null</li>
        ///         <li>parents - Full</li>
        ///         <li><c>parentsandsiblings</c> - All Stubs</li>
        ///         <li>children - Referenced Stubs</li>
        ///     </ul>
        /// </summary>
        /// <param name="value">String value. </param>
        /// <returns>
        ///     The <see cref="StructureQueryDetail" /> .
        /// </returns>
        public static StructureQueryDetail ParseString(string value)
        {
            foreach (StructureQueryDetail currentQueryDetail in Values)
            {
                if (currentQueryDetail.Value.Equals(value, StringComparison.OrdinalIgnoreCase))
                {
                    return currentQueryDetail;
                }
            }

            var sb = new StringBuilder();
            string concat = string.Empty;
            try
            {
                SdmxStructureType structEnumType = SdmxStructureType.ParseClass(value);
                if (!structEnumType.IsMaintainable)
                {
                    foreach (SdmxStructureType currentStructType in SdmxStructureType.Values)
                    {
                        if (currentStructType.IsMaintainable)
                        {
                            sb.Append(concat).Append(currentStructType.UrnClass.ToLowerInvariant());
                            concat = ", ";
                        }
                    }

                    throw new SdmxSemmanticException(
                        "Disallowed structure type " + structEnumType.UrnClass.ToLowerInvariant()
                        + " allowed parameters: " + sb);
                }
            }
            catch (Exception)
            {
                foreach (StructureQueryDetail currentQueryDetail in Values)
                {
                    sb.Append(concat + currentQueryDetail.Value);
                    concat = ", ";
                }

                throw new SdmxSemmanticException(
                    "Unknown Parameter " + value + " allowed parameters: " + sb
                    + " or a specific structure reference such as 'codelist'");
            }

            return GetFromEnum(StructureQueryDetailEnumType.Null);
        }

        /// <summary>
        ///     The to string.
        /// </summary>
        /// <returns> The <see cref="string" /> . </returns>
        public override string ToString()
        {
            return this.Value;
        }
    }
}