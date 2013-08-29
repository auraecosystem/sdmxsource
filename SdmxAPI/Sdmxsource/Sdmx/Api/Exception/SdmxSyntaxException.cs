// --------------------------------------------------------------------------------------------------------------------
// <copyright file="SdmxSyntaxException.cs" company="Eurostat">
//   Date Created : 2013-08-19
//   //   Copyright (c) 2013 by the European   Commission, represented by Eurostat.   All rights reserved.
//   // 
//   //   Licensed under the European Union Public License (EUPL) version 1.1. 
//   //   If you do not accept this license, you are not allowed to make any use of this file.
// </copyright>
// --------------------------------------------------------------------------------------------------------------------

namespace Org.Sdmxsource.Sdmx.Api.Exception
{
    #region Using Directives

    using System;

    using Org.Sdmxsource.Sdmx.Api.Constants;

    #endregion

    /// <summary>
    /// Access exception is a specialised form of SdmxException which 
    /// has a fixed Sdmx Exception type of SdmxErrorCodeEnumType.SyntaxError
    /// </summary>
    [Serializable]
    public class SdmxSyntaxException : SdmxException
    {

        /// <summary>
        /// Creates Exception from an exception code and some arguments
        /// </summary>
        /// <param name="code">
        /// The Exception code
        /// </param>
        /// <param name="args">
        /// The arguments
        /// </param>
        public SdmxSyntaxException(ExceptionCode code, params object[] args)
            : base(SdmxErrorCode.GetFromEnum(SdmxErrorCodeEnumType.SyntaxError), code, args)
        {
	    }

        /// <summary>
        /// Creates Exception from an error Message
        /// </summary>
        /// <param name="errorMessage">
        /// the error message
        /// </param>
        public SdmxSyntaxException(string errorMessage)
            : base(errorMessage, SdmxErrorCode.GetFromEnum(SdmxErrorCodeEnumType.SyntaxError))
        {
	    }

        /// <summary>
        /// Creates Exception from an exception
        /// </summary>
        /// <param name="exception">
        /// The exception
        /// </param>
        public SdmxSyntaxException(Exception exception)
            : base(exception, SdmxErrorCode.GetFromEnum(SdmxErrorCodeEnumType.SyntaxError), null, null)
        {
	    }


        /// <summary>
        /// Creates Exception from an exception and an exception code
        /// </summary>
        /// <param name="exception">
        /// The exception
        /// </param>
        /// <param name="exceptionCode">
        /// The exception code
        /// </param>
        public SdmxSyntaxException(Exception exception, ExceptionCode exceptionCode)
            : base(exception, SdmxErrorCode.GetFromEnum(SdmxErrorCodeEnumType.SyntaxError), exceptionCode, null)
        {
	    }




        /// <summary>
        /// Creates Exception from an exception and an exception code
        /// </summary>
        /// <param name="exception">
        /// The exception
        /// </param>
        /// <param name="exceptionCode">
        /// The exception code
        /// </param>
        /// <param name="args">
        /// The args
        /// </param>
        public SdmxSyntaxException(Exception exception, ExceptionCode exceptionCode, params object[] args)
            : base(exception, SdmxErrorCode.GetFromEnum(SdmxErrorCodeEnumType.SyntaxError), exceptionCode, args)
        {
        }

    }
}
