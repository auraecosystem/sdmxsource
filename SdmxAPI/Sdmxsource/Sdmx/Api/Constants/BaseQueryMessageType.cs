// -----------------------------------------------------------------------
// <copyright file="BaseQueryMessageType.cs" company="EUROSTAT">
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

    using System.Collections.Generic;

    #endregion

    /// <summary>
    ///     Contains the base query types, without concern for the detail of the query.
    ///     <p />
    ///     The types are structure query, data query or metadata query
    /// </summary>
    public enum BaseQueryMessageEnumType
    {
        /// <summary>
        ///     Null value; Can be used to check if the value is not set;
        /// </summary>
        Null = 0, 

        /// <summary>
        ///     Query for Structures
        /// </summary>
        Structure, 

        /// <summary>
        ///     Query for Data
        /// </summary>
        Data, 

        /// <summary>
        ///     Query for Metadata
        /// </summary>
        Metadata, 

        /// <summary>
        ///     Query for Schemas
        /// </summary>
        Schema
    }

    /// <summary>
    ///     Contains the base query types, without concern for the detail of the query.
    ///     The types are structure query, data query or metadata query
    /// </summary>
    public class BaseQueryMessageType : BaseConstantType<BaseQueryMessageEnumType>
    {
        /// <summary>
        ///     The _instances.
        /// </summary>
        private static readonly Dictionary<BaseQueryMessageEnumType, BaseQueryMessageType> Instances =
            new Dictionary<BaseQueryMessageEnumType, BaseQueryMessageType>
                {
                    {
                        BaseQueryMessageEnumType.Structure, 
                        new BaseQueryMessageType(
                        BaseQueryMessageEnumType.Structure, 
                        "Structure")
                    }, 
                    {
                        BaseQueryMessageEnumType.Data, 
                        new BaseQueryMessageType(
                        BaseQueryMessageEnumType.Data, 
                        "Data")
                    }, 
                    {
                        BaseQueryMessageEnumType.Metadata, 
                        new BaseQueryMessageType(
                        BaseQueryMessageEnumType.Metadata, 
                        "Metadata")
                    }, 
                    {
                        BaseQueryMessageEnumType.Schema, 
                        new BaseQueryMessageType(
                        BaseQueryMessageEnumType.Schema, 
                        "Schema")
                    }
                };

        /// <summary>
        ///     The _type.
        /// </summary>
        private readonly string _queryType;

        /// <summary>
        /// Initializes a new instance of the <see cref="BaseQueryMessageType" /> class.
        /// </summary>
        /// <param name="enumType">The enumeration type.</param>
        /// <param name="queryType">The type.</param>
        private BaseQueryMessageType(BaseQueryMessageEnumType enumType, string queryType)
            : base(enumType)
        {
            this._queryType = queryType;
        }

        /// <summary>
        ///     Gets the instances of <see cref="BaseQueryMessageType" />
        /// </summary>
        public static IEnumerable<BaseQueryMessageType> Values
        {
            get
            {
                return Instances.Values;
            }
        }

        /// <summary>
        ///     Gets the type.
        /// </summary>
        /// <remarks>
        ///     This is the corresponds to <c>getType()</c> in Java. Renamed to <c>QueryType</c> to conform to <c>FxCop</c>
        ///     rule CA1721
        /// </remarks>
        public string QueryType
        {
            get
            {
                return this._queryType;
            }
        }

        /// <summary>
        ///     Gets the instance of <see cref="BaseQueryMessageType" /> mapped to <paramref name="enumType" />
        /// </summary>
        /// <param name="enumType">
        ///     The <c>enum</c> type
        /// </param>
        /// <returns>
        ///     the instance of <see cref="BaseQueryMessageType" /> mapped to <paramref name="enumType" />
        /// </returns>
        public static BaseQueryMessageType GetFromEnum(BaseQueryMessageEnumType enumType)
        {
            BaseQueryMessageType output;
            if (Instances.TryGetValue(enumType, out output))
            {
                return output;
            }

            return null;
        }
    }
}