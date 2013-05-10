// --------------------------------------------------------------------------------------------------------------------
// <copyright file="IExceptionHandler.cs" company="EUROSTAT">
//   TODO
// </copyright>
// <summary>
//   Contains methods for handling exceptions that are thrown in the system
// </summary>
// --------------------------------------------------------------------------------------------------------------------
namespace Org.Sdmxsource.Sdmx.Api.Exception
{
    /// <summary>
    /// ExceptionHandler is used to handle exceptions that are thrown in the system
    /// </summary>
    public interface IExceptionHandler
    {
        #region Public Methods and Operators

        /// <summary>
        /// Handle exceptions that are thrown in the system
        /// </summary>
        /// <param name="ex">
        /// The SdmxException
        /// </param>
        void HandleException(SdmxException ex);

        #endregion
    }
}
