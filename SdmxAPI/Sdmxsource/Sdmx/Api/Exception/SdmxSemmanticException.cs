// --------------------------------------------------------------------------------------------------------------------
// <copyright file="SdmxSemmanticException.cs" company="Eurostat">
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
    /// has a fixed Sdmx Exception type of SdmxErrorCodeEnumType.SemanticError
    /// </summary>
    [Serializable]
    public class SdmxSemmanticException : SdmxException
    {

        #region Constructors and Destructors

        /// <summary>
        /// Creates Exception from an exception and an error Message
        /// </summary>
        /// <param name="exception">
        /// The exception
        /// </param>
        /// <param name="errorMessage">
        /// The error message
        /// </param>
        public SdmxSemmanticException(Exception exception, string errorMessage)
            : base(exception, SdmxErrorCode.GetFromEnum(SdmxErrorCodeEnumType.SemanticError), errorMessage)
        {
	    }
	
	    /// <summary>
        /// Creates Exception from an exception, an exception code and some arguments
	    /// </summary>
	    /// <param name="exception">
        /// The exception
	    /// </param>
	    /// <param name="code">
        /// The exception code
	    /// </param>
	    /// <param name="args">
	    /// The arguments
	    /// </param>
        public SdmxSemmanticException(Exception exception, ExceptionCode code, params object[] args)
            : base(exception, SdmxErrorCode.GetFromEnum(SdmxErrorCodeEnumType.SemanticError), code, args)
        {
	    }

        /// <summary>
        /// Creates Exception from an exception code and some arguments
        /// </summary>
        /// <param name="code">
        /// The exception code
        /// </param>
        /// <param name="args">
        /// The arguments
        /// </param>
        public SdmxSemmanticException(ExceptionCode code, params object[] args)
            : base(null, SdmxErrorCode.GetFromEnum(SdmxErrorCodeEnumType.SemanticError), code, args)
        {
	    }

        /// <summary>
        /// Creates Exception from an error Message
        /// </summary>
        /// <param name="errorMessage">
        /// The error message
        /// </param>
        public SdmxSemmanticException(string errorMessage)
            : base(errorMessage, SdmxErrorCode.GetFromEnum(SdmxErrorCodeEnumType.NoResultsFound))
        {
	    }

        #endregion

    }
}
