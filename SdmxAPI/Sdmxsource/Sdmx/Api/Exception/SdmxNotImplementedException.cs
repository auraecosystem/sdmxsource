// --------------------------------------------------------------------------------------------------------------------
// <copyright file="SdmxNotImplementedException.cs" company="Eurostat">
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
    using System.Collections.Generic;
    using System.Linq;
    using System.Text;

    using Org.Sdmxsource.Sdmx.Api.Constants;

    #endregion


    /// <summary>
    /// Access exception is a specialised form of SdmxException which 
    /// has a fixed Sdmx not implemented Exception types
    /// </summary>
    [Serializable]
    public class SdmxNotImplementedException : SdmxException
    {

        #region Constructors and Destructors

        /// <summary>
        /// Creates Exception from an error Message
        /// </summary>
        /// <param name="errorMessage">
        /// The error message
        /// </param>
        public SdmxNotImplementedException(string errorMessage)
            : base(errorMessage, SdmxErrorCode.GetFromEnum(SdmxErrorCodeEnumType.NotImplemented))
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
        public SdmxNotImplementedException(ExceptionCode code, params object[] args)
            : this(null, code, args)
        {
        }

        /// <summary>
        /// Creates Exception from some arguments
        /// </summary>
        /// <param name="args">
        /// The arguments
        /// </param>
        public SdmxNotImplementedException(params object[] args)
            : this(null, ExceptionCode.Unsupported, args)
        {
        }

        /// <summary>
        /// Creates Exception from an Exception
        /// </summary>
        /// <param name="exception">
        /// The exception
        /// </param>
        public SdmxNotImplementedException(Exception exception)
            : this(exception, null, null)
        {
        }

        /// <summary>
        /// Creates Exception from an Exception, an Exception code and some arguments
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
        public SdmxNotImplementedException(Exception exception, ExceptionCode code, params object[] args)
            : base(exception, SdmxErrorCode.GetFromEnum(SdmxErrorCodeEnumType.NotImplemented), code, args)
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
                return "Not Implemented Exception";
            }
        }

        #endregion

    }
}
