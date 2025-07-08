// -----------------------------------------------------------------------
// <copyright file="SdmxErrorCode.cs" company="EUROSTAT">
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

    using System.Collections.Generic;

    #endregion

    /// <summary>
    ///     Contains an enumerated list of the SDMX standard error codes, along with an english representation of the error
    /// </summary>
    public enum SdmxErrorCodeEnumType
    {
        /// <summary>
        ///     Null value; Can be used to check if the value is not set;
        /// </summary>
        Null = 0, 

        /// <summary>
        ///     The no results found.
        /// </summary>
        NoResultsFound, 

        /// <summary>
        ///     The unauthorized.
        /// </summary>
        Unauthorised, 

        /// <summary>
        ///     The response too large.
        /// </summary>
        ResponseTooLarge, 

        /// <summary>
        ///     The syntax error.
        /// </summary>
        SyntaxError, 

        /// <summary>
        ///     The semantic error.
        /// </summary>
        SemanticError, 

        /// <summary>
        ///     The internal server error.
        /// </summary>
        InternalServerError, 

        /// <summary>
        ///     The not implemented.
        /// </summary>
        NotImplemented, 

        /// <summary>
        ///     The service unavailable.
        /// </summary>
        ServiceUnavailable, 

        /// <summary>
        ///     The response size exceeds service limit.
        /// </summary>
        ResponseSizeExceedsServiceLimit,

        /// <summary>
        ///     There is a conflict
        /// </summary>
        Conflict,
        /// <summary>
        /// The not modified
        /// </summary>
        NotModified,

        /// <summary>
        /// This represents the HTTP code 406. 
        /// </summary>
        /// <seealso href="https://tools.ietf.org/html/rfc7231#section-6.5.6"/>
        NotAcceptable,
        /// <summary>
        /// This represents the HTTP code 404
        /// </summary>
        NotFound,
    }

    /// <summary>
    ///     The sdmx error code.
    /// </summary>
    public class SdmxErrorCode : BaseConstantType<SdmxErrorCodeEnumType>
    {
        /// <summary>
        ///     The _instances.
        /// </summary>
        private static readonly Dictionary<SdmxErrorCodeEnumType, SdmxErrorCode> Instances =
            new Dictionary<SdmxErrorCodeEnumType, SdmxErrorCode>
                {
                    {
                        SdmxErrorCodeEnumType.NoResultsFound, 
                        new SdmxErrorCode(
                        SdmxErrorCodeEnumType.NoResultsFound, 
                        100, 
                        "No Results Found", 
                        204)
                    }, 
                    {
                        SdmxErrorCodeEnumType.Unauthorised, 
                        new SdmxErrorCode(
                        SdmxErrorCodeEnumType.Unauthorised, 
                        110, 
                        "Unauthorized", 
                        401)
                    }, 
                    {
                        SdmxErrorCodeEnumType.ResponseTooLarge, 
                        new SdmxErrorCode(
                        SdmxErrorCodeEnumType.ResponseTooLarge, 
                        130, 
                        "ResponseToo Large", 
                        413)
                    }, 
                    {
                        SdmxErrorCodeEnumType.SyntaxError, 
                        new SdmxErrorCode(
                        SdmxErrorCodeEnumType.SyntaxError, 
                        140, 
                        "Syntax Error", 
                        400)
                    }, 
                    {
                        SdmxErrorCodeEnumType.SemanticError, 
                        new SdmxErrorCode(
                        SdmxErrorCodeEnumType.SemanticError, 
                        150, 
                        "Semantic Error", 
                        422)
                    }, 
                    {
                        SdmxErrorCodeEnumType.InternalServerError, 
                        new SdmxErrorCode(
                        SdmxErrorCodeEnumType.InternalServerError, 
                        500, 
                        "Internal Server Error", 
                        500)
                    }, 
                    {
                        SdmxErrorCodeEnumType.NotImplemented, 
                        new SdmxErrorCode(
                        SdmxErrorCodeEnumType.NotImplemented, 
                        501, 
                        "Not Implemented", 
                        501)
                    }, 
                    {
                        SdmxErrorCodeEnumType.ServiceUnavailable, 
                        new SdmxErrorCode(
                        SdmxErrorCodeEnumType.ServiceUnavailable, 
                        503, 
                        "Service Unavailable", 
                        503)
                    }, 
                    {
                        SdmxErrorCodeEnumType
                        .ResponseSizeExceedsServiceLimit, 
                        new SdmxErrorCode(
                        SdmxErrorCodeEnumType
                        .ResponseSizeExceedsServiceLimit, 
                        510, 
                        "Response size exceeds service limit", 
                        413)
                    },
                    {
                        SdmxErrorCodeEnumType
                        .Conflict,
                        new SdmxErrorCode(
                        SdmxErrorCodeEnumType
                        .Conflict,
                        160,
                        "Conflict",
                        409)
                    },
                    {
                        SdmxErrorCodeEnumType.NotModified,
                        new SdmxErrorCode(
                            SdmxErrorCodeEnumType.NotModified,
                            304,
                            "No Results Found",
                            304)
                    },
                    {
                        SdmxErrorCodeEnumType.NotAcceptable,
                        new SdmxErrorCode(
                            SdmxErrorCodeEnumType.NotAcceptable,
                            406,
                            "Not Acceptable",
                            406)
                    },
                    {
                        SdmxErrorCodeEnumType.NotFound,
                        new SdmxErrorCode(
                            SdmxErrorCodeEnumType.NotFound,
                            404,
                            "Not Found",
                            404)
                    },
                };

        /// <summary>
        ///     The _client error code.
        /// </summary>
        private readonly int _clientErrorCode;

        /// <summary>
        ///     The _error string.
        /// </summary>
        private readonly string _errorString;

        /// <summary>
        ///     The _httpRestError code.
        /// </summary>
        private readonly int _httpRestErrorCode;

        /// <summary>
        ///     Initializes a new instance of the <see cref="SdmxErrorCode" /> class.
        /// </summary>
        /// <param name="enumType">
        ///     The enumeration type.
        /// </param>
        /// <param name="clientErrorCode">
        ///     The client error code.
        /// </param>
        /// <param name="errorString">
        ///     The error string.
        /// </param>
        /// <param name="httpRestErrorCode">
        ///     The httpRestError code.
        /// </param>
        private SdmxErrorCode(
            SdmxErrorCodeEnumType enumType, 
            int clientErrorCode, 
            string errorString, 
            int httpRestErrorCode)
            : base(enumType)
        {
            this._clientErrorCode = clientErrorCode;
            this._errorString = errorString;
            this._httpRestErrorCode = httpRestErrorCode;
        }

        /// <summary>
        ///     Gets the values.
        /// </summary>
        public static IEnumerable<SdmxErrorCode> Values
        {
            get
            {
                return Instances.Values;
            }
        }

        /// <summary>
        ///     Gets the client error code.
        /// </summary>
        public int ClientErrorCode
        {
            get
            {
                return this._clientErrorCode;
            }
        }

        /// <summary>
        ///     Gets the error string.
        /// </summary>
        public string ErrorString
        {
            get
            {
                return this._errorString;
            }
        }

        /// <summary>
        ///     Gets the httpRestError code.
        /// </summary>
        public int HttpRestErrorCode
        {
            get
            {
                return this._httpRestErrorCode;
            }
        }

        /// <summary>
        ///     Gets the instance of <see cref="SdmxErrorCode" /> mapped to <paramref name="enumType" />
        /// </summary>
        /// <param name="enumType">
        ///     The <c>enum</c> type
        /// </param>
        /// <returns>
        ///     the instance of <see cref="SdmxErrorCode" /> mapped to <paramref name="enumType" />
        /// </returns>
        public static SdmxErrorCode GetFromEnum(SdmxErrorCodeEnumType enumType)
        {
            SdmxErrorCode output;
            if (Instances.TryGetValue(enumType, out output))
            {
                return output;
            }

            return null;
        }

        /// <summary>
        ///     Gets the instance of <see cref="SdmxErrorCode" /> mapped to <paramref name="code" />
        /// </summary>
        /// <param name="code">
        ///     The <c>ClientErrorCode</c> type
        /// </param>
        /// <returns>
        ///     the instance of <see cref="SdmxErrorCode" /> mapped to <paramref name="code" />
        /// </returns>
        public static SdmxErrorCode ParseClientCode(int code)
        {
            foreach (SdmxErrorCode currentCode in Values)
            {
                if (currentCode.ClientErrorCode == code)
                {
                    return currentCode;
                }
            }

            return null;
        }
    }
}