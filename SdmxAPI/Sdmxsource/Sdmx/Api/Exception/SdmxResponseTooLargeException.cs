// --------------------------------------------------------------------------------------------------------------------
// <copyright file="SdmxResponseTooLargeException.cs" company="EUROSTAT">
// TODO
// </copyright>
// <summary>
//   The response too large exception.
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
    /// has a fixed Sdmx Exception type of SdmxErrorCodeEnumType.ResponseTooLarge
    /// </summary>
    [Serializable]
    public class SdmxResponseTooLargeException : SdmxException
    {

        #region Constructors and Destructors

        /// <summary>
        /// Creates Exception from an error Message
	    /// </summary>
        /// <param name="errorMessage">
	    /// The error message
	    /// </param>
        public SdmxResponseTooLargeException(string errorMessage)
            : base(errorMessage, SdmxErrorCode.GetFromEnum(SdmxErrorCodeEnumType.ResponseTooLarge))
        {
	    }

        #endregion

    }
}
