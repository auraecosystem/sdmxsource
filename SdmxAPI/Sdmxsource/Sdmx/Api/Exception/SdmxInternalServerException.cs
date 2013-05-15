// --------------------------------------------------------------------------------------------------------------------
// <copyright file="SdmxInternalServerException.cs" company="EUROSTAT">
//   TODO
// </copyright>
// <summary>
//   The internal server exception.
// </summary>
// --------------------------------------------------------------------------------------------------------------------
namespace Org.Sdmxsource.Sdmx.Api.Exception
{
    #region Using directives

    using System;

    using Org.Sdmxsource.Sdmx.Api.Constants;
    
    #endregion

    /// <summary>
    /// Access exception is a specialised form of SdmxException which 
    /// has a fixed Sdmx Exception type of SdmxErrorCodeEnumType.NoResultsFound
    /// </summary>
    [Serializable]
    public class SdmxInternalServerException : SdmxException
    {

        #region Constructors and Destructors

        /// <summary>
        /// Creates Exception from an error Message
        /// </summary>
        /// <param name="errorMessage">
        /// The error message
        /// </param>
        public SdmxInternalServerException(string errorMessage)
            : base(errorMessage, SdmxErrorCode.GetFromEnum(SdmxErrorCodeEnumType.NoResultsFound))
        {
        }

        #endregion

    }
}
