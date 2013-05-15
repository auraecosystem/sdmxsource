// --------------------------------------------------------------------------------------------------------------------
// <copyright file="SdmxServiceUnavailableException.cs" company="EUROSTAT">
// TODO
// </copyright>
// <summary>
//   The service unavailable exception.
// </summary>
// --------------------------------------------------------------------------------------------------------------------
namespace Org.Sdmxsource.Sdmx.Api.Exception
{
    #region Using Directives

    using System;

    using Org.Sdmxsource.Sdmx.Api.Constants;

    #endregion

    /// <summary>
    /// Access exception is a specialised form of SdmxException which 
    /// has a fixed Sdmx Exception type of SdmxErrorCodeEnumType.ServiceUnavailable
    /// </summary>
    [Serializable]
    public class SdmxServiceUnavailableException : SdmxException
    {

        #region Constructors and Destructors

        /// <summary>
        /// Creates Exception from an error Message
        /// </summary>
        /// <param name="errorMessage">
        /// The error message
        /// </param>
        public SdmxServiceUnavailableException(string errorMessage)
            : base(errorMessage, SdmxErrorCode.GetFromEnum(SdmxErrorCodeEnumType.ServiceUnavailable))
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
        public SdmxServiceUnavailableException(ExceptionCode code, params object[] args)
            : base(SdmxErrorCode.GetFromEnum(SdmxErrorCodeEnumType.ServiceUnavailable), code, args)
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
        public SdmxServiceUnavailableException(Exception exception, ExceptionCode code, params object[] args)
            : base(exception, SdmxErrorCode.GetFromEnum(SdmxErrorCodeEnumType.ServiceUnavailable), code, args)
        {
	    }

        #endregion

    }
}
