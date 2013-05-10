//////////// --------------------------------------------------------------------------------------------------------------------
//////////// <copyright file="SdmxErrorCode.cs" company="EUROSTAT">
////////////   TODO
//////////// </copyright>
//////////// <summary>
////////////   Contains an enumerated list of the SDMX standard error codes, along with an english representation of the error
//////////// </summary>
//////////// --------------------------------------------------------------------------------------------------------------------

//////////namespace Org.Sdmxsource.Sdmx.Api.Constants
//////////{
//////////    #region Using directives

//////////    using System.Collections.Generic;

//////////    #endregion

//////////    /// <summary>
//////////    ///     Contains an enumerated list of the SDMX standard error codes, along with an english representation of the error
//////////    /// </summary>
//////////    public enum SdmxErrorCodeEnumType
//////////    {
//////////        /// <summary>
//////////        ///     Null value; Can be used to check if the value is not set;
//////////        /// </summary>
//////////        Null = 0, 

//////////        /// <summary>
//////////        ///     The no results found.
//////////        /// </summary>
//////////        NoResultsFound, 

//////////        /// <summary>
//////////        ///     The unauthorised.
//////////        /// </summary>
//////////        Unauthorised, 

//////////        /// <summary>
//////////        ///     The response too large.
//////////        /// </summary>
//////////        ResponseTooLarge, 

//////////        /// <summary>
//////////        ///     The syntax error.
//////////        /// </summary>
//////////        SyntaxError, 

//////////        /// <summary>
//////////        ///     The semantic error.
//////////        /// </summary>
//////////        SemanticError, 

//////////        /// <summary>
//////////        ///     The internal server error.
//////////        /// </summary>
//////////        InternalServerError, 

//////////        /// <summary>
//////////        ///     The not implemented.
//////////        /// </summary>
//////////        NotImplemented, 

//////////        /// <summary>
//////////        ///     The service unavailable.
//////////        /// </summary>
//////////        ServiceUnavailable, 

//////////        /// <summary>
//////////        ///     The response size exceeds service limit.
//////////        /// </summary>
//////////        ResponseSizeExceedsServiceLimit
//////////    }

//////////    /// <summary>
//////////    ///     The sdmx error code.
//////////    /// </summary>
//////////    public class SdmxErrorCode : BaseConstantType<SdmxErrorCodeEnumType>
//////////    {
//////////        #region Static Fields

//////////        /// <summary>
//////////        ///     The _instances.
//////////        /// </summary>
//////////        public static readonly Dictionary<SdmxErrorCodeEnumType, SdmxErrorCode> Instances =
//////////            new Dictionary<SdmxErrorCodeEnumType, SdmxErrorCode>
//////////                {
//////////                    {
//////////                        SdmxErrorCodeEnumType.NoResultsFound, 
//////////                        new SdmxErrorCode(
//////////                        SdmxErrorCodeEnumType.NoResultsFound, 
//////////                        100, 
//////////                        "No Results Found")
//////////                    }, 
//////////                    {
//////////                        SdmxErrorCodeEnumType.Unauthorised, 
//////////                        new SdmxErrorCode(
//////////                        SdmxErrorCodeEnumType.Unauthorised, 
//////////                        110, 
//////////                        "Unauthorized")
//////////                    }, 
//////////                    {
//////////                        SdmxErrorCodeEnumType.ResponseTooLarge, 
//////////                        new SdmxErrorCode(
//////////                        SdmxErrorCodeEnumType.ResponseTooLarge, 
//////////                        130, 
//////////                        "ResponseToo Large")
//////////                    }, 
//////////                    {
//////////                        SdmxErrorCodeEnumType.SyntaxError, 
//////////                        new SdmxErrorCode(
//////////                        SdmxErrorCodeEnumType.SyntaxError, 
//////////                        140, 
//////////                        "Syntax Error")
//////////                    }, 
//////////                    {
//////////                        SdmxErrorCodeEnumType.SemanticError, 
//////////                        new SdmxErrorCode(
//////////                        SdmxErrorCodeEnumType.SemanticError, 
//////////                        150, 
//////////                        "Semantic Error")
//////////                    }, 
//////////                    {
//////////                        SdmxErrorCodeEnumType.InternalServerError, 
//////////                        new SdmxErrorCode(
//////////                        SdmxErrorCodeEnumType.InternalServerError, 
//////////                        500, 
//////////                        "Internal Server Error")
//////////                    }, 
//////////                    {
//////////                        SdmxErrorCodeEnumType.NotImplemented, 
//////////                        new SdmxErrorCode(
//////////                        SdmxErrorCodeEnumType.NotImplemented, 
//////////                        501, 
//////////                        "Not Implemented")
//////////                    }, 
//////////                    {
//////////                        SdmxErrorCodeEnumType.ServiceUnavailable, 
//////////                        new SdmxErrorCode(
//////////                        SdmxErrorCodeEnumType.ServiceUnavailable, 
//////////                        503, 
//////////                        "Service Unavailable")
//////////                    }, 
//////////                    {
//////////                        SdmxErrorCodeEnumType
//////////                        .ResponseSizeExceedsServiceLimit, 
//////////                        new SdmxErrorCode(
//////////                        SdmxErrorCodeEnumType
//////////                        .ResponseSizeExceedsServiceLimit, 
//////////                        510, 
//////////                        "Response size exceeds service limit")
//////////                    }
//////////                };

//////////        #endregion

//////////        #region Fields

//////////        /// <summary>
//////////        ///     The _client error code.
//////////        /// </summary>
//////////        private readonly int _clientErrorCode;

//////////        /// <summary>
//////////        ///     The _error string.
//////////        /// </summary>
//////////        private readonly string _errorString;

