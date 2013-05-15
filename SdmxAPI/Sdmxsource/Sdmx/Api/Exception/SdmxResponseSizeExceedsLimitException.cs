// --------------------------------------------------------------------------------------------------------------------
// <copyright file="SdmxResponseSizeExceedsLimitException.cs" company="EUROSTAT">
// TODO
// </copyright>
// <summary>
//   The response size exceeds limit  exception.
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
    /// has a fixed Sdmx Exception type of SdmxErrorCodeEnumType.ResponseSizeExceedsServiceLimit
    /// </summary>
    [Serializable]
    public class SdmxResponseSizeExceedsLimitException : SdmxException
    {

        #region Constructors and Destructors

        /// <summary>
        /// Creates Exception from an error Message
        /// </summary>
        /// <param name="errorMessage">
        /// The error message
        /// </param>
        public SdmxResponseSizeExceedsLimitException(string errorMessage)
            : base(errorMessage, SdmxErrorCode.GetFromEnum(SdmxErrorCodeEnumType.ResponseSizeExceedsServiceLimit))
        {
        }

        #endregion

    }
}
