// --------------------------------------------------------------------------------------------------------------------
// <copyright file="SdmxUnauthorisedException.cs" company="Eurostat">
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
    /// has a fixed Sdmx Exception type of SdmxErrorCodeEnumType.Unauthorised
    /// </summary>
    [Serializable]
    public class SdmxUnauthorisedException : SdmxException
    {

        #region Constructors and Destructors

        /// <summary>
        /// Creates Exception from an error Message
	    /// </summary>
        /// <param name="errorMessage">
	    /// The error message
	    /// </param>
        public SdmxUnauthorisedException(string errorMessage)
            : base(errorMessage, SdmxErrorCode.GetFromEnum(SdmxErrorCodeEnumType.Unauthorised))
        {
	    }
	
	    /// <summary>
        /// Creates Exception from an Error code and some arguments
	    /// </summary>
	    /// <param name="code">
	    /// The Exception code
	    /// </param>
	    /// <param name="args">
	    /// The arguments
	    /// </param>
        public SdmxUnauthorisedException(ExceptionCode code, params object[] args)
            : base(SdmxErrorCode.GetFromEnum(SdmxErrorCodeEnumType.Unauthorised), code, args)
        {
	    }

        #endregion


        #region Public Properties

        /// <summary>
        /// Gets the error type.
	    /// </summary>
	    public override string ErrorType 
        {
            get
            {
                return "Security Exception";
            }
        }

        #endregion
    }
}
