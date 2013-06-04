// --------------------------------------------------------------------------------------------------------------------
// <copyright file="DataQueryDetail.cs" company="EUROSTAT">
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
//   Detail of data query; possible options are:
//   <ul>
//   <li>data only - Exclude attributes and groups</li>
//   <li>series keys only - return only the series elements and dimensions that make up the series key</li>
//   <li>full - Return everything</li>
//   <li>no data -</li>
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
        #region Static Fields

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
                        DataQueryDetailEnumType.Full, "full")
                    }, 
                    {
                        DataQueryDetailEnumType.NoData, 
                        new DataQueryDetail(
                        DataQueryDetailEnumType.NoData, "nodata")
                    }
                };

        #endregion

        #region Fields

        /// <summary>
        ///     The _rest param.
        /// </summary>
        private readonly string _restParam;

        #endregion

        #region Constructors and Destructors

        /// <summary>
        /// Initializes a new instance of the <see cref="DataQueryDetail"/> class.
        /// </summary>
        /// <param name="enumType">
        /// The enum type.
        /// </param>
        /// <param name="restParam">
        /// The rest param.
        /// </param>
        private DataQueryDetail(DataQueryDetailEnumType enumType, string restParam)
            : base(enumType)
        {
            this._restParam = restParam;
        }

        #endregion

        #region Public Properties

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
        ///     Gets the rest param.
        /// </summary>
        public string RestParam
        {
            get
            {
                return this._restParam;
            }
        }

        #endregion

        #region Public Methods and Operators

        /// <summary>
        /// Gets the instance of <see cref="DataQueryDetail"/> mapped to <paramref name="enumType"/>
        /// </summary>
        /// <param name="enumType">
        /// The <c>enum</c> type
        /// </param>
        /// <returns>
        /// the instance of <see cref="DataQueryDetail"/> mapped to <paramref name="enumType"/>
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
        /// The parse string.
        /// </summary>
        /// <param name="str">
        /// The str.
        /// </param>
        /// <returns>
        /// The <see cref="DataQueryDetail"/> .
        /// </returns>
        /// <exception cref="SdmxSemmanticException">
        /// Throws Validation Exception
        /// </exception>
        public static DataQueryDetail ParseString(string str)
        {

            /**
             * In SDMXQueryData.xsd the value for the detail is SeriesKeyOnly and not serieskeysonly(as in the REST Guidelines)
             * a temporary hack for this value
             */
            if (str.Equals("SeriesKeyOnly"))
            {
                str = "serieskeysonly";
            }

            foreach (DataQueryDetail currentQueryDetail in Values)
            {
                if (currentQueryDetail.RestParam.Equals(str, StringComparison.OrdinalIgnoreCase))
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

            throw new SdmxSemmanticException("Unknown Parameter " + str + " allowed parameters: " + sb.ToString());
        }

        #endregion
    }
}