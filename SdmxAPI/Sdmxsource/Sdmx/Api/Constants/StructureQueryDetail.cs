// -----------------------------------------------------------------------
// <copyright file="StructureQueryDetail.cs" company="EUROSTAT">
//   Date Created : 2013-01-29
//   Copyright (c) 2012, 2016 by the European Union. 
//     All rights reserved. This program and the accompanying materials are made
//    available under the terms of the GNU Lesser General Public License v 3.0
//    which accompanies this distribution, and is available at
//    http://www.gnu.org/licenses/lgpl.html
//     This file is part of SdmxAPI.
//     SdmxAPI is free software: you can redistribute it and/or modify
//     it under the terms of the GNU Lesser General Public License as published by
//     the Free Software Foundation, either version 3 of the License, or
//     (at your option) any later version.
//     SdmxAPI is distributed in the hope that it will be useful,
//     but WITHOUT ANY WARRANTY; without even the implied warranty of
//     MERCHANTABILITY or FITNESS FOR A PARTICULAR PURPOSE.  See the
//     GNU Lesser General Public License for more details.
//     You should have received a copy of the GNU Lesser General Public License
//     along with SdmxAPI.  If not, see <http://www.gnu.org/licenses/>.
//     Contributors:
//     Metadata Technology - initial API and implementation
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
        ReferencedStubs,
        
        /// <summary>
        ///     The reference partial.
        /// </summary>
        ReferencePartial,

        /// <summary>
        ///     The all complete stubs.
        /// </summary>
        AllCompleteStubs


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
                        "referencestubs")
                    },
                    {
                        StructureQueryDetailEnumType
                        .ReferencePartial,
                        new StructureQueryDetail(
                        StructureQueryDetailEnumType
                        .ReferencePartial,
                        "referencepartial")
                    },
                    {
                        StructureQueryDetailEnumType
                        .AllCompleteStubs,
                        new StructureQueryDetail(
                        StructureQueryDetailEnumType
                        .AllCompleteStubs,
                        "allcompletestubs")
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