//////////        #endregion

//////////        #region Constructors and Destructors

//////////        /// <summary>
//////////        /// Initializes a new instance of the <see cref="SdmxErrorCode"/> class.
//////////        /// </summary>
//////////        /// <param name="enumType">
//////////        /// The enum type.
//////////        /// </param>
//////////        /// <param name="clientErrorCode">
//////////        /// The client error code.
//////////        /// </param>
//////////        /// <param name="errorString">
//////////        /// The error string.
//////////        /// </param>
//////////        private SdmxErrorCode(SdmxErrorCodeEnumType enumType, int clientErrorCode, string errorString)
//////////            : base(enumType)
//////////        {
//////////            this._clientErrorCode = clientErrorCode;
//////////            this._errorString = errorString;
//////////        }

//////////        #endregion

//////////        #region Public Properties

//////////        /// <summary>
//////////        ///     Gets the values.
//////////        /// </summary>
//////////        public static IEnumerable<SdmxErrorCode> Values
//////////        {
//////////            get
//////////            {
//////////                return Instances.Values;
//////////            }
//////////        }

//////////        /// <summary>
//////////        ///     Gets the client error code.
//////////        /// </summary>
//////////        public int ClientErrorCode
//////////        {
//////////            get
//////////            {
//////////                return this._clientErrorCode;
//////////            }
//////////        }

//////////        /// <summary>
//////////        ///     Gets the error string.
//////////        /// </summary>
//////////        public string ErrorString
//////////        {
//////////            get
//////////            {
//////////                return this._errorString;
//////////            }
//////////        }

//////////        #endregion

//////////        #region Public Methods and Operators

//////////        /// <summary>
//////////        /// Gets the instance of <see cref="SdmxErrorCode"/> mapped to <paramref name="enumType"/>
//////////        /// </summary>
//////////        /// <param name="enumType">
//////////        /// The <c>enum</c> type
//////////        /// </param>
//////////        /// <returns>
//////////        /// the instance of <see cref="SdmxErrorCode"/> mapped to <paramref name="enumType"/>
//////////        /// </returns>
//////////        public static SdmxErrorCode GetFromEnum(SdmxErrorCodeEnumType enumType)
//////////        {
//////////            SdmxErrorCode output;
//////////            if (Instances.TryGetValue(enumType, out output))
//////////            {
//////////                return output;
//////////            }

//////////            return null;
//////////        }

//////////        #endregion
//////////    }
//////////}

// --------------------------------------------------------------------------------------------------------------------
// <copyright file="SdmxErrorCode.cs" company="EUROSTAT">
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
//   Contains an enumerated list of the SDMX standard error codes, along with an english representation of the error
// </summary>
// --------------------------------------------------------------------------------------------------------------------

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
        ///     The unauthorised.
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
        ResponseSizeExceedsServiceLimit
    }

    /// <summary>
    ///     The sdmx error code.
    /// </summary>
    public class SdmxErrorCode : BaseConstantType<SdmxErrorCodeEnumType>
    {
        #region Static Fields

        /// <summary>
        ///     The _instances.
        /// </summary>
        public static readonly Dictionary<SdmxErrorCodeEnumType, SdmxErrorCode> Instances =
            new Dictionary<SdmxErrorCodeEnumType, SdmxErrorCode>
                {
                    {
                        SdmxErrorCodeEnumType.NoResultsFound, 
                        new SdmxErrorCode(
                        SdmxErrorCodeEnumType.NoResultsFound, 
                        100, 
                        "No Results Found", 
                        404)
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
                        400)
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
                    }
                };

        #endregion

        #region Fields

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

        #endregion

        #region Constructors and Destructors

        /// <summary>
        /// Initializes a new instance of the <see cref="SdmxErrorCode"/> class.
        /// </summary>
        /// <param name="enumType">
        /// The enum type.
        /// </param>
        /// <param name="clientErrorCode">
        /// The client error code.
        /// </param>
        /// <param name="errorString">
        /// The error string.
        /// </param>
        /// <param name="httpRestErrorCode">
        /// The httpRestError code.
        /// </param>
        private SdmxErrorCode(SdmxErrorCodeEnumType enumType, int clientErrorCode, string errorString, int httpRestErrorCode)
            : base(enumType)
        {
            this._clientErrorCode = clientErrorCode;
            this._errorString = errorString;
            this._httpRestErrorCode = httpRestErrorCode;
        }

        #endregion

        #region Public Properties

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
        /// Gets the httpRestError code.
        /// </summary>
        public int HttpRestErrorCode
        {
            get
            {
                return this._httpRestErrorCode;
            }
        }

        #endregion

        #region Public Methods and Operators

        /// <summary>
        /// Gets the instance of <see cref="SdmxErrorCode"/> mapped to <paramref name="enumType"/>
        /// </summary>
        /// <param name="enumType">
        /// The <c>enum</c> type
        /// </param>
        /// <returns>
        /// the instance of <see cref="SdmxErrorCode"/> mapped to <paramref name="enumType"/>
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
        /// Gets the instance of <see cref="SdmxErrorCode"/> mapped to <paramref name="code"/>
        /// </summary>
        /// <param name="code">
        /// The <c>ClientErrorCode</c> type
        /// </param>
        /// <returns>
        /// the instance of <see cref="SdmxErrorCode"/> mapped to <paramref name="code"/>
        /// </returns>
        public static SdmxErrorCode ParseClientCode(int code) 
        {
            foreach (SdmxErrorCode currentCode in Values)
            {
			    if(currentCode.ClientErrorCode == code) {
				    return currentCode;
			    }
		    }
		    return null;
	    }

        #endregion
        	
    }
}