// -----------------------------------------------------------------------
// <copyright file="DataQueryDetail.cs" company="EUROSTAT">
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
    ///     Detail of data query; possible options are:
    ///     <ul>
    ///         <li>data only - Exclude attributes and groups</li>
    ///         <li>series keys only - return only the series elements and dimensions that make up the series key</li>
    ///         <li>full - Return everything</li>
    ///         <li>no data -</li>
    ///     </ul>
    /// </summary>
    public enum DataQueryDetailEnumType
    {
        /// <summary>
        ///     Null value; Can be used to check if the value is not set;
        /// </summary>
        Null = 0, 

        /// <summary>
        ///     Exclude attributes and groups
        /// </summary>
        DataOnly, 

        /// <summary>
        ///     Return only the series elements and dimensions that make up the series key
        /// </summary>
        SeriesKeysOnly, 

        /// <summary>
        ///     Return everything
        /// </summary>
        Full, 

        /// <summary>
        ///     No data
        /// </summary>
        NoData
    }

    /// <summary>
    ///     The data query detail.
    /// </summary>
    public class DataQueryDetail : BaseConstantType<DataQueryDetailEnumType>
    {
        /// <summary>
        ///     The _instances.
        /// </summary>
        private static readonly Dictionary<DataQueryDetailEnumType, DataQueryDetail> Instances =
            new Dictionary<DataQueryDetailEnumType, DataQueryDetail>
                {
                    {
                        DataQueryDetailEnumType.DataOnly, 
                        new DataQueryDetail(
                        DataQueryDetailEnumType.DataOnly, 
                        "dataonly")
                    }, 
                    {
                        DataQueryDetailEnumType.SeriesKeysOnly, 
                        new DataQueryDetail(
                        DataQueryDetailEnumType.SeriesKeysOnly, 
                        "serieskeysonly")
                    }, 
                    {
                        DataQueryDetailEnumType.Full, 
                        new DataQueryDetail(
                        DataQueryDetailEnumType.Full, 
                        "full")
                    }, 
                    {
                        DataQueryDetailEnumType.NoData, 
                        new DataQueryDetail(
                        DataQueryDetailEnumType.NoData, 
                        "nodata")
                    }
                };

        /// <summary>
        ///     The _rest parameter.
        /// </summary>
        private readonly string _restParam;

        /// <summary>
        ///     Initializes a new instance of the <see cref="DataQueryDetail" /> class.
        /// </summary>
        /// <param name="enumType">
        ///     The enumeration type.
        /// </param>
        /// <param name="restParam">
        ///     The rest parameter.
        /// </param>
        private DataQueryDetail(DataQueryDetailEnumType enumType, string restParam)
            : base(enumType)
        {
            this._restParam = restParam;
        }

        /// <summary>
        ///     Gets the instances of <see cref="DataQueryDetail" />
        /// </summary>
        public static IEnumerable<DataQueryDetail> Values
        {
            get
            {
                return Instances.Values;
            }
        }

        /// <summary>
        ///     Gets the rest parameter.
        /// </summary>
        public string RestParam
        {
            get
            {
                return this._restParam;
            }
        }

        /// <summary>
        ///     Gets the instance of <see cref="DataQueryDetail" /> mapped to <paramref name="enumType" />
        /// </summary>
        /// <param name="enumType">
        ///     The <c>enum</c> type
        /// </param>
        /// <returns>
        ///     the instance of <see cref="DataQueryDetail" /> mapped to <paramref name="enumType" />
        /// </returns>
        public static DataQueryDetail GetFromEnum(DataQueryDetailEnumType enumType)
        {
            DataQueryDetail output;
            if (Instances.TryGetValue(enumType, out output))
            {
                return output;
            }

            return null;
        }

        /// <summary>
        ///     Parses the string.
        /// </summary>
        /// <param name="value">The string value.</param>
        /// <returns>
        ///     The <see cref="DataQueryDetail" /> .
        /// </returns>
        /// <exception cref="SdmxSemmanticException">Throws Validation Exception</exception>
        public static DataQueryDetail ParseString(string value)
        {
            if (value == null)
            {
                throw new ArgumentNullException("value");
            }

            /**
             * In SDMXQueryData.xsd the value for the detail is SeriesKeyOnly and not serieskeysonly(as in the REST Guidelines)
             * a temporary hack for this value
             */
            if (value.Equals("SeriesKeyOnly"))
            {
                value = "serieskeysonly";
            }

            foreach (DataQueryDetail currentQueryDetail in Values)
            {
                if (currentQueryDetail.RestParam.Equals(value, StringComparison.OrdinalIgnoreCase))
                {
                    return currentQueryDetail;
                }
            }

            var sb = new StringBuilder();
            string concat = string.Empty;

            foreach (DataQueryDetail currentQueryDetail in Values)
            {
                sb.Append(concat + currentQueryDetail.RestParam);
                concat = ", ";
            }

            throw new SdmxSemmanticException("Unknown Parameter " + value + " allowed parameters: " + sb);
        }
    }
}